import { useEffect, useMemo, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { adminGetAllLoans, adminUpdateStatus } from "../services/api";
import { useNavigate } from "react-router-dom";

function badgeClass(estadoRaw) {
    const s = String(estadoRaw || "").toLowerCase();
    if (s === "aprobado" || s === "approved") return "success";
    if (s === "rechazado" || s === "rejected") return "danger";
    return "secondary";
}

export default function AdminDashboard() {
    const { user, logout } = useAuth();
    const nav = useNavigate();
    const [loans, setLoans] = useState([]);
    const [processingId, setProcessingId] = useState(null);

    const money = useMemo(
        () => new Intl.NumberFormat("es-CO", { style: "currency", currency: "COP", maximumFractionDigits: 0 }),
        []
    );

    async function load() {
        const data = await adminGetAllLoans();
        setLoans(Array.isArray(data) ? data : []);
    }
    useEffect(() => { load(); }, []);

    const change = async (id, aprobar) => {
        try {
            setProcessingId(id);

            setLoans(prev => prev.map(l =>
                l.id === id
                    ? { ...l, estado: aprobar ? "Aprobado" : "Rechazado", _justUpdated: true }
                    : l
            ));

            await adminUpdateStatus({ id, status: aprobar });

        } catch (e) {
            console.error("Error actualizando estado:", e);

        } finally {
            setProcessingId(null);
            await load();
        }
    };

    const exit = () => { logout(); nav("/login"); };

    return (
        <div className="container py-4">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h3>Hola, {user?.name || user?.email}</h3>
                <button className="btn btn-outline-dark" onClick={exit}>Cerrar sesion</button>
            </div>

            <div className="card shadow p-3">
                <div className="d-flex align-items-center justify-content-between flex-wrap gap-2">
                    <h5 className="m-0">Gestionar Solicitudes de Prestamos</h5>
                    <button className="btn btn-sm btn-outline-secondary" onClick={load}>
                        <i className="bi bi-arrow-clockwise me-1"></i> Actualizar
                    </button>
                </div>

                {loans.length === 0 && <p className="text-muted mt-3">No hay solicitudes.</p>}

                <ul className="list-group mt-3">
                    {loans.map(l => {
                        const correo = l.usuarioCorreo ?? l.UsuarioCorreo ?? l.correo ?? l.email ?? "—";
                        const monto = l.monto ?? l.amount ?? 0;
                        const plazo = l.plazoMeses ?? l.termMonths ?? 0;
                        const estado = l.estado ?? l.status ?? "Pendiente";

                        const isProcessed = String(estado).toLowerCase() !== "pendiente";
                        const isLoading = processingId === l.id;

                        return (
                            <li key={l.id} className="list-group-item">
                                <div className="d-flex flex-column flex-md-row align-items-md-center justify-content-between gap-3">
                                    <div className="d-flex flex-column">
                                        <div className="d-flex align-items-center flex-wrap gap-2">
                                            <span className="text-muted small">Usuario:</span>
                                            <span className="fw-semibold">{correo}</span>
                                        </div>
                                        <div className="d-flex align-items-center flex-wrap gap-3 mt-1">
                                            <span><b>Monto:</b> {money.format(monto)}</span>
                                            <span><b>Plazo:</b> {plazo} meses</span>
                                        </div>
                                    </div>

                                    <div className="d-flex align-items-center flex-wrap gap-3">
                                        <span className={`badge rounded-pill bg-${badgeClass(estado)} px-3 py-2 text-capitalize`}>
                                            {String(estado).toLowerCase()}
                                        </span>
                                        {!isProcessed && (
                                            <div className="d-flex gap-2">
                                                <button
                                                    className="btn btn-outline-success btn-sm px-3"
                                                    onClick={() => change(l.id, true)}
                                                    disabled={isLoading}
                                                    title="Aprobar"
                                                >
                                                    {isLoading ? (
                                                        <span className="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
                                                    ) : (
                                                        <><i className="bi bi-check2-circle me-1"></i>Aprobar</>
                                                    )}
                                                </button>
                                                <button
                                                    className="btn btn-outline-danger btn-sm px-3"
                                                    onClick={() => change(l.id, false)}
                                                    disabled={isLoading}
                                                    title="Rechazar"
                                                >
                                                    {isLoading ? (
                                                        <span className="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
                                                    ) : (
                                                        <><i className="bi bi-x-circle me-1"></i>Rechazar</>
                                                    )}
                                                </button>
                                            </div>
                                        )}
                                    </div>
                                </div>
                            </li>
                        );
                    })}
                </ul>

                <p className="text-muted small mt-3">
                    * Al aprobar o rechazar, los botones desaparecen y el estado se actualiza automaticamente.
                </p>
            </div>
        </div>
    );
}
