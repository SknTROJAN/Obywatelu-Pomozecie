/* Proceduralny generator awaryjnego portretu SVG dla nowych lub brakujacych spraw */

const SVG_EXPRESSIONS = {
    calm: {
        browLeft: "M66,78 Q78,74 90,77",
        browRight: "M110,77 Q122,74 134,78",
        eyeScaleY: 1,
        pupilOffsetX: 0,
        pupilOffsetY: 0,
        mouthPath: "M84,126 Q100,127 116,126",
        headTilt: 0,
        headShiftY: 0,
        sweatDrops: false,
        flushOpacity: 0.05,
        paleOverlay: 0
    },
    nervous: {
        browLeft: "M66,79 Q78,70 90,74",
        browRight: "M110,74 Q122,70 134,79",
        eyeScaleY: 1.15,
        pupilOffsetX: 3,
        pupilOffsetY: -1,
        mouthPath: "M83,128 Q94,124 100,127 Q108,130 117,126",
        headTilt: -1.5,
        headShiftY: 0,
        sweatDrops: false,
        flushOpacity: 0.12,
        paleOverlay: 0.05
    },
    sweating: {
        browLeft: "M66,80 Q77,69 91,73",
        browRight: "M109,73 Q123,69 134,80",
        eyeScaleY: 1.2,
        pupilOffsetX: -2,
        pupilOffsetY: 1,
        mouthPath: "M84,129 Q100,121 116,129",
        headTilt: 1,
        headShiftY: 2,
        sweatDrops: true,
        flushOpacity: 0.24,
        paleOverlay: 0.08
    },
    angry: {
        browLeft: "M66,72 L92,81",
        browRight: "M108,81 L134,72",
        eyeScaleY: 0.72,
        pupilOffsetX: 0,
        pupilOffsetY: 0,
        mouthPath: "M82,130 Q100,122 118,130",
        headTilt: 0,
        headShiftY: -3,
        sweatDrops: false,
        flushOpacity: 0.32,
        paleOverlay: 0
    },
    defensive: {
        browLeft: "M66,76 Q78,75 91,78",
        browRight: "M109,78 Q122,75 134,76",
        eyeScaleY: 0.65,
        pupilOffsetX: -4,
        pupilOffsetY: 0,
        mouthPath: "M86,127 L114,127",
        headTilt: 3,
        headShiftY: 3,
        sweatDrops: false,
        flushOpacity: 0.08,
        paleOverlay: 0.05
    },
    broken: {
        browLeft: "M66,82 Q78,74 91,71",
        browRight: "M109,71 Q122,74 134,82",
        eyeScaleY: 0.55,
        pupilOffsetX: 0,
        pupilOffsetY: 3,
        mouthPath: "M83,132 Q100,121 117,132",
        headTilt: -3,
        headShiftY: 8,
        sweatDrops: true,
        flushOpacity: 0.14,
        paleOverlay: 0.18
    },
    fainting: {
        browLeft: "M66,80 Q78,76 90,77",
        browRight: "M110,77 Q122,76 134,80",
        eyeScaleY: 0.25,
        pupilOffsetX: 1,
        pupilOffsetY: -3,
        mouthPath: "M88,129 Q100,135 112,129",
        headTilt: -6,
        headShiftY: 11,
        sweatDrops: true,
        flushOpacity: 0,
        paleOverlay: 0.42
    }
};

