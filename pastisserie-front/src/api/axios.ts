import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5174/api', // Tu URL de C#
    headers: {
        'Content-Type': 'application/json',
    },
});

// Esto servir� para que, cuando el usuario se loguee, 
// todas las peticiones lleven el token por defecto.
api.interceptors.request.use((config) => {
    const token = localStorage.getItem('token');
    if (token && config.headers) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

export default api;