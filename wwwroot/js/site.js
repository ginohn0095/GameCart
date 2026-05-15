/* ══════════════════════════════════════════════════════════════════════════════
   GameCart — site.js
══════════════════════════════════════════════════════════════════════════════ */

document.addEventListener('DOMContentLoaded', () => {

  /* ─── Navbar scroll effect ─────────────────────────────────────────────── */
  const nav = document.getElementById('mainNav');
  if (nav) {
    window.addEventListener('scroll', () => {
      nav.classList.toggle('scrolled', window.scrollY > 20);
    }, { passive: true });
  }

  /* ─── Mobile burger ────────────────────────────────────────────────────── */
  const burger = document.getElementById('burgerBtn');
  if (burger) {
    burger.addEventListener('click', () => {
      document.querySelector('.navbar__links')?.classList.toggle('open');
    });
  }

  /* ─── Cart badge count (from server) ──────────────────────────────────── */
  refreshCartCount();

  /* ─── Cart quantity controls (cart page) ──────────────────────────────── */
  document.querySelectorAll('.qty-btn').forEach(btn => {
    btn.addEventListener('click', async () => {
      const gameId  = btn.dataset.gameId;
      const delta   = parseInt(btn.dataset.delta, 10);
      const display = document.querySelector(`.qty-display[data-game-id="${gameId}"]`);
      const current = parseInt(display?.textContent ?? '1', 10);
      const newQty  = Math.max(0, current + delta);

      await updateCartQuantity(gameId, newQty);
    });
  });

  /* ─── Remove cart item ─────────────────────────────────────────────────── */
  document.querySelectorAll('.js-remove-item').forEach(btn => {
    btn.addEventListener('click', async () => {
      const gameId = btn.dataset.gameId;
      const token  = getAntiForgeryToken();
      const formData = new FormData();
      formData.append('gameId', gameId);
      formData.append('__RequestVerificationToken', token);

      const res = await fetch('/Cart/Remove', {
        method: 'POST',
        headers: { 'X-Requested-With': 'XMLHttpRequest' },
        body: formData
      });

      if (res.ok) {
        const row = document.querySelector(`.cart-item[data-game-id="${gameId}"]`);
        row?.classList.add('removing');
        setTimeout(() => {
          row?.remove();
          refreshTotals();
          checkEmptyCart();
        }, 250);
        refreshCartCount();
      }
    });
  });

  /* ─── Quick-add from catalog cards ────────────────────────────────────── */
  document.querySelectorAll('.js-quick-add').forEach(btn => {
    btn.addEventListener('click', async (e) => {
      e.preventDefault();
      btn.disabled = true;
      btn.textContent = 'Añadiendo...';

      const token = getAntiForgeryToken();
      const payload = {
        Game: {
          gameId:       parseInt(btn.dataset.gameId, 10),
          title:        btn.dataset.title,
          coverImageUrl: btn.dataset.cover,
          platform:     btn.dataset.platform,
          genre:        btn.dataset.genre,
          unitPrice:    parseFloat(btn.dataset.price),
          quantity:     1
        }
      };

      try {
        const res = await fetch('/Catalog/QuickAdd', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
            'RequestVerificationToken': token
          },
          body: JSON.stringify(payload)
        });

        if (res.ok) {
          const data = await res.json();
          updateCartBadge(data.cartCount);
          showToast(`"${btn.dataset.title}" añadido al carrito ✓`);
          btn.textContent = '✓ Añadido';
          btn.classList.add('btn--ghost');
          setTimeout(() => {
            btn.disabled = false;
            btn.textContent = '+ Carrito';
            btn.classList.remove('btn--ghost');
          }, 2000);
        }
      } catch {
        btn.textContent = 'Error';
        btn.disabled = false;
      }
    });
  });

  /* ─── Credit card formatting ───────────────────────────────────────────── */
  const cardNumber = document.getElementById('CardNumber');
  if (cardNumber) {
    cardNumber.addEventListener('input', () => {
      let v = cardNumber.value.replace(/\D/g, '').substring(0, 16);
      cardNumber.value = v.replace(/(.{4})/g, '$1 ').trim();
    });
  }

  const expiryDate = document.getElementById('ExpiryDate');
  if (expiryDate) {
    expiryDate.addEventListener('input', () => {
      let v = expiryDate.value.replace(/\D/g, '').substring(0, 4);
      if (v.length > 2) v = v.slice(0, 2) + '/' + v.slice(2);
      expiryDate.value = v;
    });
  }

  /* ─── Auto-dismiss alerts ──────────────────────────────────────────────── */
  const alert = document.getElementById('globalAlert');
  if (alert) {
    setTimeout(() => alert?.remove(), 5000);
  }

});

