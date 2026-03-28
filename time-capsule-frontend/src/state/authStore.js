import { useState } from "react";

export function useAuthStore() {
  const [token, setToken] = useState(localStorage.getItem("token"));
  const [displayName, setDisplayName] = useState(localStorage.getItem("displayName"));

  const login = (jwt, displayNameValue) => {
    localStorage.setItem("token", jwt);
    localStorage.setItem("displayName", displayNameValue);
    setToken(jwt);
    setDisplayName(displayNameValue);
  };

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("displayName");
    setToken(null);
    setDisplayName(null);
  };

  return { token, displayName, login, logout };
}
