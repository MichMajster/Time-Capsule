import { useEffect, useState } from "react";
import { getMyCapsules, deleteCapsule } from "../api/capsules";
import { useAuthStore } from "../state/authStore";
import { Link, useNavigate } from "react-router-dom";

function CapsulesPage() {
  const { token, logout, displayName } = useAuthStore();
  const navigate = useNavigate();

  const [capsules, setCapsules] = useState(() => {
    const cached = sessionStorage.getItem("capsules");
    return cached ? JSON.parse(cached) : [];
  });

  const [loading, setLoading] = useState(capsules.length === 0);

  useEffect(() => {
    if (!token) return;

    let mounted = true;
    setLoading(true);

    getMyCapsules(token)
      .then((fetched) => {
        if (!mounted) return;

        setCapsules((prev) => {
          const map = new Map();
          [...prev, ...fetched].forEach((c) => map.set(c.id, c));
          const merged = Array.from(map.values());
          sessionStorage.setItem("capsules", JSON.stringify(merged));
          return merged;
        });
      })
      .catch((err) => {
        console.error("Failed to fetch capsules:", err);
      })
      .finally(() => {
        if (mounted) setLoading(false);
      });

    return () => {
      mounted = false;
    };
  }, [token]);

  const onDelete = async (id) => {
  const ok = window.confirm("Are you sure you want to delete this capsule?");
  if (!ok) return;

  await deleteCapsule(id, token);
  setCapsules((prev) => {
    const filtered = prev.filter((c) => c.id !== id);
    sessionStorage.setItem("capsules", JSON.stringify(filtered));
    return filtered;
  });
};

  const onLogout = () => {
    logout();
    sessionStorage.removeItem("capsules");
    navigate("/login");
  };

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Navbar */}
      <div className="w-full bg-white shadow px-6 py-3 flex justify-between items-center">
        <h1 className="text-xl font-semibold">Capsules</h1>

        <div className="flex items-center gap-4">
          <span className="text-gray-700 text-sm font-medium">
            {displayName}
          </span>

          <button
            onClick={onLogout}
            className="text-sm text-red-600 hover:text-red-800 font-medium"
          >
            Log out
          </button>
        </div>
      </div>

      <div className="max-w-3xl mx-auto px-4 py-6">
        {/* Header row */}
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-lg font-semibold">My capsules</h2>
          <Link
            to="/capsules/create"
            className="px-3 py-2 rounded bg-indigo-600 text-white text-sm font-medium hover:bg-indigo-700 transition-colors"
          >
            + Create new
          </Link>
        </div>

        {/* Loader */}
        {loading && capsules.length === 0 && (
          <div className="text-center py-12">
            <div className="animate-spin rounded-full h-10 w-10 border-2 border-indigo-600 border-t-transparent mx-auto"></div>
            <p className="text-gray-600 mt-3">Loading capsules...</p>
          </div>
        )}

        {/* List */}
        {!loading && capsules.length > 0 && (
          <div className="space-y-3">
            {capsules.map((c) => (
              <div
                key={c.id}
                className="bg-white shadow rounded p-4 flex justify-between items-center"
              >
                <div>
                  <div className="font-medium">{c.title}</div>
                  {c.description && (
                    <div className="text-sm text-gray-600 truncate max-w-md">
                      {c.description}
                    </div>
                  )}
                </div>

                <div className="flex items-center gap-3">
                  <Link
                    to={`/capsules/${c.id}`}
                    className="text-indigo-600 hover:text-indigo-800 text-sm font-medium"
                  >
                    View
                  </Link>

                  <button
                    onClick={() => onDelete(c.id)}
                    className="text-red-600 hover:text-red-800 text-sm font-medium"
                  >
                    Delete
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}

        {/* Empty */}
        {!loading && capsules.length === 0 && (
          <div className="text-center text-gray-600 py-12">
            No capsules yet.
          </div>
        )}
      </div>
    </div>
  );
}

export default CapsulesPage;
