import axios from "axios";

const api = axios.create({
    baseURL: "http://localhost:5023/api/tasks" // URL del backend
});

export default api;
