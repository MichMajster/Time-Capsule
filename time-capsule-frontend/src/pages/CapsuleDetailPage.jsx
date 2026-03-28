import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { getCapsule } from "../api/capsules";
import { useAuthStore } from "../state/authStore";

function CapsuleDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { token } = useAuthStore();

  const [capsule, setCapsule] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);

  useEffect(() => {
    setLoading(true);
    getCapsule(token, id)
      .then(setCapsule)
      .catch(() => setError(true))
      .finally(() => setLoading(false));
  }, [id, token]);

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen text-gray-600">
        Loading capsule...
      </div>
    );
  }

  if (error || !capsule) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen text-gray-600">
        <div className="mb-4">Capsule not found</div>
        <button
          onClick={() => navigate("/capsules")}
          className="px-4 py-2 bg-indigo-600 text-white rounded hover:bg-indigo-700"
        >
          Back
        </button>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-100 py-10 flex justify-center">
      <div className="bg-white shadow rounded-lg p-6 w-full max-w-2xl space-y-4">
        <button
          onClick={() => navigate("/capsules")}
          className="text-sm text-indigo-600 hover:underline"
        >
          ← Back
        </button>

        <h1 className="text-2xl font-semibold">{capsule.title}</h1>

        {capsule.description && (
          <p className="text-gray-700">{capsule.description}</p>
        )}

        <div className="text-sm text-gray-600">
          Created: {new Date(capsule.createdDate).toLocaleString()}
        </div>

        <div className="text-sm text-gray-600">
          Access: {capsule.accessLevel}
        </div>

        <div className="text-sm text-gray-600">
          Author: {capsule.authorDisplayName ?? "Unknown"}
        </div>

        {!capsule.isUnlocked && (
          <div className="p-3 bg-yellow-100 border border-yellow-300 rounded">
            <div className="font-medium">
              Capsule is locked until {new Date(capsule.unlockDate).toLocaleString()}
            </div>
            <div className="text-sm">
              ({capsule.daysUntilUnlock} days remaining)
            </div>
          </div>
        )}

        {capsule.isUnlocked && capsule.canViewContent && (
          <div className="p-4 border rounded bg-gray-50">
            <h3 className="font-medium mb-2">Content:</h3>
            <pre className="whitespace-pre-wrap text-gray-800">
              {capsule.content}
            </pre>
          </div>
        )}

        {capsule.isUnlocked && !capsule.canViewContent && (
          <div className="p-3 bg-red-100 border border-red-300 rounded">
            You do not have permission to view this content.
          </div>
        )}

        <div className="text-gray-600 text-sm">
          Viewed {capsule.viewCount} times
        </div>
      </div>
    </div>
  );
}

export default CapsuleDetailPage;
