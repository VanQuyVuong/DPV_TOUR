"use client";

import { useEffect, useState } from "react";

interface WorldLandmark {
  id: string;
  name: string;
  location: string;
  tagline: string;
  color: string;
  angleOffset: number; // degrees around the globe (0..360)
}

const WORLD_LANDMARKS: WorldLandmark[] = [
  {
    id: "landmark81",
    name: "Landmark 81",
    location: "TP. Hồ Chí Minh • Việt Nam",
    tagline: "Biểu tượng hiện đại rực sáng bên sông Sài Gòn",
    color: "#38bdf8",
    angleOffset: 0,
  },
  {
    id: "fuji",
    name: "Núi Phú Sĩ",
    location: "Nhật Bản • Xứ sở Hoa Anh Đào",
    tagline: "Đỉnh tuyết trắng tinh khôi giữa sắc hồng mùa xuân",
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
    tagline: "Kỳ quan nghìn đảo đá vôi giữa làn nước ngọc",
    color: "#34d399",
    angleOffset: 300,
  },
];

function PaperLandmarkArt({ id }: { id: string }) {
  switch (id) {
    case "landmark81":
      return (
        <svg viewBox="0 0 64 76" className="h-16 w-14 drop-shadow-md">
          <rect x="29" y="4" width="6" height="68" rx="1" fill="#e0f2fe" />
          <rect x="24" y="16" width="5" height="56" rx="1" fill="#bae6fd" />
          <rect x="35" y="14" width="5" height="58" rx="1" fill="#7dd3fc" />
          <rect x="19" y="28" width="5" height="44" rx="1" fill="#38bdf8" />
          <rect x="40" y="26" width="5" height="46" rx="1" fill="#0ea5e9" />
          <rect x="14" y="42" width="5" height="30" rx="1" fill="#0284c7" />
          <rect x="45" y="40" width="5" height="32" rx="1" fill="#0369a1" />
          <line x1="32" y1="0" x2="32" y2="8" stroke="#fde047" strokeWidth="2.5" strokeLinecap="round" />
          <rect x="10" y="70" width="44" height="5" rx="2" fill="#f8fafc" />
        </svg>
      );
    case "fuji":
      return (
        <svg viewBox="0 0 76 68" className="h-15 w-16 drop-shadow-md">
          <path d="M8 62 L38 14 L68 62 Z" fill="#3b82f6" />
          <path d="M26 33 L38 14 L50 33 L44 37 L38 31 L32 37 Z" fill="#ffffff" />
          <circle cx="58" cy="18" r="7" fill="#fb7185" />
          <circle cx="16" cy="46" r="7" fill="#f9a8d4" />
          <circle cx="24" cy="52" r="5" fill="#fbcfe8" />
          <rect x="4" y="60" width="68" height="6" rx="3" fill="#f8fafc" />
        </svg>
      );
    case "eiffel":
      return (
        <svg viewBox="0 0 64 76" className="h-16 w-14 drop-shadow-md">
          <path d="M32 4 L35 28 L42 52 L52 70 L43 70 L39 58 L25 58 L21 70 L12 70 L22 52 L29 28 Z" fill="#f59e0b" />
          <rect x="24" y="34" width="16" height="4" rx="1" fill="#fef3c7" />
          <rect x="18" y="50" width="28" height="4" rx="1" fill="#fef3c7" />
          <path d="M24 70 Q32 58 40 70 Z" fill="#1e3a8a" opacity="0.6" />
          <circle cx="32" cy="4" r="3" fill="#fde047" />
          <rect x="8" y="70" width="48" height="5" rx="2" fill="#f8fafc" />
        </svg>
      );
    case "rome":
      return (
        <svg viewBox="0 0 76 64" className="h-14 w-16 drop-shadow-md">
          <path d="M10 58 L10 24 Q10 18 20 18 L56 18 L66 32 L66 58 Z" fill="#fed7aa" />
          <rect x="14" y="26" width="8" height="10" rx="4" fill="#9a3412" />
          <rect x="26" y="26" width="8" height="10" rx="4" fill="#9a3412" />
          <rect x="38" y="26" width="8" height="10" rx="4" fill="#9a3412" />
          <rect x="50" y="28" width="8" height="8" rx="4" fill="#9a3412" />
          <rect x="14" y="42" width="8" height="12" rx="4" fill="#7c2d12" />
          <rect x="26" y="42" width="8" height="12" rx="4" fill="#7c2d12" />
          <rect x="38" y="42" width="8" height="12" rx="4" fill="#7c2d12" />
          <rect x="50" y="42" width="8" height="12" rx="4" fill="#7c2d12" />
          <rect x="6" y="56" width="64" height="6" rx="3" fill="#f8fafc" />
        </svg>
      );
    case "liberty":
      return (
        <svg viewBox="0 0 64 76" className="h-16 w-14 drop-shadow-md">
          <rect x="20" y="56" width="24" height="15" rx="2" fill="#cbd5e1" />
          <path d="M24 56 L26 28 L38 28 L40 56 Z" fill="#2dd4bf" />
          <circle cx="32" cy="21" r="6" fill="#5eead4" />
          <path d="M24 18 L32 10 L40 18" stroke="#99f6e4" strokeWidth="2.5" fill="none" />
          <line x1="38" y1="30" x2="48" y2="12" stroke="#2dd4bf" strokeWidth="4" strokeLinecap="round" />
          <circle cx="49" cy="9" r="5" fill="#fde047" />
          <rect x="14" y="70" width="36" height="5" rx="2" fill="#f8fafc" />
        </svg>
      );
    default:
      return (
        <svg viewBox="0 0 76 64" className="h-14 w-16 drop-shadow-md">
          <path d="M10 56 L24 22 L38 56 Z" fill="#0f766e" />
          <path d="M28 56 L46 14 L64 56 Z" fill="#14b8a6" />
          <path d="M36 52 L56 52 L52 58 L40 58 Z" fill="#fef3c7" />
          <path d="M45 34 L45 52 L56 47 Z" fill="#ffffff" />
          <rect x="6" y="56" width="64" height="6" rx="3" fill="#38bdf8" />
        </svg>
      );
  }
}

