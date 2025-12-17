import { useEffect, useState } from "react";
import TaskForm from "./components/TaskForm";
import TaskList from "./components/TaskList";
import "./App.css"; // Importar los estilos

export default function App() {
  const [tasks, setTasks] = useState([]);
  const API_URL = "http://localhost:5023/api/tasks";

  // Traer todas las tareas al iniciar la app
  useEffect(() => {
    fetch(API_URL)
      .then((res) => res.json())
      .then(setTasks);
  }, []);

  // Agregar una nueva tarea
  const addTask = (title) => {
    fetch(API_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title }),
    })
      .then((res) => res.json())
      .then((newTask) => setTasks([...tasks, newTask]));
  };

  // Alternar completada
  const toggleTask = (id) => {
    fetch(`${API_URL}/${id}`, { method: "PUT" })
      .then((res) => res.json())
      .then((updatedTask) =>
        setTasks(tasks.map((t) => (t.id === id ? updatedTask : t)))
      );
  };

  // Eliminar tarea
  const deleteTask = (id) => {
    fetch(`${API_URL}/${id}`, { method: "DELETE" }).then(() =>
      setTasks(tasks.filter((t) => t.id !== id))
    );
  };

  return (
    <div>
      <h1>Gestor de Tareas</h1>
      <TaskForm onAdd={addTask} />
      <TaskList tasks={tasks} onToggle={toggleTask} onDelete={deleteTask} />
    </div>
  );
}
