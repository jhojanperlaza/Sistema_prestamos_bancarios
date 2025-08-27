import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { login as apiLogin } from "../services/api.js";
import { useAuth } from "../context/AuthContext.jsx";

export default function Login() {
    const [email, setEmail] = useState("");
    const [pwd, setPwd] = useState("");
    const [error, setError] = useState("");
    const { login } = useAuth();
    const nav = useNavigate();

    const onSubmit = async (e) => {
        e.preventDefault();
        setError("");
        if (!email || !pwd) { setError("Completa todos los campos"); return; }
        try {
            const u = await apiLogin(email, pwd);
            login(u);
            nav(u.role === "admin" ? "/admin" : "/usuario");
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div className="container d-flex align-items-center justify-content-center vh-100">
            <div className="card shadow p-4" style={{ maxWidth: "400px", width: "100%" }}>
                <h4 className="mb-3 text-center">Log in</h4>
                <p className="text-muted text-center">Ingrese sus credenciales para acceder</p>

                <form onSubmit={onSubmit}>
                    <div className="mb-3">
                        <label className="form-label">Email</label>
                        <input
                            type="email"
                            className="form-control"
                            placeholder="Email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                        />
                    </div>

                    <div className="mb-3">
                        <label className="form-label">Password</label>
                        <input
                            type="password"
                            className="form-control"
                            placeholder="password"
                            value={pwd}
                            onChange={(e) => setPwd(e.target.value)}
                        />
                    </div>

                    {error && <div className="alert alert-danger">{error}</div>}

                    <button type="submit" className="btn btn-dark w-100">Ingresar</button>
                </form>

                <div className="mt-3 text-muted small">
                    <b>Usuario:</b> usuario@test.com / 123 <br />
                    <b>Admin:</b> admin@test.com / 123
                </div>
            </div>
        </div>
    );
}
