import React, { useEffect, useState } from "react";
import { api } from "../shared/api";

type MeDto = { name: string; roles: string[] };

async function fetchMe(): Promise<MeDto | null> {
  const res = await fetch("/_api/admin/me", { credentials: "include" });
  if (!res.ok) return null;
  return res.json();
}

function getHeaderLabel(me: MeDto | null) {
  if (!me) return "Admin";
  if (me.roles?.includes("sales")) return "Sales";
  return "Admin"; // formation
}

type Role = "formation" | "sales";

export default function App() {
  const [role, setRole] = useState<Role>("formation");
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [view, setView] = useState<"courses" | "sessions" | "participants">("courses");
  const [sessionId, setSessionId] = useState<number>(1);
  const [me, setMe] = React.useState<MeDto | null>(null);

// React.useEffect(() => {
//   fetchMe().then(setMe);
// }, []);

  async function login() {
    // login cookie
    await api.post("/_api/admin/login", { login: role }, { withCredentials: true });

    // now fetch identity/roles (cookie is set)
    const nextMe = await fetchMe();
    setMe(nextMe);

    setIsLoggedIn(true);
    }

  async function logout() {
    await fetch("/_api/admin/logout", {
        method: "POST",
        credentials: "include",
    });

    setMe(null);
    setIsLoggedIn(false);
    setRole("formation"); // optional

    window.location.href = "/admin/login";
    }

  //  “am I logged in?” probe
  useEffect(() => {
    fetchMe()
        .then((data) => {
        if (data) {
            setMe(data);
            setIsLoggedIn(true);
        } else {
            setMe(null);
            setIsLoggedIn(false);
        }
        })
        .catch(() => {
        setMe(null);
        setIsLoggedIn(false);
        });
    }, []);

  if (!isLoggedIn) {
    return (
      <div style={{ maxWidth: 420, margin: "60px auto", fontFamily: "system-ui" }}>
        <h2>Admin Login</h2>
        <p>Choose a role and login (cookie auth).</p>

        <select
          value={role}
          onChange={(e) => setRole(e.target.value as Role)}
          style={{ width: "100%", padding: 10, marginBottom: 12 }}
        >
          <option value="formation">formation</option>
          <option value="sales">sales</option>
        </select>

        <button onClick={login} style={{ width: "100%", padding: 10 }}>
          Login
        </button>

        <div style={{ marginTop: 14, opacity: 0.8, fontSize: 13 }}>
          After login, your browser stores the cookie and all <code>/api/admin</code> calls will work.
        </div>
      </div>
    );
  }

  return (
    <div style={{ display: "flex", minHeight: "100vh", fontFamily: "system-ui" }}>
      <aside style={{ width: 260, padding: 16, borderRight: "1px solid #333" }}>
        <h3 style={{ marginTop: 0 }}>{getHeaderLabel(me)}</h3>

        <button style={{ width: "100%", marginBottom: 8 }} onClick={() => setView("courses")}>Courses</button>
        <button style={{ width: "100%", marginBottom: 8 }} onClick={() => setView("sessions")}>Sessions</button>
        <button style={{ width: "100%", marginBottom: 8 }} onClick={() => setView("participants")}>Participants</button>

        <div style={{ marginTop: 16 }}>
          <label>SessionId for participants:</label>
          <input
            type="number"
            value={sessionId}
            onChange={(e) => setSessionId(Number(e.target.value))}
            style={{ width: "100%", padding: 8, marginTop: 6 }}
          />
        </div>

        <button style={{ width: "100%", marginTop: 20 }} onClick={logout}>
          Logout (refresh)
        </button>
      </aside>

      <main style={{ flex: 1, padding: 20 }}>
        {view === "courses" && <Courses />}
        {view === "sessions" && <Sessions />}
        {view === "participants" && <Participants sessionId={sessionId} />}
      </main>
    </div>
  );
}

type Course = {
  id: number;
  name: string;
  chapo: string;
  descriptionMarkdown: string;
  durationDays: number;
  targetPopulation: number;
  maxCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
};

