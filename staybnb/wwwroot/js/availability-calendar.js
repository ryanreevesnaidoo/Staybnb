(() => {
    const root = document.getElementById('availabilityCalendar');
    if (!root) {
        return;
    }
    const selectable = root.dataset.selectable === 'true';
    const checkInInput = document.getElementById('checkInDate');
    const checkOutInput = document.getElementById('checkOutDate');
    const travelersInput = document.getElementById('travelers');
    const message = document.getElementById('bookingDateMessage');
    const estimate = document.getElementById('bookingPriceEstimate');
    const today = root.dataset.today || (() => {
        const now = new Date();
        return formatDate(now);
    })();

    let ranges = [];
    try {
        ranges = JSON.parse(root.dataset.unavailable || '[]');
    }
    catch {
        ranges = [];
    }
    const blocked = new Set();
    function parseDate(value) {
        if (!value) {
            return null;
        }
        const parts = value.split('-').map(Number);

        if (parts.length !== 3 || parts.some(Number.isNaN)) {
            return null;
        }
        return new Date(parts[0], parts[1] - 1, parts[2]);
    }
    function formatDate(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }
    function addDays(date, amount) {
        const result = new Date(date);
        result.setDate(result.getDate() + amount);
        return result;
    }
    ranges.forEach(range => {
        const start = parseDate(range.start);
        const end = parseDate(range.end);
        if (!start || !end) {
            return;
        }
        for (let day = new Date(start); day < end; day = addDays(day, 1)) {
            blocked.add(formatDate(day));
        }
    }
    );
    let month = new Date();
    month.setDate(1);
    let selectedCheckIn = '';
    let selectedCheckOut = '';
    function hasBlockedNights(start, end) {
        const current = parseDate(start);
        const checkout = parseDate(end);
        if (!current || !checkout) {
            return true;
        }
        while (current < checkout) {
            if (blocked.has(formatDate(current))) {
                return true;
            }
            current.setDate(current.getDate() + 1);
        }
        return false;
    }
    function setMessage(text, error = false) {
        if (!message) {
            return;
        }
        message.textContent = text;
        message.classList.toggle('error', error);
    }
    function updateInputs() {
        if (!checkInInput || !checkOutInput) {
            return;
        }
        checkInInput.value = selectedCheckIn;
        checkOutInput.value = selectedCheckOut;
        if (selectedCheckIn) {
            const minimumCheckout = formatDate(
                addDays(parseDate(selectedCheckIn), 1)
            );
            checkOutInput.min = minimumCheckout;
        }
        else {
            checkOutInput.min = today;
        }
    }
    function updateEstimate() {
        if (!estimate || !checkInInput || !checkOutInput || !travelersInput) {
            return;
        }
        const start = parseDate(checkInInput.value);
        const end = parseDate(checkOutInput.value);
        if (!start || !end || end <= start ||
            start < parseDate(today) ||
            blocked.has(formatDate(start)) ||
            hasBlockedNights(checkInInput.value, checkOutInput.value)) {
            resetEstimate();
            return;
        }
        const nights = Math.round((end - start) / 86400000);
        const guests = Number(travelersInput.value);
        const pricePerNight = Number(estimate.dataset.pricePerNight || 0);
        const singleGuestPrice = estimate.dataset.singleGuestPrice === ''
            ? null
            : Number(estimate.dataset.singleGuestPrice);
        const additionalGuestFee = Number(estimate.dataset.additionalGuestFee || 0);
        const cleaningFee = Number(estimate.dataset.cleaningFee || 0);
        const serviceFee = Number(estimate.dataset.serviceFee || 0);
        const nightlyPrice = guests === 1 && singleGuestPrice !== null
            ? singleGuestPrice
            : pricePerNight;
        const accommodation = nightlyPrice * nights;
        const additionalGuests = guests > 2
            ? additionalGuestFee * (guests - 2) * nights
            : 0;
        const total = accommodation +
            additionalGuests +
            cleaningFee +
            serviceFee;
        const currency = amount => new Intl.NumberFormat('en-ZA', {
            style: 'currency',
            currency: 'ZAR'
        }).format(amount);

        document.getElementById('accommodationEstimate').textContent = currency(accommodation);
        document.getElementById('additionalGuestEstimate').textContent = currency(additionalGuests);
        document.getElementById('cleaningFeeEstimate').textContent = currency(cleaningFee);
        document.getElementById('serviceFeeEstimate').textContent = currency(serviceFee);
        document.getElementById('totalPriceEstimate').textContent = currency(total);
        document.getElementById('bookingNightCount').textContent =
            `${nights} ${nights === 1 ? 'night' : 'nights'} · ${guests} ${guests === 1 ? 'guest' : 'guests'}`;
    }
    function resetEstimate() {
        if (!estimate) {
            return;
        }
        [
            'accommodationEstimate',
            'additionalGuestEstimate',
            'cleaningFeeEstimate',
            'serviceFeeEstimate',
            'totalPriceEstimate'
        ].forEach(id => {
            const element = document.getElementById(id);
            if (element) {
                element.textContent = 'R 0.00'
            };
        }
        );
        const nightCount = document.getElementById('bookingNightCount');
        if (nightCount) {
            nightCount.textContent = 'Select your dates to calculate the price.';
        }
    }
    function chooseDate(date) {
        if (!selectable) {
            return;
        }
        const clickedDate = parseDate(date);
        const minimumDate = parseDate(today);
        if (!clickedDate || clickedDate < minimumDate) return;
        if (!selectedCheckIn || selectedCheckOut) {
            if (blocked.has(date)) {
                setMessage('That date is unavailable. Please choose another check-in date.', true);
                return;
            }
            selectedCheckIn = date;
            selectedCheckOut = '';
            updateInputs();
            setMessage('Now select your check-out date.');
            render();
            updateEstimate();
            return;
        }
        if (date <= selectedCheckIn) {
            if (blocked.has(date)) {
                setMessage('That date is unavailable. Please choose another check-in date.', true);
                return;
            }
            selectedCheckIn = date;
            selectedCheckOut = '';
            updateInputs();
            setMessage('Now select your check-out date.');
            render();
            updateEstimate();
            return;
        }
        if (hasBlockedNights(selectedCheckIn, date)) {
            setMessage('Your selected stay includes unavailable dates. Please choose another check-out date.', true);
            return;
        }
        selectedCheckOut = date;
        updateInputs();
        setMessage('Your dates have been selected. You can now request your booking.');
        render();
        updateEstimate();
    }
    function render() {
        const year = month.getFullYear();
        const monthIndex = month.getMonth();
        const firstDay = new Date(year, monthIndex, 1).getDay();
        const days = new Date(year, monthIndex + 1, 0).getDate();
        const heading = month.toLocaleDateString(undefined, {
            month: 'long',
            year: 'numeric'
        }
        );
        let html = `
            <div class="availability-calendar-head">
                <button type="button" data-prev aria-label="Previous month">‹</button>
                <strong>${heading}</strong>
                <button type="button" data-next aria-label="Next month">›</button>
            </div>
            <div class="availability-calendar-grid">
        `;

        ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'].forEach(day => {
            html += `<span class="calendar-weekday">${day}</span>`;
        }
        );
        for (let i = 0; i < firstDay; i++) {
            html += '<span class="calendar-empty"></span>';
        }
        for (let day = 1; day <= days; day++) {
            const date = formatDate(new Date(year, monthIndex, day));
            const isBlocked = blocked.has(date);
            const isPast = date < today;
            const isStart = date === selectedCheckIn;
            const isEnd = date === selectedCheckOut;
            const isInRange = selectedCheckIn &&
                selectedCheckOut &&
                date > selectedCheckIn &&
                date < selectedCheckOut;
            const classes = [
                'calendar-day',
                isBlocked ? 'unavailable' : '',
                isPast ? 'past' : '',
                isStart || isEnd ? 'selected' : '',
                isInRange ? 'selected-range' : ''
            ].filter(Boolean).join(' ');
            if (selectable) {
                const disabled = isPast || (isBlocked && !selectedCheckIn);
                html += `
                    <button type="button"
                            class="${classes}"
                            data-date="${date}"
                            ${disabled ? 'disabled' : ''}
                            aria-label="${date}">
                        ${day}
                    </button>
                `;
            }
            else {
                html += `<span class="${classes}">${day}</span>`;
            }
        }
        html += '</div>';
        root.innerHTML = html;
        root.querySelector('[data-prev]').addEventListener('click', () => {
            month.setMonth(month.getMonth() - 1);
            render();
        });
        root.querySelector('[data-next]').addEventListener('click', () => {
            month.setMonth(month.getMonth() + 1);
            render();
        });
        if (selectable) {
            root.querySelectorAll('[data-date]').forEach(button => {
                button.addEventListener('click', () => {
                    chooseDate(button.dataset.date);
                });
            });
        }
    }
    if (selectable && checkInInput && checkOutInput) {
        checkInInput.addEventListener('change', () => {
            const value = checkInInput.value;

            if (!value) {
                selectedCheckIn = '';
                selectedCheckOut = '';
                setMessage('Choose your check-in and check-out dates.');
            }
            else if (value < today || blocked.has(value)) {
                selectedCheckIn = '';
                selectedCheckOut = '';
                setMessage('Please choose an available check-in date.', true);
            }
            else {
                selectedCheckIn = value;
                selectedCheckOut = '';
                setMessage('Now select your check-out date.');
            }
            updateInputs();
            render();
            updateEstimate();
        });

        checkOutInput.addEventListener('change', () => {
            const value = checkOutInput.value;

            if (!selectedCheckIn || !value || value <= selectedCheckIn ||
                hasBlockedNights(selectedCheckIn, value)) {
                selectedCheckOut = '';
                setMessage('Please choose a valid check-out date. Your stay cannot include unavailable dates.', true);
            }
            else {
                selectedCheckOut = value;
                setMessage('Your dates have been selected. You can now request your booking.');
            }
            updateInputs();
            render();
            updateEstimate();
        });
        travelersInput?.addEventListener('change', updateEstimate);
        document.getElementById('guestBookingForm')?.addEventListener('submit', event => {
            if (!selectedCheckIn || !selectedCheckOut ||
                hasBlockedNights(selectedCheckIn, selectedCheckOut)) {
                event.preventDefault();
                setMessage('Please select valid check-in and check-out dates before requesting your booking.', true);
            }
        }
        );
    }
    render();
})();