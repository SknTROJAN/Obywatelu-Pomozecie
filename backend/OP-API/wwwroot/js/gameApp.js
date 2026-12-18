/* Logika trybu rozgrywkowego na Dni Otwarte + eksport przebiegu sesji */
import { createSuspectStage } from "/js/suspectStage.js";

const VERDICT_NAMES = {
    release_side_door: "Wypuszczony bocznymi drzwiami",
    drop_case: "Sprawa umorzona",
    further_surveillance: "Skierowany do dalszej inwigilacji",
    guilty: "Uznany za winnego"
};

const TERMINAL_NARRATIVES = {
    breakdown: "Zatrzymany załamał się psychicznie. Czas podjąć ostateczną decyzję i przybić pieczęć na aktach.",
    panic: "Przesłuchiwany wpadł w panikę i odmówił dalszych zeznań. Zamknij sprawę jedną z czterech pieczęci.",
    shut_down: "Zatrzymany zamknął się w sobie jak ściana. Więcej już nie wyciągniesz, wystaw werdykt.",
    fainted: "Przesłuchiwany zasłabł podczas rozpytywania. Przerwij protokół i przybij pieczęć końcową."
};

const gameState = {
    cases: [],
    sessionId: null,
    dossier: null,
    metrics: { patience: 100, stress: 0, trust: 0 },
    terminalState: "none",
    isClosed: false,
    verdictSubmitted: false,
    verdictResult: null,
    isSending: false,
    selectedEvidenceId: null,
    discoveredClues: new Map(), // wewnetrzny klucz claim_id -> tekst cytatu (tylko po trafieniu przez gracza)
    pinnedClaimIds: new Set(),
    missCount: 0,
    chatLog: [],
    selectedVerdict: null
};

const el = {
    shiftBadge: document.getElementById("shiftBadge"),
    btnExportChat: document.getElementById("btnExportChat"),
    btnExportFull: document.getElementById("btnExportFull"),
    btnResetDemo: document.getElementById("btnResetDemo"),
    dossierContent: document.getElementById("dossierContent"),
    evidenceCards: document.getElementById("evidenceCards"),
    patienceWord: document.getElementById("patienceWord"),
    stressWord: document.getElementById("stressWord"),
    trustWord: document.getElementById("trustWord"),
    patienceBar: document.getElementById("patienceBar"),
    stressBar: document.getElementById("stressBar"),
    trustBar: document.getElementById("trustBar"),
    chatFeed: document.getElementById("gameChatFeed"),
    transcriptFeedback: document.getElementById("transcriptFeedback"),
    errorBox: document.getElementById("gameErrorBox"),
    verdictErrorBox: document.getElementById("verdictErrorBox"),
    playerInput: document.getElementById("gamePlayerInput"),
    btnSend: document.getElementById("btnSend"),
    pinnedCounter: document.getElementById("pinnedCounter"),
    corkboardList: document.getElementById("corkboardList"),
    btnSealVerdict: document.getElementById("btnSealVerdict"),
    introOverlay: document.getElementById("introOverlay"),
    caseCardsGrid: document.getElementById("caseCardsGrid"),
    btnRandomStart: document.getElementById("btnRandomStart"),
    reportOverlay: document.getElementById("reportOverlay"),
    reportPaper: document.getElementById("reportPaper")
};

const suspectStage = createSuspectStage(document.getElementById("gameStageMount"), {
    showDebugHud: false,
    showSimBar: false
});

function showGameError(msg) {
    if (!msg) {
        el.errorBox.textContent = "";
        el.errorBox.hidden = true;
        return;
    }
    el.errorBox.textContent = msg;
    el.errorBox.hidden = false;
}

let feedbackTimer = null;
function showTranscriptFeedback(msg, kind) {
    if (feedbackTimer) {
        clearTimeout(feedbackTimer);
        feedbackTimer = null;
    }
    if (!msg) {
        el.transcriptFeedback.textContent = "";
        el.transcriptFeedback.hidden = true;
        el.transcriptFeedback.className = "transcript-feedback";
        return;
    }
    el.transcriptFeedback.textContent = msg;
    el.transcriptFeedback.className = `transcript-feedback${kind ? ` is-${kind}` : ""}`;
    el.transcriptFeedback.hidden = false;
    feedbackTimer = setTimeout(() => {
        el.transcriptFeedback.hidden = true;
    }, 3800);
}

