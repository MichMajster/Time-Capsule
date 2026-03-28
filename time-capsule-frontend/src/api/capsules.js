import { request } from "../utils/request";

export async function getMyCapsules(token) {
  return request("/Capsules/my", {}, token);
}

export async function getCapsule(token, id) {
  return request(`/Capsules/${id}`,{}, token)
}

export async function createCapsule(data, token) {
  return request("/Capsules", {
    method: "POST",
    body: JSON.stringify(data)
  }, token);
}

export async function deleteCapsule(id, token) {
  return request(`/Capsules/${id}`, {
    method: "DELETE"
  }, token);
}
