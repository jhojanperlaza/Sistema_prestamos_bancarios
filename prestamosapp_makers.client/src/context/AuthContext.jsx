import { createContext, useContext, useState } from "react";
import { login as apiLogin, logout as apiLogout } from "../services/api";
import { parseJwt } from "../services/jwt";

//URIs de los ClaimTypes usados por ASP.NET
const ROLE_URI = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
const EMAIL_URI = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

const AuthContext = createContext(null);

function normalizeRole(raw) {
    const r = String(raw || "").trim().toLowerCase();
    if (["admin", "administrator", "administrador"].includes(r)) return "admin";
    if (["user", "usuario", "cliente"].includes(r)) return "user";
    return "user";
}

export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => {
        const t = localStorage.getItem("token");
        if (!t) return null;
        try {
            const p = parseJwt(t);
            return {
                id: p.sub,
                email: p.email ?? p[EMAIL_URI],
                role: normalizeRole(p[ROLE_URI] ?? p.role),
                name: p.name ?? p.unique_name ?? p.email ?? p[EMAIL_URI],
                token: t,
            };
        } catch { return null; }
    });

    async function login(email, password) {
        const { token } = await apiLogin(email, password);
        localStorage.setItem("token", token);
        const p = parseJwt(token);
        const u = {
            id: p.sub,
            email: p.email ?? p[EMAIL_URI],
            role: normalizeRole(p[ROLE_URI] ?? p.role),
            name: p.name ?? p.unique_name ?? p.email ?? p[EMAIL_URI],
            token,
        };
        setUser(u);
        return u;
    }

    function logout() {
        apiLogout();
        setUser(null);
    }

    return (
        <AuthContext.Provider value={{ user, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export const useAuth = () => useContext(AuthContext);