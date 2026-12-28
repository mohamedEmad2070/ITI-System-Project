document.querySelectorAll('[data-toggle-password]').forEach(button => {
    button.addEventListener('click', () => {
        const input = document.getElementById(button.dataset.togglePassword);
        const show = input.type === 'password';
        input.type = show ? 'text' : 'password';
        button.textContent = show ? 'Hide' : 'Show';
        button.setAttribute('aria-pressed', show);
    });
});
document.querySelectorAll('[data-print]').forEach(b => b.addEventListener('click', () => print()));

const root = document.documentElement;
const remember = (key, value) => { try { localStorage.setItem(key, value); } catch { /* storage blocked */ } };

document.querySelectorAll('[data-theme-toggle]').forEach(b => b.addEventListener('click', () => {
    const theme = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
    root.setAttribute('data-bs-theme', theme);
    remember('theme', theme);
}));

document.querySelectorAll('[data-nav-toggle]').forEach(b => b.addEventListener('click', () => {
    remember('nav', root.classList.toggle('nav-collapsed') ? 'collapsed' : 'open');
}));

// Spinner while a normal form is being sent (the exam form handles itself)
document.addEventListener('submit', e => {
    if (!e.defaultPrevented && e.target.id !== 'exam') e.submitter?.classList.add('loading');
});
addEventListener('pageshow', () =>
    document.querySelectorAll('.loading').forEach(b => b.classList.remove('loading')));
