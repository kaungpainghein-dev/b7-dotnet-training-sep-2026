# ReaderClub.Web

Responsive frontend starter using HTML, Tailwind CSS and jQuery 4.1.0.

## Setup
1. Install Node.js LTS.
2. Open a terminal in this folder.
3. Run `npm.cmd install` in PowerShell (or `npm install` in Command Prompt).
4. Run `npm.cmd run css:watch`.
5. Open `pages/register.html` with Live Server.

For a production CSS build, run `npm.cmd run css:build`.

## Local jQuery
Pages load jQuery from `node_modules/jquery/dist/jquery.min.js`. The dependency is declared in `package.json`; install dependencies before opening the pages.

## Important limitations
- Registration, login and reviews currently use browser `localStorage` for demonstration.
- Browser-side password hashing is not production authentication. Real authentication must use the .NET backend with server-side password hashing.
- Loyalty points are not fabricated. The balance remains disconnected until the actual .NET balance endpoint and response model are confirmed.
- Replace the placeholder API URL in `js/common.js` only after confirming the actual backend URL and routes.
