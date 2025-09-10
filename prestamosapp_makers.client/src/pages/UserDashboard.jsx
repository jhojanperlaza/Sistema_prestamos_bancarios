import { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { getMyLoans, requestLoan } from "../services/api";
import { useNavigate } from "react-router-dom";

//Helpers
function estadoInfo(raw) {
    const s = (raw ?? "").toString().toLowerCase();

    if (s === "1" || s === "aprobado" || s === "approved")
        return { label: "Aprobado", badge: "success" };

    if (s === "2" || s === "rechazado" || s === "rejected")
        return { label: "Rechazado", badge: "danger" };

    return { label: "Pendiente", badge: "secondary" };
}

export default function UserDashboard() {
    const { user, logout } = useAuth();
    const nav = useNavigate();

    const [amount, setAmount] = useState("");
    const [term, setTerm] = useState("");
    const [loans, setLoans] = useState([]);
    const [msg, setMsg] = useState("");
    const [err, setErr] = useState("");
    const [loading, setLoading] = useState(true);

    async function load() {
        setErr("");
        try {
            const data = await getMyLoans();
            setLoans(Array.isArray(data) ? data : []);
        } catch (e) {
            console.error("getMyLoans error:", e);
            setErr("No se pudieron cargar tus préstamos.");
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        if (!user) {
            setLoading(false);           
            nav("/login", { replace: true });
            return;
        }
        const t = user.token || localStorage.getItem("token");
        if (!t) {
            setErr("No hay sesión activa.");
            setLoading(false);          
            return;
        }
        load();
    }, [user?.token]);

    const submit = async (e) => {
        e.preventDefault();
        setMsg("");
        setErr("");

        if (!amount || !term || Number(amount) <= 0 || Number(term) <= 0) {
            setErr("Monto y plazo deben ser mayores a 0");
            return;
        }

        try {

            await requestLoan({ usuarioId: user.id, amount, termMonths: term });

            setAmount("");
            setTerm("");
            setMsg("Solicitud enviada");
            await load();
        } catch (e) {
            console.error("requestLoan error:", e);
            setErr("No se pudo enviar la solicitud.");
        }
    };

    const exit = () => { logout(); nav("/login"); };

    if (loading) return <div className="container py-4">Cargando.....</div>;

    return (
        <div className="container py-4">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h3>Bienvenido, {user?.name || user?.email}</h3>
                <button className="btn btn-outline-dark" onClick={exit}>Cerrar sesion</button>
            </div>

            {err && <div className="alert alert-danger">{err}</div>}
            {msg && <div className="alert alert-success">{msg}</div>}

            <div className="row g-4">
                <div className="col-md-6">
                    <div className="card shadow p-3">
                        <h5>Solicitar prestamo</h5>
                        <form onSubmit={submit}>
                            <div className="mb-3">
                                <label className="form-label">Monto</label>
                                <input
                                    type="number"
                                    className="form-control"
                                    placeholder="Monto"
                                    value={amount}
                                    onChange={e => setAmount(e.target.value)}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Plazo (meses)</label>
                                <input
                                    type="number"
                                    className="form-control"
                                    placeholder="Plazo"
                                    value={term}
                                    onChange={e => setTerm(e.target.value)}
                                />
                            </div>
                            <button className="btn btn-dark w-100">Solicitar</button>
                        </form>
                    </div>
                </div>

                <div className="col-md-6">
                    <div className="card shadow p-3">
                        <h5>Mis prestamos</h5>
                        {loans.length === 0 && <p className="text-muted">No tienes solicitudes.</p>}
                        <ul className="list-group">
                            {loans.map(l => {
                                const monto = l.monto ?? l.amount;
                                const plazo = l.plazoMeses ?? l.termMonths;
                                const { label, badge } = estadoInfo(l.estado ?? l.status);

                                return (
                                    <li key={l.id} className="list-group-item d-flex justify-content-between align-items-center">
                                        <span><b>Monto:</b> ${monto} <b>Plazo:</b> {plazo}meses</span>
                                        <span className={`badge rounded-pill bg-${badge}`}>{label}</span>
                                    </li>
                                );
                            })}
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    );
}
