/* Modul kontrolera sceny pokoju przesluchan (SuspectStage) */
import { renderSuspectSvg } from "./suspectSvgFallback.js";

export const VISUAL_CUE_CONFIG = {
    calm: { label: "Spokojny / Pilnuje się", tint: "rgba(201, 138, 44, 0.14)" },
    nervous: { label: "Nerwowy / Ucieka wzrokiem", tint: "rgba(224, 173, 88, 0.2)" },
    sweating: { label: "Spocony / Silny stres", tint: "rgba(224, 152, 64, 0.26)" },
    angry: { label: "Rozwścieczony / Wzburzony", tint: "rgba(201, 43, 32, 0.25)" },
    defensive: { label: "Defensywny / Zamyka się", tint: "rgba(116, 136, 168, 0.18)" },
    broken: { label: "Złamany / Skruszony", tint: "rgba(143, 150, 69, 0.2)" },
    fainting: { label: "Słabnie / Na granicy omdlenia", tint: "rgba(160, 175, 170, 0.12)" }
};

export const TERMINAL_STATE_CONFIG = {
    none: null,
    breakdown: { label: "Załamanie: przyznaje się", isSuccess: true },
    panic: { label: "Panika: przerywa zeznania", isSuccess: false },
    shut_down: { label: "Mur milczenia: odmawia rozmowy", isSuccess: false },
    fainted: { label: "Zasłabnięcie: wezwać lekarza", isSuccess: false }
};

