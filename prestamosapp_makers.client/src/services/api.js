import { parseJwt } from "../services/jwt";
const ORIGIN = import.meta.env.VITE_API_URL ?? "";

async function http(path, options = {}) {
    const token = localStorage.getItem("token"); // JWT guardado
    const headers = {
        "Content-Type": "application/json",
        ...(options.headers || {}),
    };
    if (token) headers["Authorization"] = `Bearer ${token}`;

    const url = `${ORIGIN}/api${path}`;
    const res = await fetch(url, { ...options, headers });
    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(text || `HTTP ${res.status}`);
    }
    const len = res.headers.get("content-length");
    const ctype = res.headers.get("content-type") || "";
    if (res.status === 204 || len === "0" || !ctype.includes("application/json")) return null;

    return res.json();
}

// ------------------- Auth -------------------
export async function login(email, password) {
    const res = await http("/auth/login", {
        method: "POST",
        body: JSON.stringify({ correo: email, password }),
    });

    // Backend devuelve { token: "..." }
    localStorage.setItem("token", res.token);
    return res;
}

export function logout() {
    localStorage.removeItem("token");
}

// ------------------- Prestamo -------------------
export async function requestLoan({ usuarioId, amount, termMonths }) {
    return http("/prestamos", {
        method: "POST",
        body: JSON.stringify({
            usuarioId,
            monto: Number(amount),
            plazoMeses: Number(termMonths),
        }),
    });
}

export async function getMyLoans() {
    const token = localStorage.getItem("token");
    const sub = parseJwt(token).sub;
    return http(`/prestamos/usuario/${encodeURIComponent(sub)}`);
}

export async function adminGetAllLoans() {
    return http("/prestamos");
}

export async function adminUpdateStatus({ id, status }) {
    return http("/prestamos/cambiar-estado", {
        method: "POST",
        body: JSON.stringify({ PrestamoId: id, Aprobar: status }),
    });
}