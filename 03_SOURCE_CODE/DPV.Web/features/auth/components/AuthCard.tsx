"use client";

import type { ReactNode } from "react";

export type AuthAlertTone = "ERROR" | "SUCCESS" | "WARNING" | "INFO";

const ALERT_STYLES: Record<AuthAlertTone, string> = {
  ERROR: "border-red-200 bg-red-50 text-red-800",
  SUCCESS: "border-emerald-200 bg-emerald-50 text-emerald-900",
  WARNING: "border-amber-200 bg-amber-50 text-amber-900",
  INFO: "border-blue-200 bg-blue-50 text-blue-900",
};

const ALERT_LABELS: Record<AuthAlertTone, string> = {
  ERROR: "Lỗi",
  SUCCESS: "Thành công",
  WARNING: "Lưu ý",
  INFO: "Thông báo",
};

export function AuthAlertBanner({
  tone,
  title,
  message,
  children,
}: {
  tone: AuthAlertTone;
  title?: string;
  message?: string;
  children?: ReactNode;
}) {
  return (
    <div
      role={tone === "ERROR" ? "alert" : "status"}
      className={`dpv-fade-up rounded-xl border px-3.5 py-2.5 text-xs leading-relaxed ${ALERT_STYLES[tone]}`}
    >
      <p className="font-bold">{title ?? ALERT_LABELS[tone]}</p>
      {message ? <p className="mt-0.5">{message}</p> : null}
      {children ? <div className="mt-1.5">{children}</div> : null}
    </div>
  );
}

export function AuthStepProgress({
  steps,
  currentIndex,
}: {
  steps: string[];
  currentIndex: number;
}) {
  return (
    <ol
      aria-label="Tiến trình xác thực"
      className="grid gap-1.5 text-center text-[11px]"
      style={{ gridTemplateColumns: `repeat(${steps.length}, minmax(0, 1fr))` }}
    >
      {steps.map((label, idx) => {
        const active = idx === currentIndex;
        const done = idx < currentIndex;
        return (
          <li
            key={label}
            className={`rounded-xl border px-2 py-2 font-semibold truncate ${
              active
                ? "border-blue-600 bg-blue-50 text-blue-800"
                : done
                  ? "border-emerald-200 bg-emerald-50 text-emerald-800"
                  : "border-slate-200 bg-slate-50 text-slate-500"
            }`}
          >
            {done ? `✓ ${label}` : label}
          </li>
        );
      })}
    </ol>
  );
}

export function AuthCenteredCard({
  screenCode,
  badgeIcon,
  title,
  subtitle,
  children,
  footer,
}: {
  screenCode: string;
  badgeIcon: string;
  title: string;
  subtitle: string;
  children: ReactNode;
  footer?: ReactNode;
}) {
  return (
    <div className="dpv-fade-up max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-6 sm:p-8 shadow-sm space-y-5">
      <div className="text-center space-y-2">
        <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-blue-50 text-blue-700 border border-blue-100 font-bold text-sm tracking-tight">
          {badgeIcon}
        </div>
        <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase font-mono">
          {screenCode}
        </p>
        <h1 className="text-2xl font-bold text-slate-900">{title}</h1>
        <p className="text-xs sm:text-sm text-slate-500 leading-relaxed">{subtitle}</p>
      </div>

      {children}

      {footer ? <div className="pt-3 border-t border-slate-100">{footer}</div> : null}
    </div>
  );
}

export function AuthSplitCard({
  sidePanel,
  sidePosition = "left",
  children,
}: {
  sidePanel: ReactNode;
  sidePosition?: "left" | "right";
  children: ReactNode;
}) {
  return (
    <div className="dpv-fade-up rounded-3xl border border-slate-200 bg-white shadow-lg overflow-hidden grid grid-cols-1 lg:grid-cols-12">
      {sidePosition === "left" ? (
        <>
          <div className="hidden lg:flex lg:col-span-5 flex-col justify-between dpv-sky-animated bg-gradient-to-br from-sky-500 via-blue-600 to-indigo-700 p-6 text-white">
            {sidePanel}
          </div>
          <div className="lg:col-span-7 p-5 sm:p-6 lg:p-7 flex flex-col justify-center">{children}</div>
        </>
      ) : (
        <>
          <div className="lg:col-span-7 p-5 sm:p-6 lg:p-7 flex flex-col justify-center">{children}</div>
          <div className="hidden lg:flex lg:col-span-5 flex-col justify-between dpv-sky-animated bg-gradient-to-br from-indigo-600 via-blue-600 to-cyan-500 p-6 text-white">
            {sidePanel}
          </div>
        </>
      )}
    </div>
  );
}
