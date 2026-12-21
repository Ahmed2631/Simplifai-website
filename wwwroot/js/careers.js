(function () {
  'use strict';

  const configEl = document.getElementById('sf-careers-data');
  if (!configEl) return;

  let config = { webhookUrl: '', apiUrl: '/api/careers/apply', fallbackEmail: 'info@simplifaiit.com', fallbackWhatsApp: '+20 104 110 6646', selectedJobId: '', jobs: [] };
  try {
    config = Object.assign(config, JSON.parse(configEl.textContent || '{}'));
  } catch (err) {
    console.error('Failed to parse careers config:', err);
  }

  const GENERAL_QUESTIONS = [
    {
      name: 'expertise',
      label: 'Primary Area of Expertise',
      type: 'select',
      required: true,
      options: [
        'Odoo Functional Consulting',
        'Odoo Technical / Python / OWL',
        'ERPNext / Frappe',
        '.NET / Full-Stack Engineering',
        'AI Automation / Agents',
        'Project Management / QA',
        'Other'
      ]
    },
    {
      name: 'expertise_note',
      label: 'What kind of role or collaboration are you looking for?',
      type: 'textarea',
      required: false,
      placeholder: 'Tell us about your ideal role, domain focus, or availability...'
    }
  ];

  const MAX_CV_BYTES = 5 * 1024 * 1024;
  const ALLOWED_EXTS = ['.pdf', '.doc', '.docx'];

  const modal = document.getElementById('sf-apply-modal');
  const form = document.getElementById('sf-careers-form');
  const positionSelect = document.getElementById('sf-app-position');
  const modalTitle = document.getElementById('sf-apply-modal-title');
  const extraWrap = document.getElementById('sf-extra-questions-wrap');
  const extraBody = document.getElementById('sf-extra-questions-body');
  const cvInput = document.getElementById('sf-app-cv');
  const cvNameEl = document.getElementById('sf-app-cv-name');
  const statusEl = document.getElementById('sf-app-status');
  const submitBtn = document.getElementById('sf-app-submit');

  // Share Modal Elements
  const shareModal = document.getElementById('sf-share-modal');
  const shareModalTitle = document.getElementById('sf-share-modal-title');
  const shareModalSub = document.getElementById('sf-share-modal-sub');
  const shareUrlInput = document.getElementById('sf-share-url-input');
  const shareCopyBtn = document.getElementById('sf-share-copy-btn');
  const shareFeedback = document.getElementById('sf-share-feedback');
  let activeShare = { id: '', title: '', location: '', url: '', text: '' };

  // 1. Expand / Hide Job Details
  function expandJobCard(card) {
    if (!card) return;
    const details = card.querySelector('.sf-job-details');
    const btn = card.querySelector('.js-toggle-job');
    if (details && details.classList.contains('sf-hidden')) {
      details.classList.remove('sf-hidden');
      if (btn) {
        btn.setAttribute('aria-expanded', 'true');
        btn.textContent = btn.getAttribute('data-label-hide') || 'Hide Details';
      }
    }
  }

  document.querySelectorAll('.js-toggle-job').forEach(function (btn) {
    btn.addEventListener('click', function () {
      const card = btn.closest('.sf-job-card');
      if (!card) return;
      const details = card.querySelector('.sf-job-details');
      if (!details) return;
      const isHidden = details.classList.toggle('sf-hidden');
      btn.setAttribute('aria-expanded', String(!isHidden));
      btn.textContent = isHidden
        ? (btn.getAttribute('data-label-show') || 'View Details')
        : (btn.getAttribute('data-label-hide') || 'Hide Details');
    });
  });

  // 1b. Deep-Link Auto-Focus (?job=<id> or #job-<id>)
  (function focusSharedJob() {
    const params = new URLSearchParams(window.location.search);
    let targetId = params.get('job') || config.selectedJobId || '';
    if (!targetId && window.location.hash && window.location.hash.indexOf('#job-') === 0) {
      targetId = window.location.hash.slice(5);
    }
    if (!targetId) return;
    const card = document.getElementById('job-' + targetId);
    if (!card) return;
    expandJobCard(card);
    card.classList.add('sf-job-card--highlight');
    setTimeout(function () {
      card.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }, 150);
  })();

  // 1c. Share Job Modal Logic (WhatsApp, Facebook, Instagram, X, Copy Link)
  async function copyTextToClipboard(text) {
    if (navigator.clipboard && navigator.clipboard.writeText) {
      try {
        await navigator.clipboard.writeText(text);
        return true;
      } catch (e) { /* fallback below */ }
    }
    try {
      const ta = document.createElement('textarea');
      ta.value = text;
      ta.style.position = 'fixed';
      ta.style.left = '-9999px';
      document.body.appendChild(ta);
      ta.select();
      const copied = document.execCommand('copy');
      document.body.removeChild(ta);
      return copied;
    } catch (e) {
      return false;
    }
  }

  function showShareFeedback(msg) {
    if (!shareFeedback) return;
    if (!msg) {
      shareFeedback.classList.add('sf-hidden');
      shareFeedback.textContent = '';
      return;
    }
    shareFeedback.textContent = msg;
    shareFeedback.classList.remove('sf-hidden');
  }

  function openShareModal(jobId, jobTitle, jobLocation) {
    if (!shareModal) return;
    const directUrl = window.location.origin + '/careers?job=' + encodeURIComponent(jobId);
    const shareText = 'Check out this job opening at SimplifAi IT: ' + jobTitle + (jobLocation ? ' (' + jobLocation + ')' : '');
    activeShare = { id: jobId, title: jobTitle, location: jobLocation || '', url: directUrl, text: shareText };

    if (shareModalTitle) shareModalTitle.textContent = jobTitle;
    if (shareModalSub) shareModalSub.textContent = 'Share this opening with friends on WhatsApp, Facebook, Instagram, or X.';
    if (shareUrlInput) shareUrlInput.value = directUrl;
    showShareFeedback('');
    shareModal.classList.remove('sf-hidden');
    document.body.style.overflow = 'hidden';
  }

  function closeShareModal() {
    if (!shareModal) return;
    shareModal.classList.add('sf-hidden');
    document.body.style.overflow = '';
  }

  document.querySelectorAll('.js-open-share').forEach(function (btn) {
    btn.addEventListener('click', function () {
      openShareModal(
        btn.getAttribute('data-job-id') || '',
        btn.getAttribute('data-job-title') || 'SimplifAi IT Opening',
        btn.getAttribute('data-job-location') || ''
      );
    });
  });

  document.querySelectorAll('.js-close-share').forEach(function (el) {
    el.addEventListener('click', closeShareModal);
  });

  if (shareCopyBtn) {
    shareCopyBtn.addEventListener('click', async function () {
      const ok = await copyTextToClipboard(activeShare.url);
      showShareFeedback(ok ? 'Job link copied to clipboard!' : 'Please copy the link from the box above.');
    });
  }

  document.querySelectorAll('.js-share-channel').forEach(function (btn) {
    btn.addEventListener('click', async function () {
      const channel = btn.getAttribute('data-channel');
      const encUrl = encodeURIComponent(activeShare.url);
      const encText = encodeURIComponent(activeShare.text);

      if (channel === 'whatsapp') {
        const waUrl = 'https://wa.me/?text=' + encodeURIComponent(activeShare.text + '\n' + activeShare.url);
        window.open(waUrl, '_blank', 'noopener,noreferrer');
      } else if (channel === 'facebook') {
        const fbUrl = 'https://www.facebook.com/sharer/sharer.php?u=' + encUrl + '&quote=' + encText;
        window.open(fbUrl, '_blank', 'noopener,noreferrer');
      } else if (channel === 'x') {
        const xUrl = 'https://twitter.com/intent/tweet?text=' + encText + '&url=' + encUrl;
        window.open(xUrl, '_blank', 'noopener,noreferrer');
      } else if (channel === 'instagram') {
        const isMobile = /Android|iPhone|iPad|iPod/i.test(navigator.userAgent || '');
        if (isMobile && navigator.share) {
          try {
            await navigator.share({ title: activeShare.title, text: activeShare.text, url: activeShare.url });
            return;
          } catch (err) {
            if (err && err.name === 'AbortError') return;
          }
        }
        await copyTextToClipboard(activeShare.text + '\n' + activeShare.url);
        showShareFeedback('Job link & message copied! Paste it in your Instagram DM, Story, or Bio.');
        window.open('https://www.instagram.com/', '_blank', 'noopener,noreferrer');
      }
    });
  });

  // 2. Render Dynamic Per-Job Screening Questions
  function getQuestionsForPosition(posTitle) {
    if (!posTitle) return [];
    if (posTitle === 'General application') return GENERAL_QUESTIONS;
    const match = (config.jobs || []).find(function (j) {
      return j.title && j.title.toLowerCase() === posTitle.toLowerCase();
    });
    return (match && Array.isArray(match.questions)) ? match.questions : [];
  }

  function renderExtraQuestions(posTitle) {
    const questions = getQuestionsForPosition(posTitle);
    extraBody.innerHTML = '';

    if (!questions.length) {
      extraWrap.classList.add('sf-hidden');
      return;
    }

    extraWrap.classList.remove('sf-hidden');

    questions.forEach(function (q, idx) {
      const fieldName = 'q_' + (q.name || ('q' + idx));
      const fieldId = 'sf-dyn-' + fieldName;
      const wrapper = document.createElement('div');
      wrapper.className = 'sf-field';
      wrapper.setAttribute('data-q-label', q.label || fieldName);
      wrapper.setAttribute('data-q-name', fieldName);
      wrapper.setAttribute('data-q-type', q.type || 'text');
      wrapper.setAttribute('data-q-required', q.required ? 'true' : 'false');

      const labelEl = document.createElement('label');
      labelEl.className = 'sf-label';
      if (q.type !== 'checkbox') labelEl.setAttribute('for', fieldId);
      labelEl.textContent = q.label || fieldName;
      if (q.required) {
        const star = document.createElement('span');
        star.className = 'sf-req';
        star.textContent = ' *';
        labelEl.appendChild(star);
      }
      wrapper.appendChild(labelEl);

      if (q.type === 'select') {
        const sel = document.createElement('select');
        sel.className = 'sf-select';
        sel.id = fieldId;
        sel.name = fieldName;
        if (q.required) sel.required = true;

        const emptyOpt = document.createElement('option');
        emptyOpt.value = '';
        emptyOpt.textContent = '-- Select --';
        sel.appendChild(emptyOpt);

        (q.options || []).forEach(function (optVal) {
          const opt = document.createElement('option');
          opt.value = optVal;
          opt.textContent = optVal;
          sel.appendChild(opt);
        });
        wrapper.appendChild(sel);
      } else if (q.type === 'checkbox') {
        const group = document.createElement('div');
        group.className = 'sf-check-group';
        (q.options || []).forEach(function (optVal) {
          const pill = document.createElement('label');
          pill.className = 'sf-check-pill';
          const cb = document.createElement('input');
          cb.type = 'checkbox';
          cb.name = fieldName;
          cb.value = optVal;
          const span = document.createElement('span');
          span.textContent = optVal;
          pill.appendChild(cb);
          pill.appendChild(span);
          group.appendChild(pill);
        });
        wrapper.appendChild(group);
      } else if (q.type === 'textarea') {
        const ta = document.createElement('textarea');
        ta.className = 'sf-textarea';
        ta.id = fieldId;
        ta.name = fieldName;
        ta.rows = 3;
        if (q.placeholder) ta.placeholder = q.placeholder;
        if (q.required) ta.required = true;
        wrapper.appendChild(ta);
      } else {
        const inp = document.createElement('input');
        inp.className = 'sf-input';
        inp.type = 'text';
        inp.id = fieldId;
        inp.name = fieldName;
        if (q.placeholder) inp.placeholder = q.placeholder;
        if (q.required) inp.required = true;
        wrapper.appendChild(inp);
      }

      extraBody.appendChild(wrapper);
    });
  }

  // 3. Apply Modal Open / Close
  function setStatus(type, message) {
    if (!statusEl) return;
    if (!message) {
      statusEl.className = 'sf-app-status sf-hidden';
      statusEl.textContent = '';
      return;
    }
    statusEl.className = 'sf-app-status sf-app-status--' + type;
    statusEl.textContent = message;
  }

  function openModal(position) {
    if (!modal) return;
    setStatus('', '');
    if (positionSelect && position) {
      const exists = Array.from(positionSelect.options).some(function (o) { return o.value === position; });
      if (exists) {
        positionSelect.value = position;
      } else {
        positionSelect.value = 'General application';
      }
      renderExtraQuestions(positionSelect.value);
    }
    if (modalTitle) {
      modalTitle.textContent = position && position !== 'General application'
        ? 'Apply: ' + position
        : 'General Application';
    }
    modal.classList.remove('sf-hidden');
    document.body.style.overflow = 'hidden';
  }

  function closeModal() {
    if (!modal) return;
    modal.classList.add('sf-hidden');
    document.body.style.overflow = '';
  }

  document.querySelectorAll('.js-open-apply').forEach(function (btn) {
    btn.addEventListener('click', function () {
      openModal(btn.getAttribute('data-position') || 'General application');
    });
  });

  document.querySelectorAll('.js-close-apply').forEach(function (el) {
    el.addEventListener('click', closeModal);
  });

  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
      if (modal && !modal.classList.contains('sf-hidden')) closeModal();
      if (shareModal && !shareModal.classList.contains('sf-hidden')) closeShareModal();
    }
  });

  if (positionSelect) {
    positionSelect.addEventListener('change', function () {
      const val = positionSelect.value;
      renderExtraQuestions(val);
      if (modalTitle) {
        modalTitle.textContent = val && val !== 'General application'
          ? 'Apply: ' + val
          : 'Apply for a Role';
      }
    });
  }

  if (cvInput && cvNameEl) {
    cvInput.addEventListener('change', function () {
      const file = cvInput.files && cvInput.files[0];
      if (!file) {
        cvNameEl.textContent = 'No file selected yet (PDF, DOC, or DOCX up to 5 MB)';
        return;
      }
      const mb = (file.size / (1024 * 1024)).toFixed(2);
      cvNameEl.textContent = file.name + ' (' + mb + ' MB)';
    });
  }

  // 4. Helpers for CV base64 & payload building
  function readFileAsBase64(file) {
    return new Promise(function (resolve, reject) {
      const reader = new FileReader();
      reader.onload = function () {
        const raw = String(reader.result || '');
        const idx = raw.indexOf(',');
        resolve(idx >= 0 ? raw.slice(idx + 1) : raw);
      };
      reader.onerror = function () { reject(new Error('Could not read the selected CV file.')); };
      reader.readAsDataURL(file);
    });
  }

  function getCheckedValues(name) {
    return Array.from(form.querySelectorAll('input[name="' + name + '"]:checked')).map(function (el) {
      return el.value;
    });
  }

  // 5. Submit Handler (Dual Sync: Google Drive Shared Webhook + Dashboard API)
  if (form) {
    form.addEventListener('submit', async function (e) {
      e.preventDefault();
      setStatus('', '');

      const hp = document.getElementById('sf-app-hp');
      if (hp && hp.value.trim()) {
        return;
      }

      const name = (form.elements.name.value || '').trim();
      const email = (form.elements.email.value || '').trim();
      const phone = (form.elements.phone.value || '').trim();
      const city = (form.elements.city.value || '').trim();
      const position = (form.elements.position.value || '').trim();
      const empTypes = getCheckedValues('employment_types');
      const workModes = getCheckedValues('work_modes');
      const salaryAmount = (form.elements.salary_amount.value || '').trim();
      const salaryCurrency = (form.elements.salary_currency.value || '').trim();
      const salaryBasis = (form.elements.salary_basis.value || '').trim();
      const startDate = (form.elements.start_date.value || '').trim();
      const experienceYears = (form.elements.experience_years.value || '').trim();
      const currentRole = (form.elements.current_role.value || '').trim();
      const projects = (form.elements.projects.value || '').trim();
      const links = (form.elements.links.value || '').trim();
      const source = (form.elements.source.value || '').trim();
      const message = (form.elements.message.value || '').trim();
      const consent = !!(form.elements.consent && form.elements.consent.checked);
      const cvFile = cvInput && cvInput.files ? cvInput.files[0] : null;

      if (!name || !email || !phone || !city || !position || !salaryAmount || !startDate || !experienceYears) {
        setStatus('error', 'Please complete all required fields marked with *.');
        return;
      }

      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        setStatus('error', 'Please enter a valid email address.');
        return;
      }

      if (!empTypes.length) {
        setStatus('error', 'Please select at least one preferred employment type.');
        return;
      }

      if (!workModes.length) {
        setStatus('error', 'Please select at least one preferred work mode.');
        return;
      }

      const fields = {
        name: name,
        email: email,
        phone: phone,
        city: city,
        position: position,
        employment_types: empTypes.join(', '),
        work_modes: workModes.join(', '),
        salary_amount: salaryAmount,
        salary_currency: salaryCurrency,
        salary_basis: salaryBasis,
        start_date: startDate,
        experience_years: experienceYears,
        current_role: currentRole,
        projects: projects,
        links: links,
        source: source,
        message: message
      };

      const answers = [];
      const dynNodes = Array.from(extraBody.querySelectorAll('[data-q-name]'));
      for (let i = 0; i < dynNodes.length; i++) {
        const node = dynNodes[i];
        const qName = node.getAttribute('data-q-name');
        const qLabel = node.getAttribute('data-q-label');
        const qType = node.getAttribute('data-q-type');
        const qReq = node.getAttribute('data-q-required') === 'true';

        let val = '';
        if (qType === 'checkbox') {
          val = getCheckedValues(qName).join(', ');
        } else {
          const el = node.querySelector('[name="' + qName + '"]');
          val = el ? (el.value || '').trim() : '';
        }

        if (qReq && !val) {
          setStatus('error', 'Please answer the required question: ' + qLabel);
          return;
        }

        fields[qName] = val;
        if (val) {
          answers.push({ field: qName, question: qLabel, answer: val });
        }
      }

      if (!cvFile) {
        setStatus('error', 'Please upload your CV (PDF, DOC, or DOCX).');
        return;
      }

      const lowerName = cvFile.name.toLowerCase();
      const validExt = ALLOWED_EXTS.some(function (ext) { return lowerName.endsWith(ext); });
      if (!validExt) {
        setStatus('error', 'Unsupported CV format. Please upload a PDF, DOC, or DOCX file.');
        return;
      }

      if (cvFile.size > MAX_CV_BYTES) {
        setStatus('error', 'CV file exceeds the 5 MB limit. Please upload a smaller file.');
        return;
      }

      if (!consent) {
        setStatus('error', 'Please check the consent box before submitting.');
        return;
      }

      submitBtn.disabled = true;
      submitBtn.textContent = 'Submitting Application...';
      setStatus('info', 'Uploading your CV and submitting your application...');

      try {
        const base64 = await readFileAsBase64(cvFile);
        const submittedAt = new Date().toISOString();

        const summaryLines = [
          'Name: ' + name,
          'Email: ' + email,
          'Phone: ' + phone,
          'City: ' + city,
          'Position: ' + position,
          'Employment Types: ' + fields.employment_types,
          'Work Modes: ' + fields.work_modes,
          'Expected Salary: ' + salaryAmount + ' ' + salaryCurrency + ' (' + salaryBasis + ')',
          'Availability: ' + startDate,
          'Experience: ' + experienceYears
        ];
        if (currentRole) summaryLines.push('Current Role: ' + currentRole);
        if (projects) summaryLines.push('Projects: ' + projects);
        if (links) summaryLines.push('Links: ' + links);
        if (source) summaryLines.push('Source: ' + source);
        if (message) summaryLines.push('Message: ' + message);
        answers.forEach(function (a) {
          summaryLines.push(a.question + ': ' + a.answer);
        });

        const drivePayload = {
          fields: fields,
          answers: answers,
          summary: summaryLines.join('\n'),
          consent: true,
          submitted_at: submittedAt,
          source_page: window.location.href,
          cv: {
            name: cvFile.name,
            type: cvFile.type || 'application/octet-stream',
            base64: base64
          }
        };

        let driveSynced = false;
        if (config.webhookUrl) {
          try {
            const driveResp = await fetch(config.webhookUrl, {
              method: 'POST',
              headers: { 'Content-Type': 'text/plain;charset=utf-8' },
              body: JSON.stringify(drivePayload)
            });
            const driveText = await driveResp.text();
            if (driveResp.ok && driveText.indexOf('"ok":true') !== -1) {
              driveSynced = true;
            }
          } catch (driveErr) {
            console.warn('Google Drive webhook notice:', driveErr);
          }
        }

        let dashboardSaved = false;
        try {
          const apiPayload = Object.assign({}, drivePayload, { drive_synced: driveSynced });
          const apiResp = await fetch(config.apiUrl || '/api/careers/apply', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(apiPayload)
          });
          if (apiResp.ok) {
            const apiJson = await apiResp.json();
            dashboardSaved = !!(apiJson && apiJson.ok);
          }
        } catch (apiErr) {
          console.warn('Dashboard API notice:', apiErr);
        }

        if (driveSynced || dashboardSaved) {
          setStatus('success', 'Thank you, ' + name + '! Your application for ' + position + ' has been received. Our team will review your CV and get back to you.');
          form.reset();
          if (cvNameEl) cvNameEl.textContent = 'No file selected yet (PDF, DOC, or DOCX up to 5 MB)';
          renderExtraQuestions('');
        } else {
          setStatus('error', 'We could not submit your application right now. Please email your CV to ' + config.fallbackEmail + ' or reach us on WhatsApp (' + config.fallbackWhatsApp + ').');
        }
      } catch (err) {
        setStatus('error', (err && err.message) ? err.message : 'An error occurred while submitting your application.');
      } finally {
        submitBtn.disabled = false;
        submitBtn.textContent = 'Submit Application';
      }
    });
  }
})();
