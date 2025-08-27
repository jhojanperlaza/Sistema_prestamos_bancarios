import { useEffect, useState } from "react";
import { adminGetAllLoans, adminUpdateStatus } from "../services/api.js";
import { useAuth } from "../context/AuthContext.jsx";
import { useNavigate } from "react-router-dom";

export default function AdminDashboard() {
    const { user, logout } = useAuth();
    const nav = useNavigate();
    const [loans, setLoans] = useState([]);

    async function load() {
        const data = await adminGetAllLoans();
        setLoans(data);
    }
    useEffect(() => { load(); }, []);

    const change = async (id, status) => {
        await adminUpdateStatus({ id, status });
        load();
    };

    const exit = () => { logout(); nav("/login"); };

    return (
        <div className="container py-4">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h3>Hola, {user.name}</h3>
                <button className="btn btn-outline-dark" onClick={exit}>log out</button>
            </div>

            <div className="card shadow p-3">
                <h5>Gestionar Solicitudes de Prestamos</h5>
                {loans.length === 0 && <p className="text-muted">No hay solicitudes.</p>}

                <ul className="list-group">
                    {loans.map(l => (
                        <li key={l.id} className="list-group-item d-flex justify-content-between align-items-center">
                            <span>
                                <b>Usuario:</b> {l.email} <b>Monto:</b> ${l.amount} 
                                <b> Plazo:</b> {l.termMonths}m  <b>Estado:</b> {l.status}
                            </span>
                            <div className="btn-group">
                                <button className="btn btn-sm btn-success" onClick={() => change(l.id, "aprobado")}>Aprobar</button>
                                <button className="btn btn-sm btn-danger" onClick={() => change(l.id, "rechazado")}>Rechazar</button>
                            </div>
                        </li>
                    ))}
                </ul>
            </div>
        </div>
    );
}
