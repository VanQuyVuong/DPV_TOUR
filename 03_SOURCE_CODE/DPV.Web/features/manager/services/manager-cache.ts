interface CacheEntry<T> {
  value: T;
  expiresAt: number;
}

const dataCache = new Map<string, CacheEntry<unknown>>();
const inflightCache = new Map<string, Promise<unknown>>();

export async function getCachedManagerData<T>(
  key: string,
  ttlMs: number,
  loader: () => Promise<T>
): Promise<T> {
  const now = Date.now();
  const cached = dataCache.get(key) as CacheEntry<T> | undefined;
  if (cached && cached.expiresAt > now) {
    return cached.value;
  }

  const inflight = inflightCache.get(key) as Promise<T> | undefined;
  if (inflight) {
    return inflight;
  }

  const promise = loader()
    .then((result) => {
      dataCache.set(key, { value: result, expiresAt: Date.now() + ttlMs });
      inflightCache.delete(key);
      return result;
    })
    .catch((err) => {
      inflightCache.delete(key);
      throw err;
    });

  inflightCache.set(key, promise);
  return promise;
}

export function invalidateManagerCache(prefix?: string): void {
  if (!prefix) {
    dataCache.clear();
    inflightCache.clear();
    return;
  }

  for (const key of Array.from(dataCache.keys())) {
    if (key.startsWith(prefix)) {
      dataCache.delete(key);
    }
  }
  for (const key of Array.from(inflightCache.keys())) {
    if (key.startsWith(prefix)) {
      inflightCache.delete(key);
    }
  }
}
