let currentInput = '';
let previousInput = '';
let operation = '';
let waitingForInput = false;
let memory = 0;
let isCalculating = false;

const display = document.getElementById('display');
const loadingOverlay = document.getElementById('loadingOverlay');

function updateDisplay(value = currentInput) {
    const displayValue = value === '' ? '0' : value.toString();
    display.value = displayValue;

    display.classList.add('display-flicker');
    setTimeout(() => display.classList.remove('display-flicker'), 100);
}

function addNumber(num) {
    if (waitingForInput || currentInput === '0') {
        currentInput = num.toString();
        waitingForInput = false;
    } else {
        if (currentInput.length < 12) {
            currentInput += num.toString();
        }
    }
    updateDisplay();
}

function addDecimal() {
    if (waitingForInput) {
        currentInput = '0.';
        waitingForInput = false;
    } else if (currentInput.indexOf('.') === -1) {
        currentInput += '.';
    }
    updateDisplay();
}

async function setOperation(op) {
    if (currentInput === '') return;

    if (previousInput !== '' && operation !== '' && !waitingForInput) {
        await calculate();
    }

    previousInput = currentInput;
    operation = op;
    waitingForInput = true;
}

async function calculate() {
    if (previousInput === '' || currentInput === '' || operation === '' || isCalculating) {
        return;
    }

    isCalculating = true;
    showLoading();

    const requestData = {
        firstInput: parseFloat(previousInput),
        secondInput: parseFloat(currentInput),
        operation: operation
    };

    try {
        const response = await fetch('/api/calculator/calculate', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(requestData)
        });

        const result = await response.json();

        if (result.success) {
            currentInput = formatResult(result.result);
            previousInput = '';
            operation = '';
            waitingForInput = true;
            updateDisplay();
        } else {
            showError(result.errorMessage);
        }
    } catch (error) {
        showError('NETWORK ERROR');
        console.error('Error:', error);
    } finally {
        hideLoading();
        isCalculating = false;
    }
}

function formatResult(result) {
    if (result.toString().length > 12) {
        return result.toExponential(6);
    }
    return result.toString();
}

function changeSign() {
    if (currentInput !== '' && currentInput !== '0') {
        currentInput = currentInput.startsWith('-')
            ? currentInput.substring(1)
            : '-' + currentInput;
        updateDisplay();
    }
}

function getPercentage() {
    if (currentInput !== '') {
        currentInput = (parseFloat(currentInput) / 100).toString();
        updateDisplay();
    }
}

function clearAll() {
    currentInput = '';
    previousInput = '';
    operation = '';
    waitingForInput = false;
    updateDisplay('0');
}

function memoryStore() {
    if (currentInput !== '') {
        memory = parseFloat(currentInput);
        showMemoryIndicator('MS');
    }
}

function memoryPlus() {
    if (currentInput !== '') {
        memory += parseFloat(currentInput);
        showMemoryIndicator('M+');
    }
}

function memoryRecall() {
    currentInput = memory.toString();
    updateDisplay();
    showMemoryIndicator('MR');
}

function showMemoryIndicator(operation) {
    const indicator = document.createElement('div');
    indicator.className = 'memory-indicator';
    indicator.textContent = operation;
    document.querySelector('.calc').appendChild(indicator);

    setTimeout(() => {
        indicator.classList.add('fade-out');
        setTimeout(() => indicator.remove(), 300);
    }, 1000);
}

function showLoading() {
    if (loadingOverlay) {
        loadingOverlay.style.display = 'flex';
    }
    display.classList.add('calculating');
}

function hideLoading() {
    if (loadingOverlay) {
        loadingOverlay.style.display = 'none';
    }
    display.classList.remove('calculating');
}

function showError(message) {
    display.value = 'ERROR';
    display.classList.add('error-display');

    setTimeout(() => {
        display.classList.remove('error-display');
        clearAll();
    }, 2000);
}

document.addEventListener('keydown', function (event) {
    const key = event.key;

    if ('0123456789'.includes(key)) {
        addNumber(parseInt(key));
    } else if (key === '.') {
        addDecimal();
    } else if (key === '+') {
        setOperation('add');
    } else if (key === '-') {
        setOperation('subtract');
    } else if (key === '*') {
        setOperation('multiply');
    } else if (key === '/') {
        event.preventDefault();
        setOperation('divide');
    } else if (key === 'Enter' || key === '=') {
        event.preventDefault();
        calculate();
    } else if (key === 'Escape') {
        clearAll();
    } else if (key === '%') {
        getPercentage();
    }
});

window.addEventListener('load', function () {
    updateDisplay('0');

    const calc = document.querySelector('.calc');
    if (calc) {
        setTimeout(() => {
            calc.classList.add('power-on');
        }, 100);
    }
});