export function createSuspectStage(containerEl, options = {}) {
    if (!containerEl) {
        throw new Error("Brak kontenera DOM dla SuspectStage.");
    }

    const assetBase = options.assetBasePath || "/assets/suspects";
    const showDebugHud = options.showDebugHud !== false;
    const showSimBar = options.showSimBar !== false;
    const imageCache = new Map(); // url -> "ok" | "missing"

    const stageState = {
        dossier: null,
        visualCue: "calm",
        terminalState: "none",
        metrics: { patience: 100, stress: 0, trust: 0 },
        evidenceItem: null
    };

    // Budowa DOM raz przy inicjalizacji
    containerEl.innerHTML = "";
    const root = document.createElement("div");
    root.className = "stage-root";
    root.dataset.cue = "calm";
    root.dataset.terminal = "none";

    const viewport = document.createElement("div");
    viewport.className = "stage-viewport";

    const lamp = document.createElement("div");
    lamp.className = "stage-lamp-fixture";

    const lightCone = document.createElement("div");
    lightCone.className = "stage-light-cone";

    const portraitWrap = document.createElement("div");
    portraitWrap.className = "stage-portrait-wrap";

    const emptyNotice = document.createElement("div");
    emptyNotice.className = "stage-empty-chair";
    emptyNotice.textContent = "Puste krzesło pod lampą DB. Załaduj lub wylosuj sprawę u góry.";

    const hudLeft = document.createElement("div");
    hudLeft.className = "stage-hud-left";
    const suspectPill = document.createElement("div");
    suspectPill.className = "stage-pill";
    suspectPill.textContent = "Brak zatrzymanego";
    const sourcePill = document.createElement("div");
    sourcePill.className = "stage-pill source-pill";
    sourcePill.textContent = "Tryb: oczekiwanie";
    sourcePill.hidden = !showDebugHud;
    hudLeft.append(suspectPill, sourcePill);

    const hudRight = document.createElement("div");
    hudRight.className = "stage-hud-right";
    hudRight.hidden = !showDebugHud;
    const cuePill = document.createElement("div");
    cuePill.className = "stage-pill cue-accent";
    cuePill.textContent = "Mimika: -";
    hudRight.append(cuePill);

    const deskEvidenceEl = document.createElement("div");
    deskEvidenceEl.className = "stage-desk-evidence";
    deskEvidenceEl.hidden = true;

    const terminalBannerEl = document.createElement("div");
    terminalBannerEl.className = "stage-terminal-banner";
    terminalBannerEl.hidden = true;

    viewport.append(lamp, lightCone, portraitWrap, emptyNotice, hudLeft, hudRight, deskEvidenceEl, terminalBannerEl);

    // Pasek symulacji wszystkich 7 VisualCue
    const simBar = document.createElement("div");
    simBar.className = "stage-sim-bar";
    simBar.hidden = !showSimBar;
    const simLabel = document.createElement("span");
    simLabel.className = "stage-sim-label";
    simLabel.textContent = "Podgląd mimiki:";
    simBar.appendChild(simLabel);

    const cueButtons = new Map();
    for (const cueKey of Object.keys(VISUAL_CUE_CONFIG)) {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "stage-sim-btn";
        btn.textContent = cueKey;
        btn.title = VISUAL_CUE_CONFIG[cueKey].label;
        btn.disabled = true;
        btn.addEventListener("click", () => simulateCue(cueKey));
        cueButtons.set(cueKey, btn);
        simBar.appendChild(btn);
    }

    root.append(viewport, simBar);
    containerEl.appendChild(root);

    function buildAssetUrl(caseId, cue) {
        return `${assetBase}/${encodeURIComponent(caseId)}/${encodeURIComponent(cue)}.png`;
    }

    function probeImage(url) {
        if (imageCache.has(url)) {
            return Promise.resolve(imageCache.get(url) === "ok");
        }
        return new Promise((resolve) => {
            const img = new Image();
            img.onload = () => {
                imageCache.set(url, "ok");
                resolve(true);
            };
            img.onerror = () => {
                imageCache.set(url, "missing");
                resolve(false);
            };
            img.src = url;
        });
    }

    async function preloadCaseAssets(caseId) {
        if (!caseId) return;
        await Promise.all(
            Object.keys(VISUAL_CUE_CONFIG).map((cue) => probeImage(buildAssetUrl(caseId, cue)))
        );
        if (stageState.dossier?.case_id === caseId) {
            renderPortrait();
        }
    }

    function renderPortrait() {
        if (!stageState.dossier) {
            portraitWrap.innerHTML = "";
            emptyNotice.hidden = false;
            sourcePill.textContent = "Tryb: oczekiwanie";
            return;
        }

        emptyNotice.hidden = true;
        const caseId = stageState.dossier.case_id;
        const targetUrl = buildAssetUrl(caseId, stageState.visualCue);
        const calmUrl = buildAssetUrl(caseId, "calm");

        let chosenUrl = null;
        if (imageCache.get(targetUrl) === "ok") {
            chosenUrl = targetUrl;
            sourcePill.textContent = `Sprite PNG (${stageState.visualCue})`;
        } else if (imageCache.get(calmUrl) === "ok") {
            chosenUrl = calmUrl;
            sourcePill.textContent = "Sprite PNG (calm + efekty)";
        }

        if (chosenUrl) {
            let img = portraitWrap.querySelector("img.stage-portrait-img");
            if (!img) {
                portraitWrap.innerHTML = "";
                img = document.createElement("img");
                img.className = "stage-portrait-img";
                img.alt = `${stageState.dossier.suspect?.name || ""} ${stageState.dossier.suspect?.surname || ""}`.trim();
                portraitWrap.appendChild(img);
            }
            if (img.getAttribute("src") !== chosenUrl) {
                img.src = chosenUrl;
            }
            img.onerror = () => {
                imageCache.set(chosenUrl, "missing");
                renderSvgFallback();
            };
            return;
        }

        renderSvgFallback();
    }

    function renderSvgFallback() {
        sourcePill.textContent = "Tryb: SVG (brak PNG dla sprawy)";
        portraitWrap.innerHTML = renderSuspectSvg({
            suspect: stageState.dossier?.suspect,
            visualCue: stageState.visualCue,
            terminalState: stageState.terminalState,
            metrics: stageState.metrics
        });
    }

    function applyVisuals() {
        const cueInfo = VISUAL_CUE_CONFIG[stageState.visualCue] || VISUAL_CUE_CONFIG.calm;
        const stress = Math.max(0, Math.min(100, Number(stageState.metrics?.stress ?? 25)));
        const patience = Math.max(0, Math.min(100, Number(stageState.metrics?.patience ?? 100)));
        const trust = Math.max(0, Math.min(100, Number(stageState.metrics?.trust ?? 20)));

        root.dataset.cue = stageState.visualCue;
        root.dataset.terminal = stageState.terminalState;
        root.dataset.stressHigh = stress >= 75 ? "true" : "false";

        root.style.setProperty("--stress-norm", (stress / 100).toFixed(2));
        root.style.setProperty("--patience-norm", (patience / 100).toFixed(2));
        root.style.setProperty("--trust-norm", (trust / 100).toFixed(2));
        root.style.setProperty("--cue-tint", cueInfo.tint);

        cuePill.textContent = `${stageState.visualCue.toUpperCase()} // ${cueInfo.label}`;

        const terminalInfo = TERMINAL_STATE_CONFIG[stageState.terminalState] || null;
        if (terminalInfo) {
            terminalBannerEl.hidden = false;
            terminalBannerEl.textContent = terminalInfo.label;
            terminalBannerEl.classList.toggle("is-success", terminalInfo.isSuccess);
        } else {
            terminalBannerEl.hidden = true;
        }

        if (stageState.evidenceItem) {
            deskEvidenceEl.hidden = false;
            deskEvidenceEl.textContent = `Na stole: ${stageState.evidenceItem.name}`;
        } else {
            deskEvidenceEl.hidden = true;
        }

        for (const [key, btn] of cueButtons.entries()) {
            btn.disabled = !stageState.dossier;
            btn.classList.toggle("active", Boolean(stageState.dossier) && key === stageState.visualCue);
        }

        renderPortrait();
    }

    function setCase(dossier) {
        stageState.dossier = dossier || null;
        stageState.visualCue = "calm";
        stageState.terminalState = "none";
        stageState.metrics = dossier?.initial_metrics
            ? { ...dossier.initial_metrics }
            : { patience: 100, stress: 0, trust: 0 };
        stageState.evidenceItem = null;

        if (dossier?.suspect) {
            const aliasPart = dossier.suspect.alias ? ` "${dossier.suspect.alias}"` : "";
            suspectPill.textContent = `${dossier.suspect.name} ${dossier.suspect.surname}${aliasPart} (${dossier.suspect.age} l.)`;
        } else {
            suspectPill.textContent = "Brak zatrzymanego";
        }

        applyVisuals();
        if (dossier?.case_id) {
            preloadCaseAssets(dossier.case_id);
        }
    }

    function updateState({ visualCue, terminalState, metrics, evidenceItem } = {}) {
        if (visualCue && VISUAL_CUE_CONFIG[visualCue]) {
            stageState.visualCue = visualCue;
        }
        if (terminalState !== undefined) {
            stageState.terminalState = TERMINAL_STATE_CONFIG[terminalState] !== undefined ? terminalState : "none";
        }
        if (metrics) {
            stageState.metrics = { ...stageState.metrics, ...metrics };
        }
        if (evidenceItem !== undefined) {
            stageState.evidenceItem = evidenceItem;
        }
        applyVisuals();
    }

    function simulateCue(cueKey) {
        if (!stageState.dossier || !VISUAL_CUE_CONFIG[cueKey]) return;
        stageState.visualCue = cueKey;
        applyVisuals();
        if (typeof options.onSimulatedCue === "function") {
            options.onSimulatedCue(cueKey);
        }
    }

    function reset() {
        setCase(null);
    }

    applyVisuals();

    return {
        setCase,
        updateState,
        simulateCue,
        reset
    };
}
