import { useEffect, useRef, useState } from "react";
import { userManager } from "./auth";
import "./App.css";

const PCS1_URL = import.meta.env.VITE_PCS1_URL;

export default function App() {
  const [user, setUser] = useState(null);
  const [checkingAuth, setCheckingAuth] = useState(true);
  const [groups, setGroups] = useState([]);
  const [groupName, setGroupName] = useState("");
  const [inviteCode, setInviteCode] = useState("");
  const [copiedId, setCopiedId] = useState(null);
  const [error, setError] = useState("");
  const handledCallback = useRef(false);

useEffect(() => {
    if (window.location.pathname === "/callback") {
      if (handledCallback.current) return;
      handledCallback.current = true;

      userManager
        .signinRedirectCallback()
        .then((loggedInUser) => {
          setUser(loggedInUser);
          window.history.replaceState({}, document.title, "/");
        })
        .catch((err) => setError(`Sign-in failed: ${err.message}`))
        .finally(() => setCheckingAuth(false));
    } else {
      userManager
        .getUser()
        .then((existingUser) => {
          if (!existingUser || existingUser.expired) {
            userManager.signinRedirect({ prompt: "login" });
            return;
          }
          setUser(existingUser);
          setCheckingAuth(false);
        })
        .catch(() => {
          setCheckingAuth(false);
        });
    }
  }, []);

  useEffect(() => {
    if (user?.access_token) {
      fetchGroups();
    }
  }, [user]);

  async function apiFetch(path, options = {}) {
    setError("");
    const res = await fetch(`${PCS1_URL}${path}`, {
      ...options,
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${user.access_token}`,
        ...(options.headers || {}),
      },
    });
    const data = await res.json();
    if (!res.ok) {
      throw new Error(data.detail || `Error ${res.status}`);
    }
    return data;
  }

  async function fetchGroups() {
    try {
      const data = await apiFetch("/groups");
      setGroups(data);
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleCreateGroup(e) {
    e.preventDefault();
    try {
      await apiFetch("/groups", {
        method: "POST",
        body: JSON.stringify({ name: groupName }),
      });
      setGroupName("");
      fetchGroups();
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleJoinGroup(e) {
    e.preventDefault();
    try {
      await apiFetch("/groups/join", {
        method: "POST",
        body: JSON.stringify({ invite_code: inviteCode }),
      });
      setInviteCode("");
      fetchGroups();
    } catch (err) {
      setError(err.message);
    }
  }

  function handleCopyCode(groupId, code) {
    navigator.clipboard.writeText(code);
    setCopiedId(groupId);
    setTimeout(() => setCopiedId(null), 1500);
  }

  if (checkingAuth) {
    return (
      <div className="auth-wrapper">
        <p style={{ color: "var(--text-muted)" }}>Loading PallaPalla...</p>
      </div>
    );
  }

  if (!user) {
    return (
      <div className="auth-wrapper">
        <div className="auth-card">
          <div className="brand-badge">⚽</div>
          <h1>PallaPalla</h1>
          <p className="auth-subtitle">
            Organize your five-a-side matches, manage waitlists, and stay ahead of the weather.
          </p>
          <button
            className="btn btn-primary"
            onClick={() => userManager.signinRedirect({ prompt: "login" })}
          >
            Continue to Sign In
          </button>
          {error && <div className="alert-error" style={{ marginTop: "1rem", marginBottom: 0 }}>{error}</div>}
          <div className="feature-pills">
            <span className="pill">Private Groups</span>
            <span className="pill">Auto Waitlist</span>
            <span className="pill">Weather Alerts</span>
          </div>
        </div>
      </div>
    );
  }

  const isAdmin = user.profile.groups?.includes("admins");
  const displayName = user.profile.name || user.profile.preferred_username || user.profile.email;

async function handleSignOut() {
  const idToken = user?.id_token;
  await userManager.signoutRedirect({
    id_token_hint: idToken,
  });
}

  return (
    <div>
      <header className="navbar">
        <div className="nav-brand">
          <span>⚽</span>
          <span>PallaPalla</span>
        </div>
        <div className="nav-user">
          <span>{displayName}</span>
          {isAdmin && <span className="admin-tag">Admin</span>}
          <button className="btn btn-ghost" onClick={handleSignOut}>
            Sign out
          </button>
        </div>
      </header>

      <main className="container">
        {error && <div className="alert-error">{error}</div>}

        <section className="actions-grid">
          <div className="card">
            <h2>Create a Group</h2>
            <p>Start a new calcetto squad and get a shareable invite code.</p>
            <form className="input-row" onSubmit={handleCreateGroup}>
              <input
                value={groupName}
                onChange={(e) => setGroupName(e.target.value)}
                placeholder="e.g. Povo Thursday 5v5"
                required
              />
              <button className="btn btn-inline" type="submit">
                Create
              </button>
            </form>
          </div>

          <div className="card">
            <h2>Join a Group</h2>
            <p>Enter an invite code from your organizer to see upcoming matches.</p>
            <form className="input-row" onSubmit={handleJoinGroup}>
              <input
                value={inviteCode}
                onChange={(e) => setInviteCode(e.target.value)}
                placeholder="e.g. A1B2C3D4"
                required
              />
              <button className="btn btn-inline" type="submit">
                Join
              </button>
            </form>
          </div>
        </section>

        <section>
          <div className="section-header">
            <h2>Your Groups ({groups.length})</h2>
          </div>

          {groups.length === 0 ? (
            <div className="empty-state">
              <p>You aren&apos;t in any groups yet. Create one above or join with an invite code.</p>
            </div>
          ) : (
            <div className="groups-grid">
              {groups.map((g) => (
                <div className="group-card" key={g.id}>
                  <div className="group-title">{g.name}</div>
                  <div className="invite-box">
                    <span>Code: <code>{g.invite_code}</code></span>
                    <button
                      className="copy-btn"
                      onClick={() => handleCopyCode(g.id, g.invite_code)}
                    >
                      {copiedId === g.id ? "Copied!" : "Copy"}
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </section>
      </main>
    </div>
  );
}
