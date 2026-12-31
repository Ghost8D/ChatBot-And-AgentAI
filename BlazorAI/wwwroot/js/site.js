window.chatScroll = {
    scrollToBottom: function (element) {
        if (!element) return;
        element.scrollTop = element.scrollHeight;
    }
}

window.toggleBsTheme = function () {
    const current = document.documentElement.getAttribute("data-bs-theme") || "light";
    const next = current === "dark" ? "light" : "dark";
    document.documentElement.setAttribute("data-bs-theme", next);
    localStorage.setItem("theme", next);
    return next;
};
