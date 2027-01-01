$(function () {
    if (!$("#profileName").length) return;
    const reviewer = ReaderClub.getCurrentReviewer();
    if (!reviewer) { window.location.href = "login.html"; return; }

    $("#profileName").text(reviewer.reviewerName);
    $("#profileEmail").text(reviewer.email);
    $("#profileDescription").text(reviewer.profileDescription || "No description yet.");

    const mine = ReaderClub.getReviews().filter(review =>
        String(review.reviewerId) === String(reviewer.reviewerId)
    );
    $("#myReviewCount").text(mine.length);
    if (!mine.length) {
        $("#myReviewList").html('<p class="text-muted">You have not published any reviews yet.</p>');
        return;
    }
    mine.slice().reverse().forEach(review => {
        $("#myReviewList").append(`
            <a href="review-details.html?id=${encodeURIComponent(review.reviewId)}"
               class="block rounded-xl border border-line bg-white p-4 transition hover:shadow-sm">
                <h3 class="font-bold text-forest">${escapeHtml(review.reviewTitle)}</h3>
                <p class="mt-1 text-sm text-muted">${escapeHtml(review.bookTitle)} · ${escapeHtml(review.author)}</p>
            </a>`);
    });
});
