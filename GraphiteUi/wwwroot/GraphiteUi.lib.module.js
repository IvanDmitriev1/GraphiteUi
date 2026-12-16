import { refreshUiDrawers } from './js/uiDrawer.js';
import { refreshUiInputFields } from './js/uiInputField.js';
import { refreshUiPopups } from './js/uiPopup.js';
import { refreshUiRadios } from './js/uiRadio.js';
import { refreshUiReadOnlyChoices } from './js/uiReadOnlyChoice.js';
import { refreshUiSelects } from './js/uiSelect.js';
import { refreshUiTooltips } from './js/uiTooltip.js';

let enhancedLoadRegistered = false;

function refreshAll() {
    refreshUiDrawers();
    refreshUiInputFields(document);
    refreshUiPopups(document);
    refreshUiRadios(document);
    refreshUiReadOnlyChoices();
    refreshUiSelects(document);
    refreshUiTooltips(document);
}

export function beforeWebStart() {
    refreshAll(document);
}

export function afterWebStarted(blazor) {
    if (enhancedLoadRegistered || !blazor || typeof blazor.addEventListener !== 'function') {
        return;
    }

    enhancedLoadRegistered = true;
    blazor.addEventListener('enhancedload', refreshAll);
}
