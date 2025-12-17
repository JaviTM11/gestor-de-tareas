import TaskItem from "./TaskItem";

// Componente que lista todas las tareas
export default function TaskList({ tasks, onToggle, onDelete }) {
    return (
        <ul>
            {tasks.map((task, index) => (
                <TaskItem
                    key={task.id}
                    task={task}
                    onToggle={onToggle}
                    onDelete={onDelete}
                    isNew={index === tasks.length - 1} // Animación solo para la última tarea agregada
                />
            ))}
        </ul>
    );
}
