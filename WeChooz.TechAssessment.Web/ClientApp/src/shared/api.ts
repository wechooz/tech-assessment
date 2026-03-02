import axios from "axios";

export const api = axios.create({
  // IMPORTANT: relative baseURL -> same origin (works with cookie auth)
  baseURL: "",
  withCredentials: true, // allows cookies if needed cross-origin; harmless on same-origin
  headers: { "Content-Type": "application/json" },
});