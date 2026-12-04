/* ============================================================
   Smart ATS — main.js
   Shared across every page: navbar shadow, toast helper,
   tooltip/popover init, confirm-dialog helper.
   ============================================================ */
(function () {
  "use strict";

  // ---------- Theme (dark mode) ----------
  const THEME_KEY = "smartats-theme";
  function applyTheme(theme) {
    document.documentElement.setAttribute("data-bs-theme", theme);
  }
  function currentTheme() {
    return document.documentElement.getAttribute("data-bs-theme") || "light";
  }
  // Theme is applied ASAP by an inline snippet in <head>; this just wires the toggle button.
  document.querySelectorAll("[data-theme-toggle]").forEach((btn) => {
    btn.addEventListener("click", () => {
      const next = currentTheme() === "dark" ? "light" : "dark";
      applyTheme(next);
      try { localStorage.setItem(THEME_KEY, next); } catch (e) { /* ignore */ }
    });
  });

  // ---------- Logout ----------
  document.querySelectorAll("[data-logout]").forEach((el) => {
    el.addEventListener("click", (e) => {
      e.preventDefault();
      window.SmartATS?.clearSession();
      window.location.href = "login.html";
    });
  });

  // Shrink/shadow navbar on scroll
  const navbar = document.querySelector(".navbar-app");
  if (navbar) {
    const onScroll = () => {
      navbar.style.boxShadow = window.scrollY > 6 ? "0 2px 10px -4px rgba(27,36,48,.12)" : "none";
    };
    document.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
  }

  // Bootstrap tooltips / popovers
  document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((el) => new bootstrap.Tooltip(el));
  document.querySelectorAll('[data-bs-toggle="popover"]').forEach((el) => new bootstrap.Popover(el));

  // ---------- Toast helper ----------
  // SmartATS.toast("Job saved", "success")
  function ensureToastStack() {
    let stack = document.querySelector(".toast-stack");
    if (!stack) {
      stack = document.createElement("div");
      stack.className = "toast-stack";
      document.body.appendChild(stack);
    }
    return stack;
  }

  function toast(message, type = "success") {
    try {
      const icons = {
        success: "bi-check-circle-fill text-success",
        danger: "bi-x-circle-fill text-danger",
        warning: "bi-exclamation-triangle-fill text-warning",
        info: "bi-info-circle-fill text-primary",
      };
      const stack = ensureToastStack();
      const el = document.createElement("div");
      el.className = "toast align-items-center border-0";
      el.setAttribute("role", "alert");
      el.innerHTML = `
        <div class="d-flex">
          <div class="toast-body d-flex align-items-center gap-2">
            <i class="bi ${icons[type] || icons.success}"></i>
            <span>${message}</span>
          </div>
          <button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>`;
      stack.appendChild(el);
      if (typeof bootstrap !== "undefined" && bootstrap.Toast) {
        const t = new bootstrap.Toast(el, { delay: 3200 });
        t.show();
        el.addEventListener("hidden.bs.toast", () => el.remove());
      } else {
        // Bootstrap JS didn't load (e.g. CDN unreachable) — still show, then self-remove.
        el.classList.add("show");
        el.querySelector(".btn-close")?.addEventListener("click", () => el.remove());
        setTimeout(() => el.remove(), 3200);
      }
    } catch (err) {
      // A toast is a nice-to-have; it must never break the caller's flow (e.g. a redirect after it).
      console.error("SmartATS.toast failed:", err);
    }
  }

  // ---------- Simple confirm-dialog using the shared #confirmModal ----------
  // SmartATS.confirm("Withdraw this application?", () => { ...do it... })
  function confirmAction(message, onConfirm) {
    const modalEl = document.getElementById("confirmModal");
    if (!modalEl || typeof bootstrap === "undefined") { if (window.confirm(message)) onConfirm(); return; }
    modalEl.querySelector(".confirm-message").textContent = message;
    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const btn = modalEl.querySelector(".confirm-ok");
    const handler = () => { onConfirm(); modal.hide(); btn.removeEventListener("click", handler); };
    btn.addEventListener("click", handler);
    modal.show();
  }

  // Mobile sidebar toggle (dashboards)
  document.querySelectorAll("[data-toggle-sidebar]").forEach((btn) => {
    btn.addEventListener("click", () => {
      document.querySelector(".app-sidebar")?.classList.toggle("d-none");
    });
  });

  window.SmartATS = window.SmartATS || {};
  window.SmartATS.toast = toast;
  window.SmartATS.confirm = confirmAction;
})();
