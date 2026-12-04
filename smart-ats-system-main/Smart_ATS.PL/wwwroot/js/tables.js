/* ============================================================
   Smart ATS — tables.js
   Client-side filter / sort / pagination for the candidate-
   ranking table (FR-DASH-03..06) and admin tables. Works against
   the rows already present in the <tbody> — when wired to a real
   API, replace readRows()/apply() with a server call and keep
   the same filter inputs.
   ============================================================ */
(function () {
  "use strict";

  function initRankingTable(tableWrap) {
    if (!tableWrap) return;
    // The filter toolbar (tableWrap) and the actual <table> are siblings, not
    // parent/child, so fall back to a page-wide lookup of the ranking table.
    const tbody = tableWrap.querySelector("tbody") || document.querySelector("[data-ranking-table-instance] tbody");
    if (!tbody) return;
    const rows = [...tbody.querySelectorAll("tr")];
    const countEl = document.querySelector(tableWrap.dataset.countTarget || "");
    const emptyEl = document.querySelector(tableWrap.dataset.emptyTarget || "");

    const searchInput = document.querySelector(tableWrap.dataset.search || "");
    const stageSelect = document.querySelector(tableWrap.dataset.stageFilter || "");
    const minScoreInput = document.querySelector(tableWrap.dataset.minScore || "");
    const sortSelect = document.querySelector(tableWrap.dataset.sort || "");

    function apply() {
      const q = (searchInput?.value || "").trim().toLowerCase();
      const stage = stageSelect?.value || "";
      const minScore = Number(minScoreInput?.value || 0);

      let visible = rows.filter((tr) => {
        const name = (tr.dataset.name || "").toLowerCase();
        const rowStage = tr.dataset.stage || "";
        const score = Number(tr.dataset.score || 0);
        const matchesQ = !q || name.includes(q);
        const matchesStage = !stage || rowStage === stage;
        const matchesScore = score >= minScore;
        return matchesQ && matchesStage && matchesScore;
      });

      rows.forEach((tr) => (tr.style.display = "none"));

      if (sortSelect) {
        const [key, dir] = sortSelect.value.split(":");
        visible.sort((a, b) => {
          const va = key === "name" ? (a.dataset.name || "") : Number(a.dataset[key] || 0);
          const vb = key === "name" ? (b.dataset.name || "") : Number(b.dataset[key] || 0);
          if (va < vb) return dir === "asc" ? -1 : 1;
          if (va > vb) return dir === "asc" ? 1 : -1;
          return 0;
        });
        visible.forEach((tr) => tbody.appendChild(tr));
      }

      visible.forEach((tr) => (tr.style.display = ""));
      if (countEl) countEl.textContent = visible.length;
      if (emptyEl) emptyEl.classList.toggle("d-none", visible.length !== 0);
    }

    [searchInput, stageSelect, minScoreInput, sortSelect].forEach((el) => {
      if (!el || el.dataset.rankingBound) return;
      el.dataset.rankingBound = "1";
      el.addEventListener("input", apply);
    });
    apply();
  }

  // Inline "change stage" select -> updates the row badge, persists to the
  // shared store (so candidate-dashboard / application-details reflect it).
  document.addEventListener("change", (e) => {
    if (!e.target.matches("[data-inline-stage]")) return;
    const row = e.target.closest("tr");
    const badge = row?.querySelector(".badge-stage");
    const labels = window.SmartATS?.STAGE_LABELS || {};
    const classes = window.SmartATS?.STAGE_BADGE_CLASS || {};
    const stage = e.target.value;

    if (badge && labels[stage]) {
      badge.className = `badge badge-stage ${classes[stage]}`;
      badge.textContent = labels[stage];
    }
    if (row) row.dataset.stage = stage;

    const appId = e.target.closest("[data-app-id]")?.dataset.appId || row?.dataset.appId;
    if (appId) window.SmartATS?.setApplicationStage(appId, stage);

    window.SmartATS?.toast("Application stage updated", "success");
  });

  document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-ranking-table]").forEach(initRankingTable);
  });

  window.SmartATS = window.SmartATS || {};
  window.SmartATS.initRankingTable = initRankingTable;
})();
