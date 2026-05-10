const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://127.0.0.1:5160/api";

export async function atxApi<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      "X-User-Id": "11111111-1111-1111-1111-111111111111",
      ...(init?.headers ?? {})
    }
  });

  if (!response.ok) {
    throw new Error(`ATX API error ${response.status}`);
  }

  return response.json() as Promise<T>;
}