function Courses() {
  const [items, setItems] = useState<Course[]>([]);
  const [name, setName] = useState("Formation CSE - Basics");

  async function load() {
    const res = await api.get<Course[]>("/api/admin/courses");
    setItems(res.data);
  }

  async function create() {
    await api.post("/api/admin/courses", {
      name,
      chapo: "Introduction courte",
      descriptionMarkdown: "# Hello\n\nLong markdown text",
      durationDays: 2,
      targetPopulation: 0,
      maxCapacity: 20,
      trainerFirstName: "Jean",
      trainerLastName: "Dupont",
    });
    await load();
  }

  useEffect(() => { load(); }, []);

  return (
    <div>
      <h2>Courses</h2>

      <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
        <input value={name} onChange={(e) => setName(e.target.value)} style={{ flex: 1, padding: 8 }} />
        <button onClick={create}>Create</button>
        <button onClick={load}>Refresh</button>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ textAlign: "left" }}>
            <th>ID</th>
            <th>Name</th>
            <th>Max</th>
            <th>Trainer</th>
          </tr>
        </thead>
        <tbody>
          {items.map(c => (
            <tr key={c.id} style={{ borderTop: "1px solid #333" }}>
              <td>{c.id}</td>
              <td>{c.name}</td>
              <td>{c.maxCapacity}</td>
              <td>{c.trainerFirstName} {c.trainerLastName}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

type Session = {
  id: number;
  courseId: number;
  startAt: string;
  deliveryMode: number;
  isCancelled: boolean;
  createdAt: string;
  courseName?: string;
};

function Sessions() {
  const [items, setItems] = useState<Session[]>([]);
  const [courseId, setCourseId] = useState(1);

  async function load() {
    const res = await api.get<Session[]>("/api/admin/sessions");
    setItems(res.data);
  }

  async function create() {
    await api.post("/api/admin/sessions", {
      courseId,
      startAt: new Date().toISOString(),
      deliveryMode: 0,
    });
    await load();
  }

  async function cancel(id: number) {
    await api.post(`/api/admin/sessions/${id}/cancel`);
    await load();
  }

  useEffect(() => { load(); }, []);

  return (
    <div>
      <h2>Sessions</h2>

      <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
        <input
          type="number"
          value={courseId}
          onChange={(e) => setCourseId(Number(e.target.value))}
          style={{ width: 140, padding: 8 }}
        />
        <button onClick={create}>Create</button>
        <button onClick={load}>Refresh</button>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ textAlign: "left" }}>
            <th>ID</th>
            <th>CourseId</th>
            <th>StartAt</th>
            <th>Cancelled</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {items.map(s => (
            <tr key={s.id} style={{ borderTop: "1px solid #333" }}>
              <td>{s.id}</td>
              <td>{s.courseId}</td>
              <td>{new Date(s.startAt).toLocaleString()}</td>
              <td>{String(s.isCancelled)}</td>
              <td>
                {!s.isCancelled && <button onClick={() => cancel(s.id)}>Cancel</button>}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

type Participant = {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  company: string;
};

function Participants({ sessionId }: { sessionId: number }) {
  const [items, setItems] = useState<Participant[]>([]);
  const [email, setEmail] = useState("test@example.com");

  async function load() {
    const res = await api.get<Participant[]>(`/api/admin/sessions/${sessionId}/participants`);
    setItems(res.data);
  }

  async function add() {
    await api.post(`/api/admin/sessions/${sessionId}/participants`, {
      firstName: "Test",
      lastName: "User",
      email,
      company: "Company",
    });
    await load();
  }

  async function remove(pid: number) {
    await api.delete(`/api/admin/sessions/${sessionId}/participants/${pid}`);
    await load();
  }

  useEffect(() => { load(); }, [sessionId]);

  return (
    <div>
      <h2>Participants</h2>
      <div style={{ opacity: 0.8, marginBottom: 10 }}>SessionId: {sessionId}</div>

      <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
        <input value={email} onChange={(e) => setEmail(e.target.value)} style={{ flex: 1, padding: 8 }} />
        <button onClick={add}>Add</button>
        <button onClick={load}>Refresh</button>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ textAlign: "left" }}>
            <th>ID</th>
            <th>Name</th>
            <th>Email</th>
            <th>Company</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {items.map(p => (
            <tr key={p.id} style={{ borderTop: "1px solid #333" }}>
              <td>{p.id}</td>
              <td>{p.firstName} {p.lastName}</td>
              <td>{p.email}</td>
              <td>{p.company}</td>
              <td><button onClick={() => remove(p.id)}>Remove</button></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}