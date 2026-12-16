const READ_ONLY_ROOT_SELECTOR = '[data-ui="checkbox"], [data-ui="switch"], [data-ui="radio-group"]';

let documentHandlersRegistered = false;

function isReadOnlyChoiceInput(element) {
    if (!element || (element.type !== 'checkbox' && element.type !== 'radio')) {
        return false;
    }

    return element.closest(READ_ONLY_ROOT_SELECTOR)?.dataset.readonly === 'true';
}

// A cancelled click keeps the native `checked` value and fires no `change`,
// so Blazor and static SSR form posts both see the original value.
function onDocumentClick(event) {
    if (isReadOnlyChoiceInput(event.target)) {
        event.preventDefault();
    }
}

export function refreshUiReadOnlyChoices() {
    if (documentHandlersRegistered) {
        return;
    }

    documentHandlersRegistered = true;
    document.addEventListener('click', onDocumentClick, true);
}
