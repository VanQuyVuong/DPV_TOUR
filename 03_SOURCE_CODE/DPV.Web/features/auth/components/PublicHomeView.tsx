"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import {
  OFFICIAL_ROLE_LABELS,
  OFFICIAL_ROLE_ROUTES,
  clearAuthSession,
  fetchCurrentUser,
  getStoredAccessToken,
  getValidOfficialRoles,
  type CurrentUserResponse,
} from "@/lib/api/auth-client";

interface PublicTourCardItem {
  id: string;
  code: string;
  name: string;
  shortDescription?: string | null;
  days?: number;
  nights?: number;
  adultPrice?: number;
  tourTypeName?: string | null;
  openDepartureCount?: number;
  status: string;
}

const API_BASE_URL = (
  process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5078"
).replace(/\/+$/, "");

function formatVnd(amount?: number): string {
  if (typeof amount !== "number" || !Number.isFinite(amount)) return "";
  return `${new Intl.NumberFormat("vi-VN").format(amount)} đ`;
}

export function PublicHomeView() {
  const [user, setUser] = useState<CurrentUserResponse | null>(null);
  const [checkingSession, setCheckingSession] = useState(true);
  const [publicTours, setPublicTours] = useState<PublicTourCardItem[]>([]);
  const [toursLoaded, setToursLoaded] = useState(false);

  useEffect(() => {
    let active = true;

    async function loadInitialState() {
      const token = getStoredAccessToken();
      if (token) {
        try {
          const me = await fetchCurrentUser(token);
          if (active) setUser(me);
        } catch {
          clearAuthSession();
          if (active) setUser(null);
        }
      }
      if (active) setCheckingSession(false);

      try {
        const res = await fetch(`${API_BASE_URL}/api/v1/tours?page=1&pageSize=6`, {
          headers: { Accept: "application/json" },
          cache: "no-store",
        });
        if (res.ok) {
          const data = (await res.json()) as unknown;
          const rawItems = Array.isArray(data)
            ? data
            : data && typeof data === "object" && Array.isArray((data as { items?: unknown[] }).items)
              ? (data as { items: unknown[] }).items
              : [];

          if (active) {
            setPublicTours(
              rawItems.slice(0, 6).map((raw) => {
                const item = raw as Record<string, unknown>;
                return {
                  id: String(item.id ?? item.tourId ?? ""),
                  code: String(item.code ?? ""),
                  name: String(item.name ?? ""),
                  shortDescription:
                    typeof item.shortDescription === "string" ? item.shortDescription : null,
                  days: typeof item.days === "number" ? item.days : undefined,
                  nights: typeof item.nights === "number" ? item.nights : undefined,
                  adultPrice: typeof item.adultPrice === "number" ? item.adultPrice : undefined,
                  tourTypeName:
                    typeof item.tourTypeName === "string" ? item.tourTypeName : null,
                  openDepartureCount:
                    typeof item.openDepartureCount === "number"
                      ? item.openDepartureCount
                      : undefined,
                  status: String(item.status ?? ""),
                };
              })
            );
          }
        }
      } catch {
        // Backend may be starting up or public tours empty — show honest empty state.
      } finally {
        if (active) setToursLoaded(true);
      }
    }

    void loadInitialState();
    return () => {
      active = false;
    };
  }, []);

  const validRoles = user ? getValidOfficialRoles(user.roles) : [];
  const primaryDestination =
    validRoles.length === 1
      ? OFFICIAL_ROLE_ROUTES[validRoles[0]]
      : validRoles.length > 1
        ? "/role/select"
        : "/auth/login";

  const primaryRoleLabel =
    validRoles.length === 1
      ? OFFICIAL_ROLE_LABELS[validRoles[0]]
      : validRoles.length > 1
        ? `${validRoles.length} vai trò`
        : "";

  const handleLogout = () => {
    clearAuthSession();
    setUser(null);
  };

  return (
    <div className="min-h-screen flex flex-col bg-slate-50 text-slate-900">
      {/* Top Navigation */}
      <header className="sticky top-0 z-20 bg-white/95 backdrop-blur border-b border-slate-200">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 h-16 flex items-center justify-between gap-4">
          <Link href="/" className="flex items-center gap-2.5 min-w-0">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 text-white font-bold text-sm shadow-xs">
              DPV
            </div>
            <div className="min-w-0">
              <p className="text-sm sm:text-base font-bold text-blue-700 leading-tight truncate">
                DPV TourDuLich
              </p>
              <p className="text-[11px] text-slate-500 hidden sm:block truncate">
                Khám phá hành trình trọn vẹn cùng DPV TOUR
              </p>
            </div>
          </Link>

          <div className="flex items-center gap-2 sm:gap-3">
            <span className="hidden lg:inline-flex items-center rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-800">
              Hotline 24/7: 1900 6868
            </span>

            {checkingSession ? (
              <span className="text-xs text-slate-400 px-3">Đang kiểm tra phiên...</span>
            ) : user ? (
              <>
                <div className="hidden sm:flex flex-col items-end leading-tight mr-1">
                  <span className="text-xs font-bold text-slate-800">{user.username}</span>
                  <span className="text-[11px] text-blue-700 font-medium">{primaryRoleLabel}</span>
                </div>
                <Link
                  href={primaryDestination}
                  className="rounded-xl bg-blue-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 transition-colors whitespace-nowrap"
                >
                  Vào trang của tôi →
                </Link>
                <button
                  type="button"
                  onClick={handleLogout}
                  className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors cursor-pointer"
                >
                  Đăng xuất
                </button>
              </>
            ) : (
              <>
                <Link
                  href="/auth/login"
                  className="rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors"
                >
                  Đăng nhập
                </Link>
                <Link
                  href="/auth/register"
                  className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 shadow-xs transition-colors"
                >
                  Đăng ký
                </Link>
              </>
            )}
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="flex-1">
        {/* Hero */}
        <section className="bg-gradient-to-br from-blue-700 via-blue-600 to-cyan-600 text-white">
          <div className="max-w-6xl mx-auto px-4 sm:px-6 py-16 sm:py-20 grid grid-cols-1 lg:grid-cols-12 gap-10 items-center">
            <div className="lg:col-span-7 space-y-5">
              <span className="inline-flex items-center rounded-full bg-white/15 px-3.5 py-1 text-xs font-semibold tracking-wide">
                DPV TOUR DU LỊCH • HÀNH TRÌNH AN TÂM
              </span>
              <h1 className="text-3xl sm:text-5xl font-bold leading-tight">
                Đặt tour dễ dàng, điều hành chuyên nghiệp trên một nền tảng duy nhất
              </h1>
              <p className="text-sm sm:text-base text-blue-100 leading-relaxed max-w-2xl">
                Khám phá các chương trình du lịch trong nước và quốc tế chất lượng cao cùng DPV
                TourDuLich. Đăng nhập hoặc tạo tài khoản khách hàng ngay để lưu tour yêu thích, đặt
                chỗ nhanh chóng và theo dõi lịch trình trọn vẹn.
              </p>

              <div className="flex flex-wrap items-center gap-3 pt-2">
                {user ? (
                  <Link
                    href={primaryDestination}
                    className="rounded-xl bg-white px-6 py-3 text-sm font-bold text-blue-700 shadow-sm hover:bg-blue-50 transition-colors"
                  >
                    Đi tới không gian làm việc ({primaryRoleLabel}) →
                  </Link>
                ) : (
                  <>
                    <Link
                      href="/auth/login"
                      className="rounded-xl bg-white px-6 py-3 text-sm font-bold text-blue-700 shadow-sm hover:bg-blue-50 transition-colors"
                    >
                      Đăng nhập ngay →
                    </Link>
                    <Link
                      href="/auth/register"
                      className="rounded-xl border border-white/35 bg-white/10 px-6 py-3 text-sm font-bold text-white hover:bg-white/20 transition-colors"
                    >
                      Đăng ký tài khoản khách hàng
                    </Link>
                  </>
                )}
              </div>
            </div>

            <div className="lg:col-span-5">
              <div className="rounded-3xl bg-white/12 backdrop-blur-sm border border-white/20 p-6 space-y-4">
                <p className="text-xs font-bold uppercase tracking-wider text-blue-100">
                  Trải nghiệm trọn vẹn tại DPV TOUR
                </p>
                <div className="space-y-3">
                  <div className="rounded-2xl bg-white/12 p-4">
                    <p className="text-sm font-bold">Khách hàng đặt tour nhanh chóng</p>
                    <p className="mt-1 text-xs text-blue-100">
                      Tìm kiếm tour công khai, lưu danh sách yêu thích, đặt chỗ và nhận phiếu xác
                      nhận điện tử tiện lợi.
                    </p>
                  </div>
                  <div className="rounded-2xl bg-white/12 p-4">
                    <p className="text-sm font-bold">Đội ngũ điều hành &amp; hướng dẫn viên</p>
                    <p className="mt-1 text-xs text-blue-100">
                      Sau khi đăng nhập, hệ thống tự động đưa bạn đến đúng không gian quản trị,
                      phê duyệt tour hoặc lịch dẫn đoàn theo vai trò.
                    </p>
                  </div>
                  <div className="rounded-2xl bg-white/12 p-4">
                    <p className="text-sm font-bold">Xác thực tài khoản an toàn</p>
                    <p className="mt-1 text-xs text-blue-100">
                      Hỗ trợ xác minh Email OTP cho khách hàng mới và phân quyền bảo mật theo từng
                      tài khoản.
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        {/* Public Tours Section (Real API, no fake data) */}
        <section className="max-w-6xl mx-auto px-4 sm:px-6 py-14 space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-3">
            <div>
              <h2 className="text-2xl font-bold text-slate-900">Chương trình Tour nổi bật</h2>
              <p className="mt-1 text-sm text-slate-500">
                Các hành trình đang mở bán công khai trên hệ thống DPV TourDuLich.
              </p>
            </div>
            <Link
              href={user ? primaryDestination : "/auth/login"}
              className="text-sm font-semibold text-blue-700 hover:underline"
            >
              {user ? "Vào không gian của tôi →" : "Đăng nhập để đặt tour →"}
            </Link>
          </div>

          {!toursLoaded ? (
            <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
              Đang tải danh sách tour mở bán...
            </div>
          ) : publicTours.length > 0 ? (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
              {publicTours.map((tour) => (
                <div
                  key={tour.id}
                  className="rounded-2xl border border-slate-200 bg-white p-5 shadow-2xs flex flex-col justify-between gap-4 hover:border-blue-200 transition-colors"
                >
                  <div className="space-y-2">
                    <div className="flex items-center justify-between gap-2">
                      <span className="inline-flex rounded-full bg-blue-50 px-2.5 py-0.5 text-[11px] font-bold text-blue-700">
                        {tour.code || "DPV TOUR"}
                      </span>
                      {typeof tour.days === "number" && typeof tour.nights === "number" ? (
                        <span className="text-[11px] font-semibold text-slate-500">
                          {tour.days}N{tour.nights}Đ
                        </span>
                      ) : null}
                    </div>
                    <h3 className="text-base font-bold text-slate-900 line-clamp-2">
                      {tour.name}
                    </h3>
                    {tour.shortDescription ? (
                      <p className="text-xs text-slate-500 line-clamp-2 leading-relaxed">
                        {tour.shortDescription}
                      </p>
                    ) : null}
                  </div>
                  <div className="pt-3 border-t border-slate-100 flex items-center justify-between gap-2">
                    <div>
                      {typeof tour.adultPrice === "number" ? (
                        <p className="text-sm font-bold text-blue-700">
                          {formatVnd(tour.adultPrice)}
                        </p>
                      ) : (
                        <span className="text-xs font-medium text-emerald-700">Đang mở bán</span>
                      )}
                      {typeof tour.openDepartureCount === "number" ? (
                        <p className="text-[11px] text-slate-500">
                          {tour.openDepartureCount} đợt đang mở đăng ký
                        </p>
                      ) : null}
                    </div>
                    <Link
                      href={
                        validRoles.includes("KHACH_HANG")
                          ? `/role/khach-hang/tours/${tour.id}`
                          : user
                            ? primaryDestination
                            : "/auth/login"
                      }
                      className="text-xs font-bold text-blue-700 hover:underline whitespace-nowrap"
                    >
                      Xem &amp; Đặt tour →
                    </Link>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center space-y-2">
              <p className="text-sm font-semibold text-slate-800">
                Hiện chưa có chương trình tour công khai nào được mở bán.
              </p>
              <p className="text-xs text-slate-500 max-w-lg mx-auto">
                Vui lòng đăng nhập hoặc đăng ký tài khoản khách hàng để nhận thông báo ngay khi các
                đợt khởi hành mới được công bố.
              </p>
            </div>
          )}
        </section>

        {/* Value Highlights */}
        <section className="border-t border-slate-200 bg-white">
          <div className="max-w-6xl mx-auto px-4 sm:px-6 py-12 grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Lịch trình rõ ràng, minh bạch</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Thông tin điểm đến, ngày khởi hành và số chỗ còn lại được cập nhật đồng bộ theo
                từng đợt khởi hành thực tế.
              </p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Hỗ trợ khách hàng tận tâm 24/7</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Đội ngũ tư vấn và hướng dẫn viên giàu kinh nghiệm đồng hành suốt hành trình từ lúc
                đặt chỗ đến khi kết thúc tour.
              </p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Một tài khoản, đúng quyền hạn</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Khách hàng và nhân sự nội bộ đăng nhập tại cùng một cổng chung và được phân luồng
                an toàn vào đúng trang làm việc.
              </p>
            </div>
          </div>
        </section>
      </main>

      {/* Footer */}
      <footer className="border-t border-slate-200 bg-white py-5 px-4">
        <div className="max-w-6xl mx-auto flex flex-col sm:flex-row items-center justify-between gap-2 text-xs text-slate-500">
          <p>© 2026 DPV TourDuLich. Bảo lưu mọi quyền.</p>
          <div className="flex items-center gap-4">
            <Link href="/auth/login" className="hover:text-blue-700">
              Đăng nhập
            </Link>
            <Link href="/auth/register" className="hover:text-blue-700">
              Đăng ký
            </Link>
          </div>
        </div>
      </footer>
    </div>
  );
}
