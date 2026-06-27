function setupSelectiveTaxToggle(
    switchId,
    containerId,
    inputId
) {
    const selectiveTaxSwitch = document.getElementById(switchId);
    const selectiveTaxContainer = document.getElementById(containerId);
    const selectiveTaxInput = document.getElementById(inputId);

    if (!selectiveTaxSwitch || !selectiveTaxContainer) {
        return;
    }

    function toggleSelectiveTax() {
        if (selectiveTaxSwitch.checked) {
            selectiveTaxContainer.style.display = 'block';
        } else {
            selectiveTaxContainer.style.display = 'none';

            if (selectiveTaxInput) {
                selectiveTaxInput.value = '0';
            }
        }
    }

    toggleSelectiveTax();

    selectiveTaxSwitch.addEventListener(
        'change',
        toggleSelectiveTax
    );
}