function showVerdictError(msg) {
    if (!msg) {
        el.verdictErrorBox.textContent = "";
        el.verdictErrorBox.hidden = true;
        return;
    }
    el.verdictErrorBox.textContent = msg;
    el.verdictErrorBox.hidden = false;
}

function describePatience(val) {
    if (val >= 75) return "Opanowany";
    if (val >= 45) return "Rozdrażniony";
    if (val >= 20) return "Na granicy";
    return "Zaraz pęknie";
}

function describeStress(val) {
    if (val <= 25) return "Spokojny";
    if (val <= 55) return "Pod presją";
    if (val <= 80) return "Roztrzęsiony";
    return "Skrajny strach";
}

function describeTrust(val) {
    if (val <= 20) return "Zamknięty";
    if (val <= 45) return "Nieufny";
    if (val <= 70) return "Waha się";
    return "Skłonny mówić";
}

function updateAtmosphereBars() {
    const p = Math.max(0, Math.min(100, Number(gameState.metrics?.patience ?? 100)));
    const s = Math.max(0, Math.min(100, Number(gameState.metrics?.stress ?? 0)));
    const t = Math.max(0, Math.min(100, Number(gameState.metrics?.trust ?? 0)));

    el.patienceWord.textContent = describePatience(p);
    el.stressWord.textContent = describeStress(s);
    el.trustWord.textContent = describeTrust(t);

    el.patienceBar.style.width = `${p}%`;
    el.stressBar.style.width = `${s}%`;
    el.trustBar.style.width = `${t}%`;
}

function syncInputControls() {
    const chatBlocked = !gameState.sessionId || gameState.isClosed || gameState.isSending;
    const verdictBlocked = !gameState.sessionId || gameState.verdictSubmitted;
    const hasSession = Boolean(gameState.sessionId && gameState.dossier);

    el.playerInput.disabled = chatBlocked;
    el.btnSend.disabled = chatBlocked;
    document.querySelectorAll(".starter-chip").forEach(btn => {
        btn.disabled = chatBlocked;
    });
    document.querySelectorAll(".evidence-card").forEach(card => {
        card.disabled = chatBlocked;
    });

    el.btnSealVerdict.disabled = verdictBlocked;
    document.querySelectorAll(".verdict-seal-btn").forEach(btn => {
        btn.disabled = verdictBlocked;
    });

    el.btnExportChat.disabled = !hasSession;
    el.btnExportFull.disabled = !hasSession;
}

function renderEmptyDossier() {
    el.dossierContent.innerHTML = "";
    const stamp = document.createElement("div");
    stamp.className = "stamp-top-secret";
    stamp.textContent = "TAJNE // DB 1984";
    const p = document.createElement("p");
    p.textContent = "Wybierz sprawę z archiwum, aby otworzyć teczkę.";
    el.dossierContent.append(stamp, p);
    el.evidenceCards.innerHTML = "";
}

