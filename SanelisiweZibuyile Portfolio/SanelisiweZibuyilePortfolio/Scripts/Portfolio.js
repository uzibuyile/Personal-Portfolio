(function () {
    var toggle = document.querySelector(".nav-toggle");
    var nav = document.querySelector(".main-nav");

    if (!toggle || !nav) {
        return;
    }

    function closeNavigation() {
        nav.classList.remove("open");
        toggle.setAttribute("aria-expanded", "false");
        toggle.setAttribute("aria-label", "Open navigation");
    }

    toggle.addEventListener("click", function () {
        var open = nav.classList.toggle("open");
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
        toggle.setAttribute("aria-label", open ? "Close navigation" : "Open navigation");
    });

    nav.querySelectorAll("a").forEach(function (link) {
        link.addEventListener("click", closeNavigation);
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && nav.classList.contains("open")) {
            closeNavigation();
            toggle.focus();
        }
    });

    document.addEventListener("click", function (event) {
        if (!nav.classList.contains("open")) {
            return;
        }

        if (!nav.contains(event.target) && !toggle.contains(event.target)) {
            closeNavigation();
        }
    });
})();
