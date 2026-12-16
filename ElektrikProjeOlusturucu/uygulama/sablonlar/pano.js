// Elektrik Proje Oluşturucu — pano yerleşimi: montaj plakası (ölçülü blok çizim), pano görseli, kapak görünüşü, DXF.
// sema.html'den sonra yüklenir ve şemanın hesapladığı verileri kullanır:
//   D (proje, D.pano), M (antet), KLR (klemens planı), REG / PREV.REG (şemada kullanılan klemensler).
// Kip: sema.html?pano=yerlesim | gorsel | png | kapakpng | dxf | onizle (ya da sayfadaki PANO_MOD değişkeni). Kip yoksa hiçbir şey yapmaz.
// Ölçüler mm; montaj plakası sol üst köşe orijin, y aşağı doğru artar. Cihazlar raylara tablo sırasıyla soldan dizilir (sağa yaslananlar sağdan).
(function () {
  const KIP = new URLSearchParams(location.search).get('pano') || (typeof PANO_MOD !== 'undefined' ? PANO_MOD : '');
  if (!KIP) return;

  const glob = f => { try { return f(); } catch (e) { return undefined; } };
  const S_ = v => v == null ? '' : String(v);
  const A_ = v => Array.isArray(v) ? v : [];
  const bool = v => v === true || v === 'true' || v === '1';
  const sayi = (v, d) => { const m = S_(v).match(/-?\d+(?:[.,]\d+)?/); return m ? parseFloat(m[0].replace(',', '.')) : d; };
  const yaz = v => String(+(+v).toFixed(1)).replace('.', ',');
  const kes = (s, n) => { s = S_(s); return s.length > n ? s.slice(0, n - 1) + '…' : s; };
  const escH = s => S_(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');

  const DATA = glob(() => D) || {};
  const PJ = DATA.pano || {};
  const META = glob(() => M) || DATA.meta || {};
  const TSLK = META.durum === 'TASLAK';
  const KLRALL = glob(() => KLR.left.concat(KLR.right).filter(r => !r.__group)) || [];
  const REGKL = glob(() => (PREV && PREV.REG && PREV.REG.kl) || REG.kl) || {};
  const DCS_ = glob(() => DCS) || '-X2', PLS_ = glob(() => PLS) || '-X3';
  const NETN = A_(DATA.network).length;
  const LOGO_ = typeof LOGO !== 'undefined' ? LOGO : null;

  // ---------- pano, plaka, kanal ----------
  const PW = sayi(PJ.gen, 800), PH = sayi(PJ.yuk, 600), PDp = sayi(PJ.der, 300);
  const CIFTK = PJ.kapak !== 'tek';
  const PANOAD = S_(PJ.ad) || ('Pano ' + PW + ' × ' + PH + ' × ' + PDp);
  const KAPAKYAZI = (S_(PJ.kapakMalzeme) || 'sac') + ', ' + (CIFTK ? 'çift kapak' : 'tek kapak');
  const PL = { w: sayi(PJ.plakaGen, PW - 50), h: sayi(PJ.plakaYuk, PH - 70), useful: sayi(PJ.faydali, 0), ad: S_(PJ.plakaAd) };
  const km = S_(PJ.kanal || '40x60').match(/(\d+(?:[.,]\d+)?)\s*[x×*]\s*(\d+(?:[.,]\d+)?)/);
  const DW = km ? sayi(km[1], 40) : sayi(PJ.kanal, 40);
  const KANALAD = km ? yaz(sayi(km[1])) + '×' + yaz(sayi(km[2])) : yaz(DW);
  const KENAR = 20, RAIL_X0 = KENAR + DW + 5, RAIL_X1 = PL.w - KENAR - DW - 5;
  const UST = PJ.kabloGirisi !== 'alt';
  const DELIK = (PL.w >= 500 ? [25, PL.w / 2, PL.w - 25] : [25, PL.w - 25]).reduce((a, x) => a.concat([[x, 15], [x, PL.h - 15]]), []);
  const OTO = bool(PJ.otoYerlesim);

  // ---------- cihazlar ----------
  const TURAD = {
    klemens: 'klemens', kacakAkim: 'kaçak akım', sigorta: 'sigorta', motorKoruma: 'motor koruma', kontaktor: 'kontaktör', gucKaynagi: 'güç kaynağı',
    priz: 'priz', plc: 'PLC', modul: 'PLC modülü', guvenlikRolesi: 'güvenlik rölesi', role: 'röle', switch: 'Ethernet switch', surucu: 'sürücü',
    anaSalter: 'ana şalter', yedek: 'yedek yer', diger: 'cihaz'
  };
  const SINIF = { klemens: 'trm', kacakAkim: 'pw', sigorta: 'pw', motorKoruma: 'pw', kontaktor: 'pw', gucKaynagi: 'pw', priz: 'pw', surucu: 'pw', anaSalter: 'pw',
    plc: 'ctl', modul: 'ctl', role: 'ctl', guvenlikRolesi: 'saf', switch: 'net', yedek: 'res', diger: 'oth' };
  const VARS = { sigorta: [18, 90, 70], kacakAkim: [36, 90, 70], motorKoruma: [45, 97, 97], kontaktor: [45, 85, 97], gucKaynagi: [40, 125, 115], priz: [45, 80, 60],
    plc: [100, 100, 80], modul: [40, 100, 80], guvenlikRolesi: [22.5, 100, 120], role: [16, 80, 70], switch: [40, 115, 80], surucu: [60, 150, 150],
    anaSalter: [90, 90, 80], yedek: [60, 90, 0], diger: [45, 90, 70] };
  const KLEMENS_W = 5.2, KLEMENS_UC = 12;
  const KLH = { tek: { h: 48.5, d: 35.5 }, cift: { h: 69.7, d: 51.7 } };
  const dogal = (a, b) => String(a).localeCompare(String(b), 'tr', { numeric: true });

  // Klemens şeridi: şemanın klemens planındaki satırlar + şemada kullanılan ama planda olmayan klemensler (ör. -X1:PE) + istenirse yedekler.
  function klemensler(r) {
    const seri = S_(r.bmk).trim();
    const ciftVars = r.kat === 'cift';
    const et = S_(r.etiketler).split(',').map(s => s.trim()).filter(Boolean);
    let t = [];
    const etk = x => x.sig && x.sig !== '—' ? S_(x.sig) : (seri === DCS_ && /V|PE/.test(S_(x.pot)) ? S_(x.pot).replace(/\s/g, '') : S_(x.no));
    if (et.length) {
      et.forEach(e => {
        const p = e.split('/').map(s => s.trim());
        t.push(ciftVars ? { cift: true, ust: { lbl: p[0], pot: p[0] }, alt: { lbl: p[1] || p[0], pot: p[1] || p[0] } } : { cift: false, tek: { lbl: e, pot: e } });
      });
    } else {
      const nolar = new Set();
      KLRALL.filter(x => x.seri === seri).forEach(x => {
        nolar.add(S_(x.no));
        const o = { lbl: etk(x), pot: S_(x.pot || x.tel || x.no), bos: !!x.bos || S_(x.dis) === 'yedek' };
        if (x.kat === 'üst') t.push({ cift: true, ust: o });
        else if (x.kat === 'alt') { const s = t[t.length - 1]; if (s && s.cift && s.ust && !s.alt) s.alt = o; else t.push({ cift: true, alt: o }); }
        else t.push({ cift: false, tek: o });
      });
      const ek = Object.keys(REGKL).filter(k => k.indexOf(seri + ':') === 0).map(k => k.slice(seri.length + 1)).filter(n => !nolar.has(n)).sort(dogal);
      if (ciftVars && !t.some(x => !x.cift)) for (let i = 0; i < ek.length; i += 2) t.push({ cift: true, ust: { lbl: ek[i], pot: ek[i] }, alt: ek[i + 1] != null ? { lbl: ek[i + 1], pot: ek[i + 1] } : { lbl: 'yedek', bos: true } });
      else ek.forEach(n => t.push({ cift: false, tek: { lbl: n, pot: n } }));
    }
    const n = Math.round(sayi(r.adet, 0));
    while (t.length < Math.max(n, 1)) t.push(ciftVars ? { cift: true, ust: { lbl: 'yedek', bos: true }, alt: { lbl: 'yedek', bos: true } } : { cift: false, tek: { lbl: 'yedek', bos: true } });
    return t;
  }
  function klRenk(t) {
    const o = t.tek || t.ust || t.alt || {};
    const s = S_(o.pot) + ' ' + S_(o.lbl);
    if (/(^|\s)PE\d*(\s|$)/i.test(s)) return 'pe';
    // potansiyelde renk adı yazıyorsa o renk: "L (kırmızı)", "N (mavi)"
    if (/kırmızı|kirmizi/i.test(S_(o.pot))) return 'kirmizi';
    if (/siyah/i.test(S_(o.pot))) return 'siyah';
    if (/mavi/i.test(S_(o.pot))) return 'mavi';
    if (/^N\d*$/i.test(S_(o.lbl)) || /^N(\s|$)/.test(S_(o.pot))) return 'mavi';
    if (/^L\d*'?$/i.test(S_(o.lbl))) return 'siyah';
    return 'gri';
  }

  const ROWS = A_(PJ.yerlesim).filter(r => r && (S_(r.bmk) || S_(r.tip) || S_(r.tur)));
  const items = ROWS.map((r, i) => {
    const tur = TURAD[r.tur] ? r.tur : 'diger';
    const it = { i, bmk: S_(r.bmk).trim(), tur, marka: S_(r.marka).trim(), tip: S_(r.tip).trim(), not: S_(r.not), kontrol: bool(r.kontrol), sag: bool(r.sag),
      bosluk: Math.max(0, sayi(r.bosluk, 0)), ray: Math.max(1, Math.round(sayi(r.ray, 1))), c: SINIF[tur] || 'oth', yedek: tur === 'yedek' };
    if (tur === 'klemens') {
      it.kl = klemensler(r);
      it.klemens = it.kl.length;
      it.w = it.klemens * KLEMENS_W + KLEMENS_UC;
      it.h = Math.max.apply(null, it.kl.map(t => t.cift ? KLH.cift.h : KLH.tek.h));
      it.d = Math.max.apply(null, it.kl.map(t => t.cift ? KLH.cift.d : KLH.tek.d));
    } else {
      const v = VARS[tur] || VARS.diger;
      it.w = sayi(r.gen, v[0]); it.h = sayi(r.yuk, v[1]); it.d = sayi(r.der, v[2]);
    }
    return it;
  });

  // ---------- raylar ve kanallar ----------
  const rails = Array.from(new Set(items.map(i => i.ray))).sort((a, b) => a - b).map((no, ri) => ({ no, ri, items: items.filter(i => i.ray === no) }));
  rails.forEach(r => r.items.forEach(i => { i.rail = r; }));
  const moduler = it => !!it && (it.tur === 'sigorta' || it.tur === 'kacakAkim');
  rails.forEach(r => {
    let sx = RAIL_X1 - 7;
    r.items.filter(i => i.sag).reverse().forEach(i => { sx -= i.bosluk; sx -= i.w; i.x = sx; sx -= 3; });
    r.sagSinir = r.items.some(i => i.sag) ? sx + 3 : RAIL_X1 - 7;
    let x = RAIL_X0 + 7, onceki = null;
    r.items.filter(i => !i.sag).forEach(i => { if (onceki) x += moduler(onceki) && moduler(i) ? 0 : 3; x += i.bosluk; i.x = x; x += i.w; onceki = i; });
    r.bitis = x;
    r.tasma = Math.max(0, r.bitis + (r.items.some(i => i.sag) ? 3 : 0) - r.sagSinir);
  });
  rails.forEach(r => { r.hmin = Math.max.apply(null, [35].concat(r.items.map(i => i.h))); });
  const GEREKEN = 2 * KENAR + (rails.length + 1) * DW + rails.reduce((a, r) => a + r.hmin, 0);
  const ARTAN = PL.h - GEREKEN;
  const EK = rails.length && ARTAN > 0 ? ARTAN / rails.length : 0;
  const ducts = [];
  let yAlt;
  {
    let y = KENAR, kno = 1;
    ducts.push({ x: KENAR, y, w: PL.w - 2 * KENAR, h: DW, ad: 'K' + kno++ }); y += DW;
    rails.forEach(r => {
      r.ustKanal = y; const zh = r.hmin + EK; r.y = +(y + zh / 2).toFixed(1); y += zh; r.altKanal = y;
      ducts.push({ x: KENAR, y: +y.toFixed(1), w: PL.w - 2 * KENAR, h: DW, ad: 'K' + kno++ }); y += DW;
    });
    if (!rails.length) { ducts.push({ x: KENAR, y: PL.h - KENAR - DW, w: PL.w - 2 * KENAR, h: DW, ad: 'K' + kno++ }); y = PL.h - KENAR; }
    yAlt = +y.toFixed(1);
    ducts.push({ x: KENAR, y: KENAR, w: DW, h: yAlt - KENAR, ad: 'K' + kno++ }, { x: PL.w - KENAR - DW, y: KENAR, w: DW, h: yAlt - KENAR, ad: 'K' + kno++ });
  }
  items.forEach(i => { i.y = i.rail.y - i.h / 2; });
  const placed = items;
  const DIKEY = [];
  ducts.filter(d => d.w > d.h).forEach(d => { DIKEY.push([d.y, d.ad]); DIKEY.push([+(d.y + d.h).toFixed(1), '']); });
  rails.forEach((r, i) => DIKEY.push([r.y, 'R' + (i + 1)]));
  DIKEY.sort((a, b) => a[0] - b[0]);

  // ---------- kapak elemanları ----------
  const KAPAK = A_(PJ.kapakElemanlari).filter(e => e && (S_(e.tur) || S_(e.bmk) || S_(e.tip))).map(e => ({
    bmk: S_(e.bmk).trim(), tur: S_(e.tur) || 'diger', tip: S_(e.tip), kapak: S_(e.kapak), cx: sayi(e.x, PW / 2), cy: sayi(e.y, PH / 2),
    w: sayi(e.gen, 60), h: sayi(e.yuk, 60), kesim: S_(e.kesim), kontrol: bool(e.kontrol), not: S_(e.not)
  }));
  const kesimOf = e => {
    let m = e.kesim.match(/Ø\s*(\d+(?:[.,]\d+)?)/);
    if (m) return { cap: sayi(m[1]) };
    m = e.kesim.match(/(\d+(?:[.,]\d+)?)\s*[×x]\s*(\d+(?:[.,]\d+)?)/);
    return m ? { w: sayi(m[1]), h: sayi(m[2]) } : null;
  };
  const KAPAKLAR = CIFTK ? [[3, PW / 2 - 5], [PW / 2 + 2, PW / 2 - 5]] : [[3, PW - 6]];

  // ---------- notlar ----------
  const NOTLAR = A_(PJ.notlar).map(S_).filter(Boolean);
  const OTONOT = [];
  if (OTO) OTONOT.push('Yerleşim projeden otomatik yapıldı (Pano yerleşimi tablosu boş).');
  if (ARTAN < 0) OTONOT.push('Raylar plakaya sığmıyor: ' + Math.ceil(-ARTAN) + ' mm eksik.');
  rails.forEach((r, i) => { if (r.tasma > .5) OTONOT.push('Ray ' + (i + 1) + ' taşıyor: ' + Math.ceil(r.tasma) + ' mm.'); });
  const nKontrol = placed.filter(p => p.kontrol).length;
  if (nKontrol) OTONOT.push('Kırmızı ölçüler varsayılan: ' + nKontrol + ' cihaz veri sayfasından doğrulanacak.');

  // ---------- temel çizim ----------
  function L(x1, y1, x2, y2, c) { return `<line x1="${+(+x1).toFixed(2)}" y1="${+(+y1).toFixed(2)}" x2="${+(+x2).toFixed(2)}" y2="${+(+y2).toFixed(2)}" class="${c || 'w'}"/>`; }
  function R(x, y, w, h, c, rx) { return `<rect x="${+(+x).toFixed(2)}" y="${+(+y).toFixed(2)}" width="${+(+w).toFixed(2)}" height="${+(+h).toFixed(2)}" rx="${rx || 0}" class="${c || 't'}"/>`; }
  function T(x, y, s, o) {
    o = o || {}; s = S_(s);
    if (s === '') return '';
    const sz = o.s || 2.5, a = o.a || 'start', fw = o.b ? 'bold' : 'normal';
    const rot = o.r ? ` transform="rotate(${o.r} ${+(+x).toFixed(2)} ${+(+y).toFixed(2)})"` : '';
    const cl = o.c ? ` class="${o.c}"` : '', fill = o.f ? ` fill="${o.f}"` : '';
    return `<text x="${+(+x).toFixed(2)}" y="${+(+y).toFixed(2)}" font-size="${sz}" text-anchor="${a}" font-weight="${fw}"${fill}${cl}${rot}>${escH(s)}</text>`;
  }
  function RF(x, y, w, h, fill, stroke, sw, rx, extra) {
    return `<rect x="${(+x).toFixed(2)}" y="${(+y).toFixed(2)}" width="${Math.max(0, +w).toFixed(2)}" height="${Math.max(0, +h).toFixed(2)}" rx="${rx || 0}" fill="${fill}"${stroke ? ` stroke="${stroke}" stroke-width="${sw || .25}"` : ''}${extra || ''}/>`;
  }
  function frame(n, N, title, sub) {
    let s = `<rect x="10" y="262" width="405" height="30" fill="#fff"/>` + R(10, 5, 405, 287, 'w') + L(10, 10, 415, 10, 't');
    for (let i = 0; i < 10; i++) { const x = 10 + i * 40.5; if (i) s += L(x, 5, x, 10, 't'); s += T(x + 20.25, 8.9, String(i), { s: 3, a: 'middle' }); }
    const y0 = 262;
    s += L(10, y0, 415, y0, 'w');
    [70, 135, 300, 345, 380].forEach(x => { s += L(x, y0, x, 292, 't'); });
    s += T(12, 265.6, 'Firma', { s: 1.8, c: 'xr' });
    if (LOGO_) { const lw = 54, lh = lw * LOGO_.h / LOGO_.w; s += `<image href="${LOGO_.src}" x="${40 - lw / 2}" y="${(278.5 - lh / 2).toFixed(2)}" width="${lw}" height="${lh.toFixed(2)}" preserveAspectRatio="xMidYMid meet"/>`; }
    else s += T(40, 279, 'FİRMA / LOGO', { s: 3.2, a: 'middle', c: 'xr' });
    [['Tarih', META.tarih], ['Hazırlayan', META.hazirlayan], ['Kontrol', META.kontrol], ['Onay', META.onay]].forEach((l, i) => {
      const yy = y0 + i * 7.5;
      if (i) s += L(70, yy, 135, yy, 't');
      s += T(72, yy + 2.6, l[0], { s: 1.7, c: 'xr' });
      if (l[1]) s += T(102.5, yy + 6, l[1], { s: 2.4, a: 'middle' });
    });
    s += T(137, 265.6, 'Proje', { s: 1.8, c: 'xr' }) + T(137, 271.4, kes(META.proje, 70), { s: 3.4, b: true });
    s += T(137, 276.6, S_(META.projeNo) + '  ·  Pano yerleşimi', { s: 2.4 });
    s += L(135, 279, 300, 279, 't') + T(137, 285.6, kes(title, 70), { s: 3.6, b: true });
    if (sub) s += T(137, 290.2, kes(sub, 125), { s: 2.1, c: 'xr' });
    s += T(302, 265.6, 'Tesis / Yer', { s: 1.8, c: 'xr' }) + T(322.5, 274, META.tesis, { s: 3.4, a: 'middle', b: true }) + T(322.5, 282, '+PANO', { s: 3.0, a: 'middle' });
    s += T(347, 265.6, 'Revizyon', { s: 1.8, c: 'xr' }) + T(362.5, 274.5, META.rev, { s: 4, a: 'middle', b: true }) + T(362.5, 281, META.durum, { s: 2.6, a: 'middle', b: true, c: TSLK ? 'kt' : '' }) + (TSLK ? T(362.5, 285.4, 'sahada doğrulanmadı', { s: 1.6, a: 'middle', c: 'kt' }) : '');
    s += T(382, 265.6, 'Sayfa', { s: 1.8, c: 'xr' }) + T(397.5, 280, String(n), { s: 8, a: 'middle', b: true }) + T(397.5, 288, '/ ' + N, { s: 2.6, a: 'middle' });
    return s;
  }
  // ölçek: plaka çizim alanına sığan en büyük standart ölçek (1:k)
  const OLCEKLER = [1, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10, 12.5, 15, 20, 25];
  const olcek = (w, h, aw, ah) => OLCEKLER.find(k => w / k <= aw + .01 && h / k <= ah + .01) || 25;
  const kYaz = k => '1:' + String(k).replace('.', ',');
  function dimH(x1, x2, y, txt, up) {
    let s = L(x1, y, x2, y, 'dim') + L(x1, y - 1.5, x1, y + 1.5, 'dim') + L(x2, y - 1.5, x2, y + 1.5, 'dim');
    s += `<polygon points="${x1},${y} ${x1 + 1.6},${y - .6} ${x1 + 1.6},${y + .6}" fill="#374151"/><polygon points="${x2},${y} ${x2 - 1.6},${y - .6} ${x2 - 1.6},${y + .6}" fill="#374151"/>`;
    return s + T((x1 + x2) / 2, up ? y - 1 : y + 3, txt, { s: 2.1, a: 'middle' });
  }
  function dimV(y1, y2, x, txt) {
    let s = L(x, y1, x, y2, 'dim') + L(x - 1.5, y1, x + 1.5, y1, 'dim') + L(x - 1.5, y2, x + 1.5, y2, 'dim');
    s += `<polygon points="${x},${y1} ${x - .6},${y1 + 1.6} ${x + .6},${y1 + 1.6}" fill="#374151"/><polygon points="${x},${y2} ${x - .6},${y2 - 1.6} ${x + .6},${y2 - 1.6}" fill="#374151"/>`;
    return s + T(x - 1.2, (y1 + y2) / 2, txt, { s: 2.1, a: 'middle', r: -90 });
  }
  function cihazTip(p) {
    if (p.tur === 'klemens') {
      const nc = p.kl.filter(t => t.cift).length, nt = p.klemens - nc;
      return [nc ? nc + ' çift katlı' : '', nt ? nt + ' tekli' : ''].filter(Boolean).join(' + ') + (p.tip ? ' ' + (p.marka && p.tip.toLowerCase().indexOf(p.marka.toLowerCase()) < 0 ? p.marka + ' ' : '') + p.tip : '');
    }
    const m = p.marka && p.tip.toLowerCase().indexOf(p.marka.toLowerCase().split(' ')[0]) < 0 ? p.marka + ' ' : '';
    return (m + p.tip).trim() || TURAD[p.tur];
  }
  const olcuYazi = p => yaz(p.w) + ' × ' + yaz(p.h) + ' × ' + (p.d ? yaz(p.d) : '—');
  const kapakDisi = () => KAPAK.filter(e => e.tur !== 'kilit' && e.tur !== 'etiket');
  const kapakSatir = e => [e.bmk || '', kes(e.tip, 46) + (e.kapak ? ' (' + e.kapak + ' kapak)' : '')];
  function notKutusu(x, y, w, satirlar, baslik, ymax) {
    const sat = [];
    satirlar.forEach(t => { let cur = ''; S_(t).split(' ').forEach(k => { if ((cur + ' ' + k).trim().length > 54) { sat.push(cur); cur = k; } else cur = (cur + ' ' + k).trim(); }); if (cur) sat.push(cur); });
    const maks = Math.max(0, Math.floor((ymax - y - 9) / 4));
    const g = sat.slice(0, maks);
    if (!g.length) return '';
    let s = RF(x, y, w, 9 + g.length * 4, '#fff7ed', '#c2410c', .3, 1) + T(x + 2, y + 4.2, baslik, { s: 2.4, b: true, c: 'kt' });
    g.forEach((t, i) => { s += T(x + 2, y + 8.4 + i * 4, t, { s: 1.85 }); });
    return s;
  }

  // ---------- sayfa: montaj plakası yerleşimi (blok, ölçülü) ----------
  function yerlesimSayfasi() {
    const k = olcek(PL.w, PL.h, 300, 212), S = 1 / k, PX = 26, PY = 37;
    const X = v => +(PX + v * S).toFixed(2), Y = v => +(PY + v * S).toFixed(2);
    let s = '';
    s += T(16, 19, 'Montaj plakası ' + (PL.ad ? PL.ad + ' — ' : '') + yaz(PL.w) + ' × ' + yaz(PL.h) + ' mm  (pano ' + PANOAD + ': ' + PW + ' G × ' + PH + ' Y × ' + PDp + ' D, ' + KAPAKYAZI + ')', { s: 2.6, b: true });
    s += T(16, 23.5, 'Ölçek ' + kYaz(k) + ' · ölçüler mm · plaka önden görünüş · kablo girişi ' + (UST ? 'üstten' : 'alttan') + ' · kanal ' + KANALAD + ' · cihazlar gerçek ölçülerinde', { s: 2.1, c: 'xr' });
    s += R(X(0), Y(0), PL.w * S, PL.h * S, 'plate');
    if (PL.useful > 0) { const ux0 = (PL.w - PL.useful) / 2; s += R(X(ux0), Y(0), PL.useful * S, PL.h * S, 'useful') + T(X(ux0) + 1, Y(PL.h) - 1.2, 'kapak açıklığı ' + yaz(PL.useful) + ' (faydalı genişlik)', { s: 1.7, c: 'xr' }); }
    DELIK.forEach(p => { s += `<rect x="${X(p[0]) - 1.6}" y="${Y(p[1]) - .9}" width="3.2" height="1.8" rx=".9" class="f"/>`; });
    ducts.forEach(d => {
      s += R(X(d.x), Y(d.y), d.w * S, d.h * S, 'duct');
      const adim = Math.max(12, 4 / S);
      if (d.w > d.h) for (let q = d.x + 10; q < d.x + d.w; q += adim) s += L(X(q), Y(d.y) + .4, X(q), Y(d.y + d.h) - .4, 'rail');
      else for (let q = d.y + 10; q < d.y + d.h; q += adim) s += L(X(d.x) + .4, Y(q), X(d.x + d.w) - .4, Y(q), 'rail');
    });
    rails.forEach((r, ri) => {
      s += R(X(RAIL_X0), Y(r.y - 17.5), (RAIL_X1 - RAIL_X0) * S, 35 * S, 'rail');
      // ray adı sol dikey kanalın üstünde (cihazların altında kalmasın)
      s += T(X(KENAR + DW / 2) + .7, Y(r.y), 'Ray ' + (ri + 1), { s: 1.8, a: 'middle', r: -90, b: true });
      const bos = r.sagSinir - r.bitis;
      if (bos > 40) s += T(X((r.bitis + r.sagSinir) / 2), Y(r.y) + .8, 'boş ≈ ' + Math.round(bos) + ' mm', { s: 2, a: 'middle', c: 'xr' });
      if (r.tasma > .5) s += T(X(RAIL_X1) + 1, Y(r.y) + .8, 'taşıyor ' + Math.ceil(r.tasma) + ' mm', { s: 2, c: 'kt', b: true });
    });
    placed.forEach(p => {
      const x = X(p.x), y = Y(p.y), w = p.w * S, h = p.h * S;
      s += R(x, y, w, h, p.c);
      if (p.klemens) for (let q = 1; q < p.klemens; q++) s += L(x + (KLEMENS_UC / 2 + q * KLEMENS_W) * S, y + 1, x + (KLEMENS_UC / 2 + q * KLEMENS_W) * S, y + h - 1, 'rail');
      const bs = Math.min(2.4, Math.max(1.3, h * .2));
      if (w >= 9 * bs && w >= 14) {
        s += T(x + w / 2, y + h / 2 - .4, p.bmk, { s: bs, a: 'middle', b: true });
        s += T(x + w / 2, y + h / 2 + 2.8, kes(cihazTip(p), Math.floor(w / .95)), { s: 1.6, a: 'middle', c: p.yedek ? 'xr' : '' });
      } else s += T(x + w / 2 + .7, y + h - 1, p.bmk, { s: Math.min(2, Math.max(1.2, w * .8)), b: true, r: -90 });
    });
    s += dimH(X(0), X(PL.w), Y(0) - 8, yaz(PL.w), true);
    const dx = DELIK.map(p => p[0]), dy = DELIK.map(p => p[1]);
    s += dimH(X(Math.min.apply(null, dx)), X(Math.max.apply(null, dx)), Y(0) - 3.5, yaz(Math.max.apply(null, dx) - Math.min.apply(null, dx)) + ' (delik)', true);
    s += dimV(Y(0), Y(PL.h), X(0) - 8, yaz(PL.h)) + dimV(Y(Math.min.apply(null, dy)), Y(Math.max.apply(null, dy)), X(0) - 3.5, yaz(Math.max.apply(null, dy) - Math.min.apply(null, dy)) + ' (delik)');
    const mx = X(PL.w) + 3;
    s += L(mx, Y(0), mx, Y(PL.h), 'dim');
    DIKEY.forEach(m => { s += L(mx - 1, Y(m[0]), mx + 1, Y(m[0]), 'dim') + T(mx + 1.6, Y(m[0]) + .7, yaz(m[0]) + (m[1] ? ' ' + m[1] : ''), { s: 1.7, b: m[1].charAt(0) === 'R', c: m[1].charAt(0) === 'R' ? '' : 'xr' }); });
    s += T(mx - 1, Y(PL.h) + 4, 'R = ray ekseni, K = kanal (üstten mm)', { s: 1.6, c: 'xr' });
    const lg = [['pw', '230 V / güç'], ['ctl', 'PLC / kontrol'], ['saf', 'güvenlik'], ['net', 'ağ'], ['trm', 'klemens'], ['oth', 'diğer'], ['res', 'yedek yer'], ['duct', 'kablo kanalı ' + KANALAD]];
    lg.forEach((l, i) => { const lx = 26 + i * 37; s += R(lx, 255, 6, 3.5, l[0]) + T(lx + 7.5, 257.9, l[1], { s: 2 }); });

    // sağ panel: cihaz tablosu, kapaktakiler, notlar
    const tx = 338, ty = 30, tw = 75;
    const rows = placed.filter(p => !p.yedek);
    const rh = Math.max(2.6, Math.min(4.4, 150 / (rows.length + 1))), fs = Math.min(1.75, rh * .42);
    const cols = [{ h: 'BMK', w: 11 }, { h: 'Tip', w: 30 }, { h: 'G × Y × D', w: 27 }, { h: 'Ray', w: 7 }];
    s += T(tx, ty - 3, 'Plakadaki cihazlar', { s: 2.8, b: true }) + R(tx, ty, tw, rh, 'hd');
    let cx = tx;
    cols.forEach(c => { s += T(cx + .8, ty + rh * .7, c.h, { s: Math.min(1.8, rh * .45), b: true }); cx += c.w; });
    rows.forEach((p, i) => {
      const yy = ty + rh * (i + 1);
      if (i % 2) s += R(tx, yy, tw, rh, 'zebra');
      cx = tx;
      [p.bmk, kes(cihazTip(p), 22), olcuYazi(p), String(p.rail.ri + 1)].forEach((v, j) => { s += T(cx + .8, yy + rh * .7, v, { s: fs, c: j === 2 && p.kontrol ? 'kt' : '' }); cx += cols[j].w; });
    });
    s += R(tx, ty, tw, rh * (rows.length + 1), 't');
    let ny = ty + rh * (rows.length + 1) + 7;
    const kd = kapakDisi();
    if (kd.length && ny < 225) {
      s += T(tx, ny, 'Kapakta', { s: 2.8, b: true }); ny += 4.5;
      kd.forEach(e => { if (ny > 235) return; const r = kapakSatir(e); s += T(tx, ny, r[0], { s: 1.9, b: true }) + T(tx + 10, ny, kes(r[1], 52), { s: 1.75 }); ny += 3.8; });
      ny += 3;
    }
    s += notKutusu(tx, ny, tw, OTONOT.concat(NOTLAR), 'Notlar', 250);
    return s;
  }

  // ---------- görsel: tanımlar ----------
  const DEFS = `<defs>
<linearGradient id="gPlate" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#e3e7eb"/><stop offset=".5" stop-color="#d2d7dc"/><stop offset="1" stop-color="#c5cbd1"/></linearGradient>
<linearGradient id="gRail" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#eef0f2"/><stop offset=".15" stop-color="#b9bec3"/><stop offset=".5" stop-color="#e9ecee"/><stop offset=".85" stop-color="#b3b8bd"/><stop offset="1" stop-color="#dfe2e5"/></linearGradient>
<linearGradient id="gRail2" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#f7f8f9"/><stop offset=".5" stop-color="#d6dade"/><stop offset="1" stop-color="#eceef0"/></linearGradient>
<linearGradient id="gDuctH" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a7acb1"/><stop offset="1" stop-color="#8e9399"/></linearGradient>
<linearGradient id="gDuctV" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#a7acb1"/><stop offset="1" stop-color="#8e9399"/></linearGradient>
<linearGradient id="gCoverH" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c2c6ca"/><stop offset=".45" stop-color="#b0b5ba"/><stop offset="1" stop-color="#9da2a7"/></linearGradient>
<linearGradient id="gCoverV" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#c2c6ca"/><stop offset=".45" stop-color="#b0b5ba"/><stop offset="1" stop-color="#9da2a7"/></linearGradient>
<linearGradient id="gWhite" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#ffffff"/><stop offset=".7" stop-color="#f1f1ec"/><stop offset="1" stop-color="#dcdcd5"/></linearGradient>
<linearGradient id="gWhite2" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fbfbf8"/><stop offset="1" stop-color="#e8e8e2"/></linearGradient>
<linearGradient id="gMetal" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#d9dce0"/><stop offset=".35" stop-color="#bcc1c6"/><stop offset=".7" stop-color="#d3d7db"/><stop offset="1" stop-color="#a9aeb4"/></linearGradient>
<linearGradient id="gGray" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#dfe2e5"/><stop offset=".6" stop-color="#c9cdd1"/><stop offset="1" stop-color="#aeb3b8"/></linearGradient>
<linearGradient id="gDark" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#454a51"/><stop offset="1" stop-color="#25282d"/></linearGradient>
<linearGradient id="gDark2" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#3a3f46"/><stop offset=".6" stop-color="#2b2f35"/><stop offset="1" stop-color="#1c1f23"/></linearGradient>
<linearGradient id="gYellow" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fde047"/><stop offset=".55" stop-color="#facc15"/><stop offset="1" stop-color="#d9a400"/></linearGradient>
<linearGradient id="gOrange" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fb9a3c"/><stop offset="1" stop-color="#d9700c"/></linearGradient>
<linearGradient id="gLever" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#5b626b"/><stop offset=".5" stop-color="#3a4047"/><stop offset="1" stop-color="#22262b"/></linearGradient>
<linearGradient id="gTermGray" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#d8dbde"/><stop offset=".6" stop-color="#c3c7cb"/><stop offset="1" stop-color="#a9aeb3"/></linearGradient>
<linearGradient id="gTermBlue" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#4a8ff0"/><stop offset=".6" stop-color="#2e6fd6"/><stop offset="1" stop-color="#1f53a8"/></linearGradient>
<linearGradient id="gTermBlack" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#4a4e54"/><stop offset=".6" stop-color="#2c2f33"/><stop offset="1" stop-color="#18191c"/></linearGradient>
<linearGradient id="gTermRed" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#e05252"/><stop offset=".6" stop-color="#c62828"/><stop offset="1" stop-color="#8e1b1b"/></linearGradient>
<linearGradient id="gRelay" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#f1f2f4"/><stop offset=".6" stop-color="#d9dce0"/><stop offset="1" stop-color="#b9bdc2"/></linearGradient>
<pattern id="pPE" width="5.2" height="6" patternUnits="userSpaceOnUse" patternTransform="rotate(35)"><rect width="5.2" height="6" fill="#22a046"/><rect width="5.2" height="3" fill="#facc15"/></pattern>
<radialGradient id="gScrew" cx=".35" cy=".35" r=".8"><stop offset="0" stop-color="#ffffff"/><stop offset=".5" stop-color="#c8ccd0"/><stop offset="1" stop-color="#7d8389"/></radialGradient>
<linearGradient id="gWallL" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#eceef0"/><stop offset="1" stop-color="#cdd1d5"/></linearGradient>
<linearGradient id="gWallR" x1="1" y1="0" x2="0" y2="0"><stop offset="0" stop-color="#eceef0"/><stop offset="1" stop-color="#cdd1d5"/></linearGradient>
<linearGradient id="gWallT" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#f1f2f4"/><stop offset="1" stop-color="#c9cdd2"/></linearGradient>
<linearGradient id="gFloor" x1="0" y1="1" x2="0" y2="0"><stop offset="0" stop-color="#f4f5f6"/><stop offset="1" stop-color="#d3d7db"/></linearGradient>
<linearGradient id="gBack" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#cfd3d8"/><stop offset="1" stop-color="#dde0e4"/></linearGradient>
<linearGradient id="gCable" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#9ca3af"/><stop offset=".5" stop-color="#6b7280"/><stop offset="1" stop-color="#4b5563"/></linearGradient>
<linearGradient id="gGovde" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#eceef0"/><stop offset="1" stop-color="#cfd3d7"/></linearGradient>
<linearGradient id="gKapak" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#f1f2f4"/><stop offset=".55" stop-color="#e2e5e8"/><stop offset="1" stop-color="#d3d7db"/></linearGradient>
<linearGradient id="gCam" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#dbeafe" stop-opacity=".55"/><stop offset="1" stop-color="#93c5fd" stop-opacity=".35"/></linearGradient>
<linearGradient id="gEkran" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#1e3a5f"/><stop offset="1" stop-color="#0b1524"/></linearGradient>
<filter id="fSh" x="-20%" y="-20%" width="140%" height="140%"><feDropShadow dx="1.3" dy="1.8" stdDeviation="1.3" flood-color="#000" flood-opacity=".35"/></filter>
<filter id="fSh2" x="-5%" y="-5%" width="110%" height="110%"><feDropShadow dx="2.5" dy="3.5" stdDeviation="3" flood-color="#000" flood-opacity=".3"/></filter>
</defs>`;

  // ---------- görsel: parçalar ----------
  const KABLO = { L: '#1f2124', N: '#2f7de1', DC: '#1f3f9e', V0: '#6d9ee8', SIG: '#2563eb', PE: 'pe' };
  const SAHA = ['#b91c1c', '#1d4ed8', '#374151', '#9ca3af', '#ca8a04', '#15803d', '#7c3aed', '#f97316'];
  const MARKA_RENK = [['siemens', '#009999'], ['schneider', '#3dcd58'], ['delta', '#1d4ed8'], ['mean well', '#c8102e'], ['meanwell', '#c8102e'], ['omron', '#005eb8'], ['wago', '#6ab023'],
    ['finder', '#1f2937'], ['phoenix', '#00a65a'], ['pilz', '#111111'], ['pizzato', '#111111'], ['abb', '#ff000f'], ['eaton', '#1b4f9c'], ['legrand', '#e30613']];
  const markaRenk = (m, d) => { const l = S_(m).toLowerCase(); const f = MARKA_RENK.find(x => l.indexOf(x[0]) >= 0); return f ? f[1] : (d || '#374151'); };
  const markaYaz = m => { m = S_(m).trim(); if (/mean\s*well/i.test(m)) return 'MEAN WELL'; if (/phoenix/i.test(m)) return 'PHOENIX'; return m.split(/\s+/)[0].toUpperCase(); };
  function kabloCiz(d, col) {
    let s = `<path d="${d}" fill="none" stroke="#0b1220" stroke-opacity=".45" stroke-width="2.3" stroke-linecap="round" stroke-linejoin="round"/>`;
    s += `<path d="${d}" fill="none" stroke="${col === 'pe' ? '#22a046' : col}" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/>`;
    if (col === 'pe') s += `<path d="${d}" fill="none" stroke="#facc15" stroke-width="1.6" stroke-dasharray="3 3"/>`;
    return s;
  }
  function wire(x, y1, y2, col) {
    const a = Math.min(y1, y2), b = Math.max(y1, y2);
    x = +(+x).toFixed(2);
    return kabloCiz(`M ${x} ${a.toFixed(2)} L ${x} ${b.toFixed(2)}`, col) + `<line x1="${x - .38}" y1="${a.toFixed(2)}" x2="${x - .38}" y2="${b.toFixed(2)}" stroke="#fff" stroke-opacity=".35" stroke-width=".35"/>`;
  }
  function screw(cx, cy, r) {
    return `<circle cx="${cx.toFixed(2)}" cy="${cy.toFixed(2)}" r="${r}" fill="url(#gScrew)" stroke="#5b6168" stroke-width=".2"/>` +
      `<line x1="${(cx - r * .62).toFixed(2)}" y1="${cy.toFixed(2)}" x2="${(cx + r * .62).toFixed(2)}" y2="${cy.toFixed(2)}" stroke="#3b3f45" stroke-width="${(r * .28).toFixed(2)}"/>` +
      `<line x1="${cx.toFixed(2)}" y1="${(cy - r * .62).toFixed(2)}" x2="${cx.toFixed(2)}" y2="${(cy + r * .62).toFixed(2)}" stroke="#3b3f45" stroke-width="${(r * .28).toFixed(2)}"/>`;
  }
  function tag(x, y, w, txt, h) {
    h = h || 6;
    if (!S_(txt)) return '';
    return RF(x, y, w, h, '#facc15', '#a16207', .2, .6) + `<text x="${(x + w / 2).toFixed(2)}" y="${(y + h * .74).toFixed(2)}" font-size="${Math.min(h * .62, w / Math.max(2.2, S_(txt).length * .62)).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="#111">${escH(txt)}</text>`;
  }
  function vtag(x, y, w, h, txt) {
    if (!S_(txt)) return '';
    const cx = x + w / 2 + .8, cy = y + h / 2;
    return RF(x, y, w, h, '#facc15', '#a16207', .2, .5) + `<text x="${cx.toFixed(2)}" y="${cy.toFixed(2)}" font-size="${Math.min(2.6, w * .6, h / Math.max(2.2, S_(txt).length * .62)).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="#111" transform="rotate(-90 ${cx.toFixed(2)} ${cy.toFixed(2)})">${escH(txt)}</text>`;
  }
  // BMK etiketi: geniş cihazda yatay, darda dik
  const etiket = (p, y, h) => p.w >= 14 ? tag(p.x + 2, y, p.w - 4, p.bmk, h || 5.5) : vtag(p.x + .4, y, p.w - .8, Math.min(18, p.h * .3), p.bmk);
  function dikYazi(x, y, txt, sz, renk) {
    return `<text x="${x.toFixed(2)}" y="${y.toFixed(2)}" font-size="${sz}" fill="${renk || '#374151'}" transform="rotate(-90 ${x.toFixed(2)} ${y.toFixed(2)})">${escH(txt)}</text>`;
  }
  function vidaSirasi(x, y, w, n, r, zemin) {
    let s = RF(x, y, w, 2 * r + 4, zemin || '#3a3f46', '#1f2327', .2, 1);
    for (let i = 0; i < n; i++) s += screw(x + w * (i + .5) / n, y + r + 2, r);
    return s;
  }
  function dModular(p) {
    const { x, y, w, h } = p, rcd = p.tur === 'kacakAkim', n = Math.max(1, Math.round(w / 18));
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gWhite)', '#9ca3af', .3, 1.5)}</g>`;
    s += RF(x + .8, y + 2, w - 1.6, 13, '#e6e6e0', '#b8b8b0', .2, 1) + RF(x + .8, y + h - 15, w - 1.6, 13, '#e6e6e0', '#b8b8b0', .2, 1);
    for (let i = 0; i < n; i++) {
      const cx = x + w * (i + .5) / n, r = Math.min(2.6, w / n / 2 - .9);
      s += RF(cx - r - .7, y + 4, 2 * r + 1.4, 7, '#4b5259', null, 0, .8) + screw(cx, y + 7.5, r);
      s += RF(cx - r - .7, y + h - 11, 2 * r + 1.4, 7, '#4b5259', null, 0, .8) + screw(cx, y + h - 7.5, r);
    }
    s += RF(x + 1.5, y + 18, w - 3, h - 36, 'url(#gWhite2)', '#cfcfc8', .2, 1);
    const marka = markaYaz(p.marka || 'SIEMENS');
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 22.6).toFixed(2)}" font-size="${Math.min(2.4, w / Math.max(5, marka.length * .9)).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="${markaRenk(marka, '#009999')}">${escH(marka)}</text>`;
    s += tag(x + 2, y + 25, w - 4, p.bmk, 5.5);
    const lw = rcd ? Math.min(11, w * .3) : Math.min(7, w * .4) * (n > 1 ? 1.4 : 1);
    s += RF(x + w / 2 - lw / 2, y + h / 2 - 3, lw, 17, 'url(#gLever)', '#1f2937', .3, 1.6) + RF(x + w / 2 - lw / 2 + 1, y + h / 2 - 2, lw - 2, 3, '#fff', null, 0, .8, ' fill-opacity=".25"');
    if (rcd) s += RF(x + w - 9, y + h / 2 + 15.5, 6, 4.6, '#a3a8ae', '#6b7178', .2, 1) + `<text x="${(x + w - 6).toFixed(2)}" y="${(y + h / 2 + 18.9).toFixed(2)}" font-size="2.6" text-anchor="middle" font-weight="bold" fill="#fff">T</text>`;
    else s += RF(x + w / 2 - 3, y + h / 2 + 16, 6, 2.4, '#16a34a', null, 0, .4);
    let deger = '';
    if (rcd) { const a = p.tip.match(/(\d+)\s*A\b/), ma = p.tip.match(/(\d+)\s*mA/i); deger = [a ? a[1] + 'A' : '', ma ? ma[1] + 'mA' : ''].filter(Boolean).join(' '); }
    else { const m = p.tip.match(/\b([BCDKZ]\s?\d+(?:[.,]\d+)?)\s*A?\b/); deger = m ? m[1].replace(/\s/g, '') : ''; }
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + h - 20.5).toFixed(2)}" font-size="${rcd ? 2.1 : 2.4}" text-anchor="middle" font-weight="${rcd ? 'normal' : 'bold'}" fill="#374151">${escH(deger)}</text>`;
    return s;
  }
  // yan yana tek kutuplu sigortalar arasında siyah kablo köprüsü (üst uçlar, L fazı)
  function dKopru() {
    let s = '';
    rails.forEach(r => {
      const l = r.items.filter(p => p.tur === 'sigorta' && Math.round(p.w / 18) === 1).sort((a, b) => a.x - b.x);
      for (let i = 0; i < l.length - 1; i++) {
        const a = l[i], b = l[i + 1];
        if (b.x - (a.x + a.w) > 1) continue;
        const x1 = +(a.x + a.w / 2).toFixed(2), x2 = +(b.x + b.w / 2).toFixed(2), yt = +(a.y + 7.5).toFixed(2), yu = +(a.y - 8).toFixed(2);
        const d = `M ${x1} ${yt} L ${x1} ${(a.y - 1).toFixed(2)} Q ${x1} ${yu} ${((x1 + x2) / 2).toFixed(2)} ${yu} Q ${x2} ${yu} ${x2} ${(a.y - 1).toFixed(2)} L ${x2} ${yt}`;
        s += kabloCiz(d, KABLO.L) + `<path d="${d}" fill="none" stroke="#fff" stroke-opacity=".28" stroke-width=".35" transform="translate(-.35 0)"/>`;
        s += `<circle cx="${x1}" cy="${yt}" r="1.3" fill="#c7a76a" stroke="#7c6a43" stroke-width=".2"/><circle cx="${x2}" cy="${yt}" r="1.3" fill="#c7a76a" stroke="#7c6a43" stroke-width=".2"/>`;
      }
    });
    return s;
  }
  const kopruluMu = p => {
    if (p.tur !== 'sigorta' || Math.round(p.w / 18) !== 1) return false;
    const l = p.rail.items.filter(q => q.tur === 'sigorta' && Math.round(q.w / 18) === 1);
    return l.some(q => q !== p && Math.abs(q.x + q.w - p.x) <= 1);
  };
  function dPsu(p) {
    const { x, y, w, h } = p;
    const n = w < 28 ? 2 : 3;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gMetal)', '#80868c', .3, 1.5)}</g>`;
    [y + 2, y + h - 16].forEach(ty => {
      s += RF(x + 1.5, ty, w - 3, 14, '#3a3f46', '#1f2327', .2, 1);
      for (let i = 0; i < n; i++) s += screw(x + 1.5 + (w - 3) * (i + .5) / n, ty + 7, Math.min(2.3, (w - 3) / n / 2 - .6));
    });
    s += RF(x + 3, y + 20, w - 6, h - 40, '#c7cbd0', '#9aa0a6', .2, 1);
    const marka = markaYaz(p.marka);
    if (marka) s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 26.5).toFixed(2)}" font-size="${Math.min(3.4, (w - 6) / Math.max(3, marka.length * .68)).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="${markaRenk(marka, '#1d4ed8')}">${escH(marka)}</text>`;
    s += `<circle cx="${(x + w / 2 - Math.min(5, w / 5)).toFixed(2)}" cy="${(y + 33).toFixed(2)}" r="1.5" fill="#22c55e" stroke="#15803d" stroke-width=".2"/>`;
    s += `<text x="${(x + w / 2 - Math.min(5, w / 5)).toFixed(2)}" y="${(y + 37.3).toFixed(2)}" font-size="1.6" text-anchor="middle" fill="#374151">DC OK</text>`;
    s += `<circle cx="${(x + w / 2 + Math.min(5, w / 5)).toFixed(2)}" cy="${(y + 33).toFixed(2)}" r="2.1" fill="#eef0f2" stroke="#6b7280" stroke-width=".25"/>`;
    s += tag(x + 3, y + 40, w - 6, p.bmk, 6);
    if (h > 80) s += dikYazi(x + w / 2 + 1.2, y + h - 22, kes(p.tip, Math.floor((h - 70) / 1.7)), 2.5);
    return s;
  }
  function dPlc(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gDark)', '#111', .3, 2)}</g>`;
    const marka = markaYaz(p.marka) || 'PLC';
    if (/\bAS\d{3}/i.test(p.tip) && w >= 80) {
      s += `<text x="${x + 4}" y="${y + 8}" font-size="3.4" font-weight="bold" fill="#f8fafc">${escH(marka)}</text>`;
      s += `<text x="${x + 4}" y="${y + 12.6}" font-size="2.6" fill="#cbd5e1">${escH(kes(p.tip.replace(/^delta\s*/i, ''), 12))}</text>`;
      ['POWER', 'RUN', 'ERROR', 'BAT.LOW', 'SYSTEM', 'COM1', 'COM2'].forEach((l, i) => {
        const on = i < 2;
        s += `<circle cx="${x + 5.2}" cy="${y + 18 + i * 4.4}" r=".95" fill="${on ? '#4ade80' : '#4b5563'}"${on ? ' stroke="#bbf7d0" stroke-width=".25"' : ''}/>`;
        s += `<text x="${x + 7.4}" y="${y + 18.7 + i * 4.4}" font-size="1.6" fill="#cbd5e1">${l}</text>`;
      });
      s += tag(x + 3, y + 51, 24, p.bmk, 6);
      s += RF(x + 4, y + h - 24, 14, 11, '#0b0d10', '#5b6168', .3, .8) + RF(x + 6, y + h - 22, 10, 5, '#1f2328', null, 0, .3);
      for (let q = 0; q < 6; q++) s += RF(x + 6.6 + q * 1.5, y + h - 22, .7, 2.2, '#d4a017', null, 0, 0);
      s += `<text x="${x + 4}" y="${y + h - 25.5}" font-size="1.6" fill="#cbd5e1">LAN</text>`;
      [x + w - 55, x + w - 28].forEach(bx => {
        s += RF(bx, y + 5, 24, h - 10, 'url(#gOrange)', '#9a3412', .3, 1.2);
        const n = 10, pitch = (h - 16) / n;
        for (let r = 0; r < n; r++) { const cy = y + 8 + r * pitch + pitch / 2; s += RF(bx + 2, cy - 2.2, 8, 4.4, '#1f2328', null, 0, .6) + screw(bx + 6, cy, 1.6) + RF(bx + 12.5, cy - 1.6, 9, 3.2, '#7c2d12', null, 0, .5, ' fill-opacity=".55"'); }
      });
      return s;
    }
    // genel PLC: üstte ve altta klemens blokları, önde LED'ler ve Ethernet
    const n = Math.max(4, Math.floor((w - 6) / 5));
    s += vidaSirasi(x + 2, y + 2, w - 4, n, 1.6, '#2b2f35') + vidaSirasi(x + 2, y + h - 9.2, w - 4, n, 1.6, '#2b2f35');
    s += RF(x + 3, y + 12, w - 6, h - 24, '#3b4048', '#1f2328', .2, 1);
    s += `<text x="${x + 5}" y="${y + 18}" font-size="${Math.min(3.2, (w - 8) / Math.max(4, marka.length * .7)).toFixed(2)}" font-weight="bold" fill="#f8fafc">${escH(marka)}</text>`;
    s += `<text x="${x + 5}" y="${y + 22.2}" font-size="2.1" fill="#cbd5e1">${escH(kes(p.tip.replace(new RegExp('^' + S_(p.marka).split(' ')[0] + '\\s*', 'i'), ''), Math.floor((w - 8) / 1.15)))}</text>`;
    ['RUN', 'STOP', 'ERR'].forEach((l, i) => { s += `<circle cx="${x + 6}" cy="${y + 27 + i * 4}" r=".95" fill="${i === 0 ? '#4ade80' : '#4b5563'}"/><text x="${x + 8.2}" y="${y + 27.7 + i * 4}" font-size="1.6" fill="#cbd5e1">${l}</text>`; });
    for (let r = 0; r < 2; r++) for (let q = 0; q < Math.min(16, Math.floor((w - 24) / 3.2)); q++) s += `<circle cx="${(x + 22 + q * 3.2).toFixed(2)}" cy="${y + 28 + r * 5}" r=".7" fill="${q % 3 ? '#4b5563' : '#4ade80'}"/>`;
    if (h > 60) s += RF(x + 5, y + h - 26, 10, 8, '#0b0d10', '#5b6168', .3, .8) + `<text x="${x + 5}" y="${y + h - 27.5}" font-size="1.6" fill="#cbd5e1">LAN</text>`;
    s += tag(x + w - 27, y + h - 22, 23, p.bmk, 6);
    return s;
  }
  function dModul(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gDark)', '#111', .3, 1.5)}</g>`;
    const n = Math.max(2, Math.floor((w - 3) / 4.5));
    s += vidaSirasi(x + 1, y + 2, w - 2, n, Math.min(1.6, (w - 2) / n / 2 - .4), '#2b2f35') + vidaSirasi(x + 1, y + h - 9.2, w - 2, n, Math.min(1.6, (w - 2) / n / 2 - .4), '#2b2f35');
    for (let i = 0; i < 8; i++) s += `<circle cx="${(x + 4).toFixed(2)}" cy="${(y + 15 + i * 3.4).toFixed(2)}" r=".75" fill="${i % 3 ? '#4b5563' : '#4ade80'}"/>`;
    if (w >= 22) { s += tag(x + 2, y + h - 24, w - 4, p.bmk, 5.5); s += dikYazi(x + w / 2 + 2, y + h - 28, kes(p.tip, 26), 2.1, '#cbd5e1'); }
    else { s += vtag(x + w / 2 - 2.2, y + 44, 4.4, 16, p.bmk); s += dikYazi(x + w - 3, y + h - 12, kes(p.tip, 26), Math.min(2, w * .14), '#cbd5e1'); }
    return s;
  }
  function dGuvenlik(p) {
    const { x, y, w, h } = p, pilz = /pilz|pnoz/i.test(p.marka + ' ' + p.tip);
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, pilz ? 'url(#gYellow)' : 'url(#gGray)', pilz ? '#a16207' : '#6b7280', .3, 1.2)}</g>`;
    [y + .5, y + h - 14.5].forEach(ty => {
      s += RF(x + .6, ty, w - 1.2, 14, '#1f2328', '#000', .2, .8);
      for (let r = 0; r < 2; r++) for (let c = 0; c < 2; c++) s += screw(x + w * (.25 + c * .5), ty + 3.8 + r * 6.4, Math.min(1.7, w / 7));
    });
    if (pilz) s += RF(x + 3, y + 17.5, w - 6, 5.5, '#111', null, 0, .6) + `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 21.6).toFixed(2)}" font-size="3" text-anchor="middle" font-weight="bold" fill="#fff">pilz</text>`;
    else s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 21.6).toFixed(2)}" font-size="${Math.min(2.6, w / 6).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="${markaRenk(p.marka, '#111')}">${escH(markaYaz(p.marka))}</text>`;
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 27.5).toFixed(2)}" font-size="1.55" text-anchor="middle" font-weight="bold" fill="#111">${escH(kes(p.tip.replace(/^(pilz|pizzato)\s*/i, '').replace(/\s*\(.*$/, ''), 13))}</text>`;
    ['POWER', 'CH.1', 'CH.2'].forEach((l, i) => {
      s += `<circle cx="${x + 5}" cy="${y + 32.5 + i * 4.6}" r="1.1" fill="#4ade80" stroke="#166534" stroke-width=".25"/>` + `<text x="${x + 7.4}" y="${y + 33.2 + i * 4.6}" font-size="1.7" fill="#111">${l}</text>`;
    });
    s += tag(x + 2, y + 50, w - 4, p.bmk, 5.5);
    return s;
  }
  function portSayisi(p) {
    const m = p.tip.match(/(\d+)\s*port/i) || p.tip.match(/-0*(\d{1,2})[A-Z]/);
    return Math.max(2, Math.min(24, m ? +m[1] : sayi(DATA.ag && DATA.ag.portSayisi, 5)));
  }
  function dSw(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gDark2)', '#0b0d10', .3, 1.5)}</g>`;
    s += RF(x + w / 2 - 12, y + 2.5, 24, 8.5, '#15803d', '#14532d', .2, .8);
    for (let i = 0; i < 3; i++) s += screw(x + w / 2 - 8 + i * 8, y + 6.75, 1.7);
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 16.5).toFixed(2)}" font-size="3" text-anchor="middle" font-weight="bold" fill="#f8fafc">${escH(markaYaz(p.marka) || 'SWITCH')}</text>`;
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 20.3).toFixed(2)}" font-size="1.8" text-anchor="middle" fill="#cbd5e1">${escH(kes(p.tip.replace(/^delta\s*/i, '').replace(/,.*$/, ''), 14))}</text>`;
    const n = Math.min(portSayisi(p), Math.max(1, Math.floor((h - 31) / 10.5)));
    p.portY = [];
    for (let i = 0; i < n; i++) {
      const py = y + 23 + i * 10.5, px = x + w / 2 - 9;
      p.portY.push(py + 4.6);
      s += RF(px, py, 16, 9.2, '#0b0d10', '#4b5563', .3, .6) + RF(px + 2, py + 1.5, 12, 5.8, '#2a2e33', null, 0, .4);
      for (let q = 0; q < 8; q++) s += RF(px + 2.8 + q * 1.35, py + 1.5, .6, 1.8, '#d4a017', null, 0, 0);
      s += `<circle cx="${px + 18.6}" cy="${py + 2.5}" r=".8" fill="${i < 3 ? '#4ade80' : '#374151'}"/><circle cx="${px + 18.6}" cy="${py + 6.4}" r=".8" fill="${i < 3 ? '#fbbf24' : '#374151'}"/>`;
      s += `<text x="${px - 1.2}" y="${py + 6}" font-size="1.7" text-anchor="end" fill="#cbd5e1">${i + 1}</text>`;
    }
    s += tag(x + 3, y + h - 6.5, w - 6, p.bmk, 5.5);
    return s;
  }
  function dRelay(p) {
    const { x, y, w, h } = p;
    if (w <= 9) {   // ince röle (WAGO 857, Finder 38)
      let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gRelay)', '#6b7280', .25, .8)}</g>`;
      [y + 2.5, y + 9.5, y + h - 15, y + h - 8].forEach(ey => { s += RF(x + 1, ey, w - 2, 3.4, '#2b2f33', null, 0, .3) + RF(x + 1.4, ey + 3.9, w - 2.8, 1.5, '#f28c28', null, 0, .3); });
      s += `<circle cx="${x + w / 2}" cy="${y + 21}" r="1.1" fill="#facc15" stroke="#a16207" stroke-width=".2"/>`;
      s += vtag(x + .4, y + 26, w - .8, 16, p.bmk);
      if (h > 60) s += `<text x="${x + w / 2 + .7}" y="${y + 66}" font-size="2.2" text-anchor="middle" font-weight="bold" fill="#1f2937" transform="rotate(-90 ${x + w / 2 + .7} ${y + 66})">${escH(kes((markaYaz(p.marka) + ' ' + p.tip.replace(/^wago\s*/i, '')).trim(), 18))}</text>`;
      return s;
    }
    // soketli röle: gri soket, üstünde şeffaf kapaklı röle
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, '#9ca3af', '#4b5563', .3, 1)}</g>`;
    s += vidaSirasi(x + 1, y + 2, w - 2, 2, Math.min(1.8, w / 6), '#374151') + vidaSirasi(x + 1, y + h - 9.6, w - 2, 2, Math.min(1.8, w / 6), '#374151');
    s += RF(x + 1.5, y + 13, w - 3, h - 26, 'url(#gCam)', '#64748b', .3, 1) + RF(x + 3, y + 17, w - 6, h * .3, '#1e3a8a', null, 0, .6, ' fill-opacity=".75"');
    s += vtag(x + w / 2 - 2.2, y + h * .3 + 20, 4.4, 14, p.bmk);
    return s;
  }
  function dSocket(p) {
    const { x, y, w, h } = p, cx = x + w / 2, cy = y + Math.min(40, h / 2);
    const rr = Math.min(18, w / 2 - 2, h / 2 - 12);
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gWhite)', '#9ca3af', .3, 2)}</g>`;
    s += RF(x + 2, y + 2, w - 4, 12, '#e6e6e0', '#b8b8b0', .2, 1);
    for (let i = 0; i < 3; i++) s += screw(x + 2 + (w - 4) * (i + .5) / 3, y + 8, Math.min(2.2, (w - 4) / 6 - .5));
    s += RF(cx - rr, cy - rr + 6, 2 * rr, 2 * rr, '#f4f4f1', '#a8aaa4', .3, rr * .4);
    s += `<circle cx="${cx}" cy="${cy + 6}" r="${(rr * .78).toFixed(2)}" fill="#e8e8e3" stroke="#9a9c96" stroke-width=".35"/>`;
    s += `<circle cx="${cx - rr * .28}" cy="${cy + 6}" r="${(rr * .12).toFixed(2)}" fill="#3f3f3f"/><circle cx="${cx + rr * .28}" cy="${cy + 6}" r="${(rr * .12).toFixed(2)}" fill="#3f3f3f"/>`;
    s += tag(x + 4, y + h - 9, w - 8, p.bmk, 5.5);
    return s;
  }
  function dKontaktor(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gGray)', '#6b7280', .3, 1.5)}</g>`;
    s += vidaSirasi(x + 1.5, y + 2, w - 3, 4, Math.min(2, (w - 3) / 8 - .4), '#4b5563') + vidaSirasi(x + 1.5, y + h - 10, w - 3, 4, Math.min(2, (w - 3) / 8 - .4), '#4b5563');
    s += RF(x + 4, y + 14, w - 8, h - 28, '#e5e7eb', '#9ca3af', .2, 1);
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 19).toFixed(2)}" font-size="${Math.min(2.6, w / 9).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="${markaRenk(p.marka, '#009999')}">${escH(markaYaz(p.marka))}</text>`;
    s += RF(x + w / 2 - 5, y + h / 2 - 3, 10, 6, '#9ca3af', '#6b7280', .2, .6) + RF(x + w / 2 - 3, y + h / 2 - 1.5, 6, 3, '#374151', null, 0, .4);
    s += tag(x + 3, y + h - 21, w - 6, p.bmk, 5.5);
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + h - 23).toFixed(2)}" font-size="1.7" text-anchor="middle" fill="#374151">${escH(kes(p.tip.replace(/^siemens\s*/i, ''), 16))}</text>`;
    return s;
  }
  function dMotorKoruma(p) {
    const { x, y, w, h } = p, cx = x + w / 2, cy = y + h * .45, r = Math.min(9, w / 2 - 6);
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gGray)', '#6b7280', .3, 1.5)}</g>`;
    s += vidaSirasi(x + 1.5, y + 2, w - 3, 3, Math.min(2.2, (w - 3) / 6 - .4), '#4b5563') + vidaSirasi(x + 1.5, y + h - 10.4, w - 3, 3, Math.min(2.2, (w - 3) / 6 - .4), '#4b5563');
    s += `<circle cx="${cx}" cy="${cy.toFixed(2)}" r="${(r + 2).toFixed(2)}" fill="#d1d5db" stroke="#6b7280" stroke-width=".3"/><circle cx="${cx}" cy="${cy.toFixed(2)}" r="${r.toFixed(2)}" fill="#1f2328"/>`;
    s += RF(cx - 1, cy - r + 1, 2, r - 1, '#f8fafc', null, 0, .4);
    s += `<text x="${(cx + r + 3).toFixed(2)}" y="${(cy - r).toFixed(2)}" font-size="1.6" fill="#374151">${escH(kes((p.tip.match(/\d+(?:[.,]\d+)?\s*[-…]\s*\d+(?:[.,]\d+)?\s*A/) || [''])[0], 12))}</text>`;
    s += RF(x + 4, y + h * .45 + r + 4, w - 8, 5, '#9ca3af', null, 0, .8);
    s += tag(x + 3, y + h - 22, w - 6, p.bmk, 5.5);
    return s;
  }
  function dSurucu(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gDark2)', '#0b0d10', .3, 1.5)}</g>`;
    s += RF(x + 4, y + 6, w - 8, 12, '#0b0d10', '#4b5563', .3, 1) + `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 15).toFixed(2)}" font-size="${Math.min(6, w / 6).toFixed(2)}" text-anchor="middle" font-family="Consolas, monospace" fill="#ef4444">0.00</text>`;
    for (let i = 0; i < 4; i++) s += RF(x + 4 + i * (w - 8) / 4 + .6, y + 21, (w - 8) / 4 - 1.2, 4, '#4b5563', null, 0, .6);
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 31).toFixed(2)}" font-size="${Math.min(3, w / 8).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="#f8fafc">${escH(markaYaz(p.marka))}</text>`;
    s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 35).toFixed(2)}" font-size="1.8" text-anchor="middle" fill="#cbd5e1">${escH(kes(p.tip.replace(new RegExp('^' + (S_(p.marka).split(' ')[0] || '#') + '\\s*', 'i'), ''), Math.floor(w / 1.1)))}</text>`;
    for (let i = 0; i < 3; i++) s += RF(x + 4, y + 40 + i * 9, w - 8, 6, '#1f2328', '#4b5563', .2, .5);
    s += RF(x + 4, y + h - 26, w - 8, 14, '#111827', '#374151', .2, .8);
    for (let i = 0; i < Math.max(3, Math.floor((w - 8) / 6)); i++) s += screw(x + 4 + 3 + i * 6, y + h - 19, 1.6);
    s += tag(x + 3, y + h - 9, w - 6, p.bmk, 6);
    return s;
  }
  function dAnaSalter(p) {
    const { x, y, w, h } = p, cx = x + w / 2, cy = y + h / 2;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gGray)', '#6b7280', .3, 2)}</g>`;
    s += `<circle cx="${cx}" cy="${cy}" r="${Math.min(w, h) * .32}" fill="#facc15" stroke="#a16207" stroke-width=".4"/>`;
    s += RF(cx - Math.min(w, h) * .38, cy - 4, Math.min(w, h) * .76, 8, '#dc2626', '#7f1d1d', .4, 4);
    s += tag(x + 4, y + h - 9, w - 8, p.bmk, 6);
    return s;
  }
  function dRes(p) {
    const t = p.tip || 'yedek yer';
    return RF(p.x, p.y, p.w, p.h, '#f1f4f7', '#94a3b8', .4, 3, ' fill-opacity=".92" stroke-dasharray="3 2"') +
      `<text x="${(p.x + p.w / 2).toFixed(2)}" y="${(p.y + p.h / 2 + 1).toFixed(2)}" font-size="${Math.min(3.4, p.w / Math.max(6, t.length * .62)).toFixed(2)}" text-anchor="middle" fill="#64748b">${escH(t)}</text>`;
  }
  function dDiger(p) {
    const { x, y, w, h } = p;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, 'url(#gWhite2)', '#9ca3af', .3, 1.5)}</g>`;
    s += vidaSirasi(x + 1, y + 2, w - 2, Math.max(2, Math.floor(w / 9)), Math.min(1.8, w / 10), '#4b5563');
    if (markaYaz(p.marka)) s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 17).toFixed(2)}" font-size="${Math.min(2.4, w / 8).toFixed(2)}" text-anchor="middle" font-weight="bold" fill="${markaRenk(p.marka)}">${escH(markaYaz(p.marka))}</text>`;
    s += etiket(p, y + 20, 5.5);
    if (w >= 20) s += `<text x="${(x + w / 2).toFixed(2)}" y="${(y + 31).toFixed(2)}" font-size="1.7" text-anchor="middle" fill="#374151">${escH(kes(p.tip, Math.floor(w / .95)))}</text>`;
    else if (h > 60) s += dikYazi(x + w / 2 + .7, y + h - 6, kes(p.tip, Math.floor((h - 46) / 1.2)), Math.min(1.8, w * .2));
    return s;
  }
  // WAGO TOPJOB S itmeli klemens (2002-120x tekli, 2002-2201 çift katlı)
  function dTerm(p) {
    const { x, y, h } = p, n = p.klemens;
    let s = '', cx = x;
    const stop = sx => RF(sx, y - 3, 4.5, h + 6, '#8f959b', '#5b6168', .2, .8) + screw(sx + 2.25, y + h - 6, 1.5);
    s += stop(cx) + vtag(cx + .2, y - 2.5, 4.1, 16, p.bmk); cx += 5;
    const isaret = (tx, my, mh, txt, soluk) => {
      const lx = (tx + KLEMENS_W / 2 + .65).toFixed(2), ly = my.toFixed(2);
      return RF(tx + .7, my - mh / 2, KLEMENS_W - 1.4, mh, soluk ? '#eef0f2' : '#ffffff', '#9ca3af', .15, .3) +
        `<text x="${lx}" y="${ly}" font-size="1.7" text-anchor="middle" fill="${soluk ? '#9ca3af' : '#111'}" transform="rotate(-90 ${lx} ${ly})">${escH(kes(txt, Math.floor(mh / 1.05)))}</text>`;
    };
    p.kl.forEach((t, i) => {
      const tx = cx + i * KLEMENS_W, renk = klRenk(t), cift = t.cift;
      const th = cift ? KLH.cift.h : KLH.tek.h, ty = y + (h - th) / 2;
      const fill = renk === 'mavi' ? 'url(#gTermBlue)' : (renk === 'pe' ? 'url(#pPE)' : (renk === 'siyah' ? 'url(#gTermBlack)' : (renk === 'kirmizi' ? 'url(#gTermRed)' : 'url(#gTermGray)')));
      s += RF(tx + .15, ty, KLEMENS_W - .3, th, fill, '#4b5158', .18, .4);
      const giris = cift ? [ty + 2.2, ty + 12.2, ty + th - 17.6, ty + th - 7.6] : [ty + 2.4, ty + th - 8];
      if (cift) s += RF(tx + .15, ty + 10.3, KLEMENS_W - .3, .6, '#000', null, 0, 0, ' fill-opacity=".25"') + RF(tx + .15, ty + th - 10.9, KLEMENS_W - .3, .6, '#000', null, 0, 0, ' fill-opacity=".25"') + RF(tx + .15, ty + th / 2 - .3, KLEMENS_W - .3, .6, '#000', null, 0, 0, ' fill-opacity=".3"');
      giris.forEach(gy => { s += RF(tx + 1, gy, KLEMENS_W - 2, 3.3, '#111418', null, 0, .5) + RF(tx + 1.6, gy + 3.9, KLEMENS_W - 3.2, 1.1, '#000', null, 0, .3, ' fill-opacity=".55"'); });
      if (cift) {
        s += isaret(tx, ty + 24.5, 15, t.ust ? t.ust.lbl : 'yedek', !t.ust || t.ust.bos);
        s += isaret(tx, ty + th - 24.5, 15, t.alt ? t.alt.lbl : 'yedek', !t.alt || t.alt.bos);
      } else s += isaret(tx, ty + th / 2, 12, t.tek ? t.tek.lbl : '', t.tek && t.tek.bos);
    });
    cx += n * KLEMENS_W;
    s += RF(cx, y + 1, 1.6, h - 2, '#7d8389', '#4b5158', .15, .3); cx += 2.1;
    s += stop(cx);
    return s;
  }
  function dDuct(d) {
    const hor = d.w > d.h;
    const x = hor ? Math.max(d.x, KENAR + DW) : d.x, w = hor ? Math.min(d.x + d.w, PL.w - KENAR - DW) - x : d.w, y = d.y, h = d.h;
    let s = `<g filter="url(#fSh)">${RF(x, y, w, h, hor ? 'url(#gDuctH)' : 'url(#gDuctV)', '#6b7075', .3, .6)}</g>`;
    if (hor) {
      for (let q = x + 3; q < x + w - 3; q += 6.5) s += RF(q, y, 2.6, 8, '#5f646a') + RF(q, y + h - 8, 2.6, 8, '#5f646a');
      s += RF(x, y + 7, w, h - 14, 'url(#gCoverH)', '#7d8287', .25, .8) + `<line x1="${x + 2}" y1="${y + 9}" x2="${x + w - 2}" y2="${y + 9}" stroke="#fff" stroke-opacity=".5" stroke-width=".4"/>`;
    } else {
      for (let q = y + 3; q < y + h - 3; q += 6.5) s += RF(x, q, 8, 2.6, '#5f646a') + RF(x + w - 8, q, 8, 2.6, '#5f646a');
      s += RF(x + 7, y, w - 14, h, 'url(#gCoverV)', '#7d8287', .25, .8) + `<line x1="${x + 9}" y1="${y + 2}" x2="${x + 9}" y2="${y + h - 2}" stroke="#fff" stroke-opacity=".5" stroke-width=".4"/>`;
    }
    return s;
  }
  function dRail(r) {
    const x0 = RAIL_X0, x1 = RAIL_X1, y = r.y;
    let s = RF(x0, y - 17.5, x1 - x0, 35, 'url(#gRail)', '#8d9297', .25, .5) + RF(x0, y - 12.5, x1 - x0, 25, 'url(#gRail2)', '#a3a8ad', .2, 0);
    for (let q = x0 + 12; q < x1 - 20; q += 25) s += RF(q, y - 2.6, 15, 5.2, '#7b8086', '#5f646a', .15, 2.6);
    s += screw(x0 + 5, y, 2.4) + screw(x1 - 5, y, 2.4);
    return s;
  }
  // cihazlardan kanallara giden teller (üst ve alt)
  function kablolar(p) {
    const r = p.rail, yu = r.ustKanal - 7, ya = r.altKanal + 7;
    const top = [], bot = [], k = p.tur, { x, w } = p;
    const yay = (n, a, b) => Array.from({ length: n }, (_, i) => a + (b - a) * (n === 1 ? .5 : i / (n - 1)));
    if (k === 'kacakAkim') { const n = w >= 70 ? 4 : 2; for (let i = 0; i < n; i++) { const cx = x + w * (i + .5) / n, c = i === n - 1 ? KABLO.N : KABLO.L; top.push([cx, c]); bot.push([cx, c]); } }
    if (k === 'sigorta') { const n = Math.max(1, Math.round(w / 18)); for (let i = 0; i < n; i++) { const cx = x + w * (i + .5) / n; bot.push([cx, KABLO.L]); if (!kopruluMu(p) || i > 0) top.push([cx, KABLO.L]); } }
    if (k === 'motorKoruma' || k === 'kontaktor' || k === 'anaSalter') { for (let i = 0; i < 3; i++) { const cx = x + w * (i + .5) / (k === 'kontaktor' ? 4 : 3); top.push([cx, KABLO.L]); bot.push([cx, KABLO.L]); } if (k === 'kontaktor') top.push([x + w * 3.5 / 4, KABLO.SIG]); }
    if (k === 'gucKaynagi') { const n = w < 28 ? 2 : 3; [KABLO.DC, KABLO.DC, KABLO.V0].slice(3 - n).forEach((c, i) => top.push([x + 1.5 + (w - 3) * (i + .5) / n, c])); }
    if (k === 'priz') [KABLO.L, KABLO.N, KABLO.PE].forEach((c, i) => top.push([x + 2 + (w - 4) * (i + .5) / 3, c]));
    if (k === 'guvenlikRolesi') [0, 1, 2, 3].forEach(i => { const cx = x + w * (.15 + i * .233); top.push([cx, KABLO.DC]); bot.push([cx, i % 2 ? KABLO.V0 : KABLO.DC]); });
    if (k === 'switch') top.push([x + w / 2 - 6, KABLO.DC], [x + w / 2 + 6, KABLO.V0]);
    if (k === 'role') { const a = x + Math.min(1.8, w * .2), b = x + w - Math.min(1.8, w * .2); top.push([a, KABLO.SIG], [b, KABLO.V0]); bot.push([a, KABLO.L], [b, KABLO.L]); }
    if (k === 'plc') { const n = Math.max(4, Math.min(16, Math.floor(w / 7))); yay(n, x + 8, x + w - 8).forEach(cx => { top.push([cx, KABLO.SIG]); bot.push([cx, KABLO.SIG]); }); }
    if (k === 'modul') { const n = Math.max(2, Math.min(8, Math.floor(w / 6))); yay(n, x + 3, x + w - 3).forEach(cx => { top.push([cx, KABLO.SIG]); bot.push([cx, KABLO.SIG]); }); }
    if (k === 'surucu') { yay(3, x + 8, x + w - 8).forEach((cx, i) => { bot.push([cx, [KABLO.L, KABLO.N, KABLO.PE][i]]); top.push([cx, KABLO.SIG]); }); }
    if (k === 'diger') yay(2, x + w * .3, x + w * .7).forEach(cx => top.push([cx, KABLO.SIG]));
    if (k === 'klemens') {
      p.kl.forEach((t, i) => {
        const cx = x + 5 + i * KLEMENS_W + KLEMENS_W / 2, renk = klRenk(t);
        if (p.bmk === PLS_) {
          top.push([cx - 1.2, SAHA[i % SAHA.length]]); bot.push([cx - 1.2, KABLO.SIG]);
          if (t.cift && t.alt && !t.alt.bos) { top.push([cx + 1.2, SAHA[(i + 4) % SAHA.length]]); bot.push([cx + 1.2, KABLO.SIG]); }
        } else if (p.bmk === DCS_ && t.cift) {
          top.push([cx - 1.2, KABLO.DC], [cx + 1.2, KABLO.V0]); bot.push([cx - 1.2, KABLO.DC], [cx + 1.2, KABLO.V0]);
        } else {
          const o = t.tek || t.ust || {};
          if (o.bos) return;
          const guc = renk === 'pe' ? KABLO.PE : (renk === 'mavi' ? KABLO.N : (/^[+\-0]|V$/i.test(S_(o.lbl)) ? KABLO.DC : KABLO.L));
          top.push([cx, guc]); bot.push([cx, guc]);
        }
      });
    }
    let s = '';
    top.forEach(t => { s += wire(t[0], yu, p.y + 3, t[1]); });
    bot.forEach(t => { s += wire(t[0], p.y + p.h - 3, ya, t[1]); });
    if (k === 'gucKaynagi') { const n = 3; [KABLO.L, KABLO.N, KABLO.PE].forEach((c, i) => { s += wire(x + 1.5 + (w - 3) * (i + .5) / n, p.y + p.h - 3, Math.max(ya, p.y + p.h + 2), c); }); }
    return s;
  }
  function ethKablo() {
    let s = '';
    const sw = placed.find(p => p.tur === 'switch'), plc = placed.find(p => p.tur === 'plc');
    const renk = ['#16a34a', '#2563eb', '#6b7280', '#ca8a04', '#7c3aed'];
    if (sw && sw.portY) {
      const hedef = sw.rail.altKanal + 7, n = Math.min(sw.portY.length, Math.max(2, Math.min(5, NETN || 3)));
      for (let i = 0; i < n; i++) {
        const py = sw.portY[i], sx = sw.x + sw.w / 2 + 7, ex = sw.x + sw.w + 8 + i * 6;
        const d = `M ${sx.toFixed(2)} ${py.toFixed(2)} L ${(ex - 4).toFixed(2)} ${py.toFixed(2)} Q ${ex.toFixed(2)} ${py.toFixed(2)} ${ex.toFixed(2)} ${(py + 4).toFixed(2)} L ${ex.toFixed(2)} ${hedef.toFixed(2)}`;
        s += `<path d="${d}" fill="none" stroke="#0b1220" stroke-opacity=".45" stroke-width="3.6" stroke-linecap="round"/><path d="${d}" fill="none" stroke="${renk[i % renk.length]}" stroke-width="2.8" stroke-linecap="round"/>`;
        s += RF(sx - 1, py - 2.6, 6, 5.2, '#cbd5e1', '#64748b', .2, .6);
      }
    }
    if (plc && plc.h > 60) {
      const lx = plc.x + (/\bAS\d{3}/i.test(plc.tip) && plc.w >= 80 ? 11 : 10), ly = plc.y + plc.h - (/\bAS\d{3}/i.test(plc.tip) && plc.w >= 80 ? 18.5 : 21);
      const d2 = `M ${lx.toFixed(2)} ${ly.toFixed(2)} L ${lx.toFixed(2)} ${(plc.rail.altKanal + 7).toFixed(2)}`;
      s += `<path d="${d2}" fill="none" stroke="#0b1220" stroke-opacity=".45" stroke-width="3.6" stroke-linecap="round"/><path d="${d2}" fill="none" stroke="#16a34a" stroke-width="2.8" stroke-linecap="round"/>`;
      s += RF(lx - 4, ly - 2, 8, 6, '#cbd5e1', '#64748b', .2, .6);
    }
    return s;
  }
  function cihazCiz(p) {
    switch (p.tur) {
      case 'kacakAkim': case 'sigorta': return dModular(p);
      case 'gucKaynagi': return dPsu(p);
      case 'plc': return dPlc(p);
      case 'modul': return dModul(p);
      case 'guvenlikRolesi': return dGuvenlik(p);
      case 'switch': return dSw(p);
      case 'role': return dRelay(p);
      case 'priz': return dSocket(p);
      case 'klemens': return dTerm(p);
      case 'kontaktor': return dKontaktor(p);
      case 'motorKoruma': return dMotorKoruma(p);
      case 'surucu': return dSurucu(p);
      case 'anaSalter': return dAnaSalter(p);
      case 'yedek': return dRes(p);
      default: return dDiger(p);
    }
  }
  function plakaIcerik() {
    let s = `<g filter="url(#fSh2)">${RF(0, 0, PL.w, PL.h, 'url(#gPlate)', '#9aa1a8', .5, 1.5)}</g>`;
    s += RF(2, 2, PL.w - 4, PL.h - 4, 'none', '#ffffff', .6, 1, ' stroke-opacity=".45"');
    DELIK.forEach(q => { s += `<circle cx="${q[0]}" cy="${q[1]}" r="7.5" fill="#b7bdc3" stroke="#8a9198" stroke-width=".3"/>` + screw(q[0], q[1], 5.5); });
    rails.forEach(r => { s += dRail(r); });
    placed.forEach(p => { if (!p.yedek) s += kablolar(p); });
    ducts.filter(d => d.w < d.h).forEach(d => { s += dDuct(d); });
    ducts.filter(d => d.w >= d.h).forEach(d => { s += dDuct(d); });
    let cihaz = '';
    placed.forEach(p => { cihaz += cihazCiz(p); });
    s += cihaz + dKopru() + ethKablo();
    return s;
  }
  // pano iç perspektifi (temsili) + kablo giriş rakorları
  const SC = { x0: -140, y0: -120, x1: PL.w + 140, y1: PL.h + 160 };
  function panoSahnesi() {
    const bk = { x0: -23, y0: -33, x1: PL.w + 23, y1: PL.h + 33 }, fr = { x0: -112, y0: -92, x1: PL.w + 112, y1: PL.h + 112 };
    let s = RF(SC.x0, SC.y0, SC.x1 - SC.x0, SC.y1 - SC.y0, '#f3f4f6');
    s += RF(fr.x0 - 22, fr.y0 - 22, (fr.x1 - fr.x0) + 44, (fr.y1 - fr.y0) + 44, '#e5e7ea', '#b9bec4', .6, 8);
    s += RF(fr.x0 - 4, fr.y0 - 4, (fr.x1 - fr.x0) + 8, (fr.y1 - fr.y0) + 8, '#d8dce0', '#a5abb2', .5, 3);
    s += `<polygon points="${fr.x0},${fr.y0} ${fr.x1},${fr.y0} ${bk.x1},${bk.y0} ${bk.x0},${bk.y0}" fill="url(#gWallT)"/>`;
    s += `<polygon points="${fr.x0},${fr.y1} ${fr.x1},${fr.y1} ${bk.x1},${bk.y1} ${bk.x0},${bk.y1}" fill="url(#gFloor)"/>`;
    s += `<polygon points="${fr.x0},${fr.y0} ${bk.x0},${bk.y0} ${bk.x0},${bk.y1} ${fr.x0},${fr.y1}" fill="url(#gWallL)"/>`;
    s += `<polygon points="${fr.x1},${fr.y0} ${bk.x1},${bk.y0} ${bk.x1},${bk.y1} ${fr.x1},${fr.y1}" fill="url(#gWallR)"/>`;
    s += RF(bk.x0, bk.y0, bk.x1 - bk.x0, bk.y1 - bk.y0, 'url(#gBack)', '#b4bac0', .4);
    [[fr.x0, fr.y0, bk.x0, bk.y0], [fr.x1, fr.y0, bk.x1, bk.y0], [fr.x0, fr.y1, bk.x0, bk.y1], [fr.x1, fr.y1, bk.x1, bk.y1]].forEach(q => { s += `<line x1="${q[0]}" y1="${q[1]}" x2="${q[2]}" y2="${q[3]}" stroke="#aeb4ba" stroke-width=".6"/>`; });
    [fr.y0 + 90, fr.y1 - 120].forEach(hy => { s += RF(fr.x0 - 18, hy, 10, 34, '#9aa0a6', '#6b7178', .3, 2); });
    s += `<circle cx="${fr.x1 + 11}" cy="${(fr.y0 + fr.y1) / 2}" r="5" fill="#374151"/>`;
    const a = PL.w * .093, b = PL.w * .747;
    if (UST) s += `<polygon points="${a},-84 ${b},-84 ${b - 8},-42 ${a + 8},-42" fill="#e4e7ea" stroke="#b9bec4" stroke-width=".5"/>`;
    else s += `<polygon points="${a},${PL.h + 84} ${b},${PL.h + 84} ${b - 8},${PL.h + 42} ${a + 8},${PL.h + 42}" fill="#e4e7ea" stroke="#b9bec4" stroke-width=".5"/>`;
    return s;
  }
  function girisKablolari() {
    const gy = UST ? -62 : PL.h + 62, hedef = UST ? KENAR + 6 : yAlt - 6;
    const rk = [[PL.w * .2, gy], [PL.w * .373, gy], [PL.w * .547, gy]];
    let s = '';
    rk.forEach((g, i) => {
      [-4, 0, 4].slice(0, i === 2 ? 2 : 3).forEach((dx, j) => {
        const sx = g[0] + dx * 1.6, ex = g[0] - 30 + i * 20 + j * 14;
        const d = UST ? `M ${sx} ${g[1] + 2} C ${sx} -10 ${ex} -5 ${ex} ${hedef}` : `M ${sx} ${g[1] - 2} C ${sx} ${PL.h + 10} ${ex} ${PL.h + 5} ${ex} ${hedef}`;
        s += `<path d="${d}" fill="none" stroke="#0b1220" stroke-opacity=".35" stroke-width="${7.4 - j}" stroke-linecap="round"/><path d="${d}" fill="none" stroke="url(#gCable)" stroke-width="${6.4 - j}" stroke-linecap="round"/>`;
      });
    });
    rk.forEach(g => { s += `<ellipse cx="${g[0]}" cy="${g[1]}" rx="17" ry="8" fill="#6b7280" stroke="#374151" stroke-width=".5"/><ellipse cx="${g[0]}" cy="${g[1] + 1.2}" rx="11" ry="5" fill="#9ca3af"/>`; });
    return s;
  }

  // ---------- kapak (önden görünüş, pano sol üst köşe orijin, mm) ----------
  function kapakCiz() {
    let s = `<g filter="url(#fSh2)">${RF(0, 0, PW, PH, 'url(#gGovde)', '#9aa1a8', .6, 6)}</g>`;
    const cam = PJ.kapakMalzeme === 'cam';
    KAPAKLAR.forEach(k => {
      s += RF(k[0], 3, k[1], PH - 6, 'url(#gKapak)', '#a7adb3', .5, 4) + RF(k[0] + 6, 9, k[1] - 12, PH - 18, cam ? 'url(#gCam)' : 'none', '#ffffff', .8, 3, ' stroke-opacity=".55"');
    });
    if (CIFTK) s += `<line x1="${PW / 2}" y1="3" x2="${PW / 2}" y2="${PH - 3}" stroke="#6b7178" stroke-width="1.4"/>`;
    KAPAK.forEach(e => {
      const x = e.cx - e.w / 2, y = e.cy - e.h / 2, bt = Math.max(9, Math.min(14, PW / 60));
      if (e.tur === 'anaSalter') {
        s += `<g filter="url(#fSh)">${RF(x, y, e.w, e.h, '#facc15', '#a16207', .6, 5)}</g>`;
        s += `<text x="${e.cx - e.w * .36}" y="${e.cy - e.h * .28}" font-size="${(e.h * .13).toFixed(1)}" font-weight="bold" fill="#111" text-anchor="middle">0</text><text x="${e.cx + e.w * .36}" y="${e.cy - e.h * .28}" font-size="${(e.h * .13).toFixed(1)}" font-weight="bold" fill="#111" text-anchor="middle">I</text>`;
        s += `<circle cx="${e.cx}" cy="${e.cy}" r="${(Math.min(e.w, e.h) * .28).toFixed(1)}" fill="#b91c1c" stroke="#7f1d1d" stroke-width=".6"/>`;
        s += `<g filter="url(#fSh)">${RF(e.cx - e.w * .43, e.cy - 7.5, e.w * .86, 15, '#dc2626', '#7f1d1d', .6, 7.5)}</g>` + RF(e.cx - e.w * .39, e.cy - 5.5, e.w * .78, 4, '#ffffff', null, 0, 2, ' fill-opacity=".3"');
        s += tag(e.cx - 16, y + e.h + 4, 32, e.bmk, bt);
      } else if (e.tur === 'usb' || e.tur === 'buton' || e.tur === 'lamba') {
        const r = Math.min(e.w, e.h) / 2;
        const renk = e.tur === 'usb' ? '#2b3036' : (/kırmızı|stop|reset|red/i.test(e.tip) ? '#dc2626' : /yeşil|start|green/i.test(e.tip) ? '#16a34a' : /sarı|yellow/i.test(e.tip) ? '#facc15' : /mavi|blue/i.test(e.tip) ? '#2563eb' : '#e5e7eb');
        s += `<g filter="url(#fSh)"><circle cx="${e.cx}" cy="${e.cy}" r="${r}" fill="#1f2328" stroke="#000" stroke-width=".5"/></g><circle cx="${e.cx}" cy="${e.cy}" r="${(r * .73).toFixed(2)}" fill="${renk}"/>`;
        if (e.tur === 'usb') s += RF(e.cx - 6.5, e.cy - 3, 13, 6, '#d1d5db', '#6b7280', .4, .6) + RF(e.cx - 5, e.cy - 1.2, 10, 2.4, '#111', null, 0, .3);
        if (e.tur === 'lamba') s += `<circle cx="${e.cx - r * .2}" cy="${e.cy - r * .2}" r="${(r * .25).toFixed(2)}" fill="#fff" fill-opacity=".5"/>`;
        s += tag(e.cx - 16, e.cy + r + 4, 32, e.bmk, bt);
      } else if (e.tur === 'fan' || e.tur === 'filtre') {
        s += `<g filter="url(#fSh)">${RF(x, y, e.w, e.h, '#dde1e5', '#8f959b', .7, 8)}</g>` + RF(x + 9, y + 9, e.w - 18, e.h - 18, '#c9ced3', '#9aa0a6', .5, 4);
        const nLam = Math.max(1, Math.floor((e.h - 30) / 12.3) + 1);
        for (let q = 0; q < nLam; q++) s += RF(x + 14, y + 15 + q * 12.3, e.w - 28, 6.2, '#8f959b', null, 0, 2) + RF(x + 14, y + 15 + q * 12.3, e.w - 28, 1.6, '#ffffff', null, 0, 1, ' fill-opacity=".5"');
        [[x + 6, y + 6], [x + e.w - 6, y + 6], [x + 6, y + e.h - 6], [x + e.w - 6, y + e.h - 6]].forEach(q => { s += `<circle cx="${q[0]}" cy="${q[1]}" r="2.6" fill="#b7bdc3" stroke="#6b7178" stroke-width=".4"/>`; });
        s += tag(e.cx - 22, y + e.h + 5, 44, e.bmk, bt);
        s += `<text x="${e.cx}" y="${(y + e.h + 9 + bt * 1.55).toFixed(1)}" font-size="${(bt * .6).toFixed(1)}" text-anchor="middle" fill="#374151">${escH(e.tur === 'fan' ? 'fan (hava girişi)' : 'çıkış filtresi')}</text>`;
      } else if (e.tur === 'hmi') {
        s += `<g filter="url(#fSh)">${RF(x, y, e.w, e.h, '#2b2f35', '#0b0d10', .6, 4)}</g>` + RF(x + e.w * .06, y + e.h * .08, e.w * .88, e.h * .78, 'url(#gEkran)', '#0b0d10', .4, 1.5);
        s += `<text x="${e.cx}" y="${y + e.h * .5}" font-size="${(e.h * .09).toFixed(1)}" text-anchor="middle" fill="#93c5fd">HMI</text>`;
        s += tag(e.cx - 20, y + e.h + 4, 40, e.bmk, bt);
      } else if (e.tur === 'etiket') {
        s += `<polygon points="${e.cx},${y} ${x + e.w},${y + e.h} ${x},${y + e.h}" fill="#facc15" stroke="#111" stroke-width="3" stroke-linejoin="round"/>`;
        const k = e.h / 52;
        s += `<path d="M ${e.cx + 3 * k} ${y + 14 * k} L ${e.cx - 7 * k} ${y + 32 * k} L ${e.cx + 1 * k} ${y + 32 * k} L ${e.cx - 4 * k} ${y + 46 * k} L ${e.cx + 9 * k} ${y + 27 * k} L ${e.cx + 1 * k} ${y + 27 * k} L ${e.cx + 7 * k} ${y + 14 * k} Z" fill="#111"/>`;
      } else if (e.tur === 'kilit') {
        s += `<circle cx="${e.cx}" cy="${e.cy}" r="10" fill="#2b2f33" stroke="#111" stroke-width=".5"/><circle cx="${e.cx}" cy="${e.cy}" r="7" fill="#454b52"/>` + RF(e.cx - 1.6, e.cy - 6, 3.2, 12, '#a3a9b0', null, 0, .8);
      } else {
        s += `<g filter="url(#fSh)">${RF(x, y, e.w, e.h, '#e5e7eb', '#6b7280', .6, 3)}</g>` + RF(x + 5, y + 5, e.w - 10, e.h * .45, '#111827', null, 0, 1.5);
        s += tag(e.cx - 16, y + e.h + 4, 32, e.bmk, bt);
      }
    });
    return s;
  }

  // ---------- sayfalar: görsel ----------
  function gorselSayfa1() {
    const ax = 14, ay = 13, aw = 397, ah = 246;
    const sw = SC.x1 - SC.x0, sh = SC.y1 - SC.y0, k = Math.min(aw / sw, ah / sh);
    const ox = ax + (aw - sw * k) / 2 - SC.x0 * k, oy = ay + (ah - sh * k) / 2 - SC.y0 * k;
    let s = `<g transform="translate(${ox.toFixed(3)} ${oy.toFixed(3)}) scale(${k.toFixed(5)})">${panoSahnesi()}${plakaIcerik()}${girisKablolari()}</g>`;
    s += `<rect x="16" y="14" width="186" height="9" fill="#ffffff" fill-opacity=".85"/>` + T(18, 20, 'Pano iç görünüşü — montaj plakası ve cihazlar ölçekli, pano gövdesi temsili perspektif, kablo girişi ' + (UST ? 'üstten' : 'alttan'), { s: 2.4, b: true });
    return s;
  }
  function gorselSayfa2() {
    const k = olcek(PL.w, PL.h, 300, 212), S = 1 / k, PX = 26, PY = 37;
    const X = v => +(PX + v * S).toFixed(2), Y = v => +(PY + v * S).toFixed(2);
    let s = T(16, 19, 'Montaj plakası ' + (PL.ad ? PL.ad + ' — ' : '') + yaz(PL.w) + ' × ' + yaz(PL.h) + ' mm · ölçek ' + kYaz(k) + ' · cihazlar gerçek ölçülerinde', { s: 2.6, b: true });
    s += T(16, 23.5, 'Kablo girişi ' + (UST ? 'üstten' : 'alttan') + ' · kanal ' + KANALAD + ' · ' + rails.length + ' ray · pano ' + PANOAD, { s: 2.1, c: 'xr' });
    s += `<g transform="translate(${PX} ${PY}) scale(${S.toFixed(5)})">${plakaIcerik()}</g>`;
    s += dimH(X(0), X(PL.w), Y(0) - 8, yaz(PL.w), true);
    s += dimV(Y(0), Y(PL.h), X(0) - 8, yaz(PL.h));
    const mx = X(PL.w) + 3;
    s += L(mx, Y(0), mx, Y(PL.h), 'dim');
    DIKEY.forEach(m => { s += L(mx - 1, Y(m[0]), mx + 1, Y(m[0]), 'dim') + T(mx + 1.6, Y(m[0]) + .7, yaz(m[0]) + (m[1] ? ' ' + m[1] : ''), { s: 1.7, b: m[1].charAt(0) === 'R', c: m[1].charAt(0) === 'R' ? '' : 'xr' }); });
    s += T(mx - 1, Y(PL.h) + 4, 'R = ray ekseni, K = kanal (üstten mm)', { s: 1.6, c: 'xr' });
    const tx = 338, ty = 30, tw = 75;
    const rows = placed.filter(p => !p.yedek);
    const rh = Math.max(2.5, Math.min(4.1, 130 / (rows.length + 1))), fs = Math.min(1.6, rh * .4);
    const cols = [{ h: 'BMK', w: 10 }, { h: 'Tip', w: 33 }, { h: 'G × Y × D', w: 26 }, { h: 'Ray', w: 6 }];
    s += T(tx, ty - 3, 'Plakadaki cihazlar', { s: 2.8, b: true }) + R(tx, ty, tw, rh, 'hd');
    let cx = tx; cols.forEach(c => { s += T(cx + .8, ty + rh * .7, c.h, { s: Math.min(1.7, rh * .42), b: true }); cx += c.w; });
    rows.forEach((p, i) => {
      const yy = ty + rh * (i + 1);
      if (i % 2) s += R(tx, yy, tw, rh, 'zebra');
      cx = tx; [p.bmk, kes(cihazTip(p), 25), olcuYazi(p), String(p.rail.ri + 1)].forEach((v, j) => { s += T(cx + .8, yy + rh * .7, v, { s: fs, c: j === 2 && p.kontrol ? 'kt' : '' }); cx += cols[j].w; });
    });
    s += R(tx, ty, tw, rh * (rows.length + 1), 't');
    let ny = ty + rh * (rows.length + 1) + 6;
    if (ny < 215) {
      s += T(tx, ny, 'Kablo renkleri (öneri)', { s: 2.5, b: true }); ny += 4.2;
      [['#1f2124', 'L faz (siyah)'], ['#2f7de1', 'N nötr (mavi)'], ['#22a046', 'PE (sarı-yeşil)'], ['#1f3f9e', '+24 VDC (koyu mavi)'], ['#6d9ee8', '0 V (açık mavi)'], ['#2563eb', 'PLC sinyal'], ['#16a34a', 'Ethernet']].forEach(q => {
        if (ny > 245) return;
        s += `<rect x="${tx}" y="${ny - 2.3}" width="8" height="2.5" fill="${q[0]}"/>` + T(tx + 10, ny, q[1], { s: 1.8 }); ny += 3.6;
      });
      ny += 1.5;
    }
    const kd = kapakDisi();
    if (kd.length && ny < 230) {
      s += T(tx, ny, 'Kapakta (sayfa 3)', { s: 2.5, b: true }); ny += 4;
      kd.forEach(e => { if (ny > 240) return; const r = kapakSatir(e); s += T(tx, ny, r[0], { s: 1.8, b: true }) + T(tx + 9, ny, kes(r[1], 52), { s: 1.7 }); ny += 3.5; });
      ny += 2;
    }
    s += notKutusu(tx, ny, tw, OTONOT.concat(NOTLAR), 'Notlar', 250);
    return s;
  }
  function gorselSayfa3() {
    const k = olcek(PW, PH, 270, 205), S = 1 / k, PX = 30, PY = 40;
    const X = v => +(PX + v * S).toFixed(2), Y = v => +(PY + v * S).toFixed(2);
    const ok = (x, y, yon) => yon === 'h' ? `<polygon points="${x},${y} ${x + 1.6},${y - .6} ${x + 1.6},${y + .6}" fill="#374151"/>` : `<polygon points="${x},${y} ${x - .6},${y + 1.6} ${x + .6},${y + 1.6}" fill="#374151"/>`;
    const okR = (x, y, yon) => yon === 'h' ? `<polygon points="${x},${y} ${x - 1.6},${y - .6} ${x - 1.6},${y + .6}" fill="#374151"/>` : `<polygon points="${x},${y} ${x - .6},${y - 1.6} ${x + .6},${y - 1.6}" fill="#374151"/>`;
    let s = T(16, 19, 'Pano kapakları önden görünüş — ' + PANOAD + ' (' + PW + ' G × ' + PH + ' Y × ' + PDp + ' D, ' + KAPAKYAZI + ') · ölçek ' + kYaz(k), { s: 2.6, b: true });
    s += T(16, 23.5, 'Ölçüler panonun sol üst köşesinden eleman merkezlerine (mm).', { s: 2.1, c: 'xr' });
    s += `<g transform="translate(${PX} ${PY}) scale(${S.toFixed(5)})">${kapakCiz()}</g>`;
    const yT = Y(0) - 9, yS = Y(0) - 4;
    s += L(X(0), yT, X(PW), yT, 'dim') + ok(X(0), yT, 'h') + okR(X(PW), yT, 'h') + T((X(0) + X(PW)) / 2, yT - 1, String(PW), { s: 2.2, a: 'middle' });
    if (CIFTK) s += L(X(0), yS, X(PW / 2), yS, 'dim') + ok(X(0), yS, 'h') + okR(X(PW / 2), yS, 'h') + T((X(0) + X(PW / 2)) / 2, yS - 1, yaz(PW / 2) + ' (kapak ayrımı)', { s: 1.9, a: 'middle' });
    const xL = X(0) - 7;
    s += L(xL, Y(0), xL, Y(PH), 'dim') + ok(xL, Y(0), 'v') + okR(xL, Y(PH), 'v') + T(xL - 1.2, (Y(0) + Y(PH)) / 2, String(PH), { s: 2.2, a: 'middle', r: -90 });
    const yB = Y(PH) + 8, xR = X(PW) + 6;
    s += L(X(0), yB, X(PW), yB, 'dim') + T(X(0) - 1, yB + .7, '0', { s: 1.8, a: 'end' });
    s += L(xR, Y(0), xR, Y(PH), 'dim') + T(xR, Y(0) - 1.5, '0', { s: 1.8, a: 'middle' });
    const el = KAPAK.filter(e => e.tur !== 'etiket');
    Array.from(new Set(el.map(e => e.cx))).sort((a, b) => a - b).forEach((v, i) => {
      s += L(X(v), yB - 1.2, X(v), yB + 1.2, 'dim') + `<line x1="${X(v)}" y1="${Y(PH) + 1}" x2="${X(v)}" y2="${yB - 1.2}" class="dim" stroke-dasharray="1 1"/>` + T(X(v), yB + 4 + (i % 2) * 3, yaz(v), { s: 1.8, a: 'middle' });
    });
    Array.from(new Set(el.map(e => e.cy))).sort((a, b) => a - b).forEach(v => { s += L(xR - 1.2, Y(v), xR + 1.2, Y(v), 'dim') + T(xR + 2, Y(v) + .7, yaz(v), { s: 1.8 }); });
    const tx = 312, ty = 34, tw = 98;
    const rh = Math.max(3, Math.min(5, 150 / (KAPAK.length + 1)));
    const cols = [{ h: 'BMK', w: 10 }, { h: 'Eleman', w: 37 }, { h: 'Kapak', w: 8 }, { h: 'Merkez x ; y', w: 16 }, { h: 'Kesim', w: 27 }];
    s += T(tx, ty - 3, 'Kapaktaki elemanlar', { s: 2.8, b: true }) + R(tx, ty, tw, rh, 'hd');
    let cx = tx; cols.forEach(c => { s += T(cx + .8, ty + rh * .7, c.h, { s: 1.7, b: true }); cx += c.w; });
    KAPAK.forEach((e, i) => {
      const yy = ty + rh * (i + 1);
      if (i % 2) s += R(tx, yy, tw, rh, 'zebra');
      cx = tx;
      [e.bmk || '—', kes(e.tip, 30), e.kapak, yaz(e.cx) + ' ; ' + yaz(e.cy), kes(e.kesim, 22)].forEach((v, j) => { s += T(cx + .8, yy + rh * .68, v, { s: Math.min(1.55, rh * .34), c: e.kontrol && (j === 1 || j === 4) ? 'kt' : '' }); cx += cols[j].w; });
    });
    s += R(tx, ty, tw, rh * (KAPAK.length + 1), 't');
    const ny = ty + rh * (KAPAK.length + 1) + 7;
    const nt = ['Konumlar panonun sol üst köşesinden eleman merkezine (mm).'];
    if (KAPAK.some(e => e.kontrol)) nt.push('Kırmızı: ölçüsü / kesimi varsayılan, veri sayfasından doğrulanacak.');
    KAPAK.filter(e => e.not).forEach(e => nt.push((e.bmk ? e.bmk + ': ' : '') + e.not));
    s += notKutusu(tx, ny, tw, nt, 'Notlar', 250);
    return s;
  }

  // ---------- DXF (R12, 1:1 mm) ----------
  function dxfBas(o, ext, layers) {
    const p = (c, v) => { o.push(String(c)); o.push(typeof v === 'number' ? (+v.toFixed(3)).toString() : String(v)); };
    p(0, 'SECTION'); p(2, 'HEADER'); p(9, '$ACADVER'); p(1, 'AC1009'); p(9, '$INSBASE'); p(10, 0); p(20, 0); p(30, 0);
    p(9, '$EXTMIN'); p(10, ext[0]); p(20, ext[1]); p(30, 0); p(9, '$EXTMAX'); p(10, ext[2]); p(20, ext[3]); p(30, 0);
    p(9, '$LTSCALE'); p(40, 1); p(9, '$MEASUREMENT'); p(70, 1); p(0, 'ENDSEC');
    p(0, 'SECTION'); p(2, 'TABLES');
    p(0, 'TABLE'); p(2, 'LTYPE'); p(70, 2);
    p(0, 'LTYPE'); p(2, 'CONTINUOUS'); p(70, 0); p(3, 'Solid line'); p(72, 65); p(73, 0); p(40, 0);
    p(0, 'LTYPE'); p(2, 'DASHED'); p(70, 0); p(3, '__ __ __ __'); p(72, 65); p(73, 2); p(40, 12); p(49, 8); p(49, -4);
    p(0, 'ENDTAB');
    p(0, 'TABLE'); p(2, 'LAYER'); p(70, layers.length);
    layers.forEach(l => { p(0, 'LAYER'); p(2, l.n); p(70, 0); p(62, l.c); p(6, l.lt || 'CONTINUOUS'); });
    p(0, 'ENDTAB');
    p(0, 'TABLE'); p(2, 'STYLE'); p(70, 1); p(0, 'STYLE'); p(2, 'STANDARD'); p(70, 0); p(40, 0); p(41, 1); p(50, 0); p(71, 0); p(42, 2.5); p(3, 'arial.ttf'); p(4, ''); p(0, 'ENDTAB');
    p(0, 'ENDSEC');
    p(0, 'SECTION'); p(2, 'ENTITIES');
    return p;
  }
  const dxfU = s => S_(s).replace(/[^\x20-\x7E]/g, ch => '\\U+' + ch.charCodeAt(0).toString(16).toUpperCase().padStart(4, '0'));
  function dxfCizici(p, yd) {
    const line = (ly, x1, y1, x2, y2) => { p(0, 'LINE'); p(8, ly); p(10, x1); p(20, y1); p(30, 0); p(11, x2); p(21, y2); p(31, 0); };
    const poly = (ly, pts) => { p(0, 'POLYLINE'); p(8, ly); p(66, 1); p(10, 0); p(20, 0); p(30, 0); p(70, 1); pts.forEach(q => { p(0, 'VERTEX'); p(8, ly); p(10, q[0]); p(20, q[1]); p(30, 0); }); p(0, 'SEQEND'); p(8, ly); };
    const rect = (ly, x, y, w, h) => poly(ly, [[x, yd(y)], [x + w, yd(y)], [x + w, yd(y + h)], [x, yd(y + h)]]);
    const arc = (ly, cx, cy, r, a1, a2) => { p(0, 'ARC'); p(8, ly); p(10, cx); p(20, cy); p(30, 0); p(40, r); p(50, a1); p(51, a2); };
    const circle = (ly, cx, cy, r) => { p(0, 'CIRCLE'); p(8, ly); p(10, cx); p(20, yd(cy)); p(30, 0); p(40, r); };
    const text = (ly, x, y, h, s, rot, merkez) => {
      p(0, 'TEXT'); p(8, ly); p(10, x); p(20, y); p(30, 0); p(40, h); p(1, dxfU(s)); if (rot) p(50, rot);
      if (merkez === 'r') { p(72, 2); p(11, x); p(21, y); p(31, 0); }
      else if (merkez) { p(72, 1); p(11, x); p(21, y); p(31, 0); p(73, 2); }
    };
    return { line, poly, rect, arc, circle, text };
  }
  function plakaDxf() {
    const o = [];
    const layers = [{ n: 'PLAKA', c: 7 }, { n: 'DELIK', c: 7 }, { n: 'KAPAK_ACIKLIGI', c: 8, lt: 'DASHED' }, { n: 'KANAL', c: 8 }, { n: 'RAY', c: 9 },
      { n: 'GUC', c: 30 }, { n: 'PLC', c: 5 }, { n: 'GUVENLIK', c: 1 }, { n: 'AG', c: 6 }, { n: 'KLEMENS', c: 2 }, { n: 'DIGER', c: 3 }, { n: 'YEDEK', c: 8, lt: 'DASHED' }, { n: 'YAZI', c: 7 }, { n: 'OLCU', c: 3 }];
    const katman = { pw: 'GUC', ctl: 'PLC', saf: 'GUVENLIK', net: 'AG', trm: 'KLEMENS', oth: 'DIGER', res: 'YEDEK' };
    const p = dxfBas(o, [-60, -60, PL.w + 60, PL.h + 60], layers);
    const yd = y => PL.h - y;
    const d = dxfCizici(p, yd);
    d.rect('PLAKA', 0, 0, PL.w, PL.h);
    DELIK.forEach(q => {   // M8 için 9 × 14 oval
      const cx = q[0], cy = yd(q[1]);
      d.arc('DELIK', cx - 2.5, cy, 4.5, 90, 270); d.arc('DELIK', cx + 2.5, cy, 4.5, 270, 90);
      d.line('DELIK', cx - 2.5, cy + 4.5, cx + 2.5, cy + 4.5); d.line('DELIK', cx - 2.5, cy - 4.5, cx + 2.5, cy - 4.5);
    });
    if (PL.useful > 0) d.rect('KAPAK_ACIKLIGI', (PL.w - PL.useful) / 2, 0, PL.useful, PL.h);
    ducts.forEach(k => { d.rect('KANAL', k.x, k.y, k.w, k.h); d.text('KANAL', k.x + k.w / 2, yd(k.y + k.h / 2), Math.min(5, DW * .12), k.ad + '  KANAL ' + KANALAD, k.w > k.h ? 0 : 90, true); });
    rails.forEach((r, i) => {
      d.rect('RAY', RAIL_X0, r.y - 17.5, RAIL_X1 - RAIL_X0, 35);
      d.line('RAY', RAIL_X0, yd(r.y), RAIL_X1, yd(r.y));
      d.text('RAY', RAIL_X1 - 3, yd(r.y) - 1.5, 4, 'TS35 RAY ' + (i + 1) + ' - eksen alttan ' + yaz(PL.h - r.y) + ' mm', 0, 'r');
    });
    placed.forEach(q => {
      const ly = katman[q.c] || 'YAZI';
      d.rect(ly, q.x, q.y, q.w, q.h);
      if (q.klemens) for (let i = 1; i < q.klemens; i++) { const lx = q.x + KLEMENS_UC / 2 + i * KLEMENS_W; d.line(ly, lx, yd(q.y + 2), lx, yd(q.y + q.h - 2)); }
      const cx = q.x + q.w / 2, cy = yd(q.y + q.h / 2);
      if (q.w >= 40) { d.text(ly, cx, cy + 4, 6, q.bmk || 'YEDEK', 0, true); d.text(ly, cx, cy - 5, 3.5, kes(cihazTip(q), Math.floor(q.w / 2.4)), 0, true); }
      else d.text(ly, cx, cy, Math.min(5, q.w * .7), ((q.bmk || '') + '  ' + kes(cihazTip(q), Math.floor(q.h / 3.4))).trim(), 90, true);
    });
    d.line('OLCU', 0, PL.h + 20, PL.w, PL.h + 20); d.line('OLCU', 0, PL.h + 15, 0, PL.h + 25); d.line('OLCU', PL.w, PL.h + 15, PL.w, PL.h + 25);
    d.text('OLCU', PL.w / 2, PL.h + 24, 6, yaz(PL.w), 0, true);
    d.line('OLCU', -20, 0, -20, PL.h); d.line('OLCU', -25, 0, -15, 0); d.line('OLCU', -25, PL.h, -15, PL.h);
    d.text('OLCU', -24, PL.h / 2, 6, yaz(PL.h), 90, true);
    d.text('YAZI', 0, -20, 7, 'MONTAJ PLAKASI ' + (PL.ad ? PL.ad + '  ' : '') + yaz(PL.w) + ' x ' + yaz(PL.h) + '  -  ' + S_(META.projeNo) + (META.rev ? '  -  rev ' + META.rev : ''), 0, false);
    d.text('YAZI', 0, -32, 4.5, 'Pano ' + PANOAD + ' (' + PW + ' G x ' + PH + ' Y x ' + PDp + ' D). Olcek 1:1 mm. Kablo girisi ' + (UST ? 'ustte' : 'altta') + '. Kanal ' + KANALAD + ', klemens 5,2 mm.', 0, false);
    p(0, 'ENDSEC'); p(0, 'EOF');
    return o.join('\n');   // program dosyaya \r\n ile yazar
  }
  function kapakDxf() {
    const o = [];
    const layers = [{ n: 'PANO', c: 7 }, { n: 'KAPAK', c: 8 }, { n: 'KESIM', c: 1 }, { n: 'ELEMAN', c: 5 }, { n: 'KILIT', c: 8 }, { n: 'YAZI', c: 7 }, { n: 'OLCU', c: 3 }];
    const p = dxfBas(o, [-60, -60, PW + 60, PH + 60], layers);
    const yd = y => PH - y;
    const d = dxfCizici(p, yd);
    const tx = (ly, x, y, h, s, merkez) => d.text(ly, x, yd(y), h, s, 0, merkez);
    d.rect('PANO', 0, 0, PW, PH);
    KAPAKLAR.forEach(k => d.rect('KAPAK', k[0], 3, k[1], PH - 6));
    if (CIFTK) d.line('KAPAK', PW / 2, yd(3), PW / 2, yd(PH - 3));
    KAPAK.forEach(e => {
      const k = kesimOf(e);
      if (e.tur === 'kilit') { d.circle('KILIT', e.cx, e.cy, 10); return; }
      if (e.tur === 'etiket') { d.poly('ELEMAN', [[e.cx, yd(e.cy - e.h / 2)], [e.cx + e.w / 2, yd(e.cy + e.h / 2)], [e.cx - e.w / 2, yd(e.cy + e.h / 2)]]); return; }
      if (e.tur === 'usb' || e.tur === 'buton' || e.tur === 'lamba') d.circle('ELEMAN', e.cx, e.cy, Math.min(e.w, e.h) / 2);
      else d.rect('ELEMAN', e.cx - e.w / 2, e.cy - e.h / 2, e.w, e.h);
      if (k && k.cap) d.circle('KESIM', e.cx, e.cy, k.cap / 2);
      else if (k) d.rect('KESIM', e.cx - k.w / 2, e.cy - k.h / 2, k.w, k.h);
      else if (e.kesim) tx('KESIM', e.cx, e.cy, 4, 'KESIM: ' + e.kesim, true);
      d.line('OLCU', e.cx - 6, yd(e.cy), e.cx + 6, yd(e.cy)); d.line('OLCU', e.cx, yd(e.cy) - 6, e.cx, yd(e.cy) + 6);
      tx('YAZI', e.cx, e.cy + e.h / 2 + 12, 6, ((e.bmk ? e.bmk + '  ' : '') + kes(e.tip, 40)).trim(), true);
      tx('OLCU', e.cx, e.cy + e.h / 2 + 22, 4.5, 'merkez x=' + yaz(e.cx) + ' y=' + yaz(e.cy) + ' (sol ust koseden)' + (e.kesim ? '  kesim: ' + e.kesim : ''), true);
    });
    d.line('OLCU', 0, PH + 20, PW, PH + 20); tx('OLCU', PW / 2, -24, 6, String(PW), true);
    d.line('OLCU', -20, 0, -20, PH); tx('OLCU', -30, PH / 2, 6, String(PH), true);
    tx('YAZI', 0, PH + 20, 7, 'PANO KAPAKLARI ONDEN GORUNUS - ' + PANOAD + ' - ' + S_(META.projeNo) + (META.rev ? ' - rev ' + META.rev : ''), false);
    p(0, 'ENDSEC'); p(0, 'EOF');
    return o.join('\n');
  }

  // ---------- çıktı ----------
  // şema stilindeki "svg text { fill:#000 }" görseldeki renkli yazıları ezmesin
  for (const ss of Array.from(document.styleSheets)) { try { for (const r of Array.from(ss.cssRules)) if (r.selectorText === 'svg text' && r.style) r.style.removeProperty('fill'); } catch (e) { /* başka kaynaktan stil */ } }
  const stil = document.createElement('style');
  stil.textContent = '.plate{stroke:#000;stroke-width:.4;fill:#f3f4f6}.useful{stroke:#6b7280;stroke-width:.2;fill:none;stroke-dasharray:2 1}.duct{stroke:#6b7280;stroke-width:.2;fill:#d1d5db}' +
    '.rail{stroke:#9ca3af;stroke-width:.15;fill:#e5e7eb}.pw{stroke:#000;stroke-width:.25;fill:#fde68a}.ctl{stroke:#000;stroke-width:.25;fill:#bfdbfe}.saf{stroke:#000;stroke-width:.25;fill:#fecaca}' +
    '.net{stroke:#000;stroke-width:.25;fill:#c7d2fe}.trm{stroke:#000;stroke-width:.2;fill:#f5f5dc}.oth{stroke:#000;stroke-width:.25;fill:#e5e7eb}.res{stroke:#6b7280;stroke-width:.25;fill:none;stroke-dasharray:2 1.2}' +
    '.dim{stroke:#374151;stroke-width:.15;fill:none}svg.pg text.kt{fill:#c00}svg.pg text.xr{fill:#555}';
  document.head.appendChild(stil);
  document.body.classList.remove('onayli');

  const root = document.getElementById('root');
  const pg = (n, N, body, title, sub) => `<svg class="pg" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 420 297">${body}${frame(n, N, title, sub)}</svg>`;
  const defsSvg = `<svg xmlns="http://www.w3.org/2000/svg" width="0" height="0" style="position:absolute">${DEFS}</svg>`;
  const altBaslik = PANOAD + ' · plaka ' + yaz(PL.w) + ' × ' + yaz(PL.h) + (META.rev ? ' · rev ' + META.rev : '');
  const yerlesimPg = (n, N) => pg(n, N, yerlesimSayfasi(), 'Pano montaj plakası yerleşimi', altBaslik);
  const gorselPgs = (n0, N) => pg(n0, N, gorselSayfa1(), 'Pano iç görünüşü (görsel)', altBaslik) +
    pg(n0 + 1, N, gorselSayfa2(), 'Montaj plakası ölçülü yerleşim', 'cihazlar ve kanallar gerçek ölçülerinde · ' + altBaslik) +
    pg(n0 + 2, N, gorselSayfa3(), 'Kapak görünüşü ve kesimler', PANOAD + ' · ' + KAPAKYAZI);

  if (KIP === 'png') {
    document.body.style.overflow = 'hidden';
    root.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${SC.x0} ${SC.y0} ${SC.x1 - SC.x0} ${SC.y1 - SC.y0}" style="display:block;width:100vw;height:100vh;background:#f3f4f6">${DEFS}${panoSahnesi()}${plakaIcerik()}${girisKablolari()}</svg>`;
  } else if (KIP === 'kapakpng') {
    document.body.style.overflow = 'hidden';
    root.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-40 -40 ${PW + 80} ${PH + 80}" style="display:block;width:100vw;height:100vh;background:#f3f4f6">${DEFS}<rect x="-40" y="-40" width="${PW + 80}" height="${PH + 80}" fill="#f3f4f6"/>${kapakCiz()}</svg>`;
  } else if (KIP === 'dxf') {
    const a = document.createElement('pre'); a.id = 'dxfPlaka'; a.textContent = plakaDxf();
    const b = document.createElement('pre'); b.id = 'dxfKapak'; b.textContent = kapakDxf();
    root.innerHTML = '';
    root.appendChild(a); root.appendChild(b);
  } else if (KIP === 'yerlesim') {
    root.innerHTML = yerlesimPg(1, 1);
  } else if (KIP === 'gorsel') {
    root.innerHTML = defsSvg + gorselPgs(1, 3);
  } else {
    root.innerHTML = defsSvg + yerlesimPg(1, 4) + gorselPgs(2, 4);
  }
  document.title = S_(META.projeNo) + ' Pano yerleşimi';
  // özet (program --dump-dom ile okur)
  const oz = document.createElement('script'); oz.type = 'application/json'; oz.id = 'panoOzet';
  oz.textContent = JSON.stringify({ ray: rails.length, cihaz: placed.length, kapak: KAPAK.length, sigmiyor: ARTAN < 0 ? Math.ceil(-ARTAN) : 0, tasan: rails.filter(r => r.tasma > .5).map(r => r.ri + 1), notlar: OTONOT }).replace(/</g, '\\u003c');
  document.body.appendChild(oz);
})();
