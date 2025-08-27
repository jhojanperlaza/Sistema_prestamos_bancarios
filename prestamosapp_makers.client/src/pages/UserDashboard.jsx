import { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext.jsx";
import { getMyLoans, requestLoan } from "../services/api.js";
import { useNavigate } from "react-router-dom";

export default function UserDashboard() {
    const { user, logout } = useAuth();
    const nav = useNavigate();
    const [amount, setAmount] = useState("");
    const [term, setTerm] = useState("");
    const [loans, setLoans] = useState([]);
    const [msg, setMsg] = useState("");

    async function load() {
        const data = await getMyLoans(user.email);
        setLoans(data);
    }
    useEffect(() => { load(); }, []);

    const submit = async (e) => {
        e.preventDefault();
        setMsg("");
        if (!amount || !term || Number(amount) <= 0 || Number(term) <= 0) {
            setMsg("Monto y plazo deben ser mayores a 0"); return;
        }
        await requestLoan({ email: user.email, amount, termMonths: term });
        setAmount(""); setTerm("");
        setMsg("Solicitud enviada");
        load();
    };

    const exit = () => { logout(); nav("/login"); };

    return (
        <div className="container py-4">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h3>Bienvenido, {user.name}</h3>
                <button className="btn btn-outline-dark" onClick={exit}>log out</button>
            </div>

            <div className="row g-4">
                <div className="col-md-6">
                    <div className="card shadow p-3">
                        <h5>Solicitar Prestamo</h5>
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
                            {msg && <div className="alert alert-success">{msg}</div>}
                            <button className="btn btn-dark w-100">Solicitar</button>
                        </form>
                    </div>
                </div>

                <div className="col-md-6">
                    <div className="card shadow p-3">
                        <h5>Mis Prestamos</h5>
                        {loans.length === 0 && <p className="text-muted">No tienes solicitudes.</p>}
                        <ul className="list-group">
                            {loans.map(l => (
                                <li key={l.id} className="list-group-item d-flex justify-content-between">
                                    <span><b>Monto:</b> ${l.amount}  <b>Plazo:</b> {l.termMonths}m</span>
                                    <span className={`badge bg-${l.status === "aprobado" ? "success" : l.status === "rechazado" ? "danger" : "secondary"}`}>
                                        {l.status}
                                    </span>
                                </li>
                            ))}
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    );
}
