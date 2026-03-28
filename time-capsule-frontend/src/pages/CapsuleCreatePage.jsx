import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { createCapsule } from "../api/capsules";
import { useAuthStore } from "../state/authStore";

function CapsuleCreatePage() {
  const { token } = useAuthStore();
  const navigate = useNavigate();

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [content, setContent] = useState("");
  const [unlockDate, setUnlockDate] = useState("");
  const [accessLevel, setAccessLevel] = useState("Private");
  const [loading, setLoading] = useState(false);

  const onSubmit = async (e) => {
    e.preventDefault();
    if (loading) return;
    setLoading(true);

    try {
      await createCapsule({
        title,
        description,
        content,
        unlockDate,
        accessLevel,
      }, token);

      navigate("/capsules");
    } catch (err) {
      console.error(err);
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-100 flex justify-center items-start py-10">
      <form
        onSubmit={onSubmit}
        className="bg-white shadow-md rounded-lg p-6 w-full max-w-lg space-y-5"
      >
        <h2 className="text-xl font-semibold mb-2">Create capsule</h2>

        {/* Title */}
        <div>
          <label className="block text-sm font-medium mb-1">Title</label>
          <input
            className="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={title}
            onChange={e => setTitle(e.target.value)}
            placeholder="e.g. Message to future me"
          />
        </div>

        {/* Description */}
        <div>
          <label className="block text-sm font-medium mb-1">Description</label>
          <textarea
            className="w-full border rounded px-3 py-2 h-20 resize-none focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={description}
            onChange={e => setDescription(e.target.value)}
            placeholder="Short summary of your capsule"
          />
        </div>

        {/* Content */}
        <div>
          <label className="block text-sm font-medium mb-1">Content</label>
          <textarea
            className="w-full border rounded px-3 py-2 h-28 resize-none focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={content}
            onChange={e => setContent(e.target.value)}
            placeholder="Write your message to the future..."
          />
        </div>

        {/* Unlock date */}
        <div>
          <label className="block text-sm font-medium mb-1">Unlock date</label>
          <input
            type="datetime-local"
            className="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={unlockDate}
            onChange={e => setUnlockDate(e.target.value)}
          />
        </div>

        {/* Access level */}
        <div>
          <label className="block text-sm font-medium mb-1">Access level</label>
          <select
            className="w-full border rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            value={accessLevel}
            onChange={e => setAccessLevel(e.target.value)}
          >
            <option value="Private">Private</option>
            <option value="Friends">Friends</option>
            <option value="Public">Public</option>
          </select>
        </div>

        {/* Submit */}
        <button
          type="submit"
          disabled={loading}
          className={`w-full py-2 rounded font-medium transition-colors text-white 
            ${loading ? "bg-gray-400 cursor-not-allowed" : "bg-indigo-600 hover:bg-indigo-700"}
          `}
        >
          {loading ? "Creating..." : "Create capsule"}
        </button>
      </form>
    </div>
  );
}

export default CapsuleCreatePage;
