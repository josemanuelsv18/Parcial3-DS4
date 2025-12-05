(function(){
  const baseUrlInput = document.getElementById('baseUrl');
  const saveBaseUrlBtn = document.getElementById('saveBaseUrl');
  const entitySelect = document.getElementById('entity');
  const refreshBtn = document.getElementById('refresh');
  const statusSpan = document.getElementById('status');
  const tableHead = document.getElementById('tableHead');
  const tableBody = document.getElementById('tableBody');
  const formEl = document.getElementById('form');
  const createBtn = document.getElementById('createBtn');
  const updateBtn = document.getElementById('updateBtn');
  const deleteBtn = document.getElementById('deleteBtn');
  const resetBtn = document.getElementById('resetBtn');

  const DEFAULT_BASE_URL = 'http://localhost:5291'; // from launchSettings
  const API_PREFIX = '/api';

  let currentEntity = 'Workers';
  let selectedId = null;

  const ENTITIES = {
    Workers: {
      key: 'WorkerID',
      fields: [
        { name: 'WorkerID', label: 'WorkerID', type: 'number', readonly: true },
        { name: 'Username', label: 'Username', type: 'text' },
        // Do not show password in the list; mask in form
        { name: 'PasswordHash', label: 'Password', type: 'password', hideInTable: true },
        { name: 'FullName', label: 'Full Name', type: 'text' },
        { name: 'CreatedAt', label: 'CreatedAt', type: 'datetime-local', readonly: true },
        { name: 'LastLogin', label: 'LastLogin', type: 'datetime-local' },
      ],
    },
    Passports: {
      key: 'PassportID',
      fields: [
        { name: 'PassportID', label: 'PassportID', type: 'number', readonly: true },
        { name: 'PassportNumber', label: 'Passport Number', type: 'text' },
        { name: 'FirstName', label: 'First Name', type: 'text' },
        { name: 'LastName', label: 'Last Name', type: 'text' },
        { name: 'Nationality', label: 'Nationality', type: 'text' },
        { name: 'DateOfBirth', label: 'Date Of Birth', type: 'date' },
        { name: 'PlaceOfBirth', label: 'Place Of Birth', type: 'text' },
        { name: 'Gender', label: 'Gender', type: 'text' },
        { name: 'IssueDate', label: 'Issue Date', type: 'date' },
        { name: 'ExpiryDate', label: 'Expiry Date', type: 'date' },
        { name: 'Status', label: 'Status', type: 'text' },
        { name: 'CreatedAt', label: 'Created At', type: 'datetime-local', readonly: true },
      ],
    },
    Tramites: {
      key: 'TramiteID',
      fields: [
        { name: 'TramiteID', label: 'TramiteID', type: 'number', readonly: true },
        { name: 'PassportID', label: 'PassportID', type: 'number' },
        { name: 'WorkerID', label: 'WorkerID', type: 'number' },
        { name: 'TramiteType', label: 'Tramite Type', type: 'text' },
        { name: 'SolicitudDate', label: 'Solicitud Date', type: 'date' },
        { name: 'CompletionDate', label: 'Completion Date', type: 'date' },
        { name: 'Status', label: 'Status', type: 'text' },
        { name: 'Notes', label: 'Notes', type: 'textarea' },
      ],
    },
  };

  // Helpers to work with ASP.NET Core default camelCase JSON
  const toCamel = (s) => s ? s.charAt(0).toLowerCase() + s.slice(1) : s;
  const getProp = (obj, name) => obj[name] ?? obj[toCamel(name)] ?? undefined;
  const setProp = (obj, name, value) => { obj[name] = value; obj[toCamel(name)] = value; };

  function getBaseUrl(){
    return localStorage.getItem('apiBaseUrl') || DEFAULT_BASE_URL;
  }
  function setBaseUrl(url){
    localStorage.setItem('apiBaseUrl', url);
  }
  function setStatus(text){
    statusSpan.textContent = text;
    setTimeout(()=>{ statusSpan.textContent = ''; }, 3000);
  }

  function buildForm(){
    const meta = ENTITIES[currentEntity];
    formEl.innerHTML = '';
    meta.fields.forEach(f=>{
      const wrap = document.createElement('div');
      wrap.className = 'form-row';
      const label = document.createElement('label');
      label.textContent = f.label;
      label.htmlFor = f.name;
      let input;
      if (f.type === 'textarea') {
        input = document.createElement('textarea');
      } else {
        input = document.createElement('input');
        input.type = f.type;
      }
      input.id = f.name;
      input.name = f.name;
      if (f.readonly) input.readOnly = true;
      wrap.appendChild(label);
      wrap.appendChild(input);
      formEl.appendChild(wrap);
    });
    updateBtn.disabled = true;
    deleteBtn.disabled = true;
    selectedId = null;
  }

  function formatValueForDisplay(val){
    if (val == null) return '';
    if (typeof val === 'string') return val;
    if (typeof val === 'number') return String(val);
    if (typeof val === 'object' && 'toString' in val) return String(val);
    return JSON.stringify(val);
  }

  function valueFromInput(field){
    const el = document.getElementById(field.name);
    if (!el) return null;
    if (field.type === 'number') return el.value ? Number(el.value) : null;
    if (field.type === 'date' || field.type === 'datetime-local') return el.value ? el.value : null;
    return el.value;
  }

  function fillForm(obj){
    const meta = ENTITIES[currentEntity];
    meta.fields.forEach(f=>{
      const el = document.getElementById(f.name);
      if (!el) return;
      let v = getProp(obj, f.name);
      if (v == null) { el.value = ''; return; }
      if (f.type === 'date' || f.type === 'datetime-local') {
        // Try to normalize ISO date
        try {
          const d = new Date(v);
          if (f.type === 'date') {
            el.value = d.toISOString().slice(0,10);
          } else {
            el.value = d.toISOString().slice(0,16);
          }
        } catch {
          el.value = v;
        }
      } else {
        el.value = v;
      }
    });
    selectedId = getProp(obj, ENTITIES[currentEntity].key) || null;
    updateBtn.disabled = !selectedId;
    deleteBtn.disabled = !selectedId;
  }

  function buildTable(items){
    const meta = ENTITIES[currentEntity];
    // Head
    tableHead.innerHTML = '';
    const headRow = document.createElement('tr');
    meta.fields.forEach(f=>{
      if (f.hideInTable) return; // skip hidden fields like password
      const th = document.createElement('th'); th.textContent = f.label; headRow.appendChild(th);
    });
    const actTh = document.createElement('th'); actTh.textContent = 'Acciones'; headRow.appendChild(actTh);
    tableHead.appendChild(headRow);

    // Body
    tableBody.innerHTML = '';
    items.forEach(item => {
      const tr = document.createElement('tr');
      meta.fields.forEach(f=>{
        if (f.hideInTable) return; // skip hidden fields like password
        const td = document.createElement('td');
        td.textContent = formatValueForDisplay(getProp(item, f.name));
        tr.appendChild(td);
      });
      const tdAct = document.createElement('td');
      const selBtn = document.createElement('button'); selBtn.textContent = 'Seleccionar';
      selBtn.addEventListener('click', ()=> fillForm(item));
      tdAct.appendChild(selBtn);
      tr.appendChild(tdAct);
      tableBody.appendChild(tr);
    });
  }

  async function apiFetch(path, options={}){
    const base = getBaseUrl();
    const url = base.replace(/\/$/, '') + API_PREFIX + path;
    const resp = await fetch(url, {
      headers: { 'Content-Type': 'application/json' },
      ...options,
    });
    if (!resp.ok) {
      const text = await resp.text();
      throw new Error(`HTTP ${resp.status}: ${text}`);
    }
    const ct = resp.headers.get('content-type') || '';
    if (ct.includes('application/json')) return resp.json();
    return null;
  }

  async function loadList(){
    setStatus('Cargando...');
    try {
      const data = await apiFetch(`/${currentEntity}`);
      buildTable(Array.isArray(data) ? data : []);
      setStatus('Listo');
    } catch (e) {
      console.error(e);
      setStatus('Error al cargar: ' + e.message);
    }
  }

  function collectFormData(){
    const meta = ENTITIES[currentEntity];
    const obj = {};
    meta.fields.forEach(f=>{
      const v = valueFromInput(f);
      if (v === null || v === '') {
        // Skip readonly empty fields
        if (!f.readonly) setProp(obj, f.name, f.type === 'number' ? null : '');
      } else {
        setProp(obj, f.name, v);
      }
    });
    return obj;
  }

  async function createItem(){
    const obj = collectFormData();
    try {
      const created = await apiFetch(`/${currentEntity}`, {
        method: 'POST',
        body: JSON.stringify(obj),
      });
      setStatus('Creado con ID ' + created[ENTITIES[currentEntity].key]);
      fillForm(created);
      await loadList();
    } catch(e){ setStatus('Error al crear: ' + e.message); }
  }

  async function updateItem(){
    const key = ENTITIES[currentEntity].key;
    const id = selectedId;
    if (!id) { setStatus('Seleccione un registro primero'); return; }
    const obj = collectFormData();
    obj[key] = id; // ensure id matches route
    try {
      await apiFetch(`/${currentEntity}/${id}`, {
        method: 'PUT',
        body: JSON.stringify(obj),
      });
      setStatus('Actualizado');
      await loadList();
    } catch(e){ setStatus('Error al actualizar: ' + e.message); }
  }

  async function deleteItem(){
    const id = selectedId;
    if (!id) { setStatus('Seleccione un registro primero'); return; }
    try {
      await apiFetch(`/${currentEntity}/${id}`, { method: 'DELETE' });
      setStatus('Eliminado');
      resetForm();
      await loadList();
    } catch(e){ setStatus('Error al eliminar: ' + e.message); }
  }

  function resetForm(){
    formEl.reset();
    selectedId = null;
    updateBtn.disabled = true;
    deleteBtn.disabled = true;
  }

  // Events
  entitySelect.addEventListener('change', ()=>{
    currentEntity = entitySelect.value;
    buildForm();
    loadList();
  });
  refreshBtn.addEventListener('click', loadList);
  createBtn.addEventListener('click', createItem);
  updateBtn.addEventListener('click', updateItem);
  deleteBtn.addEventListener('click', deleteItem);
  resetBtn.addEventListener('click', resetForm);
  saveBaseUrlBtn.addEventListener('click', ()=>{
    const url = baseUrlInput.value.trim();
    if (!url) { setStatus('Ingrese una URL'); return; }
    setBaseUrl(url);
    setStatus('Base URL guardada');
  });

  // Init
  baseUrlInput.value = getBaseUrl();
  currentEntity = entitySelect.value;
  buildForm();
  loadList();
})();
