// 1) Don't allow past dates in the departure date picker
document.querySelectorAll('input[data-min-today]').forEach(function (input) {
    var today = new Date();
    var iso = today.getFullYear() + '-' +
        String(today.getMonth() + 1).padStart(2, '0') + '-' +
        String(today.getDate()).padStart(2, '0');
    input.setAttribute('min', iso);
});

// 2) Submit the filter form automatically when the sort option changes
document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () {
        if (el.form) { el.form.submit(); }
    });
});

// 3) Basic filter validation: min price must not be greater than max price
var filterForm = document.getElementById('filterForm');
if (filterForm) {
    filterForm.addEventListener('submit', function (e) {
        var min = parseFloat(filterForm.elements['MinPrice'].value);
        var max = parseFloat(filterForm.elements['MaxPrice'].value);
        if (!isNaN(min) && !isNaN(max) && min > max) {
            e.preventDefault();
            alert('Minimum price cannot be greater than maximum price.');
        }
    });
}