export function renderSuspectSvg({ suspect, visualCue = "calm", terminalState = "none", metrics = {} }) {
    const expr = SVG_EXPRESSIONS[visualCue] || SVG_EXPRESSIONS.calm;
    const isOlder = Number(suspect?.age || 35) >= 50;
    const stress = Number(metrics?.stress ?? 25);

    const coatColor = isOlder ? "#4e5334" : "#3b4338";
    const skinTone = isOlder ? "#c6ab8f" : "#d4baa0";
    const hairColor = isOlder ? "#9b9d99" : "#2b241e";
    const showSweat = expr.sweatDrops || stress >= 75;
    const tilt = terminalState === "fainted" ? -9 : expr.headTilt;
    const shiftY = terminalState === "fainted" ? 15 : expr.headShiftY;
    const eyeScale = terminalState === "fainted" ? 0.18 : expr.eyeScaleY;

    const eyeRy = Math.max(1.4, (5.5 * eyeScale)).toFixed(2);
    const leftEyeY = 92;
    const rightEyeY = 92;
    const initial = `${(suspect?.name || "?")[0] || ""}${(suspect?.surname || "?")[0] || ""}`.toUpperCase();

    return `
    <svg class="stage-portrait-svg" viewBox="0 0 200 185" xmlns="http://www.w3.org/2000/svg" role="img" aria-label="Portret przesluchiwanego">
        <defs>
            <radialGradient id="svgLampGrad" cx="50%" cy="15%" r="72%">
                <stop offset="0%" stop-color="#e0ad58" stop-opacity="0.22"/>
                <stop offset="60%" stop-color="#191d1f" stop-opacity="0.1"/>
                <stop offset="100%" stop-color="#090b0c" stop-opacity="0.72"/>
            </radialGradient>
        </defs>

        <rect width="200" height="185" fill="#171b1d"/>
        <line x1="20" y1="30" x2="180" y2="30" stroke="#252b2e" stroke-width="1"/>
        <line x1="20" y1="60" x2="180" y2="60" stroke="#252b2e" stroke-width="1"/>
        <line x1="20" y1="90" x2="180" y2="90" stroke="#252b2e" stroke-width="1"/>
        <text x="14" y="23" fill="#465054" font-family="Courier New, monospace" font-size="9">AKT // ${initial}</text>

        <g transform="translate(0, ${shiftY}) rotate(${tilt}, 100, 145)">
            <!-- Ramiona i kufajka / kurtka -->
            <path d="M32,185 C36,146 60,136 100,136 C140,136 164,146 168,185 Z" fill="${coatColor}" stroke="#1b1e17" stroke-width="2"/>
            <path d="M84,137 L100,162 L116,137" fill="#232624" stroke="#151716" stroke-width="1.5"/>
            <rect x="90" y="124" width="20" height="22" rx="4" fill="#ab9074"/>

            <!-- Glowa i uszy -->
            <ellipse cx="62" cy="96" rx="5.5" ry="11" fill="#b4977b"/>
            <ellipse cx="138" cy="96" rx="5.5" ry="11" fill="#b4977b"/>
            <path d="M64,76 C64,46 136,46 136,76 C137,108 124,139 100,141 C76,139 63,108 64,76 Z" fill="${skinTone}" stroke="#231c15" stroke-width="1.8"/>

            <!-- Rumieniec stresu / zlosci lub bladnaca cera -->
            <ellipse cx="80" cy="109" rx="10" ry="6" fill="#a83226" opacity="${expr.flushOpacity}"/>
            <ellipse cx="120" cy="109" rx="10" ry="6" fill="#a83226" opacity="${expr.flushOpacity}"/>
            ${expr.paleOverlay > 0 ? `<path d="M64,76 C64,46 136,46 136,76 C137,108 124,139 100,141 C76,139 63,108 64,76 Z" fill="#e5ece8" opacity="${expr.paleOverlay}"/>` : ""}

            <!-- Wlosy -->
            <path d="M62,79 C60,46 84,36 102,38 C124,39 140,51 138,79 C132,62 119,56 100,56 C82,56 68,62 62,79 Z" fill="${hairColor}"/>

            <!-- Zmarszczki u starszego podejrzanego -->
            ${isOlder ? `
                <path d="M80,67 Q100,64 120,67" fill="none" stroke="#856e57" stroke-width="1.2" opacity="0.7"/>
                <path d="M74,106 Q77,118 82,126" fill="none" stroke="#856e57" stroke-width="1.2" opacity="0.65"/>
                <path d="M126,106 Q123,118 118,126" fill="none" stroke="#856e57" stroke-width="1.2" opacity="0.65"/>
                <path d="M74,122 Q100,146 126,122 C122,136 112,142 100,142 C88,142 78,136 74,122 Z" fill="#706d67" opacity="0.32"/>
            ` : ""}

            <!-- Brwi -->
            <path d="${expr.browLeft}" fill="none" stroke="#231c15" stroke-width="3" stroke-linecap="round"/>
            <path d="${expr.browRight}" fill="none" stroke="#231c15" stroke-width="3" stroke-linecap="round"/>

            <!-- Oczy i zrenice -->
            <ellipse cx="81" cy="${leftEyeY}" rx="8.5" ry="${eyeRy}" fill="#efe9dc" stroke="#231c15" stroke-width="1.4"/>
            <ellipse cx="119" cy="${rightEyeY}" rx="8.5" ry="${eyeRy}" fill="#efe9dc" stroke="#231c15" stroke-width="1.4"/>
            <circle cx="${81 + expr.pupilOffsetX}" cy="${leftEyeY + expr.pupilOffsetY}" r="${Math.min(3.3, Number(eyeRy))}" fill="#1a1715"/>
            <circle cx="${119 + expr.pupilOffsetX}" cy="${rightEyeY + expr.pupilOffsetY}" r="${Math.min(3.3, Number(eyeRy))}" fill="#1a1715"/>

            <!-- Nos -->
            <path d="M100,88 L96,110 L105,112" fill="none" stroke="#7d644d" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>

            <!-- Usta -->
            <path d="${expr.mouthPath}" fill="none" stroke="#36221c" stroke-width="2.6" stroke-linecap="round"/>

            <!-- Krople potu przy stresie / sweating -->
            ${showSweat ? `
                <path d="M128,72 C128,72 132,78 132,81 C132,83 130,85 128,85 C126,85 124,83 124,81 C124,78 128,72 128,72 Z" fill="#a8d1db" opacity="0.88"/>
                <path d="M72,82 C72,82 75,86 75,88 C75,90 73.5,91.5 72,91.5 C70.5,91.5 69,90 69,88 C69,86 72,82 72,82 Z" fill="#a8d1db" opacity="0.78"/>
            ` : ""}
        </g>

        <rect width="200" height="185" fill="url(#svgLampGrad)"/>
    </svg>`;
}