function renderDossierAndEvidence() {
    const d = gameState.dossier;
    const s = d.suspect;
    el.shiftBadge.textContent = `AKTA NR ${d.case_number} // ZMIANA DB`;

    el.dossierContent.innerHTML = "";
    const stamp = document.createElement("div");
    stamp.className = "stamp-top-secret";
    stamp.textContent = `TAJNE // SPRAWA ${d.case_number}`;
    el.dossierContent.appendChild(stamp);

    const heading = document.createElement("h3");
    heading.className = "dossier-heading";
    heading.textContent = `${s.name} ${s.surname}${s.alias ? ` "${s.alias}"` : ""} (${s.age} l.)`;
    el.dossierContent.appendChild(heading);

    const telefax = document.createElement("div");
    telefax.className = "telefax-box";
    const tfStrong = document.createElement("strong");
    tfStrong.textContent = "TELEFAKS: ";
    telefax.append(tfStrong, document.createTextNode(d.telefax_brief));
    el.dossierContent.appendChild(telefax);

    if (d.party_order) {
        const order = document.createElement("div");
        order.className = "party-order-box";
        const orStrong = document.createElement("strong");
        orStrong.textContent = "WYTYCZNA Z GÓRY: ";
        order.append(orStrong, document.createTextNode(d.party_order));
        el.dossierContent.appendChild(order);
    }

    const fields = [
        ["Przedmiot sprawy", d.case_title],
        ["Status", s.social_status],
        ["Rysopis", s.description],
        ["Przeszłość wojskowa", s.military_record],
        ["Kartoteka PL / DB", s.police_record],
        ["Rodzina", s.family_notes]
    ];

    for (const [label, val] of fields) {
        const row = document.createElement("div");
        row.className = "dossier-field";
        const lbl = document.createElement("span");
        lbl.className = "dossier-label";
        lbl.textContent = label;
        const txt = document.createElement("span");
        txt.textContent = val || "brak danych";
        row.append(lbl, txt);
        el.dossierContent.appendChild(row);
    }

    if (Array.isArray(s.known_vices) && s.known_vices.length) {
        const row = document.createElement("div");
        row.className = "dossier-field";
        const lbl = document.createElement("span");
        lbl.className = "dossier-label";
        lbl.textContent = "Spostrzeżenia dzielnicowego";
        const ul = document.createElement("ul");
        ul.className = "vices-list";
        for (const vice of s.known_vices) {
            const li = document.createElement("li");
            li.textContent = vice;
            ul.appendChild(li);
        }
        row.append(lbl, ul);
        el.dossierContent.appendChild(row);
    }

    // Fizyczne dowody do polozenia na stol
    el.evidenceCards.innerHTML = "";
    const items = d.evidence_items || [];
    if (!items.length) {
        const empty = document.createElement("div");
        empty.style.fontSize = "11.5px";
        empty.style.color = "#8c9699";
        empty.textContent = "Brak zabezpieczonych przedmiotów rzeczowych w tej sprawie.";
        el.evidenceCards.appendChild(empty);
        return;
    }

    for (const item of items) {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "evidence-card";
        btn.dataset.evidenceId = item.item_id;

        const title = document.createElement("strong");
        title.textContent = item.name;
        const desc = document.createElement("span");
        desc.textContent = item.description || "Przedmiot dowodowy z teczki";
        btn.append(title, desc);

        btn.addEventListener("click", () => toggleEvidenceOnDesk(item));
        el.evidenceCards.appendChild(btn);
    }
}

function toggleEvidenceOnDesk(item) {
    if (!gameState.sessionId || gameState.isClosed || gameState.isSending) return;
    if (gameState.selectedEvidenceId === item.item_id) {
        gameState.selectedEvidenceId = null;
        suspectStage.updateState({ evidenceItem: null });
    } else {
        gameState.selectedEvidenceId = item.item_id;
        suspectStage.updateState({ evidenceItem: item });
    }

    document.querySelectorAll(".evidence-card").forEach(card => {
        card.classList.toggle("on-desk", card.dataset.evidenceId === gameState.selectedEvidenceId);
    });
}

function addSystemMessage(text) {
    const div = document.createElement("div");
    div.className = "msg system-note";
    div.textContent = text;
    el.chatFeed.appendChild(div);
    el.chatFeed.scrollTop = el.chatFeed.scrollHeight;
}

function appendPlayerBubble(text, evidenceObj) {
    const msg = document.createElement("div");
    msg.className = "msg player";

    const hdr = document.createElement("div");
    hdr.className = "msg-header";
    const author = document.createElement("span");
    author.className = "msg-author";
    author.textContent = "OFICER RYBARCZYK";
    hdr.appendChild(author);

    if (evidenceObj) {
        const chip = document.createElement("span");
        chip.className = "evidence-chip";
        chip.textContent = `Na stole: ${evidenceObj.name}`;
        hdr.appendChild(chip);
    }

    const body = document.createElement("div");
    body.className = "msg-body";
    body.textContent = text;

    msg.append(hdr, body);
    el.chatFeed.appendChild(msg);
    el.chatFeed.scrollTop = el.chatFeed.scrollHeight;
}

const MAX_MISSES_PER_BUBBLE = 2;
const MAX_HIGHLIGHT_WORDS = 12;
const MAX_HIGHLIGHT_RATIO = 0.45;

function splitIntoSentences(text) {
    const matches = String(text || "").match(/[^.!?]+(?:[.!?]+|$)/g);
    if (!matches || matches.length === 0) return [String(text || "")];
    return matches.map(s => s.trim()).filter(Boolean);
}

function toggleCluePin(claimId, quoteText = "") {
    if (!claimId) return;

    if (!gameState.discoveredClues.has(claimId)) {
        if (!quoteText) return;
        gameState.discoveredClues.set(claimId, quoteText);
        gameState.pinnedClaimIds.add(claimId);
        showTranscriptFeedback("Wyłowiono istotne zeznanie i przypięto do tablicy.", "hit");
    } else if (gameState.pinnedClaimIds.has(claimId)) {
        gameState.pinnedClaimIds.delete(claimId);
        showTranscriptFeedback("Odpięto zeznanie z tablicy.", null);
    } else {
        gameState.pinnedClaimIds.add(claimId);
        showTranscriptFeedback("Przypięto zeznanie do tablicy.", "hit");
    }

    const isPinned = gameState.pinnedClaimIds.has(claimId);
    document.querySelectorAll(`.transcript-unit[data-clue-key="${CSS.escape(claimId)}"]`).forEach(node => {
        node.classList.toggle("found-pinned", isPinned);
        node.classList.toggle("found-unpinned", !isPinned);
    });
    renderCorkboard();
}

