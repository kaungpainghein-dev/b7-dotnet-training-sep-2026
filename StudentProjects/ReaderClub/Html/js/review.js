$(function () {
    const reviewer = ReaderClub.getCurrentReviewer();

    if ($("#reviewForm").length) {
        if (!reviewer) { window.location.href = "login.html"; return; }
        $("#reviewForm").on("submit", function (e) {
            e.preventDefault();
            const reviews = ReaderClub.getReviews();
            reviews.push({
                reviewId: Date.now(),
                reviewerId: reviewer.reviewerId,
                reviewerName: reviewer.reviewerName,
                bookTitle: $("#bookTitle").val().trim(),
                author: $("#author").val().trim(),
                reviewTitle: $("#reviewTitle").val().trim(),
                reviewContent: $("#reviewContent").val().trim(),
                reviewDate: new Date().toISOString()
            });
            ReaderClub.saveReviews(reviews);
            window.location.href = "index.html";
        });
    }

    if ($("#reviewList").length) {
        if (!reviewer) { window.location.href = "login.html"; return; }
        const reviews = ReaderClub.getReviews();
        if (!reviews.length) {
            $("#reviewList").html('<p class="text-muted">No reviews yet. Be the first to write one.</p>');
        }
        reviews.slice().reverse().forEach(review => {
            $("#reviewList").append(`
                <a href="review-details.html?id=${encodeURIComponent(review.reviewId)}"
                   class="block rounded-2xl border border-line bg-white p-5 shadow-sm transition hover:-translate-y-1 hover:shadow-md">
                    <h2 class="text-xl font-bold text-forest">${escapeHtml(review.reviewTitle)}</h2>
                    <p class="mt-1 text-sm text-muted">${escapeHtml(review.bookTitle)} · ${escapeHtml(review.author)}</p>
                    <p class="mt-3 text-body">${escapeHtml(review.reviewContent)}</p>
                    <p class="mt-4 text-sm font-semibold text-icon">By ${escapeHtml(review.reviewerName)}</p>
                    <span class="mt-3 inline-block text-sm font-semibold text-icon">Read full review →</span>
                </a>`);
        });
    }

    if ($("#reviewDetails").length) {
        const reviewId = new URLSearchParams(window.location.search).get("id");
        const review = ReaderClub.getReviews().find(item => String(item.reviewId) === String(reviewId));
        if (!review) {
            $("#reviewDetails").html('<h1 class="text-2xl font-bold text-forest">Review not found</h1><p class="mt-3 text-muted">This review may have been removed.</p>');
            return;
        }
        const date = review.reviewDate ? new Date(review.reviewDate).toLocaleDateString() : "";
        $("#reviewDetails").html(`
            <p class="text-sm font-semibold uppercase tracking-wide text-icon">Book Review</p>
            <h1 class="mt-2 text-3xl font-bold text-forest">${escapeHtml(review.reviewTitle)}</h1>
            <p class="mt-2 text-muted">${escapeHtml(review.bookTitle)} · ${escapeHtml(review.author)}</p>
            <div class="my-6 border-t border-line"></div>
            <p class="whitespace-pre-line leading-7 text-body">${escapeHtml(review.reviewContent)}</p>
            <div class="mt-8 border-t border-line pt-4 text-sm text-muted">
                <p>Written by <span class="font-semibold text-icon">${escapeHtml(review.reviewerName)}</span></p>
                <p class="mt-1">${escapeHtml(date)}</p>
            </div>`);
    }
});
