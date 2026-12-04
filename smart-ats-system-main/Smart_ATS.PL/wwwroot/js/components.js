/* ============================================================
   Smart ATS — components.js
   Reusable render helpers used on job-details / match-preview /
   application-details / dashboards.
   ============================================================ */
(function () {
  "use strict";

  // ---------- Score stamp ----------
  // tier: score >=80 seal(high) / >=60 amber(mid) / else brick(low)  — per SRS §6.8
  function tierOf(score) {
    if (score >= 80) return { cls: "tier-high", label: "Strong match" };
    if (score >= 60) return { cls: "tier-mid", label: "Moderate match" };
    return { cls: "tier-low", label: "Weak match" };
  }

  function renderStamp(el, score, size = "") {
    const t = tierOf(score);
    el.classList.add("score-stamp", t.cls);
    if (size) el.classList.add(size);
    el.style.setProperty("--pct", score);
    el.innerHTML = `<div class="stamp-inner">
        <div class="stamp-num">${score}</div>
        <div class="stamp-lbl">${t.label}</div>
      </div>`;
  }

  // ---------- Criteria breakdown bars ----------
  // rows: [{label, pct, value}]
  function renderCriteria(el, rows) {
    el.innerHTML = rows.map(r => `
      <div class="crit-row">
        <div class="crit-label">${r.label}</div>
        <div class="crit-bar"><span style="width:${r.pct}%"></span></div>
        <div class="crit-val">${r.value}</div>
      </div>`).join("");
  }

  // ---------- Skill chips ----------
  // skills: [{name, state: matched|missing|declared}]
  function renderChips(el, skills) {
    const icon = { matched: "bi-check-lg", missing: "bi-x-lg", declared: "bi-dash" };
    el.innerHTML = skills.map(s => `
      <span class="skill-chip skill-chip--${s.state}">
        <i class="bi ${icon[s.state]}"></i>${s.name}
      </span>`).join("");
  }

  // ---------- Vertical timeline ----------
  // items: [{date, title, note}]
  function renderTimeline(el, items) {
    el.classList.add("timeline");
    el.innerHTML = items.map(it => `
      <div class="timeline-item">
        <div class="t-date">${it.date}</div>
        <div class="t-title">${it.title}</div>
        ${it.note ? `<div class="t-note">${it.note}</div>` : ""}
      </div>`).join("");
  }

  // ---------- Horizontal pipeline stepper ----------
  // stages: ["Submitted","In review",...]  currentIndex, rejectedAt(optional index)
  function renderStepper(el, stages, currentIndex, rejectedAt = null) {
    el.classList.add("stepper");
    el.innerHTML = stages.map((s, i) => {
      let cls = "";
      if (rejectedAt !== null && i === rejectedAt) cls = "rejected";
      else if (i < currentIndex) cls = "done";
      else if (i === currentIndex) cls = "current";
      return `<div class="step ${cls}">
                <div class="dot">${i < currentIndex || cls === "done" ? '<i class="bi bi-check"></i>' : i + 1}</div>
                <div class="lbl">${s}</div>
              </div>`;
    }).join("");
  }

  window.SmartATS = window.SmartATS || {};
  Object.assign(window.SmartATS, {
    tierOf, renderStamp, renderCriteria, renderChips, renderTimeline, renderStepper,
  });
})();
