(function () {
  const storageKey = "dersmatik-theme";

  function getPreferredTheme() {
    const savedTheme = localStorage.getItem(storageKey);
    if (savedTheme === "light" || savedTheme === "dark") {
      return savedTheme;
    }

    return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
  }

  function getThemeMeta(theme) {
    return theme === "dark"
      ? {
          label: "Açık mod",
          icon: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="4"></circle><path d="M12 2v2.2"></path><path d="M12 19.8V22"></path><path d="m4.93 4.93 1.55 1.55"></path><path d="m17.52 17.52 1.55 1.55"></path><path d="M2 12h2.2"></path><path d="M19.8 12H22"></path><path d="m4.93 19.07 1.55-1.55"></path><path d="m17.52 6.48 1.55-1.55"></path></svg>'
        }
      : {
          label: "Koyu mod",
          icon: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M21 12.8A8.8 8.8 0 1 1 11.2 3a7 7 0 0 0 9.8 9.8z"></path></svg>'
        };
  }

  function applyTheme(theme) {
    document.documentElement.dataset.theme = theme;
    document.body.dataset.theme = theme;
    localStorage.setItem(storageKey, theme);

    document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
      const iconHolder = button.querySelector(".theme-icon");
      const labelHolder = button.querySelector(".theme-label");
      const meta = getThemeMeta(theme);

      if (iconHolder) iconHolder.innerHTML = meta.icon;
      if (labelHolder) labelHolder.textContent = meta.label;

      button.setAttribute("aria-label", meta.label);
      button.setAttribute("title", meta.label);
    });
  }

  document.addEventListener("DOMContentLoaded", function () {
    applyTheme(getPreferredTheme());

    document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
      button.addEventListener("click", function () {
        const nextTheme = document.body.dataset.theme === "dark" ? "light" : "dark";
        applyTheme(nextTheme);
      });
    });
  });
})();
