// Shared browser-side helpers for the ReaderClub demo.
const ReaderClub = {
    apiBaseUrl: "https://localhost:0000/api", // Replace after confirming your .NET API URL.
    getCurrentReviewer() {
        const value = localStorage.getItem("currentReviewer");
        return value ? JSON.parse(value) : null;
    },
    setCurrentReviewer(reviewer) {
        localStorage.setItem("currentReviewer", JSON.stringify(reviewer));
    },
    getReviews() {
        return JSON.parse(localStorage.getItem("reviews") || "[]");
    },
    saveReviews(reviews) {
        localStorage.setItem("reviews", JSON.stringify(reviews));
    }
};

function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, character => ({
        "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
    }[character]));
}
