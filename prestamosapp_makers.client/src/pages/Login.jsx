import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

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
            const u = await login(email, pwd);
            console.log(u.role)
            nav(u.role === "admin" ? "/admin" : "/usuario");
        } catch (err) {
            setError("Credenciales inválidas");
            console.log(err)
        }
    };

    return (
        <div className="container d-flex align-items-center justify-content-center vh-100">
            <div className="card p-4" style={{ maxWidth: "400px", width: "100%" }}>
                <h4 className="mb-3 text-center">Inicio</h4>
                <p className="text-muted text-center">Ingrese sus credenciales para acceder</p>

                <form onSubmit={onSubmit}>
                    <div className="mb-3">
                        <label>Email</label>
                        <input
                            type="email"
                            className="form-control"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                        />
                    </div>

                    <div className="mb-3">
                        <label>Password</label>
                        <input
                            type="password"
                            className="form-control"
                            value={pwd}
                            onChange={(e) => setPwd(e.target.value)}
                        />
                    </div>

                    {error && <div className="alert alert-danger">{error}</div>}
                    <button type="submit" className="btn btn-dark w-100">
                        Ingresar
                    </button>
                </form>
            </div>
        </div>
    );
}
