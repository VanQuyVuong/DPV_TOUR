"use client";

import { useEffect, useRef, useState } from "react";
import { createPortal } from "react-dom";

export interface RowActionItem {
  label: string;
  icon?: string;
  tone?: "default" | "primary" | "warning" | "danger" | "success";
  disabled?: boolean;
  title?: string;
  onClick: () => void;
}

export function RowActionMenu({
  items,
  ariaLabel = "Thao tác dòng",
}: {
  items: RowActionItem[];
  ariaLabel?: string;
}) {
  const [open, setOpen] = useState(false);
  const [menuPos, setMenuPos] = useState<{ top: number; left: number }>({ top: 0, left: 0 });
  const btnRef = useRef<HTMLButtonElement | null>(null);
  const menuRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (!open) return;
    const handleClickOutside = (event: MouseEvent) => {
      if (
        menuRef.current &&
        !menuRef.current.contains(event.target as Node) &&
        btnRef.current &&
        !btnRef.current.contains(event.target as Node)
      ) {
        setOpen(false);
      }
    };
    const handleEsc = (event: KeyboardEvent) => {
      if (event.key === "Escape") setOpen(false);
    };
    const handleScroll = () => setOpen(false);

    document.addEventListener("mousedown", handleClickOutside);
    document.addEventListener("keydown", handleEsc);
    window.addEventListener("scroll", handleScroll, true);
    return () => {
      document.removeEventListener("mousedown", handleClickOutside);
      document.removeEventListener("keydown", handleEsc);
      window.removeEventListener("scroll", handleScroll, true);
    };
  }, [open]);

  const toggle = (e: React.MouseEvent) => {
    e.stopPropagation();
    if (!open && btnRef.current) {
      const rect = btnRef.current.getBoundingClientRect();
      const menuWidth = 196;
      const estimatedHeight = items.length * 40 + 16;
      const spaceBelow = window.innerHeight - rect.bottom;
      const top =
        spaceBelow < estimatedHeight && rect.top > estimatedHeight
          ? Math.max(8, rect.top - estimatedHeight - 6)
          : Math.min(window.innerHeight - estimatedHeight - 8, rect.bottom + 6);
      const left = Math.max(12, Math.min(rect.right - menuWidth, window.innerWidth - menuWidth - 12));
      setMenuPos({ top, left });
    }
    setOpen((prev) => !prev);
  };

  const toneClass = (tone: RowActionItem["tone"]) => {
    switch (tone) {
      case "primary":
        return "text-blue-700 hover:bg-blue-50";
      case "success":
        return "text-emerald-700 hover:bg-emerald-50";
      case "warning":
        return "text-amber-700 hover:bg-amber-50";
      case "danger":
        return "text-rose-700 hover:bg-rose-50";
      default:
        return "text-slate-700 hover:bg-slate-100";
    }
  };

  const menuPortal =
    open && typeof document !== "undefined"
      ? createPortal(
          <div
            ref={menuRef}
            style={{ top: menuPos.top, left: menuPos.left }}
            onClick={(e) => e.stopPropagation()}
            className="dpv-scale-in fixed z-[9999] w-48 rounded-xl border border-slate-200 bg-white p-1.5 shadow-2xl shadow-slate-900/20"
          >
            {items.map((item, idx) => (
              <button
                key={idx}
                type="button"
                disabled={item.disabled}
                title={item.title}
                onClick={(e) => {
                  e.stopPropagation();
                  setOpen(false);
                  item.onClick();
                }}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-left text-xs font-semibold transition-colors ${
                  item.disabled
                    ? "text-slate-300 cursor-not-allowed"
                    : `${toneClass(item.tone)} cursor-pointer`
                }`}
              >
                {item.icon ? <span className="text-sm">{item.icon}</span> : null}
                <span className="truncate">{item.label}</span>
              </button>
            ))}
          </div>,
          document.body
        )
      : null;

  return (
    <div className="inline-block" onClick={(e) => e.stopPropagation()}>
      <button
        ref={btnRef}
        type="button"
        aria-label={ariaLabel}
        aria-expanded={open}
        onClick={toggle}
        className={`flex h-8 w-8 items-center justify-center rounded-lg border transition-colors cursor-pointer ${
          open
            ? "border-blue-400 bg-blue-50 text-blue-700"
            : "border-slate-200 bg-white text-slate-600 hover:border-blue-300 hover:bg-sky-50 hover:text-blue-700"
        }`}
      >
        <svg viewBox="0 0 20 20" fill="currentColor" className="h-4 w-4">
          <circle cx="10" cy="4" r="1.7" />
          <circle cx="10" cy="10" r="1.7" />
          <circle cx="10" cy="16" r="1.7" />
        </svg>
      </button>
      {menuPortal}
    </div>
  );
}
