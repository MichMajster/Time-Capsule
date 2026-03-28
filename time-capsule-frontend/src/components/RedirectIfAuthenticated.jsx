import { Navigate } from "react-router-dom";
import { useAuthStore } from "../state/authStore";

export default function RedirectIfAuthenticated({ children }) {
  const { token } = useAuthStore();

  if (token) {
    return <Navigate to="/capsules" replace />;
  }

  return children;
}
