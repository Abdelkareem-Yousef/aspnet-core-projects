/* ============================================================
   Smart ATS — data.js
   A tiny localStorage-backed "database" shared by every page, so
   actions on one screen (posting a job, applying, changing a
   stage, approving a recruiter) are reflected on every other
   screen. This stands in for a real backend/API.
   ============================================================ */
(function () {
  "use strict";

  const DB_KEY = "smartats_db_v1";
  const SESSION_KEY = "smartats_session_v1";

  const CANDIDATE_SKILLS = ["C#", "ASP.NET Core", "SQL Server", "Git", "MVC", "MySQL"];

  function seed() {
    return {
      jobs: [
        {
          id: "JOB-0391",
          title: "Backend Developer — ASP.NET Core",
          company: "Smart Tech Company",
          location: "Cairo · Hybrid",
          type: "Full-time",
          experience: 3,
          education: "Bachelor's degree",
          postedDate: "2026-11-03",
          closeDate: "2026-11-20",
          status: "open",
          description:
            "We're looking for a Backend Developer to join our product team, building and maintaining APIs with ASP.NET Core and EF Core, with a focus on performance, code quality and unit testing.",
          requiredSkills: ["C#", "ASP.NET Core", "SQL Server", "EF Core", "Git"],
          preferredSkills: ["Docker", "Azure", "CI/CD"],
          weights: { required: 50, preferred: 15, experience: 25, education: 10 },
        },
        {
          id: "JOB-0388",
          title: "Senior UX/UI Designer",
          company: "Digital Solutions Studio",
          location: "Alexandria",
          type: "Full-time",
          experience: 5,
          education: "Bachelor's degree",
          postedDate: "2026-11-07",
          closeDate: "2026-11-28",
          status: "open",
          description:
            "Lead end-to-end product design: discovery, wireframes, a scalable design system and polished UI, working closely with engineering and product.",
          requiredSkills: ["Figma", "Design Systems", "User Research"],
          preferredSkills: ["Motion Design", "Front-end basics"],
          weights: { required: 50, preferred: 15, experience: 25, education: 10 },
        },
        {
          id: "JOB-0385",
          title: "Data Analyst — Remote",
          company: "Future Data Co.",
          location: "Fully remote",
          type: "Remote",
          experience: 2,
          education: "Bachelor's degree",
          postedDate: "2026-11-14",
          closeDate: "2026-12-05",
          status: "open",
          description:
            "Turn raw data into dashboards and decisions. You'll write SQL queries, build Power BI reports and support the team with ad-hoc analysis.",
          requiredSkills: ["SQL", "Power BI", "Python"],
          preferredSkills: ["Statistics", "ETL"],
          weights: { required: 50, preferred: 15, experience: 25, education: 10 },
        },
        {
          id: "JOB-0360",
          title: "Frontend Developer",
          company: "Smart Tech Company",
          location: "Cairo",
          type: "Full-time",
          experience: 2,
          education: "Bachelor's degree",
          postedDate: "2026-09-10",
          closeDate: "2026-10-01",
          status: "closed",
          description: "Build and maintain our customer-facing web app.",
          requiredSkills: ["React", "JavaScript", "CSS"],
          preferredSkills: ["TypeScript"],
          weights: { required: 50, preferred: 15, experience: 25, education: 10 },
        },
      ],

      applications: [
        {
          id: "APP-10241",
          jobId: "JOB-0391",
          candidateName: "Sara Mahmoud",
          candidateEmail: "sara@example.com",
          cvName: "CV_Sara_Mahmoud.pdf",
          experienceYears: 4,
          education: "Bachelor's degree",
          score: 91,
          matchedRequired: ["C#", "ASP.NET Core", "SQL Server", "EF Core", "Git"],
          missingRequired: [],
          matchedPreferred: ["Azure"],
          missingPreferred: ["Docker", "CI/CD"],
          stage: "shortlisted",
          appliedDate: "2026-11-03",
          notes: [{ author: "Omar Hassan", when: "1 day ago", text: "Great first technical interview — answers EF Core questions confidently." }],
        },
        {
          id: "APP-10238",
          jobId: "JOB-0391",
          candidateName: "Mohamed Ahmed",
          candidateEmail: "mohamed@example.com",
          cvName: "CV_Mohamed_2026.pdf",
          experienceYears: 3.5,
          education: "Bachelor's degree",
          score: 82,
          matchedRequired: ["C#", "ASP.NET Core", "SQL Server", "EF Core"],
          missingRequired: ["Git"],
          matchedPreferred: [],
          missingPreferred: ["Docker", "Azure", "CI/CD"],
          stage: "shortlisted",
          appliedDate: "2026-11-03",
          notes: [],
        },
        {
          id: "APP-10233",
          jobId: "JOB-0391",
          candidateName: "Ahmed Khaled",
          candidateEmail: "ahmed.khaled@example.com",
          cvName: "CV_Ahmed_Khaled.pdf",
          experienceYears: 2,
          education: "Diploma",
          score: 68,
          matchedRequired: ["C#", "ASP.NET Core", "Git"],
          missingRequired: ["SQL Server", "EF Core"],
          matchedPreferred: [],
          missingPreferred: ["Docker", "Azure", "CI/CD"],
          stage: "review",
          appliedDate: "2026-11-02",
          notes: [],
        },
        {
          id: "APP-10229",
          jobId: "JOB-0391",
          candidateName: "Yasmin Ali",
          candidateEmail: "yasmin.ali@example.com",
          cvName: "CV_Yasmin_Ali.pdf",
          experienceYears: 1,
          education: "Bachelor's degree",
          score: 45,
          matchedRequired: ["C#", "Git"],
          missingRequired: ["ASP.NET Core", "SQL Server", "EF Core"],
          matchedPreferred: [],
          missingPreferred: ["Docker", "Azure", "CI/CD"],
          stage: "rejected",
          rejectionReason: "Required experience is 5+ years.",
          appliedDate: "2026-11-01",
          notes: [],
        },
        {
          id: "APP-9981",
          jobId: "JOB-0388",
          candidateName: "Mohamed Ahmed",
          candidateEmail: "mohamed@example.com",
          cvName: "CV_Mohamed_2026.pdf",
          experienceYears: 3.5,
          education: "Bachelor's degree",
          score: 54,
          matchedRequired: [],
          missingRequired: ["Figma", "Design Systems", "User Research"],
          matchedPreferred: [],
          missingPreferred: [],
          stage: "rejected",
          rejectionReason: "Required experience is 5+ years.",
          appliedDate: "2026-10-28",
          notes: [],
        },
        {
          id: "APP-9840",
          jobId: "JOB-0385",
          candidateName: "Mohamed Ahmed",
          candidateEmail: "mohamed@example.com",
          cvName: "CV_Mohamed_2026.pdf",
          experienceYears: 3.5,
          education: "Bachelor's degree",
          score: 77,
          matchedRequired: ["SQL"],
          missingRequired: ["Power BI", "Python"],
          matchedPreferred: [],
          missingPreferred: [],
          stage: "accepted",
          appliedDate: "2026-10-15",
          notes: [],
        },
      ],

      users: [
        { name: "Mohamed Ahmed", email: "mohamed@example.com", password: "Password123", role: "candidate" },
        { name: "Smart Tech Company", email: "hr@smarttech.com", password: "Password123", role: "recruiter", status: "approved" },
        { name: "System Admin", email: "admin@smartats.com", password: "Password123", role: "admin" },
      ],

      recruiterRequests: [
        { company: "Digital Solutions Studio", email: "hr@digitalstudio.com", requestedDate: "2026-11-02", status: "pending" },
        { company: "Software Factory", email: "careers@swfactory.com", requestedDate: "2026-11-01", status: "pending" },
        { company: "Smart Tech Company", email: "hr@smarttech.com", requestedDate: "2026-10-15", status: "approved" },
      ],

      auditLog: [
        { time: "04:12 · Nov 5", user: "Omar Hassan", action: "Changed application stage", entity: "APP-10241" },
        { time: "22:40 · Nov 4", user: "Smart Tech Company", action: "Posted a new job", entity: "JOB-0391" },
        { time: "19:05 · Nov 4", user: "Mohamed Ahmed", action: "Deleted account", entity: "USR-2290" },
        { time: "11:30 · Nov 3", user: "System Admin", action: "Approved a suggested skill", entity: "SKL-0088" },
      ],
    };
  }

  function load() {
    try {
      const raw = localStorage.getItem(DB_KEY);
      if (raw) return JSON.parse(raw);
    } catch (e) { /* fall through to reseed */ }
    const fresh = seed();
    save(fresh);
    return fresh;
  }

  function save(db) {
    try { localStorage.setItem(DB_KEY, JSON.stringify(db)); } catch (e) { /* storage unavailable */ }
  }

  let db = load();

  function nextId(prefix, list) {
    const n = 10000 + list.length + Math.floor(Math.random() * 900);
    return `${prefix}-${n}`;
  }

  /* ---------------- Jobs ---------------- */
  function getJobs() { return db.jobs; }
  function getOpenJobs() { return db.jobs.filter((j) => j.status === "open"); }
  function getJob(id) { return db.jobs.find((j) => j.id === id); }
  function addJob(job) {
    job.id = job.id || nextId("JOB", db.jobs);
    job.status = job.status || "open";
    db.jobs.unshift(job);
    save(db);
    return job;
  }
  function closeJob(id) {
    const job = getJob(id);
    if (job) { job.status = "closed"; save(db); }
  }

  /* ---------------- Applications ---------------- */
  function getApplications() { return db.applications; }
  function getApplicationsForJob(jobId) { return db.applications.filter((a) => a.jobId === jobId); }
  function getApplication(id) { return db.applications.find((a) => a.id === id); }
  function getApplicationsForCandidate(email) {
    return db.applications.filter((a) => a.candidateEmail === email);
  }
  function addApplication(app) {
    app.id = app.id || nextId("APP", db.applications);
    app.stage = app.stage || "submitted";
    db.applications.unshift(app);
    const job = getJob(app.jobId);
    save(db);
    return app;
  }
  function setApplicationStage(id, stage) {
    const app = getApplication(id);
    if (app) { app.stage = stage; save(db); }
    return app;
  }
  function addApplicationNote(id, note) {
    const app = getApplication(id);
    if (app) { app.notes = app.notes || []; app.notes.unshift(note); save(db); }
    return app;
  }

  const STAGE_LABELS = {
    submitted: "Submitted",
    review: "In review",
    shortlisted: "Shortlisted",
    interview: "Interview",
    accepted: "Accepted",
    rejected: "Rejected",
  };
  const STAGE_BADGE_CLASS = {
    submitted: "bg-submitted",
    review: "bg-review",
    shortlisted: "bg-shortlisted",
    interview: "bg-interview",
    accepted: "bg-accepted",
    rejected: "bg-rejected",
  };
  const STAGE_ORDER = ["submitted", "review", "shortlisted", "interview", "accepted"];

  /* ---------------- Matching ---------------- */
  // Scores a job against the signed-in candidate's (simulated) extracted CV skills.
  function matchJob(job, candidateSkills) {
    candidateSkills = candidateSkills || CANDIDATE_SKILLS;
    const w = job.weights || { required: 50, preferred: 15, experience: 25, education: 10 };
    const has = (skill) => candidateSkills.some((s) => s.toLowerCase() === skill.toLowerCase());

    const matchedRequired = job.requiredSkills.filter(has);
    const missingRequired = job.requiredSkills.filter((s) => !has(s));
    const matchedPreferred = job.preferredSkills.filter(has);
    const missingPreferred = job.preferredSkills.filter((s) => !has(s));

    const reqScore = job.requiredSkills.length ? (matchedRequired.length / job.requiredSkills.length) * w.required : w.required;
    const prefScore = job.preferredSkills.length ? (matchedPreferred.length / job.preferredSkills.length) * w.preferred : w.preferred;
    const expScore = w.experience; // demo candidate always meets the minimum
    const eduScore = w.education;

    const total = Math.round(reqScore + prefScore + expScore + eduScore);

    return {
      score: total,
      breakdown: [
        { label: `Required skills (${w.required}%)`, pct: job.requiredSkills.length ? Math.round((matchedRequired.length / job.requiredSkills.length) * 100) : 100, value: `${Math.round(reqScore)}/${w.required}` },
        { label: `Preferred skills (${w.preferred}%)`, pct: job.preferredSkills.length ? Math.round((matchedPreferred.length / job.preferredSkills.length) * 100) : 100, value: `${Math.round(prefScore)}/${w.preferred}` },
        { label: `Experience (${w.experience}%)`, pct: 100, value: `${w.experience}/${w.experience}` },
        { label: `Education (${w.education}%)`, pct: 100, value: `${w.education}/${w.education}` },
      ],
      matchedRequired, missingRequired, matchedPreferred, missingPreferred,
    };
  }

  function tierOf(score) {
    if (score >= 80) return { cls: "tier-high", label: "Strong match" };
    if (score >= 60) return { cls: "tier-mid", label: "Moderate match" };
    return { cls: "tier-low", label: "Weak match" };
  }

  /* ---------------- Users / recruiter approvals ---------------- */
  function findUser(email) { return db.users.find((u) => u.email.toLowerCase() === email.toLowerCase()); }
  function addUser(user) { db.users.push(user); save(db); return user; }
  function getRecruiterRequests() { return db.recruiterRequests; }
  function addRecruiterRequest(req) { db.recruiterRequests.unshift(req); save(db); return req; }
  function setRecruiterRequestStatus(email, status) {
    const req = db.recruiterRequests.find((r) => r.email === email);
    if (req) req.status = status;
    const user = findUser(email);
    if (user) user.status = status;
    save(db);
  }
  function getAuditLog() { return db.auditLog; }
  function addAuditEntry(entry) { db.auditLog.unshift(entry); save(db); }

  /* ---------------- Session ---------------- */
  function getSession() {
    try { return JSON.parse(localStorage.getItem(SESSION_KEY) || "null"); } catch (e) { return null; }
  }
  function setSession(session) {
    try { localStorage.setItem(SESSION_KEY, JSON.stringify(session)); } catch (e) { /* ignore */ }
  }
  function clearSession() {
    try { localStorage.removeItem(SESSION_KEY); } catch (e) { /* ignore */ }
  }
  // Makes standalone pages usable even without going through login first.
  function ensureSession(role) {
    let s = getSession();
    if (!s) {
      const defaults = {
        candidate: { name: "Mohamed Ahmed", email: "mohamed@example.com", role: "candidate" },
        recruiter: { name: "Smart Tech Company", email: "hr@smarttech.com", role: "recruiter" },
        admin: { name: "System Admin", email: "admin@smartats.com", role: "admin" },
      };
      s = defaults[role] || defaults.candidate;
      setSession(s);
    }
    return s;
  }

  /* ---------------- Navbar user render ---------------- */
  function renderUserNav(role) {
    const session = ensureSession(role);
    document.querySelectorAll("[data-user-name]").forEach((el) => { el.textContent = session.name; });
    return session;
  }

  window.SmartATS = window.SmartATS || {};
  Object.assign(window.SmartATS, {
    getJobs, getOpenJobs, getJob, addJob, closeJob,
    getApplications, getApplicationsForJob, getApplication, getApplicationsForCandidate, addApplication, setApplicationStage, addApplicationNote,
    STAGE_LABELS, STAGE_BADGE_CLASS, STAGE_ORDER,
    matchJob, tierOf, CANDIDATE_SKILLS,
    findUser, addUser, getRecruiterRequests, addRecruiterRequest, setRecruiterRequestStatus,
    getAuditLog, addAuditEntry,
    getSession, setSession, clearSession, ensureSession, renderUserNav,
  });
})();
