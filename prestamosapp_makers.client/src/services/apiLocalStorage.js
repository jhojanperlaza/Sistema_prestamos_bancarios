// Persistencia simple en localStorage
const LS_KEY = "loans:data";
const seedUsers = [
    { email: "usuario@test.com", password: "123", role: "user", name: "Usuario" },
    { email: "admin@test.com", password: "123", role: "admin", name: "Admin Admin" },
];

function readLoans() {
    const raw = localStorage.getItem(LS_KEY);
    return raw ? JSON.parse(raw) : [];
}
function writeLoans(data) {
    localStorage.setItem(LS_KEY, JSON.stringify(data));
}

// ---------- "Autenticación" dummy ----------
export async function login(email, password) {
    const match = seedUsers.find(u => u.email === email && u.password === password);
    if (!match) throw new Error("Credenciales inválidas");
    return { email: match.email, role: match.role, name: match.name };
}

// ---------- Préstamos ----------
let _id = Date.now();

export async function requestLoan({ email, amount, termMonths }) {
    const loans = readLoans();
    const loan = {
        id: (++_id).toString(),
        email,
        amount: Number(amount),
        termMonths: Number(termMonths),
        createdAt: new Date().toISOString(),
        status: "pendiente",
    };
    loans.push(loan);
    writeLoans(loans);
    return loan;
}

export async function getMyLoans(email) {
    return readLoans().filter(x => x.email === email).sort((a, b) => b.id - a.id);
}

export async function adminGetAllLoans() {
    return readLoans().sort((a, b) => b.id - a.id);
}

export async function adminUpdateStatus({ id, status }) {
    const loans = readLoans();
    const idx = loans.findIndex(x => x.id === id);
    if (idx === -1) throw new Error("Préstamo no encontrado");
    loans[idx].status = status; // "aprobado" | "rechazado" | "pendiente"
    writeLoans(loans);
    return loans[idx];
}
