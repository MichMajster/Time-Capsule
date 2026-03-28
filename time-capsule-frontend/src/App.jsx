import { Routes, Route, Navigate } from "react-router-dom";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import CapsulesPage from "./pages/CapsulesPage";
import CapsuleDetailPage from "./pages/CapsuleDetailPage";
import CapsuleCreatePage from "./pages/CapsuleCreatePage";
import ProtectedRoute from "./components/ProtectedRoute";
import RedirectIfAuthenticated from "./components/RedirectIfAuthenticated";

function App() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" />} />

      <Route
        path="/login"
        element={
          <RedirectIfAuthenticated>
            <LoginPage />
          </RedirectIfAuthenticated>
        }
      />

      <Route
        path="/capsules"
        element={
          <ProtectedRoute>
            <CapsulesPage />
          </ProtectedRoute>
        }
      />

      <Route
        path="/capsules/create"
        element={
          <ProtectedRoute>
            <CapsuleCreatePage />
          </ProtectedRoute>
        }
      />

      <Route
        path="/capsules/:id"
        element={
          <ProtectedRoute>
            <CapsuleDetailPage />
          </ProtectedRoute>
        }
      />

      <Route
        path="/register"
        element={
          <RedirectIfAuthenticated>
            <RegisterPage />
          </RedirectIfAuthenticated>
        }
     />
    </Routes>
  );
}

export default App;
