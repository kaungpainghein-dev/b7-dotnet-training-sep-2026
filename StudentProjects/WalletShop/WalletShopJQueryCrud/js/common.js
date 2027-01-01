// ============================================================
// common.js — shared constants, storage helpers, and dropdown
// helpers used by every page in WalletShop.
// All data lives in localStorage; there is no backend.
// ============================================================


// ===== Table keys =====
// Each entity is stored as a JSON array under its own localStorage key.

const TableNames = {
    wallets: 'ws_wallets',
    users:   'ws_users',
    sales:   'ws_sales'
};


// ===== Code generation =====
// Every record gets a human-readable code: WAL-0001, USR-0001, INV-00001.
// CodePrefixes and CodePads drive makeCode() and nextCode() so the
// format is defined in one place.

const CodePrefixes = {
    wallet: 'WAL-',
    user:   'USR-',
    sale:   'INV-'
};

// Number of digits after the prefix (sale invoices are wider).
const CodePads = {
    wallet: 4,
    user:   4,
    sale:   5
};

/**
 * Build one code string from a prefix and a sequential number.
 * e.g. makeCode('WAL-', 3) → 'WAL-0003'
 *
 * @param {string} prefix - The leading text (e.g. 'WAL-').
 * @param {number} no     - The sequential number to embed.
 * @param {number} pad    - Total digit width; defaults to 4.
 */
function makeCode(prefix, no, pad = 4) {
    return prefix + String(no).padStart(pad, '0');
}

/**
 * Return the next unique code for a list, guaranteed not to collide
 * even after deletions (finds the current max number and adds 1).
 *
 * @param {Array}    list          - The full stored array (wallets, users, or sales).
 * @param {'wallet'|'user'|'sale'} prefixKey - Which code family to use.
 * @param {Function} codeExtractor - fn(item) → the code string on that item.
 *                                   e.g. w => w.productCode
 */
function nextCode(list, prefixKey, codeExtractor) {
    const prefix = CodePrefixes[prefixKey];
    const pad    = CodePads[prefixKey];

    const maxNo = list.reduce((max, item) => {
        const n = parseInt(codeExtractor(item).replace(prefix, '')) || 0;
        return n > max ? n : max;
    }, 0);

    return makeCode(prefix, maxNo + 1, pad);
}


// ===== Stock =====
// Wallets with quantity below this threshold are highlighted in red.

const LowStockThreshold = 5;


// ===== Gender lookup =====
// Gender is stored as a numeric key (1/2/3) and displayed as a label.

const Genders = {
    1: 'Men',
    2: 'Women',
    3: 'Unisex'
};


// ===== Storage helpers =====

// Return a stored list; fall back to an empty array on first use.
function getFromStorage(tableName) {
    const existing = localStorage.getItem(tableName);
    return existing != null ? JSON.parse(existing) : [];
}

// Overwrite a stored list.
function saveToStorage(tableName, list) {
    localStorage.setItem(tableName, JSON.stringify(list));
}

// Ask for confirmation, then delete one item by index.
// Returns true if the item was deleted, false if the user cancelled.
function deleteFromStorage(tableName, index) {
    if (!confirm('Are you sure you want to delete?')) return false;

    const list = getFromStorage(tableName);
    list.splice(index, 1);
    saveToStorage(tableName, list);

    return true;
}


// ===== Dropdown helpers =====

// Populate a <select> with every saved user.
// The option value is the userCode so it can be stored directly on a sale.
// Returns the users array so the caller can reuse it without a second read.
function appendUserOptions(selector) {
    const users = getFromStorage(TableNames.users);
    users.forEach(u => {
        $(selector).append(`<option value="${u.userCode}">${u.fullName} (${u.userCode})</option>`);
    });
    return users;
}

// Populate a <select> with the three gender options from the Genders map.
function appendGenderOptions(selector) {
    for (const key in Genders) {
        $(selector).append(`<option value="${key}">${Genders[key]}</option>`);
    }
}
