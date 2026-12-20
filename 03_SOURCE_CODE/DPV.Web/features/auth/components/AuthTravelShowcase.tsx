"use client";

import { useEffect, useState } from "react";

interface WorldLandmark {
  id: string;
  name: string;
  location: string;
  tagline: string;
  color: string;
  angleOffset: number;
}

const WORLD_LANDMARKS: WorldLandmark[] = [
  {
    id: "landmark81",
    name: "Landmark 81",
    location: "TP. Hồ Chí Minh • Việt Nam",
    tagline: "Biểu tượng hiện đại vươn cao bên sông Sài Gòn",
    color: "#38bdf8",
    angleOffset: 0,
  },
  {
    id: "fuji",
    name: "Núi Phú Sĩ",
    location: "Nhật Bản • Xứ sở Hoa Anh Đào",
    tagline: "Đỉnh tuyết trắng hòa cùng sắc hồng hoa anh đào",
    color: "#f472b6",
    angleOffset: 60,
  },
  {
    id: "eiffel",
    name: "Tháp Eiffel",
    location: "Paris • Cộng hòa Pháp",
    tagline: "Kinh đô ánh sáng lãng mạn bậc nhất châu Âu",
    color: "#fbbf24",
    angleOffset: 120,
  },
  {
    id: "rome",
    name: "Đấu trường La Mã",
    location: "Thành Rome • Nước Ý",
    tagline: "Kỳ quan kiến trúc cổ đại lưu dấu ngàn năm",
    color: "#fb923c",
    angleOffset: 180,
  },
  {
    id: "liberty",
    name: "Tượng Nữ Thần Tự Do",
    location: "New York • Hoa Kỳ",
    tagline: "Ngọn đuốc tự do rực sáng giữa vịnh biển",
    color: "#2dd4bf",
    angleOffset: 240,
  },
  {
    id: "halong",
    name: "Vịnh Hạ Long",
    location: "Quảng Ninh • Di sản Thiên nhiên",
    tagline: "Nghìn đảo đá vôi kỳ vĩ giữa làn nước ngọc bích",
    color: "#34d399",
    angleOffset: 300,
  },
];

