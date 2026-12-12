const OVERLAY_DISMISS_DELAY_MS = 100;

let activeScrollLocks = 0;
let previousBodyOverflow = '';

const dialogStateByDialog = new WeakMap();
const openDialogs = new Set();
let removalObserver = null;

function lockScroll() {
    if (activeScrollLocks === 0) {
        previousBodyOverflow = document.body.style.overflow;
        document.body.style.overflow = 'hidden';
    }

    activeScrollLocks++;
}

function unlockScroll() {
    if (activeScrollLocks === 0) {
        return;
    }

    activeScrollLocks--;

    if (activeScrollLocks === 0) {
        document.body.style.overflow = previousBodyOverflow;
        previousBodyOverflow = '';
    }
}

function isOutsideDialog(dialog, event) {
    const bounds = dialog.getBoundingClientRect();

    return (
        event.clientX < bounds.left ||
        event.clientX > bounds.right ||
        event.clientY < bounds.top ||
        event.clientY > bounds.bottom
    );
}

function isBackdropClick(dialog, event) {
    return event.target === dialog && isOutsideDialog(dialog, event);
}

// Blazor can remove a dialog element without it ever firing `close`, which would leak the scroll lock.
function cleanupRemovedDialogs() {
    for (const dialog of Array.from(openDialogs)) {
        if (!dialog.isConnected) {
            cleanupDialog(dialog);
        }
    }
}

function watchDialogRemoval(dialog) {
    openDialogs.add(dialog);

    if (!removalObserver) {
        removalObserver = new MutationObserver(cleanupRemovedDialogs);
        removalObserver.observe(document.body, { childList: true, subtree: true });
    }
}

function unwatchDialogRemoval(dialog) {
    openDialogs.delete(dialog);

    if (openDialogs.size === 0 && removalObserver) {
        removalObserver.disconnect();
        removalObserver = null;
    }
}

function cleanupDialog(dialog) {
    const state = dialogStateByDialog.get(dialog);
    if (!state) {
        return;
    }

    clearTimeout(state.overlayTimerId);
    dialog.removeEventListener('keydown', state.onKeyDown);
    dialog.removeEventListener('pointerdown', state.onPointerDown);
    dialog.removeEventListener('click', state.onOverlayClick);

    dialogStateByDialog.delete(dialog);
    unwatchDialogRemoval(dialog);
    unlockScroll();
}

export function openModalDialog(dialog, dismissOnOverlayClick, closeOnEscape) {
    if (!dialog || dialog.open) {
        return;
    }

    cleanupDialog(dialog);

    const state = {
        overlayTimerId: 0,
        pointerDownOnBackdrop: false,
        onKeyDown: (event) => {
            if (event.key === 'Escape' && closeOnEscape === false) {
                event.preventDefault();
                event.stopPropagation();
            }
        },
        onPointerDown: (event) => {
            state.pointerDownOnBackdrop = isBackdropClick(dialog, event);
        },
        onOverlayClick: (event) => {
            const closeRequested = state.pointerDownOnBackdrop && isBackdropClick(dialog, event);
            state.pointerDownOnBackdrop = false;

            if (closeRequested) {
                dialog.close();
            }
        }
    };

    dialogStateByDialog.set(dialog, state);
    dialog.addEventListener('keydown', state.onKeyDown);
    dialog.addEventListener(
        'close',
        () => {
            cleanupDialog(dialog);
        },
        { once: true }
    );

    if (dismissOnOverlayClick) {
        dialog.addEventListener('pointerdown', state.onPointerDown);
        state.overlayTimerId = window.setTimeout(() => {
            dialog.addEventListener('click', state.onOverlayClick);
            state.overlayTimerId = 0;
        }, OVERLAY_DISMISS_DELAY_MS);
    }

    dialog.showModal();
    lockScroll();
    watchDialogRemoval(dialog);
}

// Compatibility alias for existing C# interop calls.
export function OpenModalDialog(dialog, dismissOnOverlayClick, closeOnEscape) {
    openModalDialog(dialog, dismissOnOverlayClick, closeOnEscape);
}
