import { env } from "@/lib/env";

type HttpMethod = "GET" | "POST";

export async function apiFetch<T>(
  path: string,
  options?: {
    method?: HttpMethod;
    body?: unknown;
    cache?: RequestCache;
  }
): Promise<T> {
  const url = `${env.apiBaseUrl}${path}`;

  const res = await fetch(url, {
    method: options?.method ?? "GET",
    headers: options?.body
      ? { "Content-Type": "application/json" }
      : undefined,
    body: options?.body ? JSON.stringify(options.body) : undefined,
    cache: options?.cache ?? "no-store",
  });

  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(`API ${res.status} ${res.statusText}: ${text}`);
  }

  // EventService devuelve JSON normal (o Results.Text json) -> parse ok
  return (await res.json()) as T;
}