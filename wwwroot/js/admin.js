(function () {
  'use strict';

  const toastEl = document.getElementById('adm-toast');
  let toastTimer = null;

  function showToast(msg, isError) {
    if (!toastEl) return;
    toastEl.textContent = msg;
    toastEl.className = 'adm-toast' + (isError ? ' adm-toast--error' : '');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(function () {
      toastEl.classList.add('adm-hidden');
    }, 3200);
  }

  function escapeHtml(str) {
    return String(str || '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }

  // =========================================================================
  // 1. JOBS CRUD DASHBOARD
  // =========================================================================
  const jobModal = document.getElementById('adm-job-modal');
  const jobForm = document.getElementById('adm-job-form');
  const sectionsList = document.getElementById('adm-sections-list');
  const questionsList = document.getElementById('adm-questions-list');
  const jobSearch = document.getElementById('adm-job-search');

  if (jobSearch) {
    jobSearch.addEventListener('input', function () {
      const q = jobSearch.value.trim().toLowerCase();
      document.querySelectorAll('#adm-jobs-table tbody tr').forEach(function (tr) {
        const hay = tr.getAttribute('data-search') || '';
        tr.style.display = !q || hay.indexOf(q) !== -1 ? '' : 'none';
      });
    });
  }

  function addSectionRow(sec) {
    if (!sectionsList) return;
    const item = document.createElement('div');
    item.className = 'adm-builder-item js-sec-item';
    const titleVal = sec && sec.title ? sec.title : '';
    const itemsVal = sec && Array.isArray(sec.items) ? sec.items.join('\n') : '';

    item.innerHTML =
      '<div class="adm-builder-item__top">' +
      '<span>Section</span>' +
      '<button type="button" class="adm-btn adm-btn--danger adm-btn--xs js-remove-row">Remove</button>' +
      '</div>' +
      '<div class="adm-field" style="margin-bottom:10px;">' +
      '<label class="adm-label">Section Heading</label>' +
      '<input class="adm-input js-sec-title" type="text" placeholder="e.g., Responsibilities or Requirements" value="' + escapeHtml(titleVal) + '" />' +
      '</div>' +
      '<div class="adm-field" style="margin-bottom:0;">' +
      '<label class="adm-label">Bullet Items (one per line)</label>' +
      '<textarea class="adm-textarea js-sec-items" rows="3" placeholder="Enter each bullet point on a new line...">' + escapeHtml(itemsVal) + '</textarea>' +
      '</div>';

    item.querySelector('.js-remove-row').addEventListener('click', function () { item.remove(); });
    sectionsList.appendChild(item);
  }

  function addQuestionRow(q) {
    if (!questionsList) return;
    const item = document.createElement('div');
    item.className = 'adm-builder-item js-q-item';
    const nameVal = q && q.name ? q.name : '';
    const labelVal = q && q.label ? q.label : '';
    const typeVal = q && q.type ? q.type : 'text';
    const reqVal = !!(q && q.required);
    const optsVal = q && Array.isArray(q.options) ? q.options.join(', ') : '';

    item.innerHTML =
      '<div class="adm-builder-item__top">' +
      '<span>Screening Question</span>' +
      '<button type="button" class="adm-btn adm-btn--danger adm-btn--xs js-remove-row">Remove</button>' +
      '</div>' +
      '<div class="adm-grid-2">' +
      '<div class="adm-field" style="margin-bottom:10px;">' +
      '<label class="adm-label">Question Label</label>' +
      '<input class="adm-input js-q-label" type="text" placeholder="e.g., Odoo versions worked with" value="' + escapeHtml(labelVal) + '" />' +
      '</div>' +
      '<div class="adm-field" style="margin-bottom:10px;">' +
      '<label class="adm-label">Field Key (slug)</label>' +
      '<input class="adm-input js-q-name" type="text" placeholder="e.g., odoo_versions" value="' + escapeHtml(nameVal) + '" />' +
      '</div>' +
      '<div class="adm-field" style="margin-bottom:0;">' +
      '<label class="adm-label">Input Type</label>' +
      '<select class="adm-select js-q-type">' +
      '<option value="text"' + (typeVal === 'text' ? ' selected' : '') + '>Short Text</option>' +
      '<option value="textarea"' + (typeVal === 'textarea' ? ' selected' : '') + '>Long Text</option>' +
      '<option value="select"' + (typeVal === 'select' ? ' selected' : '') + '>Dropdown (Select)</option>' +
      '<option value="checkbox"' + (typeVal === 'checkbox' ? ' selected' : '') + '>Multi-Select Checkboxes</option>' +
      '</select>' +
      '</div>' +
      '<div class="adm-field" style="margin-bottom:0;">' +
      '<label class="adm-label">Options (comma-separated for Select/Checkbox)</label>' +
      '<input class="adm-input js-q-options" type="text" placeholder="e.g., v16, v17, v18" value="' + escapeHtml(optsVal) + '" />' +
      '</div>' +
      '</div>' +
      '<div style="margin-top:10px;">' +
      '<label class="adm-check-inline"><input type="checkbox" class="js-q-req"' + (reqVal ? ' checked' : '') + ' /><span>Required question</span></label>' +
      '</div>';

    item.querySelector('.js-remove-row').addEventListener('click', function () { item.remove(); });
    questionsList.appendChild(item);
  }

  function openJobModal(job) {
    if (!jobModal || !jobForm) return;
    document.getElementById('adm-job-modal-title').textContent = job ? 'Edit Job Offer' : 'New Job Offer';
    document.getElementById('job-id').value = job ? (job.id || '') : '';
    document.getElementById('job-title').value = job ? (job.title || '') : '';
    document.getElementById('job-dept').value = job ? (job.department || '') : '';
    document.getElementById('job-location').value = job ? (job.location || 'Cairo, Egypt') : 'Cairo, Egypt';
    document.getElementById('job-type').value = job ? (job.employmentType || 'Full-time / Part-time / Project-based') : 'Full-time / Part-time / Project-based';
    document.getElementById('job-summary').value = job ? (job.summary || '') : '';
    document.getElementById('job-order').value = job ? (job.displayOrder || 1) : 1;
    document.getElementById('job-active').checked = job ? !!job.isActive : true;

    sectionsList.innerHTML = '';
    questionsList.innerHTML = '';

    if (job && Array.isArray(job.sections) && job.sections.length) {
      job.sections.forEach(addSectionRow);
    } else if (!job) {
      addSectionRow({ title: 'Key Responsibilities', items: [] });
      addSectionRow({ title: 'Requirements', items: [] });
    }

    if (job && Array.isArray(job.questions) && job.questions.length) {
      job.questions.forEach(addQuestionRow);
    }

    jobModal.classList.remove('adm-hidden');
  }

  function closeJobModal() {
    if (jobModal) jobModal.classList.add('adm-hidden');
  }

  const addJobBtn = document.getElementById('adm-add-job-btn');
  if (addJobBtn) addJobBtn.addEventListener('click', function () { openJobModal(null); });

  const addSecBtn = document.getElementById('adm-add-section-btn');
  if (addSecBtn) addSecBtn.addEventListener('click', function () { addSectionRow(null); });

  const addQBtn = document.getElementById('adm-add-question-btn');
  if (addQBtn) addQBtn.addEventListener('click', function () { addQuestionRow(null); });

  document.querySelectorAll('.js-close-job-modal').forEach(function (el) {
    el.addEventListener('click', closeJobModal);
  });

  document.querySelectorAll('.js-edit-job').forEach(function (btn) {
    btn.addEventListener('click', async function () {
      const id = btn.getAttribute('data-job-id');
      try {
        const res = await fetch('/admin/admin/jobs/' + encodeURIComponent(id));
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Could not load job.');
        openJobModal(data.job);
      } catch (err) {
        showToast(err.message || 'Failed to load job details.', true);
      }
    });
  });

  document.querySelectorAll('.js-toggle-job').forEach(function (btn) {
    btn.addEventListener('click', async function () {
      const id = btn.getAttribute('data-job-id');
      try {
        const res = await fetch('/admin/admin/jobs/' + encodeURIComponent(id) + '/toggle', { method: 'POST' });
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Failed to toggle status.');
        window.location.reload();
      } catch (err) {
        showToast(err.message || 'Failed to update status.', true);
      }
    });
  });

  document.querySelectorAll('.js-delete-job').forEach(function (btn) {
    btn.addEventListener('click', async function () {
      const id = btn.getAttribute('data-job-id');
      const title = btn.getAttribute('data-job-title') || 'this job';
      if (!window.confirm('Delete "' + title + '" from Careers? This cannot be undone.')) return;
      try {
        const res = await fetch('/admin/admin/jobs/' + encodeURIComponent(id) + '/delete', { method: 'POST' });
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Failed to delete job.');
        window.location.reload();
      } catch (err) {
        showToast(err.message || 'Failed to delete job.', true);
      }
    });
  });

  if (jobForm) {
    jobForm.addEventListener('submit', async function (e) {
      e.preventDefault();
      const saveBtn = document.getElementById('adm-save-job-btn');

      const sections = [];
      sectionsList.querySelectorAll('.js-sec-item').forEach(function (node) {
        const title = (node.querySelector('.js-sec-title').value || '').trim();
        const rawItems = (node.querySelector('.js-sec-items').value || '').split(/\r?\n/).map(function (s) { return s.trim(); }).filter(Boolean);
        if (title || rawItems.length) {
          sections.push({ title: title || 'Details', items: rawItems });
        }
      });

      const questions = [];
      questionsList.querySelectorAll('.js-q-item').forEach(function (node, idx) {
        const label = (node.querySelector('.js-q-label').value || '').trim();
        let name = (node.querySelector('.js-q-name').value || '').trim();
        const type = node.querySelector('.js-q-type').value || 'text';
        const required = node.querySelector('.js-q-req').checked;
        const options = (node.querySelector('.js-q-options').value || '').split(',').map(function (s) { return s.trim(); }).filter(Boolean);
        if (label) {
          if (!name) name = 'q_' + (idx + 1);
          questions.push({ name: name, label: label, type: type, required: required, options: options });
        }
      });

      const payload = {
        id: document.getElementById('job-id').value.trim() || null,
        title: document.getElementById('job-title').value.trim(),
        department: document.getElementById('job-dept').value.trim(),
        location: document.getElementById('job-location').value.trim(),
        employmentType: document.getElementById('job-type').value.trim(),
        summary: document.getElementById('job-summary').value.trim(),
        displayOrder: parseInt(document.getElementById('job-order').value, 10) || 1,
        isActive: document.getElementById('job-active').checked,
        sections: sections,
        questions: questions
      };

      saveBtn.disabled = true;
      saveBtn.textContent = 'Saving...';

      try {
        const res = await fetch('/admin/admin/jobs/save', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(payload)
        });
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Could not save job.');
        window.location.reload();
      } catch (err) {
        showToast(err.message || 'Failed to save job.', true);
        saveBtn.disabled = false;
        saveBtn.textContent = 'Save Job Offer';
      }
    });
  }

  // =========================================================================
  // 2. RECEIVED APPLICATIONS PAGE
  // =========================================================================
  const appSearch = document.getElementById('adm-app-search');
  if (appSearch) {
    appSearch.addEventListener('input', function () {
      const q = appSearch.value.trim().toLowerCase();
      document.querySelectorAll('#adm-apps-table tbody tr').forEach(function (tr) {
        const hay = tr.getAttribute('data-search') || '';
        tr.style.display = !q || hay.indexOf(q) !== -1 ? '' : 'none';
      });
    });
  }

  document.querySelectorAll('.js-app-status').forEach(function (sel) {
    sel.addEventListener('change', async function () {
      const id = sel.getAttribute('data-app-id');
      const status = sel.value;
      try {
        const res = await fetch('/admin/admin/applications/' + encodeURIComponent(id) + '/status', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ status: status })
        });
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Status update failed.');
        showToast('Status updated to ' + data.status, false);
      } catch (err) {
        showToast(err.message || 'Failed to update status.', true);
      }
    });
  });

  document.querySelectorAll('.js-delete-app').forEach(function (btn) {
    btn.addEventListener('click', async function () {
      const id = btn.getAttribute('data-app-id');
      const name = btn.getAttribute('data-app-name') || 'this applicant';
      if (!window.confirm('Delete application from ' + name + '?')) return;
      try {
        const res = await fetch('/admin/admin/applications/' + encodeURIComponent(id) + '/delete', { method: 'POST' });
        const data = await res.json();
        if (!res.ok || !data.ok) throw new Error(data.message || 'Delete failed.');
        window.location.reload();
      } catch (err) {
        showToast(err.message || 'Failed to delete application.', true);
      }
    });
  });

  const appsDataEl = document.getElementById('adm-apps-data');
  const appModal = document.getElementById('adm-app-modal');
  const appModalBody = document.getElementById('adm-app-modal-body');
  const appModalCv = document.getElementById('adm-app-modal-cv');
  let appsMap = {};
  if (appsDataEl) {
    try { appsMap = JSON.parse(appsDataEl.textContent || '{}'); } catch (e) { appsMap = {}; }
  }

  function closeAppModal() {
    if (appModal) appModal.classList.add('adm-hidden');
  }

  document.querySelectorAll('.js-close-app-modal').forEach(function (el) {
    el.addEventListener('click', closeAppModal);
  });

  document.querySelectorAll('.js-view-app').forEach(function (btn) {
    btn.addEventListener('click', function () {
      const id = btn.getAttribute('data-app-id');
      const app = appsMap[id];
      if (!app || !appModal || !appModalBody) return;

      document.getElementById('adm-app-modal-title').textContent = app.fullName || 'Applicant';
      document.getElementById('adm-app-modal-sub').textContent = (app.position || '') + ' • ' + (app.email || '');

      const items = [
        ['Phone / WhatsApp', app.phone],
        ['City / Country', app.city],
        ['Employment Types', app.employmentTypes],
        ['Work Modes', app.workModes],
        ['Expected Salary', app.expectedSalary],
        ['Availability', app.startDate],
        ['Experience', app.experienceYears],
        ['Current / Last Role', app.currentRole],
        ['Links', app.links],
        ['Source', app.source],
        ['Google Drive Sync', app.driveSynced ? 'Synced to Shared Drive' : 'Saved Locally Only'],
        ['CV File', app.cvFileName || 'Not attached']
      ];

      let html = '<div class="adm-detail-grid">';
      items.forEach(function (pair) {
        if (!pair[1]) return;
        html += '<div class="adm-detail-box">' +
          '<div class="adm-detail-box__label">' + escapeHtml(pair[0]) + '</div>' +
          '<div class="adm-detail-box__val">' + escapeHtml(pair[1]) + '</div>' +
          '</div>';
      });
      html += '</div>';

      if (app.projects) {
        html += '<div class="adm-detail-box" style="margin-bottom:12px;">' +
          '<div class="adm-detail-box__label">Relevant Projects &amp; Achievements</div>' +
          '<div class="adm-detail-box__val">' + escapeHtml(app.projects) + '</div>' +
          '</div>';
      }

      if (app.message) {
        html += '<div class="adm-detail-box" style="margin-bottom:12px;">' +
          '<div class="adm-detail-box__label">Cover Note / Message</div>' +
          '<div class="adm-detail-box__val">' + escapeHtml(app.message) + '</div>' +
          '</div>';
      }

      if (Array.isArray(app.answers) && app.answers.length) {
        html += '<div class="adm-detail-box">' +
          '<div class="adm-detail-box__label">Role-Specific Screening Answers</div>';
        app.answers.forEach(function (ans) {
          html += '<div style="margin-top:8px;padding-top:8px;border-top:1px solid #e2e8f0;">' +
            '<div style="font-size:12.5px;font-weight:600;color:#111a40;">' + escapeHtml(ans.question || ans.field) + '</div>' +
            '<div class="adm-detail-box__val" style="margin-top:2px;">' + escapeHtml(ans.answer) + '</div>' +
            '</div>';
        });
        html += '</div>';
      }

      appModalBody.innerHTML = html;

      if (appModalCv) {
        if (app.cvStoredFileName) {
          appModalCv.href = '/admin/admin/applications/' + encodeURIComponent(app.id) + '/cv';
          appModalCv.classList.remove('adm-hidden');
        } else {
          appModalCv.classList.add('adm-hidden');
        }
      }

      appModal.classList.remove('adm-hidden');
    });
  });

  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
      closeJobModal();
      closeAppModal();
    }
  });
})();