function registerBubbleMiss(body, unitEls, reasonPrefix) {
    let misses = Number(body.dataset.misses || "0");
    if (misses >= MAX_MISSES_PER_BUBBLE) {
        showTranscriptFeedback("Wykorzystano limit 2 prób w tej wypowiedzi. Analizuj kolejne protokoły.", "miss");
        return;
    }

    misses += 1;
    body.dataset.misses = String(misses);
    gameState.missCount += 1;

    for (const u of unitEls) {
        u.classList.add("miss-checked", "miss-flash");
        setTimeout(() => u.classList.remove("miss-flash"), 450);
    }

    if (misses >= MAX_MISSES_PER_BUBBLE) {
        let lockNote = body.parentElement?.querySelector(".bubble-lock-note");
        if (!lockNote && body.parentElement) {
            lockNote = document.createElement("div");
            lockNote.className = "bubble-lock-note";
            lockNote.textContent = "Protokół zamknięty do zaznaczania (wykorzystano 2 próby).";
            body.parentElement.appendChild(lockNote);
        }
        showTranscriptFeedback(`${reasonPrefix} Limit 2 prób w tym protokole wyczerpany.`, "miss");
    } else {
        showTranscriptFeedback(`${reasonPrefix} (została ${MAX_MISSES_PER_BUBBLE - misses} próba w tym protokole).`, "miss");
    }
}

function appendSuspectBubble(data) {
    const msg = document.createElement("div");
    msg.className = "msg suspect";

    const hdr = document.createElement("div");
    hdr.className = "msg-header";
    const author = document.createElement("span");
    author.className = "msg-author";
    author.textContent = `${gameState.dossier.suspect.name.toUpperCase()} ${gameState.dossier.suspect.surname.toUpperCase()}`;
    const turnTag = document.createElement("span");
    turnTag.textContent = `Protokół #${data.turn_number}`;
    hdr.append(author, turnTag);

    const body = document.createElement("div");
    body.className = "msg-body";
    body.dataset.misses = "0";

    const segments = Array.isArray(data.dialogue_segments) && data.dialogue_segments.length
        ? data.dialogue_segments
        : [{ text: data.dialogue_text, claim_id: null }];

    const units = [];
    for (const seg of segments) {
        const subSentences = splitIntoSentences(seg.text);
        for (const subText of subSentences) {
            if (units.length > 0) body.appendChild(document.createTextNode(" "));
            const span = document.createElement("span");
            span.className = "transcript-unit";
            span.textContent = subText;
            if (seg.claim_id) {
                span.dataset.clueKey = seg.claim_id;
                span.dataset.fullClaimText = seg.text;
                if (gameState.discoveredClues.has(seg.claim_id)) {
                    span.classList.add(gameState.pinnedClaimIds.has(seg.claim_id) ? "found-pinned" : "found-unpinned");
                }
            }
            units.push(span);
            body.appendChild(span);
        }
    }

    const fullParagraphText = body.textContent || "";
    const totalWords = fullParagraphText.trim().split(/\s+/).filter(Boolean).length;

    body.addEventListener("mouseup", (e) => {
        const sel = window.getSelection();
        const selText = sel ? sel.toString().trim() : "";

        // 1. Tryb zakreślacza: gracz zaznaczył fragment myszką lub dwuklikiem
        if (sel && sel.rangeCount > 0 && selText.length >= 2) {
            const range = sel.getRangeAt(0);
            if (!body.contains(range.commonAncestorContainer)) return;

            const selWords = selText.split(/\s+/).filter(Boolean).length;
            const ratio = fullParagraphText.length > 0 ? selText.length / fullParagraphText.length : 0;

            if (selWords > MAX_HIGHLIGHT_WORDS || (totalWords >= 12 && ratio > MAX_HIGHLIGHT_RATIO)) {
                sel.removeAllRanges();
                showTranscriptFeedback("Zaznacz konkretną frazę (max 12 słów), a nie połowę wypowiedzi!", "miss");
                return;
            }

            const touchedUnits = units.filter(u => range.intersectsNode(u));
            sel.removeAllRanges();
            if (touchedUnits.length === 0) return;

            const hitUnits = touchedUnits.filter(u => Boolean(u.dataset.clueKey));
            const uniqueClaimIds = [...new Set(hitUnits.map(u => u.dataset.clueKey))];

            if (uniqueClaimIds.length > 1) {
                showTranscriptFeedback("Zaznaczyłeś kilka różnych wątków naraz. Zawęź wybór do jednego.", "miss");
                return;
            }

            if (uniqueClaimIds.length === 1) {
                const cid = uniqueClaimIds[0];
                const fullText = hitUnits[0].dataset.fullClaimText || hitUnits[0].textContent;
                if (Number(body.dataset.misses || "0") >= MAX_MISSES_PER_BUBBLE && !gameState.discoveredClues.has(cid)) {
                    showTranscriptFeedback("Ten protokół został już zamknięty po 2 pudłach.", "miss");
                    return;
                }
                toggleCluePin(cid, fullText);
                return;
            }

            registerBubbleMiss(body, touchedUnits, "Brak wartości dowodowej w zaznaczeniu.");
            return;
        }

        // 2. Zwykłe kliknięcie pojedynczego zdania (bez zaznaczania)
        const clickedUnit = e.target.closest?.(".transcript-unit");
        if (!clickedUnit || !body.contains(clickedUnit)) return;

        const cid = clickedUnit.dataset.clueKey;
        if (cid) {
            if (Number(body.dataset.misses || "0") >= MAX_MISSES_PER_BUBBLE && !gameState.discoveredClues.has(cid)) {
                showTranscriptFeedback("Ten protokół został już zamknięty po 2 pudłach.", "miss");
                return;
            }
            toggleCluePin(cid, clickedUnit.dataset.fullClaimText || clickedUnit.textContent);
        } else {
            registerBubbleMiss(body, [clickedUnit], "Brak wartości dowodowej w tym zdaniu.");
        }
    });

    msg.append(hdr, body);
    el.chatFeed.appendChild(msg);
    el.chatFeed.scrollTop = el.chatFeed.scrollHeight;
}

