"use client";

export function CulturalTravelBannerDecor({ variant = "customer" }: { variant?: "customer" | "admin" }) {
  return (
    <div className="pointer-events-none absolute inset-0 overflow-hidden select-none" aria-hidden="true">
      {/* Radiant rotating sun */}
      <svg
        viewBox="0 0 100 100"
        className="dpv-sun-spin absolute right-8 top-4 h-16 w-16 sm:h-20 sm:w-20 opacity-40"
      >
        <circle cx="50" cy="50" r="22" fill="#FDE047" />
        {[0, 45, 90, 135, 180, 225, 270, 315].map((deg) => (
          <line
            key={deg}
            x1="50"
            y1="8"
            x2="50"
            y2="20"
            stroke="#FEF08A"
            strokeWidth="5"
            strokeLinecap="round"
            transform={`rotate(${deg} 50 50)`}
          />
        ))}
      </svg>

      {/* Swaying cultural lanterns (left & right) */}
      {variant === "customer" ? (
        <>
          <div className="dpv-lantern-sway absolute right-28 top-0 hidden sm:flex flex-col items-center opacity-80">
            <div className="h-5 w-0.5 bg-amber-200/80" />
            <div className="h-9 w-7 rounded-full bg-gradient-to-b from-amber-400 via-orange-500 to-rose-600 shadow-lg shadow-amber-500/40 border border-amber-200/70" />
            <div className="h-3 w-1 rounded-full bg-amber-300" />
          </div>
          <div
            className="dpv-lantern-sway absolute right-40 top-0 hidden md:flex flex-col items-center opacity-70"
            style={{ animationDelay: "0.9s" }}
          >
            <div className="h-8 w-0.5 bg-amber-200/80" />
            <div className="h-7 w-6 rounded-full bg-gradient-to-b from-rose-400 via-pink-500 to-red-600 shadow-lg shadow-rose-500/40 border border-amber-200/70" />
            <div className="h-2.5 w-1 rounded-full bg-amber-300" />
          </div>
        </>
      ) : null}

      {/* Floating Hot Air Balloons */}
      <svg
        viewBox="0 0 64 80"
        className="dpv-balloon-bob absolute right-14 bottom-10 hidden sm:block h-16 w-12 opacity-85 drop-shadow-md"
      >
        <ellipse cx="32" cy="28" rx="22" ry="25" fill="#FB7185" />
        <path d="M32 3 C42 12 42 44 32 53 C22 44 22 12 32 3 Z" fill="#FDE047" />
        <path d="M18 10 C25 22 25 36 22 49" stroke="#FFFFFF" strokeWidth="2.5" fill="none" opacity="0.6" />
        <line x1="25" y1="53" x2="27" y2="63" stroke="#FEF3C7" strokeWidth="1.5" />
        <line x1="39" y1="53" x2="37" y2="63" stroke="#FEF3C7" strokeWidth="1.5" />
        <rect x="25" y="63" width="14" height="10" rx="2" fill="#B45309" />
      </svg>

      <svg
        viewBox="0 0 64 80"
        className="dpv-balloon-bob absolute right-52 bottom-16 hidden lg:block h-11 w-9 opacity-75"
        style={{ animationDelay: "1.6s" }}
      >
        <ellipse cx="32" cy="28" rx="22" ry="25" fill="#38BDF8" />
        <path d="M32 3 C42 12 42 44 32 53 C22 44 22 12 32 3 Z" fill="#34D399" />
        <rect x="26" y="62" width="12" height="9" rx="2" fill="#92400E" />
      </svg>

      {/* Gliding Airplane across top */}
      <div className="dpv-plane-glide absolute top-7 left-0 flex items-center gap-1.5 text-white/55 text-xl">
        <span className="text-xs tracking-widest opacity-60">┈┈┈┈┈</span>
        <span>✈️</span>
      </div>

      {/* Soft drifting clouds */}
      <div className="dpv-cloud-drift absolute left-12 top-6 h-12 w-32 rounded-full bg-white/10 blur-xl" />
      <div
        className="dpv-cloud-drift absolute right-1/3 bottom-6 h-16 w-44 rounded-full bg-amber-200/15 blur-2xl"
        style={{ animationDelay: "2s" }}
      />

      {/* Cultural wave silhouette along bottom */}
      <svg
        viewBox="0 0 1200 60"
        preserveAspectRatio="none"
        className="absolute bottom-0 left-0 h-6 w-full opacity-25"
      >
        <path
          d="M0,30 C200,60 400,0 600,30 C800,60 1000,0 1200,30 L1200,60 L0,60 Z"
          fill="#FFFFFF"
        />
      </svg>
    </div>
  );
}
