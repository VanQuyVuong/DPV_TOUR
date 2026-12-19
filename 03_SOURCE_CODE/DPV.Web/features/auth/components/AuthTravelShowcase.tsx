"use client";

import { useEffect, useState } from "react";

interface LandmarkSlide {
  id: string;
  name: string;
  region: string;
  tagline: string;
  accentFrom: string;
  accentTo: string;
  icon: "halong" | "hoian" | "greatwall" | "fuji";
}

const LANDMARKS: LandmarkSlide[] = [
  {
    id: "halong",
    name: "Vịnh Hạ Long",
    region: "Quảng Ninh • Di sản Thiên nhiên",
    tagline: "Du thuyền giữa nghìn đảo đá vôi kỳ vĩ",
    accentFrom: "#06b6d4",
    accentTo: "#2563eb",
    icon: "halong",
  },
  {
    id: "hoian",
    name: "Phố cổ Hội An",
    region: "Quảng Nam • Di sản Văn hóa",
    tagline: "Rực rỡ đèn lồng bên dòng sông Hoài thơ mộng",
    accentFrom: "#f59e0b",
    accentTo: "#ea580c",
    icon: "hoian",
  },
  {
    id: "greatwall",
    name: "Vạn Lý Trường Thành",
    region: "Bắc Kinh • Kỳ quan Thế giới",
    tagline: "Chinh phục sắc thu rực rỡ trên dãy núi hùng vĩ",
    accentFrom: "#ec4899",
    accentTo: "#8b5cf6",
    icon: "greatwall",
  },
  {
    id: "fuji",
    name: "Núi Phú Sĩ & Hoa Anh Đào",
    region: "Nhật Bản • Hành trình Bốn Mùa",
    tagline: "Ngắm tuyết trắng hòa cùng sắc hồng mùa xuân",
    accentFrom: "#10b981",
    accentTo: "#0ea5e9",
    icon: "fuji",
  },
];

function PaperCraftLandmarkSvg({ icon }: { icon: LandmarkSlide["icon"] }) {
  if (icon === "halong") {
    return (
      <svg viewBox="0 0 180 90" className="h-20 w-40 drop-shadow-md">
        <path d="M10 72 Q45 64 90 72 T170 72 L170 86 L10 86 Z" fill="#38bdf8" opacity="0.85" />
        <path d="M22 72 L40 34 L58 72 Z" fill="#0f766e" />
        <path d="M48 72 L72 22 L96 72 Z" fill="#14b8a6" />
        <path d="M98 72 L120 38 L142 72 Z" fill="#0d9488" />
        <path d="M74 66 L106 66 L100 74 L80 74 Z" fill="#fef3c7" />
        <path d="M88 42 L88 66 L104 60 Z" fill="#ffffff" />
        <circle cx="148" cy="22" r="10" fill="#fde047" />
      </svg>
    );
  }
  if (icon === "hoian") {
    return (
      <svg viewBox="0 0 180 90" className="h-20 w-40 drop-shadow-md">
        <rect x="24" y="42" width="132" height="34" rx="4" fill="#fde68a" />
        <path d="M16 44 L90 18 L164 44 Z" fill="#b45309" />
        <rect x="52" y="52" width="22" height="24" rx="3" fill="#92400e" />
        <rect x="106" y="52" width="22" height="24" rx="3" fill="#92400e" />
        <circle cx="42" cy="46" r="7" fill="#ef4444" />
        <circle cx="90" cy="46" r="7" fill="#f97316" />
        <circle cx="138" cy="46" r="7" fill="#ec4899" />
        <path d="M12 78 Q90 72 168 78 L168 86 L12 86 Z" fill="#38bdf8" opacity="0.8" />
      </svg>
    );
  }
  if (icon === "greatwall") {
    return (
      <svg viewBox="0 0 180 90" className="h-20 w-40 drop-shadow-md">
        <path d="M8 82 Q55 34 100 54 T172 28 L172 82 Z" fill="#7c3aed" opacity="0.45" />
        <path d="M22 76 L58 48 L116 56 L154 34 L154 46 L116 68 L58 60 L22 84 Z" fill="#fef3c7" />
        <rect x="50" y="34" width="20" height="24" rx="2" fill="#f59e0b" />
        <rect x="136" y="20" width="22" height="26" rx="2" fill="#ec4899" />
        <circle cx="34" cy="24" r="9" fill="#fde047" />
      </svg>
    );
  }
  return (
    <svg viewBox="0 0 180 90" className="h-20 w-40 drop-shadow-md">
      <path d="M26 78 L90 18 L154 78 Z" fill="#3b82f6" />
      <path d="M72 35 L90 18 L108 35 L98 40 L90 34 L82 40 Z" fill="#ffffff" />
      <circle cx="144" cy="24" r="10" fill="#fb7185" />
      <circle cx="36" cy="56" r="10" fill="#f9a8d4" />
      <circle cx="50" cy="64" r="8" fill="#fbcfe8" />
      <path d="M12 78 L168 78 L168 86 L12 86 Z" fill="#34d399" opacity="0.85" />
    </svg>
  );
}

