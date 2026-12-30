import { useEffect, useState, useRef } from "react";
import { userManager } from "./auth";

const PCS1_URL = import.meta.env.VITE_PCS1_URL;

export default function App() {
  const [user, setUser] = useState(null);
  const [groups, setGroups] = useState([]);
  const [groupName, setGroupName] = useState("");
  const [inviteCode, setInviteCode] = useState("");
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
        .catch((err) => setError(`Login callback failed: ${err.message}`));
    } else {
    userManager.getUser().then((existingUser) => {
        if (existingUser && !existingUser.expired) {
        setUser(existingUser);
        }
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

  if (!user) {
    return (
      <div style={{ padding: "2rem", fontFamily: "sans-serif" }}>
        <h1>PallaPalla</h1>
        <p>Sign in with Authentik to manage your calcetto groups.</p>
        <button onClick={() => userManager.signinRedirect()}>
          Login with Authentik
        </button>
        {error && <p style={{ color: "red" }}>{error}</p>}
      </div>
    );
  }

  return (
    <div style={{ padding: "2rem", fontFamily: "sans-serif", maxWidth: "600px" }}>
      <div style={{ display: "flex", justifyContent: "space-between" }}>
        <h1>PallaPalla</h1>
        <button onClick={() => userManager.signoutRedirect()}>Logout</button>
      </div>
      <p>
        Signed in as <strong>{user.profile.email || user.profile.preferred_username}</strong>{" "}
        {user.profile.groups?.includes("admins") && "(Admin)"}
      </p>

      {error && <p style={{ color: "red" }}>{error}</p>}

      <h3>Create a Group</h3>
      <form onSubmit={handleCreateGroup} style={{ display: "flex", gap: "0.5rem" }}>
        <input
          value={groupName}
          onChange={(e) => setGroupName(e.target.value)}
          placeholder="Group name"
          required
        />
        <button type="submit">Create</button>
      </form>

      <h3>Join a Group</h3>
      <form onSubmit={handleJoinGroup} style={{ display: "flex", gap: "0.5rem" }}>
        <input
          value={inviteCode}
          onChange={(e) => setInviteCode(e.target.value)}
          placeholder="Invite code"
          required
        />
        <button type="submit">Join</button>
      </form>

      <h3>My Groups</h3>
      {groups.length === 0 ? (
        <p>No groups yet.</p>
      ) : (
        <ul>
          {groups.map((g) => (
            <li key={g.id}>
              <strong>{g.name}</strong> — Invite Code: <code>{g.invite_code}</code>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
