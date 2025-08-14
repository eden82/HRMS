import { Navigate, Outlet } from "react-router-dom";
import { jwtDecode } from "jwt-decode";



const ProtectedRoute = () => {
    const token = localStorage.getItem("jwtToken");
    console.log("Checking protected route");
    console.log("Token found:", token);

    if (!token) {
        console.log("No token, redirecting to login");
        return <Navigate to="/login" replace />;
    }

    try {
        const decoded = jwtDecode(token);
        console.log("Decoded token:", decoded);

        const expiry = decoded.exp * 1000;
        console.log("Token expiry (ms):", expiry);
        console.log("Current time (ms):", Date.now());

        if (Date.now() >= expiry) {
            localStorage.removeItem("jwtToken");
            console.log("Token expired, redirecting to login");
            return <Navigate to="/login" replace />;
        }
    } catch (err) {
        console.error("Invalid token, redirecting to login", err);
        return <Navigate to="/login" replace />;
    }

    console.log("Token valid, rendering protected route");
    return <Outlet />;
};

export default ProtectedRoute;
