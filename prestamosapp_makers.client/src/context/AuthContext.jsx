import React, { createContext, useContext, useEffect, useState } from "react";

const AuthCtx = createContext(null);
export const useAuth = () => useContext(AuthCtx);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => {
        const raw = localStorage.getItem("auth:user");
        return raw ? JSON.parse(raw) : null;
    });

    const login = ({ email, role, name }) => {
        const u = { email, role, name };
        setUser(u);
        localStorage.setItem("auth:user", JSON.stringify(u));
    };

    const logout = () => {
        setUser(null);
        localStorage.removeItem("auth:user");
    };

    return (
        <AuthCtx.Provider value={{ user, login, logout }}>
            {children}
        </AuthCtx.Provider>
    );
}
