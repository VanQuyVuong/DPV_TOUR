import type { CartItem } from "../types/customer-api.types";

const CART_KEY = "dpv_customer_cart_v1";

export function readCustomerCart(): CartItem[] {
  if (typeof window === "undefined") return [];
  try {
    const raw = window.localStorage.getItem(CART_KEY);
    if (!raw) return [];
    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) ? (parsed as CartItem[]) : [];
  } catch {
    return [];
  }
}

export function writeCustomerCart(items: CartItem[]): void {
  if (typeof window === "undefined") return;
  try {
    window.localStorage.setItem(CART_KEY, JSON.stringify(items));
    window.dispatchEvent(new Event("dpv-cart-updated"));
  } catch {
    // Ignore storage quota errors.
  }
}

export function addOrUpdateCartItem(item: CartItem): CartItem[] {
  const current = readCustomerCart();
  const idx = current.findIndex((c) => c.departureId === item.departureId);
  const next =
    idx >= 0
      ? current.map((c, i) => (i === idx ? item : c))
      : [item, ...current];
  writeCustomerCart(next);
  return next;
}

export function removeCartItem(departureId: string): CartItem[] {
  const next = readCustomerCart().filter((c) => c.departureId !== departureId);
  writeCustomerCart(next);
  return next;
}
