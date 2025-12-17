import { useState } from "react";

// Componente para agregar nuevas tareas
export default function TaskForm({ onAdd }) {
    const [title, setTitle] = useState(""); // Estado del input

    // Maneja el envío del formulario
    const handleSubmit = (e) => {
        e.preventDefault();
        if (!title) return; // No agregar tareas vacías
        onAdd(title); // Llama a la función que agrega la tarea
        setTitle(""); // Limpiar input
    };

    return (
        <form onSubmit={handleSubmit}>
            <input
                type="text"
                placeholder="Nueva tarea"
                value={title}
                onChange={(e) => setTitle(e.target.value)}
            />
            <button type="submit">Agregar</button>
        </form>
    );
}
