// Public, read-only status for development galleries. Never loaded by the player.
(() => {
  const panel = document.querySelector('[data-release-status]');
  const workflow = 'mortenbroesby/beyond-the-hills/actions/workflows/valley.yml';
  const live = document.createElement('a');
  live.href = 'https://beyond-the-hills.vercel.app/';
  const queue = document.createElement('a');
  queue.href = 'https://github.com/' + workflow;
  panel.replaceChildren(live, queue);

  async function read(url) {
    const response = await fetch(url, {cache: 'no-store', credentials: 'omit', signal: AbortSignal.timeout(10000)});
    if (!response.ok) throw new Error(response.status);
    return response.json();
  }

  async function refresh() {
    if (document.hidden) return;
    await Promise.all([
      read('https://mortenbroesby.github.io/beyond-the-hills/version.json')
        .then(({version}) => {
          const match = /^valley-(\d+)-[a-f0-9]{8}$/.exec(version);
          live.textContent = match ? 'Live v' + match[1] : 'Live unavailable';
        }).catch(() => { live.textContent = 'Live unavailable'; }),
      read('https://api.github.com/repos/' + workflow + '/runs?branch=main&event=push&per_page=100')
        .then(({workflow_runs: runs}) => {
          const active = runs.find(run => run.status === 'in_progress');
          const waiting = runs.find(run => ['queued', 'pending', 'waiting', 'requested'].includes(run.status));
          queue.textContent = [
            active ? 'Running v' + active.run_number : 'Idle',
            waiting ? 'Waiting v' + waiting.run_number : 'No wait'
          ].join(' · ');
        }).catch(() => { queue.textContent = 'Queue unavailable'; })
    ]);
  }

  live.textContent = 'Checking live version';
  queue.textContent = 'Checking queue';
  refresh();
  setInterval(refresh, 120000);
})();
