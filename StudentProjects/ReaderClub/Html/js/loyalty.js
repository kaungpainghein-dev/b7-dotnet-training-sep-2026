// The third-party loyalty API key must remain in the .NET backend.
// A real balance cannot be displayed until the ReaderClub balance endpoint is confirmed.
$(function () {
    if ($("#pointBalance").length) $("#pointBalance").text("Not connected");
});
