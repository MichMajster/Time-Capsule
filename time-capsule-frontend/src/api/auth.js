import { request } from "../utils/request";

export async function loginApi(email, password) {
  return request("/Auth/login", {
    method: "POST",
    body: JSON.stringify({ email, password })
  });
}

export async function registerApi(email, password, displayName) {
  return request("/Auth/register", {
    method: "POST",
    body: JSON.stringify({ email, password, displayName })
  });
}