/* ═══ Helpers ═══════════════════════════════════════════════════════════════ */

function getAntiForgeryToken() {
  return document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';
}

async function refreshCartCount() {
  try {
    const res = await fetch('/Cart/Summary', { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
    const html = await res.text();
    const parser = new DOMParser();
    const doc    = parser.parseFromString(html, 'text/html');
    const count  = doc.querySelector('[data-cart-count]')?.dataset.cartCount ?? '0';
    updateCartBadge(parseInt(count, 10));
  } catch { /* silently fail */ }
}

function updateCartBadge(count) {
  const badge = document.getElementById('cartCount');
  if (!badge) return;
  badge.textContent = count;
  badge.classList.add('bump');
  setTimeout(() => badge.classList.remove('bump'), 300);
}

async function updateCartQuantity(gameId, quantity) {
  const token = getAntiForgeryToken();
  const formData = new FormData();
  formData.append('gameId', gameId);
  formData.append('quantity', quantity);
  formData.append('__RequestVerificationToken', token);

  const res = await fetch('/Cart/UpdateQuantity', {
    method: 'POST',
    headers: { 'X-Requested-With': 'XMLHttpRequest' },
    body: formData
  });

  if (res.ok) {
    const data = await res.json();
    const display = document.querySelector(`.qty-display[data-game-id="${gameId}"]`);
    if (display) display.textContent = quantity;

    const subtotalEl = document.querySelector(`.cart-item__subtotal[data-game-id="${gameId}"]`);
    if (subtotalEl) subtotalEl.textContent = formatCurrency(data.itemSubtotal);

    updateTotals(data);
    updateCartBadge(data.cartCount);

    if (quantity === 0) {
      const row = document.querySelector(`.cart-item[data-game-id="${gameId}"]`);
      row?.remove();
      checkEmptyCart();
    }
  }
}

function updateTotals(data) {
  const set = (sel, val) => {
    const el = document.querySelector(sel);
    if (el) el.textContent = formatCurrency(val);
  };
  set('[data-summary="subtotal"]', data.subtotal);
  set('[data-summary="taxes"]',    data.taxes);
  set('[data-summary="total"]',    data.total);
}

function refreshTotals() {
  // Recalcula desde los subtotales presentes en el DOM
  let subtotal = 0;
  document.querySelectorAll('.cart-item__subtotal').forEach(el => {
    subtotal += parseCurrency(el.textContent);
  });
  const taxes = subtotal * 0.16;
  const total = subtotal + taxes;
  updateTotals({ subtotal, taxes, total });
}

function checkEmptyCart() {
  const items = document.querySelectorAll('.cart-item');
  if (items.length === 0) {
    window.location.reload();
  }
}

function formatCurrency(value) {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value);
}

function parseCurrency(str) {
  return parseFloat(str.replace(/[^0-9.-]+/g, '')) || 0;
}

function showToast(message, type = 'success') {
  const toast = document.createElement('div');
  toast.className = `alert alert--${type}`;
  toast.style.cssText = 'position:fixed;bottom:24px;right:24px;z-index:9999;min-width:280px;border-radius:8px;animation:slideDown .3s ease;';
  toast.innerHTML = `<span>${message}</span>`;
  document.body.appendChild(toast);
  setTimeout(() => toast.remove(), 3500);
}