export function AuthTravelShowcase({
  variant = "login",
}: {
  variant?: "login" | "register" | "otp";
}) {
  const [activeIndex, setActiveIndex] = useState(0);

  useEffect(() => {
    const timer = window.setInterval(() => {
      setActiveIndex((prev) => (prev + 1) % LANDMARKS.length);
    }, 3400);
    return () => window.clearInterval(timer);
  }, []);

  const current = LANDMARKS[activeIndex];
  const greeting =
    variant === "register"
      ? "Bắt đầu hành trình mới cùng DPV TOUR!"
      : variant === "otp"
        ? "Chỉ còn một bước nhỏ để cất cánh!"
        : "Xin chào! Hôm nay bạn muốn đi đâu?";

  return (
    <div className="relative flex h-full flex-col justify-between overflow-hidden text-white select-none">
      {/* Floating decorative clouds & sparkles */}
      <div className="pointer-events-none absolute -top-6 -right-8 h-36 w-36 rounded-full bg-amber-300/25 blur-2xl" />
      <div className="pointer-events-none absolute -bottom-10 -left-10 h-44 w-44 rounded-full bg-pink-400/25 blur-2xl" />
      <div className="dpv-cloud-drift pointer-events-none absolute top-10 right-6 opacity-70">
        <svg width="54" height="26" viewBox="0 0 54 26" fill="none">
          <path d="M12 22h30a9 9 0 0 0 1-17.9A13 13 0 0 0 18 7a8 8 0 0 0-6 15Z" fill="white" fillOpacity="0.65" />
        </svg>
      </div>
      <div className="dpv-cloud-drift pointer-events-none absolute top-28 left-4 opacity-50" style={{ animationDelay: "1.8s" }}>
        <svg width="42" height="20" viewBox="0 0 54 26" fill="none">
          <path d="M12 22h30a9 9 0 0 0 1-17.9A13 13 0 0 0 18 7a8 8 0 0 0-6 15Z" fill="white" fillOpacity="0.7" />
        </svg>
      </div>

      {/* Top Welcome Header */}
      <div className="relative z-10 space-y-2.5">
        <span className="inline-flex items-center gap-1.5 rounded-full bg-white/20 px-3 py-1 text-[11px] font-bold tracking-wider uppercase backdrop-blur-xs">
          ✈ DPV TOUR DU LỊCH
        </span>
        <h2 className="text-2xl font-extrabold leading-snug tracking-tight drop-shadow-xs">
          {greeting}
        </h2>
        <p className="text-xs sm:text-sm text-sky-50/95 leading-relaxed">
          Khám phá di sản khắp năm châu, đặt tour nhanh chóng và tận hưởng trọn vẹn từng khoảnh khắc đáng nhớ.
        </p>
      </div>

      {/* Center Animated Stage: Spinning Globe + 2 Running Chibi Travelers + Orbiting Airplane */}
      <div className="relative z-10 my-5 flex flex-col items-center justify-center">
        <div className="relative flex h-52 w-52 items-center justify-center">
          {/* Dashed flight orbit ring */}
          <div className="absolute inset-1 rounded-full border-2 border-dashed border-white/35" />

          {/* Orbiting Airplane */}
          <div className="dpv-plane-orbit absolute flex items-center justify-center">
            <span className="inline-flex h-8 w-8 items-center justify-center rounded-full bg-white text-blue-600 shadow-lg text-base">
              ✈
            </span>
          </div>

          {/* Two cute Chibi travelers running on top of the globe */}
          <div className="absolute -top-2 z-20 flex items-end gap-1.5">
            {/* Chibi 1 */}
            <svg viewBox="0 0 40 48" className="dpv-chibi-run-a h-12 w-10 drop-shadow-md">
              <circle cx="20" cy="14" r="10" fill="#fde68a" />
              <path d="M10 12 Q20 2 30 12 Z" fill="#ef4444" />
              <circle cx="17" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="23" cy="14" r="1.5" fill="#1e293b" />
              <path d="M17 18 Q20 21 23 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
              <rect x="13" y="24" width="14" height="13" rx="6" fill="#38bdf8" />
              <rect x="7" y="26" width="6" height="9" rx="3" fill="#f59e0b" />
              <line x1="16" y1="37" x2="12" y2="45" stroke="#1e293b" strokeWidth="3" strokeLinecap="round" />
              <line x1="24" y1="37" x2="29" y2="44" stroke="#1e293b" strokeWidth="3" strokeLinecap="round" />
            </svg>
            {/* Chibi 2 */}
            <svg viewBox="0 0 40 48" className="dpv-chibi-run-b h-11 w-9 drop-shadow-md">
              <circle cx="20" cy="14" r="10" fill="#fed7aa" />
              <path d="M9 13 Q20 1 31 13 Z" fill="#f59e0b" />
              <circle cx="17" cy="14" r="1.5" fill="#1e293b" />
              <circle cx="23" cy="14" r="1.5" fill="#1e293b" />
              <path d="M17 18 Q20 21 23 18" stroke="#1e293b" strokeWidth="1.5" fill="none" strokeLinecap="round" />
              <rect x="13" y="24" width="14" height="13" rx="6" fill="#ec4899" />
              <line x1="16" y1="37" x2="11" y2="44" stroke="#1e293b" strokeWidth="3" strokeLinecap="round" />
              <line x1="24" y1="37" x2="28" y2="45" stroke="#1e293b" strokeWidth="3" strokeLinecap="round" />
            </svg>
          </div>

          {/* Spinning Earth Globe */}
          <div className="dpv-globe-spin relative h-36 w-36 overflow-hidden rounded-full border-4 border-white/70 bg-gradient-to-br from-sky-300 via-cyan-400 to-blue-600 shadow-xl">
            <svg viewBox="0 0 140 140" className="h-full w-full">
              <path d="M18 42 Q35 22 62 34 T94 52 Q84 72 60 76 T24 68 Z" fill="#34d399" opacity="0.9" />
              <path d="M88 78 Q112 68 128 88 T108 122 Q86 116 82 96 Z" fill="#10b981" opacity="0.9" />
              <path d="M22 98 Q44 88 58 106 T36 128 Z" fill="#6ee7b7" opacity="0.85" />
              <ellipse cx="48" cy="36" rx="22" ry="9" fill="white" opacity="0.25" />
            </svg>
          </div>
        </div>
      </div>

      {/* Bottom Paper-Craft Pop-up Heritage Landmark Stage */}
      <div className="dpv-papercraft-stage relative z-10">
        <div className="relative h-40">
          {LANDMARKS.map((item, idx) => {
            const isActive = idx === activeIndex;
            return (
              <div
                key={item.id}
                style={{
                  background: `linear-gradient(135deg, ${item.accentFrom}dd, ${item.accentTo}dd)`,
                }}
                className={`dpv-papercraft-card absolute inset-0 flex items-center justify-between gap-3 rounded-2xl border border-white/35 p-4 shadow-lg backdrop-blur-xs ${
                  isActive ? "dpv-papercraft-up" : "dpv-papercraft-down"
                }`}
              >
                <div className="min-w-0 space-y-1">
                  <p className="text-[10px] font-bold uppercase tracking-wider text-white/85">
                    Điểm đến nổi bật
                  </p>
                  <p className="text-base font-extrabold text-white truncate">{item.name}</p>
                  <p className="text-[11px] font-semibold text-white/90">{item.region}</p>
                  <p className="text-[11px] text-white/85 line-clamp-2">{item.tagline}</p>
                </div>
                <div className="shrink-0">
                  <PaperCraftLandmarkSvg icon={item.icon} />
                </div>
              </div>
            );
          })}
        </div>

        {/* Indicator Dots */}
        <div className="mt-3 flex items-center justify-between">
          <div className="flex items-center gap-1.5">
            {LANDMARKS.map((item, idx) => (
              <button
                key={item.id}
                type="button"
                aria-label={item.name}
                onClick={() => setActiveIndex(idx)}
                className={`h-2 rounded-full transition-all cursor-pointer ${
                  idx === activeIndex ? "w-6 bg-white" : "w-2 bg-white/45 hover:bg-white/75"
                }`}
              />
            ))}
          </div>
          <span className="text-[11px] font-semibold text-white/90">{current.name}</span>
        </div>
      </div>
    </div>
  );
}