function PaperLandmarkArt({ id }: { id: string }) {
  switch (id) {
    case "landmark81":
      return (
        <svg viewBox="0 0 64 82" className="h-20 w-16 drop-shadow-lg">
          <rect x="29" y="6" width="6" height="72" rx="1" fill="#f0f9ff" />
          <rect x="24" y="18" width="5" height="60" rx="1" fill="#bae6fd" />
          <rect x="35" y="16" width="5" height="62" rx="1" fill="#7dd3fc" />
          <rect x="19" y="32" width="5" height="46" rx="1" fill="#38bdf8" />
          <rect x="40" y="30" width="5" height="48" rx="1" fill="#0ea5e9" />
          <rect x="14" y="46" width="5" height="32" rx="1" fill="#0284c7" />
          <rect x="45" y="44" width="5" height="34" rx="1" fill="#0369a1" />
          <line x1="32" y1="0" x2="32" y2="9" stroke="#fde047" strokeWidth="2.5" strokeLinecap="round" />
          <ellipse cx="32" cy="78" rx="22" ry="4" fill="#15803d" />
        </svg>
      );
    case "fuji":
      return (
        <svg viewBox="0 0 84 72" className="h-18 w-20 drop-shadow-lg">
          <path d="M8 66 L42 12 L76 66 Z" fill="#2563eb" />
          <path d="M28 34 L42 12 L56 34 L49 39 L42 32 L35 39 Z" fill="#ffffff" />
          <circle cx="64" cy="20" r="7" fill="#fb7185" />
          <circle cx="16" cy="50" r="8" fill="#f9a8d4" />
          <circle cx="25" cy="56" r="6" fill="#fbcfe8" />
          <ellipse cx="42" cy="66" rx="34" ry="4.5" fill="#16a34a" />
        </svg>
      );
    case "eiffel":
      return (
        <svg viewBox="0 0 68 84" className="h-20 w-16 drop-shadow-lg">
          <path d="M34 4 L37 30 L45 56 L56 78 L46 78 L42 64 L26 64 L22 78 L12 78 L23 56 L31 30 Z" fill="#d97706" />
          <path d="M34 4 L36 30 L43 56 L51 78 L46 78 L42 64 L26 64 L22 78 L17 78 L25 56 L32 30 Z" fill="#fbbf24" />
          <rect x="25" y="36" width="18" height="4" rx="1" fill="#fef3c7" />
          <rect x="19" y="54" width="30" height="4.5" rx="1" fill="#fef3c7" />
          <path d="M25 78 Q34 64 43 78 Z" fill="#1e3a8a" opacity="0.6" />
          <circle cx="34" cy="4" r="3" fill="#fde047" />
          <ellipse cx="34" cy="79" rx="24" ry="4" fill="#15803d" />
        </svg>
      );
    case "rome":
      return (
        <svg viewBox="0 0 84 68" className="h-16 w-20 drop-shadow-lg">
          <path d="M10 62 L10 24 Q10 18 22 18 L60 18 L74 34 L74 62 Z" fill="#fde68a" />
          <path d="M10 42 L74 42 L74 62 L10 62 Z" fill="#fcd34d" />
          <rect x="16" y="25" width="9" height="11" rx="4.5" fill="#9a3412" />
          <rect x="29" y="25" width="9" height="11" rx="4.5" fill="#9a3412" />
          <rect x="42" y="25" width="9" height="11" rx="4.5" fill="#9a3412" />
          <rect x="55" y="27" width="9" height="9" rx="4.5" fill="#9a3412" />
          <rect x="16" y="45" width="9" height="13" rx="4.5" fill="#7c2d12" />
          <rect x="29" y="45" width="9" height="13" rx="4.5" fill="#7c2d12" />
          <rect x="42" y="45" width="9" height="13" rx="4.5" fill="#7c2d12" />
          <rect x="55" y="45" width="9" height="13" rx="4.5" fill="#7c2d12" />
          <ellipse cx="42" cy="63" rx="34" ry="4" fill="#16a34a" />
        </svg>
      );
    case "liberty":
      return (
        <svg viewBox="0 0 68 84" className="h-20 w-16 drop-shadow-lg">
          <rect x="21" y="60" width="26" height="18" rx="2" fill="#e2e8f0" />
          <path d="M25 60 L28 30 L40 30 L43 60 Z" fill="#2dd4bf" />
          <circle cx="34" cy="22" r="6.5" fill="#5eead4" />
          <path d="M25 19 L34 10 L43 19" stroke="#99f6e4" strokeWidth="2.5" fill="none" />
          <line x1="40" y1="32" x2="52" y2="12" stroke="#2dd4bf" strokeWidth="4.5" strokeLinecap="round" />
          <circle cx="53" cy="8" r="5.5" fill="#fde047" />
          <ellipse cx="34" cy="79" rx="20" ry="4" fill="#0ea5e9" />
        </svg>
      );
    default:
      return (
        <svg viewBox="0 0 84 68" className="h-16 w-20 drop-shadow-lg">
          <path d="M10 60 L26 22 L42 60 Z" fill="#0f766e" />
          <path d="M30 60 L50 12 L70 60 Z" fill="#14b8a6" />
          <path d="M38 56 L60 56 L56 62 L42 62 Z" fill="#fef3c7" />
          <path d="M48 36 L48 56 L60 50 Z" fill="#ffffff" />
          <ellipse cx="42" cy="62" rx="34" ry="4.5" fill="#0ea5e9" />
        </svg>
      );
  }
}

function normalizeSignedAngle(deg: number): number {
  let a = (((deg % 360) + 540) % 360) - 180;
  if (a < -180) a += 360;
  return a;
}

