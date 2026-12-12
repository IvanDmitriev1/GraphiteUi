const DRAWER_SELECTOR = '[data-ui="drawer"]';
const TOGGLE_SELECTOR = ':scope > [data-part="toggle"]';
const OPEN_OVERLAY_SELECTOR = 'dialog[open], [data-slot="popup-trigger"][data-open="true"]';

let documentHandlersRegistered = false;

function findDrawerToClose(roots) {
    for (let index = roots.length - 1; index >= 0; index--) {
        const root = roots[index];
        const toggle = root.querySelector(TOGGLE_SELECTOR);

        if (toggle && toggle.checked && !toggle.disabled && root.dataset.closeOnEscape === 'true') {
            return root;
        }
    }

    return null;
}

function onDocumentKeyDown(event) {
    if (event.key !== 'Escape' || event.defaultPrevented) {
        return;
    }

    // Dialogs and popups own Escape while open; the drawer is the lower layer.
    if (document.querySelector(OPEN_OVERLAY_SELECTOR)) {
        return;
    }

    const root = findDrawerToClose(Array.from(document.querySelectorAll(DRAWER_SELECTOR)));
    if (!root) {
        return;
    }

    const toggle = root.querySelector(TOGGLE_SELECTOR);
    toggle.checked = false;
    toggle.focus();
    event.preventDefault();
}

export function refreshUiDrawers() {
    if (documentHandlersRegistered) {
        return;
    }

    documentHandlersRegistered = true;
    document.addEventListener('keydown', onDocumentKeyDown);
}
