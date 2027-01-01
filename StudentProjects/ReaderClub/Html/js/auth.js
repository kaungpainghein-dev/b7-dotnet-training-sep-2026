// Frontend demonstration only. Production authentication must use the .NET API.
async function hashPassword(password) {
    const bytes = new TextEncoder().encode(password);
    const digest = await crypto.subtle.digest("SHA-256", bytes);
    return Array.from(new Uint8Array(digest)).map(value => value.toString(16).padStart(2, "0")).join("");
}

$(function () {
    $("#registerForm").on("submit", async function (e) {
        e.preventDefault();
        const $message = $("#message");
        $message.removeClass("text-green-700").addClass("text-red-700").text("");

        const password = $("#password").val();
        if (password !== $("#confirmPassword").val()) {
            $message.text("Passwords do not match.");
            return;
        }
        if (password.length < 8) {
            $message.text("Password must be at least 8 characters.");
            return;
        }

        const email = $("#email").val().trim().toLowerCase();
        const reviewers = JSON.parse(localStorage.getItem("reviewers") || "[]");
        if (reviewers.some(x => (x.email || "").toLowerCase() === email)) {
            $message.text("This email is already registered.");
            return;
        }

        const reviewer = {
            reviewerId: Date.now(),
            reviewerName: $("#reviewerName").val().trim(),
            email: email,
            profileDescription: $("#description").val().trim(),
            passwordHash: await hashPassword(password)
        };
        reviewers.push(reviewer);
        localStorage.setItem("reviewers", JSON.stringify(reviewers));
        $message.removeClass("text-red-700").addClass("text-green-700").text("Account created. You can now log in.");
        this.reset();
    });

    $("#loginForm").on("submit", async function (e) {
        e.preventDefault();
        const $message = $("#message");
        $message.text("");
        const email = $("#loginEmail").val().trim().toLowerCase();
        const password = $("#loginPassword").val();
        const reviewers = JSON.parse(localStorage.getItem("reviewers") || "[]");
        const reviewer = reviewers.find(x => (x.email || "").toLowerCase() === email);

        if (!reviewer) {
            $message.text("Account not found. Please register first.");
            return;
        }
        if (!reviewer.passwordHash || reviewer.passwordHash !== await hashPassword(password)) {
            $message.text("Incorrect password. If this is an older demo account, register again.");
            return;
        }
        ReaderClub.setCurrentReviewer(reviewer);
        window.location.href = "index.html";
    });
});
