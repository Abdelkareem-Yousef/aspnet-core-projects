/* ============================================================
   Smart ATS — forms.js
   - Job weight sliders: must sum to 100 (SRS §6.1) with an
     auto-balance action.
   - CV dropzone: client-side type/size validation (FR-CV-02/03).
   - Password strength meter (register page).
   ============================================================ */
(function () {
  "use strict";

  /* ---------------- Weight sliders ---------------- */
  function initWeightSliders(formEl) {
    if (!formEl) return;
    const sliders = [...formEl.querySelectorAll("[data-weight]")];
    const totalEl = formEl.querySelector("[data-weight-total]");
    const rebalanceBtn = formEl.querySelector("[data-weight-rebalance]");
    if (!sliders.length || !totalEl) return;

    function update() {
      let total = 0;
      sliders.forEach((s) => {
        const out = formEl.querySelector(`output[for="${s.id}"]`);
        if (out) out.textContent = s.value;
        total += Number(s.value);
      });
      totalEl.textContent = `Current total: ${total}% (must equal 100%)`;
      totalEl.classList.toggle("ok", total === 100);
      totalEl.classList.toggle("bad", total !== 100);
      const submitBtn = formEl.querySelector('[type="submit"]');
      if (submitBtn) submitBtn.disabled = total !== 100;
    }

    sliders.forEach((s) => s.addEventListener("input", update));

    rebalanceBtn?.addEventListener("click", () => {
      const even = Math.floor(100 / sliders.length);
      let remainder = 100 - even * sliders.length;
      sliders.forEach((s) => {
        s.value = even + (remainder > 0 ? 1 : 0);
        if (remainder > 0) remainder--;
      });
      update();
      window.SmartATS?.toast("Weights redistributed evenly", "info");
    });

    update();
  }

  /* ---------------- CV Dropzone ---------------- */
  function initDropzone(zoneEl) {
    if (!zoneEl) return;
    const input = zoneEl.querySelector('input[type="file"]');
    const listEl = document.querySelector(zoneEl.dataset.fileList || "");
    const maxMb = Number(zoneEl.dataset.maxMb || 5);
    const allowed = (zoneEl.dataset.accept || ".pdf,.docx").split(",");

    ["dragenter", "dragover"].forEach((evt) =>
      zoneEl.addEventListener(evt, (e) => { e.preventDefault(); zoneEl.classList.add("dragover"); })
    );
    ["dragleave", "drop"].forEach((evt) =>
      zoneEl.addEventListener(evt, (e) => { e.preventDefault(); zoneEl.classList.remove("dragover"); })
    );
    zoneEl.addEventListener("drop", (e) => {
      if (e.dataTransfer.files.length) { input.files = e.dataTransfer.files; handleFiles(e.dataTransfer.files); }
    });
    zoneEl.addEventListener("click", () => input?.click());
    input?.addEventListener("change", () => handleFiles(input.files));

    function handleFiles(files) {
      if (!files.length || !listEl) return;
      const file = files[0];
      const ext = "." + file.name.split(".").pop().toLowerCase();
      listEl.innerHTML = "";
      if (!allowed.includes(ext)) {
        window.SmartATS?.toast("Unsupported file type. Only PDF or DOCX are allowed", "danger");
        input.value = ""; return;
      }
      if (file.size > maxMb * 1024 * 1024) {
        window.SmartATS?.toast(`File is larger than ${maxMb} MB`, "danger");
        input.value = ""; return;
      }
      const pill = document.createElement("div");
      pill.className = "file-pill";
      pill.innerHTML = `
        <span class="d-flex align-items-center gap-2">
          <i class="bi bi-file-earmark-check text-success"></i>
          <span>${file.name}</span>
          <span class="text-faint">(${(file.size / 1024 / 1024).toFixed(2)} MB)</span>
        </span>
        <button type="button" class="btn btn-sm btn-ghost remove-file"><i class="bi bi-x-lg"></i></button>`;
      pill.querySelector(".remove-file").addEventListener("click", () => { input.value = ""; pill.remove(); });
      listEl.appendChild(pill);
      window.SmartATS?.toast("File uploaded successfully, awaiting processing", "success");
    }
  }

  /* ---------------- Password strength ---------------- */
  function initPasswordStrength(inputEl) {
    if (!inputEl) return;
    const bar = document.querySelector(inputEl.dataset.strengthBar || "");
    const label = document.querySelector(inputEl.dataset.strengthLabel || "");
    inputEl.addEventListener("input", () => {
      const v = inputEl.value;
      let score = 0;
      if (v.length >= 8) score++;
      if (/[A-Z]/.test(v)) score++;
      if (/[0-9]/.test(v)) score++;
      if (/[^A-Za-z0-9]/.test(v)) score++;
      const levels = [
        { w: "10%", cls: "bg-danger", txt: "Very weak" },
        { w: "35%", cls: "bg-danger", txt: "Weak" },
        { w: "65%", cls: "bg-warning", txt: "Medium" },
        { w: "90%", cls: "bg-success", txt: "Strong" },
        { w: "100%", cls: "bg-success", txt: "Very strong" },
      ];
      const lvl = levels[score] || levels[0];
      if (bar) { bar.style.width = v ? lvl.w : "0%"; bar.className = `progress-bar ${lvl.cls}`; }
      if (label) label.textContent = v ? `Password strength: ${lvl.txt}` : "";
    });
  }

  // Auto-init on DOM ready
  document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-weight-form]").forEach(initWeightSliders);
    document.querySelectorAll(".dropzone").forEach(initDropzone);
    document.querySelectorAll("[data-strength-input]").forEach(initPasswordStrength);
  });

  window.SmartATS = window.SmartATS || {};
  Object.assign(window.SmartATS, { initWeightSliders, initDropzone, initPasswordStrength });
})();