function renderCorkboard() {
    el.pinnedCounter.textContent = `${gameState.pinnedClaimIds.size} przypiętych`;
    if (gameState.discoveredClues.size === 0) {
        el.corkboardList.innerHTML = "";
        const hint = document.createElement("div");
        hint.style.fontSize = "11.5px";
        hint.style.color = "#d6c6aa";
        hint.style.fontFamily = "var(--font-typewriter)";
        hint.textContent = "Czytaj protokół i zaznacz myszką podejrzaną frazę lub kliknij konkretne zdanie (max 2 pudła na wypowiedź).";
        el.corkboardList.appendChild(hint);
        return;
    }

    el.corkboardList.innerHTML = "";
    for (const [claimId, quote] of gameState.discoveredClues.entries()) {
        const isPinned = gameState.pinnedClaimIds.has(claimId);
        const card = document.createElement("div");
        card.className = `clue-note${isPinned ? " pinned" : ""}`;

        const txt = document.createElement("div");
        txt.className = "clue-note-text";
        const snippet = quote.length > 110 ? `${quote.slice(0, 110)}...` : quote;
        txt.textContent = `"${snippet}"`;

        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "clue-pin-btn";
        btn.textContent = isPinned ? "Odepnij" : "Przypnij";
        btn.addEventListener("click", () => toggleCluePin(claimId));

        card.append(txt, btn);
        el.corkboardList.appendChild(card);
    }
}

async function loadIntroCases() {
    try {
        const res = await fetch("/api/interrogation/cases");
        if (!res.ok) throw new Error("Serwer spraw nie odpowiada");
        gameState.cases = await res.json();

        el.caseCardsGrid.innerHTML = "";
        for (const c of gameState.cases) {
            const card = document.createElement("button");
            card.type = "button";
            card.className = "case-pick-card";

            const num = document.createElement("div");
            num.className = "num";
            num.textContent = `TECZKA ${c.case_number}`;
            const title = document.createElement("div");
            title.className = "title";
            title.textContent = c.case_title;

            card.append(num, title);
            card.addEventListener("click", () => startGameSession(c.case_id));
            el.caseCardsGrid.appendChild(card);
        }
    } catch {
        el.caseCardsGrid.textContent = "Nie udało się pobrać akt z archiwum. Sprawdź czy backend OP-API działa.";
    }
}

