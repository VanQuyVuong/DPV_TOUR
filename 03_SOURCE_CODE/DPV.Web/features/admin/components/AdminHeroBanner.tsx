"use client";

import { useEffect, useState, type ReactNode } from "react";

export function AdminHeroBanner({ children }: { children: ReactNode }) {
  const [heroProgress, setHeroProgress] = useState(0);

  useEffect(() => {
    const onScroll = () => {
      const p = Math.min(1, Math.max(0, window.scrollY / 180));
      setHeroProgress(p);
    };
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  return (
    <div
      className="-mx-4 -mt-4 sm:-mx-6 sm:-mt-6 lg:-mx-8 lg:-mt-8 border-b border-slate-200 bg-white px-4 pb-5 pt-2 sm:px-6 lg:px-8 origin-top will-change-transform"
      style={{
        transform: `scale(${1 - heroProgress * 0.04})`,
        opacity: 1 - heroProgress * 0.85,
      }}
    >
      {children}
    </div>
  );
}
