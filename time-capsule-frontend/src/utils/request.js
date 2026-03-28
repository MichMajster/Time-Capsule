import { API_URL } from "../config";

export async function request(path, options = {}, token) {
  const headers = { "Content-Type": "application/json" };
  if (token) headers.Authorization = `Bearer ${token}`;

  const url = `${API_URL}/api${path}`;

  const res = await fetch(url, { ...options, headers });

  if (!res.ok) {
    throw new Error(`API error ${res.status}`);
  }

  return res.status !== 204 ? res.json() : null;
}