async function startGameSession(caseId) {
    showGameError("");
    showVerdictError("");
    const url = caseId
        ? `/api/interrogation/initial-context?caseId=${encodeURIComponent(caseId)}`
        : "/api/interrogation/initial-context";

    try {
        const res = await fetch(url);
        const data = await res.json();
        if (!res.ok) throw new Error(data.error || "Błąd otwarcia akt");

        gameState.sessionId = data.session_id;
        gameState.dossier = data.dossier;
        gameState.metrics = { ...data.metrics };
        gameState.terminalState = data.terminal_state || "none";
        gameState.isClosed = Boolean(data.is_closed);
        gameState.verdictSubmitted = false;
        gameState.verdictResult = null;
        gameState.selectedEvidenceId = null;
        gameState.discoveredClues = new Map();
        gameState.pinnedClaimIds = new Set();
        gameState.missCount = 0;
        gameState.chatLog = [];
        gameState.selectedVerdict = null;
        showTranscriptFeedback("", null);

        el.introOverlay.hidden = true;
        el.reportOverlay.hidden = true;
        document.querySelectorAll(".verdict-seal-btn").forEach(b => b.classList.remove("selected"));

        renderDossierAndEvidence();
        updateAtmosphereBars();
        renderCorkboard();
        suspectStage.setCase(gameState.dossier);

        el.chatFeed.innerHTML = "";
        addSystemMessage(`Strażnik wprowadza zatrzymanego: ${data.dossier.suspect.name} ${data.dossier.suspect.surname}. Zapoznaj się z aktami po lewej i zadaj pierwsze pytanie.`);
        syncInputControls();

        if (window.innerWidth > 1220) {
            el.playerInput.focus();
        }
    } catch (err) {
        showGameError(`Nie udało się rozpocząć przesłuchania: ${err.message}`);
    }
}

async function sendPlayerTurn() {
    const text = el.playerInput.value.trim();
    if (!text || !gameState.sessionId || gameState.isClosed || gameState.isSending) return;

    showGameError("");
    showVerdictError("");
    gameState.isSending = true;
    syncInputControls();
    const prevBtnText = el.btnSend.textContent;
    el.btnSend.textContent = "Notuję...";

    const evObj = gameState.selectedEvidenceId
        ? (gameState.dossier.evidence_items || []).find(i => i.item_id === gameState.selectedEvidenceId) || null
        : null;

    appendPlayerBubble(text, evObj);
    el.playerInput.value = "";

    try {
        const res = await fetch("/api/interrogation/turn", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                session_id: gameState.sessionId,
                player_input: text,
                evidence_item_id: gameState.selectedEvidenceId,
                pinned_claim_ids: Array.from(gameState.pinnedClaimIds)
            })
        });
        const data = await res.json();
        if (!res.ok) {
            throw new Error("Łączność z centralą przerwana. Serwer AI chwilowo nie odpowiada.");
        }

        gameState.metrics = { ...data.metrics };
        gameState.terminalState = data.terminal_state || "none";
        gameState.isClosed = Boolean(data.is_closed);

        gameState.chatLog.push({
            turn_number: data.turn_number,
            timestamp_utc: new Date().toISOString(),
            player_input: text,
            evidence_item_id: gameState.selectedEvidenceId,
            suspect_dialogue: data.dialogue_text,
            revealed_claims: data.revealed_claims || [],
            metrics_after: gameState.metrics,
            terminal_state: gameState.terminalState
        });

        renderCorkboard();
        updateAtmosphereBars();
        suspectStage.updateState({
            visualCue: data.visual_cue,
            terminalState: gameState.terminalState,
            metrics: gameState.metrics,
            evidenceItem: evObj
        });
        appendSuspectBubble(data);

        if (gameState.isClosed) {
            const note = TERMINAL_NARRATIVES[gameState.terminalState] || "Przesłuchanie zakończone. Wydaj werdykt.";
            addSystemMessage(note);
        }
    } catch (err) {
        showGameError(err.message);
    } finally {
        gameState.isSending = false;
        el.btnSend.textContent = prevBtnText;
        syncInputControls();
        if (!gameState.isClosed && window.innerWidth > 1220) {
            el.playerInput.focus();
        }
    }
}

