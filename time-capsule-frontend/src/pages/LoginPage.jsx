import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { loginApi } from "../api/auth";
import { useAuthStore } from "../state/authStore";

function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const { login } = useAuthStore();
  const navigate = useNavigate();

const onSubmit = async (e) => {
  e.preventDefault();
  const res = await loginApi(email, password);
  login(res.token, res.displayName);
  navigate("/capsules");
};

  return (
    <div className="flex items-center justify-center min-h-screen bg-gray-100">
      <form
        onSubmit={onSubmit}
        className="bg-white shadow-lg rounded-lg p-8 w-full max-w-sm"
      >
        <h1 className="text-2xl font-semibold text-center mb-6">
          Sign in
        </h1>

        <div className="mb-4">
          <label className="block mb-1 text-sm font-medium">Email</label>
          <input
            className="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={email}
            onChange={e => setEmail(e.target.value)}
            placeholder="you@example.com"
            type="email"
          />
        </div>

        <div className="mb-6">
          <label className="block mb-1 text-sm font-medium">Password</label>
          <input
            className="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={password}
            onChange={e => setPassword(e.target.value)}
            placeholder="••••••••"
            type="password"
          />
        </div>

        <button
          type="submit"
          className="w-full py-2 rounded bg-indigo-600 text-white font-medium hover:bg-indigo-700 transition-colors"
        >
          Log in
        </button>

        <div className="text-center text-sm mt-4">
          Don't have an account?{" "}
          <button
            onClick={() => navigate("/register")}
            className="text-indigo-600 hover:underline"
            type="button"
          >
            Sign up
          </button>
        </div>

      </form>
    </div>
  );
}

export default LoginPage;
