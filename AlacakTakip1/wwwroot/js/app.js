function para(tutar) {
    return tutar.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' });
}

function hataGoster(mesaj) {
    const kutu = document.getElementById('hata');
    kutu.textContent = mesaj;
    kutu.classList.remove('d-none');
}

async function ozetiYukle() {
    const cevap = await fetch('/api/ozet');
    const ozet = await cevap.json();
    document.getElementById('toplamAlacak').textContent = para(ozet.toplamAlacak);
    document.getElementById('toplamTahsilat').textContent = para(ozet.toplamTahsilat);
    document.getElementById('toplamKalan').textContent = para(ozet.toplamKalan);
    document.getElementById('gecikmisTutar').textContent = para(ozet.gecikmisTutar);
    document.getElementById('gecikmisSayisi').textContent = ozet.gecikmisSayisi;
}
async function musteriYukle() {
    const cevap = await fetch("api/musteriler");
    const musteriler = await cevap.json();
    const tablo = document.getElementById("musteriTablosu");
    tablo.innerHTML = '';
    for (const m of musteriler) {
        tablo.innerHTML += `
            <tr>
                <td>${m.adSoyad??"" }</td>
                <td>${m.telefon ?? ""}</td>
                <td>${m.eposta ?? ""}</td>
                <td>${m.adres ?? ""}</td>

                <td class="text-end">
                    <button class="btn btn-sm btn-outline-danger" onclick="musteriSil(${m.id})">Sil</button>
                </td>

       </tr>`;
    }

    const secim = document.getElementById("alacakMusteri");
    secim.innerHTML = '<option value="">Müşteri seçin...</option>';
    for (const m of musteriler) {
        secim.innerHTML += `<option value="${m.id}">${m.adSoyad}</option>`;
    }
}
async function musteriEkle() {
    const yeniMusteri = {
        adSoyad: document.getElementById("adSoyad").value,
        telefon: document.getElementById("telefon").value || null,
        eposta: document.getElementById("eposta").value || null,
        adres: document.getElementById("adres").value || null,

        notlar: null
    };
    const cevap = await fetch('/api/musteriler', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(yeniMusteri)
    });
    if (!cevap.ok) {
        hataGoster('Müşteri eklenmedi.Ad soyad boş olabilir ya da e-posta geçersiz ')
        return;
    }
    document.getElementById('adSoyad').value = '';
    document.getElementById('telefon').value = '';
    document.getElementById('eposta').value = '';
    document.getElementById('adres').value = '';

    musteriYukle();
    ozetiYukle();
}
async function alacaklariYukle() {
    const cevap = await fetch('/api/alacaklar');
    const alacaklar = await cevap.json();
    const tablo = document.getElementById('alacakTablosu');
    tablo.innerHTML = '';
    const aranan = document.getElementById('alacakAra').value.toLocaleLowerCase('tr-TR');
    for (const a of alacaklar)
    {
        if (!a.aciklama.toLocaleLowerCase('tr-TR').includes(aranan)) {
            continue;
        }
        tablo.innerHTML += `

            <tr>
                <td>${a.musteriAdi}</td>
                <td>${a.aciklama}</td>
                <td class="text-end">${para(a.tutar)}</td>
                <td class="text-end">${para(a.odenen)}</td>
                <td class="text-end fw-bold">${para(a.kalan)}</td>
                <td>${a.vadeTarihi}</td>
                <td class="text-end">

                    <button class="btn btn-sm btn-outline-danger" onclick="alacakSil(${a.id})">Sil</button>
                </td>
            </tr>`;
    }

    const secim = document.getElementById('tahsilatAlacak');
    secim.innerHTML = '<option value="">Alacak seçin...</option>';
    for (const a of alacaklar) {
        if (a.kalan > 0) {
            secim.innerHTML += `<option value="${a.id}">${a.musteriAdi} - ${a.aciklama} (kalan ${para(a.kalan)})</option>`;
        }
    }

    const tTablo = document.getElementById('tahsilatTablosu');
    tTablo.innerHTML = '';
    for (const a of alacaklar) {
        for (const t of a.tahsilatlar) {
            tTablo.innerHTML += `
                <tr>
                    <td>${t.tarih}</td>
                    <td>${a.musteriAdi}</td>
                    <td>${a.aciklama}</td>
                    <td class="text-end">${para(t.tutar)}</td>
                    <td>${t.aciklama ?? ''}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-outline-danger" onclick="tahsilatSil(${t.id})">Sil</button>
                    </td>
                </tr>`;
        }
    }
}

async function alacakEkle() {
    const yeniAlacak = {
        musteriId: Number(document.getElementById('alacakMusteri').value),
        aciklama: document.getElementById('alacakAciklama').value,
        tutar: Number(document.getElementById('alacakTutar').value),
        vadeTarihi: document.getElementById('alacakVade').value
    };
    const cevap = await fetch('/api/alacaklar', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(yeniAlacak)
    });
    if (!cevap.ok) {
        hataGoster('Alacak eklenemedi.Müşteri ,açıklama ,tutar ve vade dolu olmalı ');
        return;
    }
    document.getElementById('alacakAciklama').value = '';
    document.getElementById('alacakTutar').value = '';
    document.getElementById('alacakVade').value = '';
    alacaklariYukle();
    ozetiYukle();
}
async function tahsilatEkle() {
    const alacakId = document.getElementById('tahsilatAlacak').value;
    if (!alacakId) {
        hataGoster('Önce bir alacak seçin.');
        return;
    }
    const yeniTahsilat = {
        tutar: Number(document.getElementById('tahsilatTutar').value),
        tarih: document.getElementById('tahsilatTarih').value,
        aciklama: document.getElementById('tahsilatAciklama').value || null
    };
    const cevap = await fetch(`/api/alacaklar/${alacakId}/tahsilatlar`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(yeniTahsilat)
    });
    if (!cevap.ok) {
        const hata = await cevap.json();
        hataGoster(hata.mesaj ?? 'Tahsilat eklenemedi. Alacak, tutar ve tarih dolu olmalı.');
        return;
    }
    document.getElementById('tahsilatTutar').value = '';
    document.getElementById('tahsilatTarih').value = '';
    document.getElementById('tahsilatAciklama').value = '';
    alacaklariYukle();
    ozetiYukle();
}
async function alacakSil(id) {
    if (!confirm('Bu alacak ve tahsilatları silinsin mi?')) {
        return;
    }

    const cevap = await fetch(`/api/alacaklar/${id}`, {
        method: 'Delete'
    });
    if (!cevap.ok) {
        hataGoster('Alacak silinemedi.');
        return;
    }
    alacaklariYukle();
    ozetiYukle();
}
async function musteriSil(id) {
    if (!confirm('Bu müşteri silinsin mi?')) {
        return;
    }
    const cevap = await fetch(`/api/musteriler/${id}`,{ method: 'Delete' });
    if (!cevap.ok) {
        const mesaj = await cevap.text();
        hataGoster(mesaj || 'Müşteri silinemedi ');
        return;
    }

    musteriYukle();
    ozetiYukle();
}
async function tahsilatSil(id) {
    if (!confirm('Bu tahsilat silinsin mi?')) {
        return;
    }
    const cevap = await fetch(`/api/alacaklar/tahsilatlar/${id}`,{ method: 'Delete' });
    if (!cevap.ok) {
        hataGoster('Tahsilat silinemedi.');
        return;
    }
    alacaklariYukle();
    ozetiYukle();
}

ozetiYukle();
musteriYukle();
alacaklariYukle();