function normalizeSignedAngle(deg: number): number {
  let a = ((deg % 360) + 540) % 360 - 180;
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

  // Continuous rotation angles
  const globeAngle = -(elapsedSec * 20) % 360; // counter-clockwise spin
  const planeAngle = (elapsedSec * 38) % 360; // orbiting airplane
  const runPhase = elapsedSec * 10; // fast happy running stride

  // Running Chibi 1 physics
  const chibi1Bounce = Math.abs(Math.sin(runPhase)) * -8;
  const chibi1LegL = Math.sin(runPhase) * 28;
  const chibi1LegR = -Math.sin(runPhase) * 28;
  const chibi1Arm = Math.cos(runPhase) * 24;

  // Running Chibi 2 physics (offset phase so they alternate jumps!)
  const chibi2Bounce = Math.abs(Math.sin(runPhase + 1.5)) * -9;
  const chibi2LegL = Math.sin(runPhase + 1.5) * 28;
  const chibi2LegR = -Math.sin(runPhase + 1.5) * 28;
  const chibi2Arm = Math.cos(runPhase + 1.5) * 24;

  // Determine which landmark is currently closest to the top (0 deg = right beside the 2 chibi kids)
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

  const cloud1X = Math.sin(elapsedSec * 0.7) * 18;
  const cloud2X = Math.cos(elapsedSec * 0.55) * 22;

  return (
    <div className="relative flex h-full flex-col justify-between overflow-hidden text-white select-none">
      {/* Ambient Glowing Orbs */}
      <div className="pointer-events-none absolute -top-10 -right-10 h-36 w-36 rounded-full bg-amber-300/30 blur-2xl" />
      <div className="pointer-events-none absolute -bottom-12 -left-10 h-44 w-44 rounded-full bg-pink-400/25 blur-2xl" />

      {/* Drifting Clouds */}
      <div
        className="pointer-events-none absolute top-14 right-4 opacity-75"
        style={{ transform: `translateX(${cloud1X.toFixed(1)}px)` }}
      >
        <svg width="56" height="26" viewBox="0 0 54 26" fill="none">
          <path d="M12 22h30a9 9 0 0 0 1-17.9A13 13 0 0 0 18 7a8 8 0 0 0-6 15Z" fill="white" fillOpacity="0.7" />
        </svg>
      </div>
      <div
        className="pointer-events-none absolute top-32 left-3 opacity-55"
        style={{ transform: `translateX(${cloud2X.toFixed(1)}px)` }}
      >
        <svg width="42" height="20" viewBox="0 0 54 26" fill="none">
          <path d="M12 22h30a9 9 0 0 0 1-17.9A13 13 0 0 0 18 7a8 8 0 0 0-6 15Z" fill="white" fillOpacity="0.7" />
        </svg>
      </div>

      {/* Top Welcome Header (Compact so whole screen fits 100%) */}
      <div className="relative z-10 space-y-1.5">
        <span className="inline-flex items-center gap-1.5 rounded-full bg-white/20 px-3 py-1 text-[11px] font-bold tracking-wider uppercase backdrop-blur-xs">
          ✈ DPV TOUR DU LỊCH
        </span>
        <h2 className="text-xl xl:text-2xl font-extrabold leading-snug tracking-tight drop-shadow-xs">
          {greeting}
        </h2>
        <p className="text-xs text-sky-50/95 leading-relaxed">
          Khám phá kỳ quan khắp năm châu cùng hành trình sống động mỗi ngày.
        </p>
      </div>

      {/* Center Live 3D Pop-Up World Globe + 2 Running Chibi Kids + Orbiting Airplane */}
      <div className="relative z-10 my-2 flex items-center justify-center">
        <div className="relative flex h-64 w-64 items-center justify-center" style={{ perspective: "900px" }}>
          {/* Dashed Flight Orbit */}
          <div className="absolute inset-3 rounded-full border-2 border-dashed border-white/35" />

          {/* Orbiting Airplane */}
          <div
            className="pointer-events-none absolute inset-3 flex items-start justify-center"
            style={{ transform: `rotate(${planeAngle.toFixed(1)}deg)` }}
          >
            <span className="-mt-3.5 inline-flex h-7 w-7 items-center justify-center rounded-full bg-white text-blue-600 shadow-lg text-sm">
              ✈
            </span>
          </div>

          {/* 6 Paper-Craft 3D Pop-Up Landmarks Mounted Around the Rotating Globe */}
          {WORLD_LANDMARKS.map((lm) => {
            const worldDeg = normalizeSignedAngle(lm.angleOffset + globeAngle);
            const absDeg = Math.abs(worldDeg);
            // Pop up smoothly when within 72° of the top (near the 2 chibi travelers), fold flat when past!
            const rawPop = Math.max(0, 1 - absDeg / 72);
            const popEase = rawPop * rawPop * (3 - 2 * rawPop); // smoothstep
            const foldRotateX = -82 * (1 - popEase);
            const scale = 0.45 + 0.72 * popEase;
            const opacity = Math.min(1, popEase * 1.45);

            // Position on the globe rim (radius 80px from center)
            const rad = ((worldDeg - 90) * Math.PI) / 180;
            const radius = 78;
            const x = Math.cos(rad) * radius;
            const y = Math.sin(rad) * radius;

            return (
              <div
                key={lm.id}
                className="pointer-events-none absolute flex flex-col items-center"
                style={{
                  transform: `translate(${x.toFixed(1)}px, ${y.toFixed(1)}px) rotate(${(worldDeg * 0.45).toFixed(1)}deg)`,
                  zIndex: Math.round(10 + popEase * 20),
                }}
              >
                <div
                  style={{
                    transformOrigin: "bottom center",
                    transform: `translateY(-26px) rotateX(${foldRotateX.toFixed(1)}deg) scale(${scale.toFixed(2)})`,
                    opacity: opacity.toFixed(2),
                  }}
                >
                  <PaperLandmarkArt id={lm.id} />
                </div>
              </div>
            );
          })}

          {/* Two Cute Chibi Travelers Actively Running & Jumping on Top of the Globe */}
          <div className="pointer-events-none absolute top-4 z-30 flex items-end gap-1">
            {/* Chibi 1 (Red Cap + Yellow Backpack) */}
            <svg
              viewBox="0 0 44 52"
              className="h-12 w-10 drop-shadow-lg"
              style={{ transform: `translateY(${chibi1Bounce.toFixed(1)}px) rotate(4deg)` }}
            >
              {/* Backpack */}
              <rect x="6" y="25" width="8" height="11" rx="3" fill="#f59e0b" />
              {/* Left & Right Running Legs */}
              <line
                x1="19" y1="36" x2="15" y2="48"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1LegL.toFixed(1)} 19 36)`}
              />
              <line
                x1="25" y1="36" x2="29" y2="48"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1LegR.toFixed(1)} 25 36)`}
              />
              {/* Body */}
              <rect x="14" y="23" width="16" height="15" rx="7" fill="#38bdf8" />
              {/* Swinging Arm */}
              <line
                x1="28" y1="27" x2="36" y2="33"
                stroke="#fde68a" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi1Arm.toFixed(1)} 28 27)`}
              />
              {/* Head & Cap */}
              <circle cx="22" cy="14" r="10" fill="#fde68a" />
              <path d="M12 12 Q22 2 32 12 Z" fill="#ef4444" />
              <rect x="22" y="10" width="12" height="3" rx="1.5" fill="#dc2626" />
              <circle cx="19" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="25" cy="14" r="1.5" fill="#1e293b" />
              <path d="M19 18 Q22 21 25 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
            </svg>

            {/* Chibi 2 (Sunny Hat + Pink Jacket) */}
            <svg
              viewBox="0 0 44 52"
              className="h-11 w-9 drop-shadow-lg"
              style={{ transform: `translateY(${chibi2Bounce.toFixed(1)}px) rotate(-3deg)` }}
            >
              {/* Legs */}
              <line
                x1="19" y1="36" x2="15" y2="48"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2LegL.toFixed(1)} 19 36)`}
              />
              <line
                x1="25" y1="36" x2="29" y2="48"
                stroke="#1e293b" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2LegR.toFixed(1)} 25 36)`}
              />
              {/* Body */}
              <rect x="14" y="23" width="16" height="15" rx="7" fill="#ec4899" />
              {/* Swinging Arm */}
              <line
                x1="28" y1="27" x2="36" y2="23"
                stroke="#fed7aa" strokeWidth="3.5" strokeLinecap="round"
                transform={`rotate(${chibi2Arm.toFixed(1)} 28 27)`}
              />
              {/* Head & Hat */}
              <circle cx="22" cy="14" r="10" fill="#fed7aa" />
              <ellipse cx="22" cy="9" rx="13" ry="3.5" fill="#fbbf24" />
              <path d="M14 9 Q22 2 30 9 Z" fill="#f59e0b" />
              <circle cx="19" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="25" cy="14" r="1.5" fill="#1e293b" />
              <path d="M19 18 Q22 21 25 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
            </svg>
          </div>

          {/* Rotating Earth Globe */}
          <div
            className="relative z-10 h-38 w-38 overflow-hidden rounded-full border-4 border-white/80 bg-gradient-to-br from-sky-300 via-cyan-400 to-blue-600 shadow-2xl"
            style={{ transform: `rotate(${globeAngle.toFixed(1)}deg)` }}
          >
            <svg viewBox="0 0 140 140" className="h-full w-full">
              <path d="M16 42 Q35 20 64 34 T96 52 Q84 72 60 76 T22 68 Z" fill="#34d399" opacity="0.92" />
              <path d="M88 78 Q114 66 130 88 T108 124 Q86 116 82 96 Z" fill="#10b981" opacity="0.92" />
              <path d="M22 98 Q44 86 60 106 T36 130 Z" fill="#6ee7b7" opacity="0.88" />
              <ellipse cx="48" cy="34" rx="24" ry="9" fill="white" opacity="0.28" />
              <circle cx="104" cy="36" r="10" fill="#a7f3d0" opacity="0.7" />
            </svg>
          </div>
        </div>
      </div>

      {/* Bottom Live Active Landmark Card (Syncs automatically as the globe turns!) */}
      <div className="relative z-10 space-y-2">
        <div className="flex items-center justify-between gap-3 rounded-2xl border border-white/30 bg-white/15 px-4 py-3 backdrop-blur-md shadow-lg transition-all duration-300">
          <div className="min-w-0">
            <p className="text-[10px] font-bold uppercase tracking-wider text-amber-200">
              Đang đi qua điểm đến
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

        {/* Progress Dots */}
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
