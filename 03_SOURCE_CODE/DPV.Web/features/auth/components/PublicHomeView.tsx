"use client";

import Link from "next/link";
import { useEffect, useState, type FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  OFFICIAL_ROLE_LABELS,
  OFFICIAL_ROLE_ROUTES,
  clearAuthSession,
  fetchCurrentUser,
  getStoredAccessToken,
  getValidOfficialRoles,
  type CurrentUserResponse,
} from "@/lib/api/auth-client";

interface PublicDepartureCardItem {
  departureId: string;
  departureCode: string;
  startDateUtc: string;
  endDateUtc: string;
  maxSeats: number;
  bookedSeats: number;
  remainingSeats: number;
  adultPrice: number;
  status: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  shortDescription?: string | null;
  days: number;
  nights: number;
  tourTypeName?: string | null;
  coverImageUrl?: string | null;
  galleryCount?: number;
}

const API_BASE_URL = (
  process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5078"
).replace(/\/+$/, "");

function formatVnd(amount?: number): string {
  if (typeof amount !== "number" || !Number.isFinite(amount)) return "";
  return `${new Intl.NumberFormat("vi-VN").format(amount)} ₫`;
}

function formatDateVi(iso?: string): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  return d.toLocaleDateString("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

export function PublicHomeView() {
  const { showToast } = useToast();
  const [user, setUser] = useState<CurrentUserResponse | null>(null);
  const [checkingSession, setCheckingSession] = useState(true);
  const [departures, setDepartures] = useState<PublicDepartureCardItem[]>([]);
  const [totalOpenDepartures, setTotalOpenDepartures] = useState(0);
  const [loaded, setLoaded] = useState(false);
  const [searchInput, setSearchInput] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [wishlistIds, setWishlistIds] = useState<Set<string>>(new Set());
  const [busyWishlistTourId, setBusyWishlistTourId] = useState<string | null>(null);
  const [heroProgress, setHeroProgress] = useState(0);

  useEffect(() => {
    const onScroll = () => {
      const p = Math.min(1, Math.max(0, window.scrollY / 260));
      setHeroProgress(p);
    };
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  useEffect(() => {
    let active = true;

    async function loadSessionAndWishlist() {
      const token = getStoredAccessToken();
      if (token) {
        try {
          const me = await fetchCurrentUser(token);
          if (!active) return;
          setUser(me);

          if (getValidOfficialRoles(me.roles).includes("KHACH_HANG")) {
            const wRes = await fetch(`${API_BASE_URL}/api/v1/customer/wishlist`, {
              headers: {
                Accept: "application/json",
                Authorization: `Bearer ${token}`,
              },
              cache: "no-store",
            }).catch(() => null);
            if (wRes && wRes.ok) {
              const items = (await wRes.json()) as Array<{ tourId: string }>;
              if (active && Array.isArray(items)) {
                setWishlistIds(new Set(items.map((w) => w.tourId)));
              }
            }
          }
        } catch {
          clearAuthSession();
          if (active) setUser(null);
        }
      }
      if (active) setCheckingSession(false);
    }

    void loadSessionAndWishlist();
    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    let active = true;
    const qs = new URLSearchParams({ page: "1", pageSize: "6" });
    if (appliedSearch.trim()) {
      qs.set("search", appliedSearch.trim());
    }

    async function fetchDepartures() {
      try {
        const res = await fetch(`${API_BASE_URL}/api/v1/departures/public?${qs.toString()}`, {
          headers: { Accept: "application/json" },
          cache: "no-store",
        });
        if (res.ok && active) {
          const data = (await res.json()) as {
            items?: PublicDepartureCardItem[];
            totalCount?: number;
          };
          setDepartures(Array.isArray(data.items) ? data.items : []);
          setTotalOpenDepartures(typeof data.totalCount === "number" ? data.totalCount : 0);
        }
      } catch {
        // Backend may be starting up — keep empty list without throwing.
      } finally {
        if (active) setLoaded(true);
      }
    }

    void fetchDepartures();
    return () => {
      active = false;
    };
  }, [appliedSearch]);

  const validRoles = user ? getValidOfficialRoles(user.roles) : [];
  const isCustomer = validRoles.includes("KHACH_HANG");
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
    setWishlistIds(new Set());
    showToast({ title: "Đã đăng xuất tài khoản", variant: "info" });
  };

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    setLoaded(false);
    setAppliedSearch(searchInput.trim());
  };

  const handleToggleWishlist = async (dep: PublicDepartureCardItem) => {
    const token = getStoredAccessToken();
    if (!token || !isCustomer) {
      showToast({
        variant: "info",
        title: "Đăng nhập Khách hàng để lưu Yêu thích",
        description: "Hãy đăng nhập bằng tài khoản Khách hàng để đồng bộ tour yêu thích của bạn.",
      });
      return;
    }

    const currentlyLiked = wishlistIds.has(dep.tourId);
    setBusyWishlistTourId(dep.tourId);
    try {
      const res = await fetch(
        `${API_BASE_URL}/api/v1/customer/wishlist/${encodeURIComponent(dep.tourId)}`,
        {
          method: currentlyLiked ? "DELETE" : "POST",
          headers: {
            Accept: "application/json",
            Authorization: `Bearer ${token}`,
          },
        }
      );
      if (!res.ok) {
        throw new Error("Không thể cập nhật yêu thích.");
      }

      setWishlistIds((prev) => {
        const next = new Set(prev);
        if (currentlyLiked) {
          next.delete(dep.tourId);
        } else {
          next.add(dep.tourId);
        }
        return next;
      });

      showToast({
        variant: currentlyLiked ? "info" : "wishlist",
        title: currentlyLiked ? "Đã bỏ khỏi Yêu thích" : "Đã thêm vào Yêu thích ♥",
        description: dep.tourName,
      });
    } catch {
      showToast({
        variant: "error",
        title: "Không thể cập nhật danh sách yêu thích",
      });
    } finally {
      setBusyWishlistTourId(null);
    }
  };

  return (
    <div className="min-h-screen flex flex-col bg-slate-50 text-slate-900">
      {/* Top Navigation */}
      <header className="sticky top-0 z-30 bg-white/90 backdrop-blur-md border-b border-slate-200/80 shadow-2xs">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 h-16 flex items-center justify-between gap-4">
          <Link href="/" className="group flex items-center gap-2.5 min-w-0">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-gradient-to-br from-blue-600 to-cyan-600 text-white font-bold text-sm shadow-xs transition-transform duration-200 group-hover:scale-105">
              DPV
            </div>
            <div className="min-w-0">
              <p className="text-sm sm:text-base font-bold text-blue-700 leading-tight truncate group-hover:text-blue-800 transition-colors">
                DPV TourDuLich
              </p>
              <p className="text-[11px] text-slate-500 hidden sm:block truncate">
                Khám phá hành trình trọn vẹn cùng DPV TOUR
              </p>
            </div>
          </Link>

          <div className="flex items-center gap-2 sm:gap-3">
            <span className="hidden lg:inline-flex items-center gap-1.5 rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-800">
              <span className="h-2 w-2 rounded-full bg-emerald-500 animate-pulse" />
              Hotline 24/7: 1900 6868
            </span>

            {checkingSession ? (
              <span className="text-xs text-slate-400 px-3">Đang kiểm tra...</span>
            ) : user ? (
              <>
                <div className="hidden sm:flex flex-col items-end leading-tight mr-1">
                  <span className="text-xs font-bold text-slate-800">{user.username}</span>
                  <span className="text-[11px] text-blue-700 font-medium">{primaryRoleLabel}</span>
                </div>
                <Link
                  href={primaryDestination}
                  className="dpv-btn rounded-xl bg-blue-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 shadow-xs whitespace-nowrap"
                >
                  Vào trang của tôi →
                </Link>
                <button
                  type="button"
                  onClick={handleLogout}
                  className="dpv-btn rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-100"
                >
                  Đăng xuất
                </button>
              </>
            ) : (
              <>
                <Link
                  href="/auth/login"
                  className="dpv-btn rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 hover:border-slate-300"
                >
                  Đăng nhập
                </Link>
                <Link
                  href="/auth/register"
                  className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 shadow-xs"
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
        {/* Hero Banner tràn ngang, dính sát thanh tiêu đề (2 góc trên vuông, 2 góc dưới bo tròn) */}
        <div
          className="-mt-2 origin-top will-change-transform"
          style={{
            transform: `scale(${1 - heroProgress * 0.03})`,
            opacity: 1 - heroProgress * 0.85,
          }}
        >
          <section className="relative w-full overflow-hidden rounded-t-none rounded-b-3xl bg-gradient-to-br from-blue-700 via-blue-600 to-cyan-600 text-white shadow-lg shadow-blue-600/20">
            <div className="pointer-events-none absolute -top-24 -right-24 h-80 w-80 rounded-full bg-cyan-300/20 blur-3xl" />
            <div className="pointer-events-none absolute -bottom-24 -left-16 h-72 w-72 rounded-full bg-indigo-400/20 blur-3xl" />

            <div className="relative max-w-6xl mx-auto px-4 sm:px-6 pt-12 pb-12 sm:pt-14 sm:pb-14 grid grid-cols-1 lg:grid-cols-12 gap-8 items-center">
              <div className="lg:col-span-7 space-y-5 dpv-fade-up">
                <span className="dpv-float-slow inline-flex items-center gap-2 rounded-full bg-white/15 px-3.5 py-1 text-xs font-semibold tracking-wide backdrop-blur-xs border border-white/20">
                  ✨ DPV TOUR DU LỊCH • HÀNH TRÌNH AN TÂM
                </span>
                <h1 className="text-3xl sm:text-5xl font-bold leading-tight tracking-tight">
                  Chọn ngày khởi hành phù hợp, đặt tour chỉ trong vài chạm
                </h1>
                <p className="text-sm sm:text-base text-blue-100 leading-relaxed max-w-2xl">
                  Mỗi đợt khởi hành hiển thị đầy đủ hình ảnh, ngày đi → ngày về, số chỗ còn trống và
                  lịch trình chi tiết theo từng ngày.
                </p>

                {/* Interactive Search Bar (như cũ ở đầu trang) */}
                <form
                  onSubmit={handleSearchSubmit}
                  className="flex flex-col sm:flex-row gap-2.5 rounded-2xl bg-white/12 p-2 backdrop-blur-md border border-white/20 shadow-lg max-w-xl"
                >
                  <input
                    type="search"
                    value={searchInput}
                    onChange={(e) => setSearchInput(e.target.value)}
                    placeholder="Tìm điểm đến, tên tour (VD: Đà Nẵng, Hội An)..."
                    className="flex-1 rounded-xl bg-white px-4 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:outline-none focus:ring-2 focus:ring-cyan-300"
                  />
                  <button
                    type="submit"
                    className="dpv-btn rounded-xl bg-slate-900 px-5 py-2.5 text-sm font-bold text-white hover:bg-slate-800 whitespace-nowrap cursor-pointer"
                  >
                    Tìm chuyến đi
                  </button>
                </form>

                <div className="flex flex-wrap items-center gap-3 pt-1">
                  {user ? (
                    <Link
                      href={primaryDestination}
                      className="dpv-btn rounded-xl bg-white px-6 py-3 text-sm font-bold text-blue-700 shadow-sm hover:bg-blue-50"
                    >
                      Đi tới không gian làm việc ({primaryRoleLabel}) →
                    </Link>
                  ) : (
                    <>
                      <Link
                        href="/auth/login"
                        className="dpv-btn rounded-xl bg-white px-6 py-3 text-sm font-bold text-blue-700 shadow-sm hover:bg-blue-50"
                      >
                        Đăng nhập ngay →
                      </Link>
                      <Link
                        href="/auth/register"
                        className="dpv-btn rounded-xl border border-white/35 bg-white/10 px-6 py-3 text-sm font-bold text-white hover:bg-white/20"
                      >
                        Đăng ký tài khoản khách hàng
                      </Link>
                    </>
                  )}
                </div>
              </div>

              <div className="lg:col-span-5 dpv-fade-up dpv-stagger-2">
                <div className="rounded-3xl bg-white/12 backdrop-blur-md border border-white/20 p-6 space-y-3.5 shadow-xl">
                  <p className="text-xs font-bold uppercase tracking-wider text-blue-100">
                    Trải nghiệm trọn vẹn tại DPV TOUR
                  </p>
                  <div className="space-y-3">
                    <div className="dpv-card rounded-2xl bg-white/12 border border-white/10 p-4 hover:bg-white/18">
                      <p className="text-sm font-bold">Mỗi ngày đi là một hành trình riêng</p>
                      <p className="mt-1 text-xs text-blue-100 leading-relaxed">
                        Xem trực tiếp từng chuyến khởi hành với ngày đi, ngày về, chỗ trống và giá vé
                        minh bạch.
                      </p>
                    </div>
                    <div className="dpv-card rounded-2xl bg-white/12 border border-white/10 p-4 hover:bg-white/18">
                      <p className="text-sm font-bold">Lưu Yêu thích &amp; Đặt tour liền mạch</p>
                      <p className="mt-1 text-xs text-blue-100 leading-relaxed">
                        Đánh dấu hành trình quan tâm, thêm vào giỏ hàng, nhập danh sách khách và nhận
                        phiếu QR điện tử.
                      </p>
                    </div>
                    <div className="dpv-card rounded-2xl bg-white/12 border border-white/10 p-4 hover:bg-white/18">
                      <p className="text-sm font-bold">Điều hành &amp; Hướng dẫn viên đồng bộ</p>
                      <p className="mt-1 text-xs text-blue-100 leading-relaxed">
                        Đăng nhập một cổng chung để truy cập đúng không gian Trưởng ban, Admin hoặc
                        Hướng dẫn viên.
                      </p>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </section>
        </div>

        {/* Thanh tìm kiếm thu gọn chỉ hiện sát góc trên bên phải khi đã cuộn qua banner */}
        <div
          className={`fixed top-[72px] right-4 sm:right-6 z-20 transition-all duration-250 ease-out ${
            heroProgress >= 0.7
              ? "opacity-100 translate-y-0 pointer-events-auto"
              : "opacity-0 -translate-y-2 pointer-events-none"
          }`}
          aria-hidden={heroProgress < 0.7}
        >
          <form
            onSubmit={handleSearchSubmit}
            className="flex items-center gap-1.5 rounded-xl border border-slate-200/90 bg-white/95 p-1.5 backdrop-blur-md shadow-lg w-[300px] sm:w-[360px]"
          >
            <input
              type="search"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="Tìm điểm đến, tên tour..."
              className="flex-1 min-w-0 rounded-lg border border-slate-200 bg-slate-50 px-3 py-1.5 text-xs sm:text-sm text-slate-900 placeholder:text-slate-400 focus:bg-white focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
            <button
              type="submit"
              className="dpv-btn rounded-lg bg-slate-900 px-3.5 py-1.5 text-xs font-bold text-white hover:bg-slate-800 whitespace-nowrap cursor-pointer"
            >
              Tìm kiếm
            </button>
          </form>
        </div>

        {/* Individual Departure Cards Section */}
        <section className="max-w-6xl mx-auto px-4 sm:px-6 py-14 space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-3">
            <div>
              <span className="inline-flex items-center rounded-full bg-blue-50 px-3 py-1 text-[11px] font-bold uppercase tracking-wider text-blue-700 border border-blue-100">
                Lịch khởi hành đang mở bán
              </span>
              <h2 className="mt-2 text-2xl sm:text-3xl font-bold text-slate-900">
                Chuyến đi nổi bật theo ngày khởi hành
              </h2>
              <p className="mt-1 text-sm text-slate-500">
                {loaded
                  ? `Hiển thị ${departures.length} / ${totalOpenDepartures} chuyến khởi hành đang mở đăng ký.`
                  : "Đang tải các chuyến khởi hành mới nhất..."}
              </p>
            </div>
            <div className="flex items-center gap-3">
              {appliedSearch ? (
                <button
                  type="button"
                  onClick={() => {
                    setSearchInput("");
                    setLoaded(false);
                    setAppliedSearch("");
                  }}
                  className="dpv-btn rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Xóa tìm kiếm
                </button>
              ) : null}
              <Link
                href={isCustomer ? "/role/khach-hang" : user ? primaryDestination : "/auth/login"}
                className="text-sm font-semibold text-blue-700 hover:text-blue-800 hover:underline"
              >
                {isCustomer ? "Xem toàn bộ chuyến đi →" : "Đăng nhập để đặt tour →"}
              </Link>
            </div>
          </div>

          {!loaded ? (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
              {[0, 1, 2].map((idx) => (
                <div
                  key={idx}
                  className="overflow-hidden rounded-2xl border border-slate-200 bg-white p-4 space-y-4"
                >
                  <div className="dpv-skeleton h-48 w-full rounded-xl" />
                  <div className="dpv-skeleton h-4 w-2/3 rounded" />
                  <div className="dpv-skeleton h-5 w-full rounded" />
                  <div className="dpv-skeleton h-9 w-full rounded-xl" />
                </div>
              ))}
            </div>
          ) : departures.length > 0 ? (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
              {departures.map((dep, index) => {
                const liked = wishlistIds.has(dep.tourId);
                const lowSeats = dep.remainingSeats > 0 && dep.remainingSeats <= 5;
                const detailHref = isCustomer
                  ? `/role/khach-hang/departures/${dep.departureId}`
                  : user
                    ? primaryDestination
                    : "/auth/login";
                const staggerClass = `dpv-stagger-${(index % 6) + 1}`;

                return (
                  <article
                    key={dep.departureId}
                    className={`dpv-card dpv-card-press dpv-fade-up ${staggerClass} group overflow-hidden rounded-2xl border border-slate-200 bg-white flex flex-col justify-between hover:border-blue-300`}
                  >
                    {/* Top Cover Image */}
                    <div className="relative h-52 w-full overflow-hidden bg-slate-100">
                      <Link href={detailHref} className="block h-full w-full">
                        <TourMediaImage
                          src={dep.coverImageUrl}
                          alt={dep.tourName}
                          fallbackTitle={dep.tourName}
                          fallbackBadge={`${dep.days}N${dep.nights}Đ • ${dep.departureCode}`}
                          className="h-full w-full object-cover transition-transform duration-500 ease-out group-hover:scale-105"
                        />
                      </Link>
                      <div className="pointer-events-none absolute inset-0 bg-gradient-to-t from-slate-950/65 via-transparent to-black/15" />

                      <div className="absolute top-3 left-3 right-3 flex items-start justify-between gap-2">
                        <span className="inline-flex items-center rounded-full bg-slate-950/65 px-2.5 py-1 text-[11px] font-bold text-white backdrop-blur-md">
                          {dep.departureCode}
                        </span>
                        <WishlistButton
                          variant="icon"
                          liked={liked}
                          busy={busyWishlistTourId === dep.tourId}
                          onToggle={() => handleToggleWishlist(dep)}
                        />
                      </div>

                      <div className="pointer-events-none absolute bottom-3 left-3 right-3 flex items-center justify-between gap-2 text-white">
                        <span className="rounded-lg bg-white/20 px-2.5 py-1 text-[11px] font-semibold backdrop-blur-md">
                          {dep.days} ngày {dep.nights} đêm
                        </span>
                        {dep.galleryCount && dep.galleryCount > 0 ? (
                          <span className="rounded-lg bg-black/45 px-2 py-1 text-[11px] font-medium backdrop-blur-md">
                            📷 {dep.galleryCount + (dep.coverImageUrl ? 1 : 0)} ảnh
                          </span>
                        ) : null}
                      </div>
                    </div>

                    {/* Body */}
                    <div className="p-5 flex-1 flex flex-col justify-between gap-4">
                      <div className="space-y-2.5">
                        <div className="flex flex-wrap items-center gap-1.5 text-[11px]">
                          {dep.tourTypeName ? (
                            <span className="rounded-md bg-blue-50 px-2 py-0.5 font-semibold text-blue-700">
                              {dep.tourTypeName}
                            </span>
                          ) : null}
                          <span
                            className={`rounded-md px-2 py-0.5 font-semibold ${
                              lowSeats
                                ? "bg-amber-50 text-amber-700 border border-amber-200"
                                : "bg-emerald-50 text-emerald-700"
                            }`}
                          >
                            Còn {dep.remainingSeats}/{dep.maxSeats} chỗ
                          </span>
                        </div>

                        <Link href={detailHref} className="block">
                          <h3 className="text-base font-bold text-slate-900 line-clamp-2 group-hover:text-blue-700 transition-colors">
                            {dep.tourName}
                          </h3>
                        </Link>

                        {dep.shortDescription ? (
                          <p className="text-xs text-slate-500 line-clamp-2 leading-relaxed">
                            {dep.shortDescription}
                          </p>
                        ) : null}

                        {/* Exact 2 time milestones */}
                        <div className="rounded-xl border border-slate-100 bg-slate-50 px-3 py-2 text-xs text-slate-700 flex items-center justify-between gap-2">
                          <span className="font-medium text-slate-500">Khởi hành → Kết thúc</span>
                          <strong className="text-slate-900 whitespace-nowrap">
                            {formatDateVi(dep.startDateUtc)} → {formatDateVi(dep.endDateUtc)}
                          </strong>
                        </div>
                      </div>

                      <div className="pt-3 border-t border-slate-100 flex items-center justify-between gap-2">
                        <div>
                          <p className="text-[11px] text-slate-500">Giá từ</p>
                          <p className="text-base font-bold text-blue-700">
                            {formatVnd(dep.adultPrice)}
                          </p>
                        </div>
                        <Link
                          href={detailHref}
                          className="dpv-btn rounded-xl bg-slate-900 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-600 whitespace-nowrap"
                        >
                          Xem hành trình →
                        </Link>
                      </div>
                    </div>
                  </article>
                );
              })}
            </div>
          ) : (
            <div className="rounded-2xl border border-slate-200 bg-white p-10 text-center space-y-2.5">
              <p className="text-base font-semibold text-slate-800">
                {appliedSearch
                  ? `Không tìm thấy chuyến khởi hành nào khớp "${appliedSearch}".`
                  : "Hiện chưa có chuyến khởi hành nào đang mở bán."}
              </p>
              <p className="text-xs text-slate-500 max-w-lg mx-auto">
                Vui lòng thử từ khóa khác hoặc đăng nhập để cập nhật lịch khởi hành mới nhất từ hệ
                thống.
              </p>
            </div>
          )}
        </section>

        {/* Value Highlights */}
        <section className="border-t border-slate-200 bg-white">
          <div className="max-w-6xl mx-auto px-4 sm:px-6 py-12 grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="dpv-card rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Lịch trình từng ngày minh bạch</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Thông tin ngày khởi hành, ngày kết thúc, điểm tham quan và số chỗ còn lại được đồng
                bộ trực tiếp theo từng chuyến.
              </p>
            </div>
            <div className="dpv-card rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Hỗ trợ khách hàng tận tâm 24/7</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Đội ngũ tư vấn và hướng dẫn viên giàu kinh nghiệm đồng hành suốt hành trình từ lúc
                đặt chỗ đến khi kết thúc tour.
              </p>
            </div>
            <div className="dpv-card rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
              <p className="text-sm font-bold text-slate-900">Một tài khoản, đúng quyền hạn</p>
              <p className="mt-2 text-xs text-slate-600 leading-relaxed">
                Khách hàng và nhân sự nội bộ đăng nhập tại cùng một cổng chung và được phân luồng an
                toàn vào đúng trang làm việc.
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
            <Link href="/auth/login" className="hover:text-blue-700 transition-colors">
              Đăng nhập
            </Link>
            <Link href="/auth/register" className="hover:text-blue-700 transition-colors">
              Đăng ký
            </Link>
          </div>
        </div>
      </footer>
    </div>
  );
}
