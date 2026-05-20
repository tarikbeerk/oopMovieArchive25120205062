// Favori toggle - AJAX ile sayfa yenilemeden çalışır
async function toggleFavorite(id, btn) {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    if (!tokenInput) {
        console.error('AntiForgeryToken bulunamadı');
        return;
    }

    const formData = new FormData();
    formData.append('__RequestVerificationToken', tokenInput.value);

    try {
        const res = await fetch(`/Movies/ToggleFavorite/${id}`, {
            method: 'POST',
            body: formData
        });

        if (!res.ok) {
            console.error('Toggle başarısız:', res.status);
            return;
        }

        const data = await res.json();

        // Buton görünümünü güncelle
        btn.classList.toggle('active', data.isFavorite);
        btn.classList.add('pop');
        setTimeout(() => btn.classList.remove('pop'), 350);

        // İkonu değiştir
        const icon = btn.querySelector('i');
        if (icon) {
            icon.className = data.isFavorite ? 'bi bi-heart-fill' : 'bi bi-heart';
        }

        // Detay sayfasındaki text'i güncelle
        const label = btn.querySelector('.fav-label');
        if (label) {
            label.textContent = data.isFavorite ? 'Favorilerde' : 'Favorilere ekle';
        }

        // Tab'daki sayacı güncelle
        const tabCount = document.querySelector('.filter-tab .tab-count');
        if (tabCount) {
            tabCount.textContent = data.favoriteCount;
        }

        // Eğer "Favoriler" sekmesindeysek ve favoriden çıkardıysak, kartı kaldır
        const urlParams = new URLSearchParams(window.location.search);
        if (urlParams.get('favoritesOnly') === 'true' && !data.isFavorite) {
            const card = btn.closest('.movie-card');
            if (card) {
                card.style.transition = 'opacity .25s ease, transform .25s ease';
                card.style.opacity = '0';
                card.style.transform = 'scale(0.94)';
                setTimeout(() => {
                    card.remove();
                    // Liste boşaldıysa sayfayı yenile (empty state göster)
                    if (document.querySelectorAll('.movie-card').length === 0) {
                        location.reload();
                    }
                }, 260);
            }
        }
    } catch (e) {
        console.error('Favori toggle hatası:', e);
    }
}