export function AuthTravelShowcase({
  variant = "login",
}: {
  variant?: "login" | "register" | "otp";
}) {
  const [elapsedSec, setElapsedSec] = useState(0);

  useEffect(() => {
    let rafId = 0;
    const start = performance.now();
    const tick = (now: number) => {
      setElapsedSec((now - start) / 1000);
      rafId = window.requestAnimationFrame(tick);
    };
    rafId = window.requestAnimationFrame(tick);
    return () => window.cancelAnimationFrame(rafId);
  }, []);

  // Globe rotates counter-clockwise beneath the 2 chibi runners' feet (so landmarks approach from right -> top -> left)
  const globeAngle = -(elapsedSec * 22) % 360;
  const runPhase = elapsedSec * 11;

  // Chibi 1 running & hopping right on top of the Earth's crust
  const chibi1Hop = Math.abs(Math.sin(runPhase)) * -6;
  const chibi1LegL = Math.sin(runPhase) * 32;
  const chibi1LegR = -Math.sin(runPhase) * 32;
  const chibi1Arm = Math.cos(runPhase) * 28;

  // Chibi 2 running & hopping slightly behind Chibi 1
  const chibi2Hop = Math.abs(Math.sin(runPhase + 1.6)) * -7;
  const chibi2LegL = Math.sin(runPhase + 1.6) * 32;
  const chibi2LegR = -Math.sin(runPhase + 1.6) * 32;
  const chibi2Arm = Math.cos(runPhase + 1.6) * 28;

  // Airplane swooping across the upper sky
  const planeProgress = (elapsedSec * 0.14) % 1;
  const planeX = -110 + planeProgress * 240;
  const planeY = -98 - Math.sin(planeProgress * Math.PI) * 28;
  const planeTilt = -18 + planeProgress * 16;

  // Hot air balloons bobbing gently on left & right
  const balloon1Y = Math.sin(elapsedSec * 1.4) * 7;
  const balloon2Y = Math.cos(elapsedSec * 1.2) * 8;

  // Active landmark closest to 12 o'clock (0 deg)
  let activeLandmark = WORLD_LANDMARKS[0];
  let smallestDist = 999;
  for (const lm of WORLD_LANDMARKS) {
    const rel = Math.abs(normalizeSignedAngle(lm.angleOffset + globeAngle));
    if (rel < smallestDist) {
      smallestDist = rel;
      activeLandmark = lm;
    }
  }

  const greeting =
    variant === "register"
      ? "Bắt đầu hành trình mới cùng DPV TOUR!"
      : variant === "otp"
        ? "Chỉ còn một bước nhỏ để cất cánh!"
        : "Xin chào! Hôm nay bạn muốn đi đâu?";

  // Globe radius = 84px (diameter = 168px). Everything anchors directly to radius = 84px!
  const GLOBE_RADIUS = 84;

  return (
    <div className="relative flex h-full flex-col justify-between overflow-hidden text-white select-none">
      {/* Ambient Sun & Sky Glow */}
      <div className="pointer-events-none absolute -top-10 -right-10 h-36 w-36 rounded-full bg-amber-300/30 blur-2xl" />
      <div className="pointer-events-none absolute -bottom-12 -left-10 h-44 w-44 rounded-full bg-cyan-300/25 blur-2xl" />

      {/* Top Welcome Header */}
      <div className="relative z-20 space-y-1">
        <span className="inline-flex items-center gap-1.5 rounded-full bg-white/20 px-3 py-1 text-[11px] font-bold tracking-wider uppercase backdrop-blur-xs">
          ✈ DPV TOUR DU LỊCH
        </span>
        <h2 className="text-xl xl:text-2xl font-extrabold leading-snug tracking-tight drop-shadow-xs">
          {greeting}
        </h2>
        <p className="text-xs text-sky-50/95 leading-relaxed">
          Khám phá kỳ quan năm châu sống động ngay trước mắt bạn.
        </p>
      </div>

      {/* Center Miniature World Stage: Big Globe + Grounded Chibi Runners + Radial 3D Pop-up Landmarks */}
      <div className="relative z-10 my-1 flex flex-1 items-center justify-center">
        <div
          className="relative flex h-72 w-72 items-center justify-center"
          style={{ perspective: "900px" }}
        >
          {/* Floating Hot Air Balloon Left */}
          <div
            className="pointer-events-none absolute left-2 top-16 z-10"
            style={{ transform: `translateY(${balloon1Y.toFixed(1)}px)` }}
          >
            <svg viewBox="0 0 28 38" className="h-9 w-7 drop-shadow-md">
              <ellipse cx="14" cy="13" rx="11" ry="12" fill="#f97316" />
              <path d="M14 1 Q20 13 14 25 Q8 13 14 1 Z" fill="#fef08a" />
              <line x1="10" y1="24" x2="11" y2="30" stroke="#fff" strokeWidth="1.2" />
              <line x1="18" y1="24" x2="17" y2="30" stroke="#fff" strokeWidth="1.2" />
              <rect x="10" y="30" width="8" height="6" rx="1.5" fill="#92400e" />
            </svg>
          </div>

          {/* Floating Hot Air Balloon Right */}
          <div
            className="pointer-events-none absolute right-2 top-12 z-10"
            style={{ transform: `translateY(${balloon2Y.toFixed(1)}px)` }}
          >
            <svg viewBox="0 0 28 38" className="h-8 w-6 drop-shadow-md">
              <ellipse cx="14" cy="13" rx="11" ry="12" fill="#ec4899" />
              <path d="M14 1 Q20 13 14 25 Q8 13 14 1 Z" fill="#bae6fd" />
              <line x1="10" y1="24" x2="11" y2="30" stroke="#fff" strokeWidth="1.2" />
              <line x1="18" y1="24" x2="17" y2="30" stroke="#fff" strokeWidth="1.2" />
              <rect x="10" y="30" width="8" height="6" rx="1.5" fill="#78350f" />
            </svg>
          </div>

          {/* Soaring Airplane in Upper Sky */}
          <div
            className="pointer-events-none absolute z-30"
            style={{
              transform: `translate(${planeX.toFixed(1)}px, ${planeY.toFixed(1)}px) rotate(${planeTilt.toFixed(1)}deg)`,
            }}
          >
            <svg viewBox="0 0 64 32" className="h-7 w-14 drop-shadow-lg">
              <path d="M4 18 L48 11 Q60 10 60 15 Q60 19 48 19 L14 23 L4 18 Z" fill="#ffffff" />
              <path d="M24 16 L38 2 L44 3 L35 15 Z" fill="#bae6fd" />
              <path d="M28 19 L40 29 L45 28 L37 18 Z" fill="#e0f2fe" />
              <path d="M6 18 L12 8 L17 9 L14 17 Z" fill="#0284c7" />
              <circle cx="48" cy="14" r="1.5" fill="#0284c7" />
              <circle cx="42" cy="15" r="1.5" fill="#0284c7" />
              <circle cx="36" cy="16" r="1.5" fill="#0284c7" />
            </svg>
          </div>

          {/* 6 Paper-Craft 3D Pop-Up Landmarks Planted Directly ON the Curved Surface of the Globe */}
          {WORLD_LANDMARKS.map((lm) => {
            const worldDeg = normalizeSignedAngle(lm.angleOffset + globeAngle);
            const absDeg = Math.abs(worldDeg);

            // Pop-up physics:
            // - Stand upright (popEase -> 1) as the landmark approaches the 2 running chibi kids at the top (0 deg).
            // - Fold flat down onto the ground (popEase -> 0) after passing them!
            const rawPop = Math.max(0, 1 - absDeg / 85);
            const popEase = rawPop * rawPop * (3 - 2 * rawPop);
            const scaleY = 0.14 + 0.96 * popEase;
            const scaleX = 0.72 + 0.34 * popEase;
            const foldRotateX = -78 * (1 - popEase);
            const opacity = absDeg > 105 ? 0 : Math.min(1, 0.25 + popEase * 0.95);

            return (
              <div
                key={lm.id}
                className="pointer-events-none absolute left-1/2 top-1/2"
                style={{
                  // Rotate around globe center, then push straight up by GLOBE_RADIUS so base sits ON the Earth surface!
                  transform: `translate(-50%, -50%) rotate(${worldDeg.toFixed(1)}deg) translateY(-${GLOBE_RADIUS - 6}px)`,
                  zIndex: Math.round(12 + popEase * 15),
                }}
              >
                <div
                  style={{
                    transformOrigin: "bottom center",
                    transform: `translateY(-50%) rotateX(${foldRotateX.toFixed(1)}deg) scaleX(${scaleX.toFixed(2)}) scaleY(${scaleY.toFixed(2)})`,
                    opacity: opacity.toFixed(2),
                  }}
                >
                  <PaperLandmarkArt id={lm.id} />
                </div>
              </div>
            );
          })}

          {/* 2 Cute Chibi Travelers Planted Directly ON TOP of the Earth's Surface (y = -GLOBE_RADIUS) */}
          <div
            className="pointer-events-none absolute left-1/2 top-1/2 z-30 flex items-end gap-0.5"
            style={{
              // Feet sit right on the top rim of the 168px globe!
              transform: `translate(-50%, calc(-100% - ${GLOBE_RADIUS - 4}px))`,
            }}
          >
            {/* Chibi 2 (Running just behind Chibi 1) */}
            <svg
              viewBox="0 0 44 52"
              className="h-12 w-10 drop-shadow-lg"
              style={{ transform: `translateY(${chibi2Hop.toFixed(1)}px) rotate(4deg)` }}
            >
              <line
                x1="19" y1="36" x2="14" y2="49"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2LegL.toFixed(1)} 19 36)`}
              />
              <line
                x1="25" y1="36" x2="30" y2="49"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2LegR.toFixed(1)} 25 36)`}
              />
              <rect x="14" y="23" width="16" height="15" rx="7" fill="#ec4899" />
              <line
                x1="28" y1="27" x2="37" y2="23"
                stroke="#fed7aa" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2Arm.toFixed(1)} 28 27)`}
              />
              <circle cx="22" cy="14" r="10" fill="#fed7aa" />
              <ellipse cx="22" cy="9" rx="13" ry="3.5" fill="#fbbf24" />
              <path d="M14 9 Q22 2 30 9 Z" fill="#f59e0b" />
              <circle cx="20" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="26" cy="14" r="1.5" fill="#1e293b" />
              <path d="M20 18 Q23 21 26 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
            </svg>

            {/* Chibi 1 (Leading runner with red cap & backpack) */}
            <svg
              viewBox="0 0 44 52"
              className="h-13 w-11 drop-shadow-lg"
              style={{ transform: `translateY(${chibi1Hop.toFixed(1)}px) rotate(6deg)` }}
            >
              <rect x="6" y="25" width="8" height="11" rx="3" fill="#f59e0b" />
              <line
                x1="19" y1="36" x2="14" y2="49"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1LegL.toFixed(1)} 19 36)`}
              />
              <line
                x1="25" y1="36" x2="30" y2="49"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1LegR.toFixed(1)} 25 36)`}
              />
              <rect x="14" y="23" width="16" height="15" rx="7" fill="#38bdf8" />
              <line
                x1="28" y1="27" x2="37" y2="33"
                stroke="#fde68a" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1Arm.toFixed(1)} 28 27)`}
              />
              <circle cx="22" cy="14" r="10" fill="#fde68a" />
              <path d="M12 12 Q22 2 32 12 Z" fill="#ef4444" />
              <rect x="22" y="10" width="12" height="3" rx="1.5" fill="#dc2626" />
              <circle cx="20" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="26" cy="14" r="1.5" fill="#1e293b" />
              <path d="M20 18 Q23 21 26 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
            </svg>
          </div>

          {/* Big Lush 3D Rotating Earth Globe (168px x 168px) */}
          <div className="relative z-20 h-[168px] w-[168px] overflow-hidden rounded-full border-4 border-white/85 shadow-2xl">
            {/* Rotating Continents & Ocean Layer */}
            <div
              className="h-full w-full bg-gradient-to-br from-sky-300 via-cyan-500 to-blue-700"
              style={{ transform: `rotate(${globeAngle.toFixed(1)}deg)` }}
            >
              <svg viewBox="0 0 168 168" className="h-full w-full">
                {/* Continents in lush green + warm land highlights */}
                <path d="M18 46 Q42 18 76 34 T114 58 Q102 82 72 88 T26 76 Z" fill="#4ade80" />
                <path d="M28 50 Q52 34 74 44 T96 62 Q82 74 58 76 Z" fill="#86efac" opacity="0.7" />
                <path d="M104 92 Q134 76 154 102 T128 148 Q100 138 96 114 Z" fill="#22c55e" />
                <path d="M24 116 Q52 102 70 126 T44 156 Z" fill="#34d399" />
                <circle cx="126" cy="40" r="16" fill="#4ade80" opacity="0.9" />
                <ellipse cx="64" cy="18" rx="22" ry="8" fill="#dcfce7" opacity="0.85" />
                {/* Latitude/Longitude decorative grid */}
                <circle cx="84" cy="84" r="62" stroke="#ffffff" strokeOpacity="0.16" strokeWidth="1" fill="none" />
                <ellipse cx="84" cy="84" rx="34" ry="80" stroke="#ffffff" strokeOpacity="0.16" strokeWidth="1" fill="none" />
                <line x1="4" y1="84" x2="164" y2="84" stroke="#ffffff" strokeOpacity="0.18" strokeWidth="1" />
              </svg>
            </div>
            {/* Static 3D Spherical Lighting Gloss Overlay */}
            <div
              className="pointer-events-none absolute inset-0 rounded-full"
              style={{
                background:
                  "radial-gradient(circle at 30% 25%, rgba(255,255,255,0.45) 0%, rgba(255,255,255,0.08) 38%, rgba(15,23,42,0.32) 100%)",
              }}
            />
          </div>
        </div>
      </div>

      {/* Bottom Live Active Destination Card */}
      <div className="relative z-20 space-y-1.5">
        <div className="flex items-center justify-between gap-3 rounded-2xl border border-white/30 bg-white/15 px-4 py-2.5 backdrop-blur-md shadow-lg">
          <div className="min-w-0">
            <p className="text-[10px] font-bold uppercase tracking-wider text-amber-200">
              Hai bạn nhỏ đang đi đến
            </p>
            <p className="text-sm font-extrabold text-white truncate">{activeLandmark.name}</p>
            <p className="text-[11px] font-medium text-sky-100 truncate">{activeLandmark.location}</p>
            <p className="text-[10.5px] text-white/80 truncate">{activeLandmark.tagline}</p>
          </div>
          <div
            className="h-3 w-3 shrink-0 rounded-full shadow-md"
            style={{ backgroundColor: activeLandmark.color }}
          />
        </div>

        <div className="flex items-center justify-center gap-1.5">
          {WORLD_LANDMARKS.map((lm) => (
            <span
              key={lm.id}
              className={`h-1.5 rounded-full transition-all duration-300 ${
                lm.id === activeLandmark.id ? "w-5 bg-white" : "w-1.5 bg-white/40"
              }`}
            />
          ))}
        </div>
      </div>
    </div>
  );
}
