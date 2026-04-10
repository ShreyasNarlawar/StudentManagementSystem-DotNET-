import React, { useState, useEffect } from "react";
import API from "./api";

export default function App() {
  const [students, setStudents] = useState([]);

  const login = async () => {
    const res = await API.post("/auth/login", {
      username: "admin",
      password: "admin123"
    });
    localStorage.setItem("token", res.data.token);
    fetchStudents();
  };

  const fetchStudents = async () => {
    const res = await API.get("/student");
    setStudents(res.data);
  };

  useEffect(() => {}, []);

  return (
    <div style={{ padding: 20 }}>
      <h2>Student Management</h2>
      <button onClick={login}>Login</button>
      <button onClick={fetchStudents}>Load Students</button>
      <ul>
        {students.map(s => (
          <li key={s.id}>{s.name} - {s.course}</li>
        ))}
      </ul>
    </div>
  );
}
