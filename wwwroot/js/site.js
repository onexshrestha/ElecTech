// Small client-side enhancements for the ElecTech MVC interface.
document.querySelectorAll("form").forEach(form => {
    form.addEventListener("submit", () => {
        const button = form.querySelector("button[type='submit']");
        if (button && !button.disabled) {
            button.dataset.originalText = button.textContent;
            button.disabled = true;
            setTimeout(() => button.disabled = false, 2500);
        }
    });
});
function addCompare(id) {
    const key = "electechCompare";
    let ids = JSON.parse(localStorage.getItem(key) || "[]");
    if (ids.includes(id)) ids = ids.filter(x => x !== id);
    else if (ids.length < 3) ids.push(id);
    else { alert("You can compare up to three products."); return; }
    localStorage.setItem(key, JSON.stringify(ids));
    if (ids.length >= 2 && confirm("Compare selected products now?")) {
        window.location.href = "/Compare/Index?ids=" + ids.join(",");
    } else {
        alert(ids.length + " product(s) selected for comparison.");
    }
}