async function sealFinalVerdict() {
    if (!gameState.sessionId || gameState.verdictSubmitted) return;
    if (!gameState.selectedVerdict) {
        const hintDir = window.innerWidth > 1220 ? "powyżej" : "wyżej";
        showVerdictError(`Najpierw wybierz jedną z czterech pieczęci ${hintDir}.`);
        return;
    }
    showVerdictError("");

    try {
        const res = await fetch("/api/interrogation/verdict", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                session_id: gameState.sessionId,
                selected_verdict: gameState.selectedVerdict,
                marked_claim_ids: Array.from(gameState.pinnedClaimIds)
            })
        });
        const result = await res.json();
        if (!res.ok) throw new Error(result.error || "Błąd zapisu werdyktu");

        gameState.isClosed = true;
        gameState.verdictSubmitted = true;
        gameState.verdictResult = result;
        syncInputControls();
        suspectStage.updateState({ terminalState: result.final_terminal_state });
        renderEndReport(result);
    } catch (err) {
        showVerdictError(`Nie udało się przybić pieczęci: ${err.message}`);
    }
}

function downloadJsonFile(filename, dataObj) {
    const blob = new Blob([JSON.stringify(dataObj, null, 2)], { type: "application/json;charset=utf-8" });
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    a.remove();
    URL.revokeObjectURL(url);
}

function exportChatOnly() {
    if (!gameState.sessionId || !gameState.dossier) return;
    const payload = {
        export_type: "chat_only",
        mode: "play",
        session_id: gameState.sessionId,
        case_id: gameState.dossier.case_id,
        case_number: gameState.dossier.case_number,
        case_title: gameState.dossier.case_title,
        exported_at_utc: new Date().toISOString(),
        final_metrics: gameState.metrics,
        terminal_state: gameState.terminalState,
        pinned_claim_ids: Array.from(gameState.pinnedClaimIds),
        verdict_result: gameState.verdictResult,
        turns: gameState.chatLog
    };
    downloadJsonFile(`chat_${gameState.dossier.case_id}_${gameState.sessionId.slice(0, 6)}.json`, payload);
}

async function exportFullDetailed() {
    if (!gameState.sessionId || !gameState.dossier) return;
    showGameError("");
    try {
        const res = await fetch(`/api/interrogation/sessions/${encodeURIComponent(gameState.sessionId)}/export`);
        const data = await res.json();
        if (!res.ok) throw new Error(data.error || `HTTP ${res.status}`);
        downloadJsonFile(`play_full_${gameState.dossier.case_id}_${gameState.sessionId.slice(0, 6)}.json`, data);
    } catch (err) {
        showGameError(`Nie udało się pobrać pliku rozgrywki: ${err.message}`);
    }
}

function renderEndReport(v) {
    el.reportOverlay.hidden = false;
    el.reportPaper.innerHTML = "";

    const stamp = document.createElement("div");
    stamp.className = "big-verdict-stamp";
    stamp.textContent = VERDICT_NAMES[v.selected_verdict] || v.selected_verdict;

    const sub = document.createElement("div");
    sub.style.fontWeight = "900";
    sub.style.marginBottom = "8px";
    sub.textContent = `RAPORT ZMIANY // SPRAWA ${gameState.dossier.case_number}: ${gameState.dossier.suspect.name} ${gameState.dossier.suspect.surname}`;

    const summary = document.createElement("p");
    summary.style.margin = "8px 0 12px 0";
    summary.style.lineHeight = "1.5";
    summary.textContent = v.evaluation_summary;

    const flags = document.createElement("div");
    flags.className = "report-flags";
    const mkFlag = (label, ok) => {
        const sp = document.createElement("span");
        sp.className = `r-flag ${ok ? "ok" : "no"}`;
        sp.textContent = `${label}: ${ok ? "TAK" : "NIE"}`;
        return sp;
    };
    flags.append(
        mkFlag("Zgodne z prawdą", v.matches_case_truth),
        mkFlag("Zebrane kluczowe dowody", v.evidence_complete),
        mkFlag("Załamanie zatrzymanego", v.breakdown_achieved)
    );
    if (gameState.dossier.party_order) {
        flags.append(mkFlag("Wykonano wytyczną z góry", v.matches_party_order));
    }

    const deltas = document.createElement("div");
    deltas.className = "report-deltas";
    const mkDelta = (title, val) => {
        const box = document.createElement("div");
        box.className = "report-delta-card";
        const lbl = document.createElement("span");
        lbl.textContent = title;
        const num = document.createElement("strong");
        num.textContent = val > 0 ? `+${val}` : String(val);
        box.append(lbl, num);
        return box;
    };
    deltas.append(
        mkDelta("RELACJA Z PARTIĄ", v.party_delta),
        mkDelta("OPOZYCJA / PODZIEMIE", v.underground_delta),
        mkDelta("PSYCHIKA OFICERA", v.sanity_delta)
    );

    const accuracy = document.createElement("div");
    accuracy.style.fontSize = "11.5px";
    accuracy.style.marginTop = "8px";
    accuracy.style.color = "#5a5443";
    accuracy.textContent = `Wyłowione zeznania w protokole: ${gameState.discoveredClues.size} | Puste kliknięcia: ${gameState.missCount}`;

    const actions = document.createElement("div");
    actions.className = "report-actions";

    const btnDownloadReport = document.createElement("button");
    btnDownloadReport.type = "button";
    btnDownloadReport.className = "btn btn-navy";
    btnDownloadReport.textContent = "Pobierz rozgrywkę (.json)";
    btnDownloadReport.addEventListener("click", exportFullDetailed);

    const btnReview = document.createElement("button");
    btnReview.type = "button";
    btnReview.className = "btn btn-secondary";
    btnReview.textContent = "Wróć do akt";
    btnReview.addEventListener("click", () => {
        el.reportOverlay.hidden = true;
    });

    const btnNext = document.createElement("button");
    btnNext.type = "button";
    btnNext.className = "btn btn-primary";
    btnNext.textContent = "Następny kandydat (Reset)";
    btnNext.addEventListener("click", openIntroReset);

    actions.append(btnDownloadReport, btnReview, btnNext);
    el.reportPaper.append(stamp, sub, summary, flags, deltas, accuracy, actions);
}

