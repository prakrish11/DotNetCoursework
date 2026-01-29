window.analyticsCharts = (function(){
  let moodChart = null;
  let tagChart = null;

  function ensureCtx(canvas) {
    if (!canvas) return null;
    return canvas.getContext('2d');
  }

  function destroy(chart) {
    if (chart) {
      chart.destroy();
    }
  }

  function renderPie(canvas, labels, data, colors){
    const ctx = ensureCtx(canvas);
    if (!ctx) return;
    const isDark = document.body.classList.contains('theme-dark');
    const textColor = isDark ? '#e6e6e6' : '#333';
    destroy(moodChart);
    moodChart = new Chart(ctx, {
      type: 'pie',
      data: { labels: labels, datasets: [{ data: data, backgroundColor: colors }] },
      options: { responsive: true, plugins: { legend: { position: 'bottom', labels: { color: textColor } } } }
    });
  }

  function renderBar(canvas, labels, data, colors){
    const ctx = ensureCtx(canvas);
    if (!ctx) return;
    const isDark = document.body.classList.contains('theme-dark');
    const textColor = isDark ? '#e6e6e6' : '#333';
    const gridColor = isDark ? '#333' : 'rgba(0,0,0,0.1)';
    destroy(tagChart);
    tagChart = new Chart(ctx, {
      type: 'bar',
      data: { labels: labels, datasets: [{ data: data, backgroundColor: colors }] },
      options: { responsive: true, plugins: { legend: { display: false } }, scales: { x: { ticks: { color: textColor }, grid: { color: gridColor } }, y: { beginAtZero: true, ticks: { precision:0, color: textColor }, grid: { color: gridColor } } } }
    });
  }

  function dispose(){
    destroy(moodChart); moodChart = null;
    destroy(tagChart); tagChart = null;
  }

  return { renderPie, renderBar, dispose };
})();
