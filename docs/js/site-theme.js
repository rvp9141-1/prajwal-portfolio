(() => {
  const body = document.body;
  const select = document.querySelector('.palette-select');
  const lightPalettes = new Set(['ice', 'arctic', 'sage', 'sandstone']);
  const chrome = {
    terminal:'#070a0f',graphite:'#101318',emerald:'#071713',teal:'#07191c',
    ocean:'#071827',cobalt:'#081a3a',royal:'#10183b','navy-gold':'#0b1830',
    slate:'#172033',ice:'#dcebf4',arctic:'#d8e9f8',steel:'#151d26',
    'carbon-orange':'#17120f',copper:'#21140f',amber:'#211a09',gold:'#1d190d',
    forest:'#09170e',olive:'#181b0d',sage:'#dde8da',sandstone:'#e8dfcf',
    charcoal:'#111315',monochrome:'#0d0e10',azure:'#071d32',turquoise:'#071c1d'
  };
  const apply = (palette) => {
    const selected = chrome[palette] ? palette : 'terminal';
    body.dataset.palette = selected;
    body.classList.toggle('normal-theme', !lightPalettes.has(selected));
    if (select) select.value = selected;
    document.querySelector('meta[name="theme-color"]')?.setAttribute('content', chrome[selected]);
    localStorage.setItem('prajwal-portfolio-palette-v4', selected);
  };
  apply(localStorage.getItem('prajwal-portfolio-palette-v4') || 'terminal');
  select?.addEventListener('change', () => apply(select.value));
})();