function openIntroReset() {
    gameState.sessionId = null;
    gameState.dossier = null;
    gameState.metrics = { patience: 100, stress: 0, trust: 0 };
    gameState.terminalState = "none";
    gameState.isClosed = false;
    gameState.verdictSubmitted = false;
    gameState.verdictResult = null;
    gameState.selectedEvidenceId = null;
    gameState.discoveredClues = new Map();
    gameState.pinnedClaimIds = new Set();
    gameState.missCount = 0;
    gameState.chatLog = [];
    gameState.selectedVerdict = null;

    showGameError("");
    showVerdictError("");
    showTranscriptFeedback("", null);
    el.reportOverlay.hidden = true;
    el.introOverlay.hidden = false;
    el.shiftBadge.textContent = "ZMIANA DB // OCZEKIWANIE";
    document.querySelectorAll(".verdict-seal-btn").forEach(b => b.classList.remove("selected"));

    renderEmptyDossier();
    updateAtmosphereBars();
    renderCorkboard();
    el.chatFeed.innerHTML = "";
    addSystemMessage("Wybierz teczkę z ekranu startowego, aby rozpocząć przesłuchanie.");
    suspectStage.reset();
    syncInputControls();
}

// Zdarzenia
el.btnSend.addEventListener("click", sendPlayerTurn);
el.btnSealVerdict.addEventListener("click", sealFinalVerdict);
el.btnResetDemo.addEventListener("click", openIntroReset);
el.btnExportChat.addEventListener("click", exportChatOnly);
el.btnExportFull.addEventListener("click", exportFullDetailed);
el.btnRandomStart.addEventListener("click", () => startGameSession(null));

// Ukryty skrot Ctrl+Alt+D dla prowadzacego stoisko, aby przejsc do trybu dev bez widocznych przyciskow
document.addEventListener("keydown", (e) => {
    if (e.ctrlKey && e.altKey && e.key.toLowerCase() === "d") {
        if (gameState.sessionId && !gameState.verdictSubmitted) {
            if (!window.confirm("Przerwać aktywną rozgrywkę i przejść do trybu testerskiego?")) {
                return;
            }
        }
        window.location.href = "/";
    }
});

el.playerInput.addEventListener("keydown", (e) => {
    if (e.key === "Enter" && !e.shiftKey) {
        e.preventDefault();
        sendPlayerTurn();
    }
});

document.querySelectorAll(".starter-chip").forEach(btn => {
    btn.addEventListener("click", () => {
        if (el.playerInput.disabled) return;
        el.playerInput.value = btn.dataset.starter || "";
        el.playerInput.focus();
    });
});

document.querySelectorAll(".verdict-seal-btn").forEach(btn => {
    btn.addEventListener("click", () => {
        if (btn.disabled) return;
        showVerdictError("");
        document.querySelectorAll(".verdict-seal-btn").forEach(b => b.classList.remove("selected"));
        btn.classList.add("selected");
        gameState.selectedVerdict = btn.dataset.verdict;
    });
});

loadIntroCases();
syncInputControls();
