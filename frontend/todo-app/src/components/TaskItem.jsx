// Componente que representa una tarea individual
export default function TaskItem({ task, onToggle, onDelete, isNew }) {
    return (
        <li className={isNew ? "new-task" : ""}>
            <input
                type="checkbox"
                checked={task.isCompleted}
                onChange={() => onToggle(task.id)}
            />
            <span className={task.isCompleted ? "completed" : ""}>
                {task.title}
            </span>
            <button onClick={() => onDelete(task.id)}>Eliminar</button>
        </li>
    );
}
