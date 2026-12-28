const form = document.getElementById('exam');
const token = form.querySelector('[name="__RequestVerificationToken"]').value;
const endsAt = Date.now() + Number(form.dataset.seconds) * 1000;
const questions = [...form.querySelectorAll('.question')];
const queues = {}, pending = {};
const modal = new bootstrap.Modal('#finishModal');

function refresh() {
    let done = 0;
    for (const q of questions) {
        const answered = !!q.querySelector('input:checked');
        done += answered;
        const link = document.querySelector(`[data-nav="${q.dataset.id}"]`);
        link.classList.toggle('done', answered);
        link.setAttribute('aria-label', `Question ${link.textContent.trim()}, ${answered ? 'answered' : 'not answered'}`);
    }
    document.getElementById('count').textContent = done;
    return questions.length - done;
}

function show(q, text, failed) {
    const box = q.querySelector('.save');
    box.textContent = text;
    box.classList.toggle('fail', failed);
    document.querySelector(`[data-nav="${q.dataset.id}"]`).classList.toggle('unsaved', failed);
    if (failed) {
        const retry = document.createElement('button');
        retry.type = 'button';
        retry.className = 'btn btn-link p-0 ms-2 align-baseline';
        retry.textContent = 'Retry';
        retry.onclick = () => save(q);
        box.append(retry);
    }
}

// One request at a time per question, so an older choice never overwrites a newer one
function save(q) {
    const id = q.dataset.id;
    pending[id] = (pending[id] || 0) + 1;
    show(q, 'Saving…', false);
    queues[id] = (queues[id] || Promise.resolve()).then(async () => {
        let ok = false;
        try {
            const body = new URLSearchParams({
                questionId: id,
                choiceId: q.querySelector('input:checked').value,
                __RequestVerificationToken: token
            });
            const response = await fetch(form.dataset.saveUrl, { method: 'POST', body });
            ok = response.ok && !response.redirected;
        } catch { /* no connection */ }
        if (--pending[id] === 0) show(q, ok ? 'Saved' : 'Not saved.', !ok);
    });
}

form.addEventListener('change', e => { refresh(); save(e.target.closest('.question')); });

form.addEventListener('submit', e => {
    e.preventDefault();
    const left = refresh();
    document.getElementById('unanswered').textContent = left === 0
        ? 'You answered every question.'
        : `${left} ${left === 1 ? 'question is' : 'questions are'} unanswered.`;
    modal.show();
});

document.getElementById('confirmFinish').addEventListener('click', e => {
    e.target.disabled = true;
    form.submit();
});

document.querySelectorAll('[data-nav]').forEach(a => a.addEventListener('click', () => {
    bootstrap.Collapse.getInstance('#sheet')?.hide();
}));

let warned = Infinity;
function tick() {
    const left = Math.max(0, Math.round((endsAt - Date.now()) / 1000));
    const timer = document.getElementById('timer');
    timer.textContent = Math.floor(left / 60) + ':' + String(left % 60).padStart(2, '0');
    const limit = left <= 60 ? 60 : left <= 300 ? 300 : Infinity;
    if (limit < warned) {
        warned = limit;
        timer.className = 'timer ' + (limit === 60 ? 'fail' : 'warn');
        const text = limit === 60 ? 'Less than 1 minute left.' : 'Less than 5 minutes left.';
        document.getElementById('warning').textContent = text;
    }
    if (left === 0) form.submit();   // no confirm when time is over
    else setTimeout(tick, 1000);
}
refresh();
tick();
