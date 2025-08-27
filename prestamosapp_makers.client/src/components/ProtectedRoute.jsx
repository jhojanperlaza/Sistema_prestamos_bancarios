import { Navigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext.jsx";

export default function ProtectedRoute({ roles, children }) {
    const { user } = useAuth();
    if (!user) return <Navigate to="/login" replace />;

    if (roles && !roles.includes(user.role)) {
        // Redirige según rol
        return <Navigate to={user.role === "admin" ? "/admin" : "/usuario"} replace />;
    }
    return children;
}
