document.addEventListener("DOMContentLoaded", function () {
    const themeToggle = document.getElementById("themeToggle");

    if (!themeToggle) return;

    // Recupera o tema salvo
    const temaSalvo = localStorage.getItem("tema") || "light";

    themeToggle.checked = temaSalvo === "dark";

    themeToggle.addEventListener("change", function () {
        const novoTema = themeToggle.checked ? "dark" : "light";

        document.documentElement.setAttribute("data-theme", novoTema);
        localStorage.setItem("tema", novoTema);
    });
});