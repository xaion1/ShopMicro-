let allProducts = [];

async function loadCategories() {
    const categories = await apiFetch('/api/categories');
    const container = document.getElementById('category-filters');

    categories.forEach(cat => {
        const btn = document.createElement('button');
        btn.className = 'filter-btn';
        btn.textContent = cat.name;
        btn.onclick = () => filterProducts(cat.id, btn);
        container.appendChild(btn);
    });
}

async function loadProducts(categoryId = null) {
    const grid = document.getElementById('products-grid');
    grid.innerHTML = '<div class="loader">Ürünler yükleniyor...</div>';

    const url = categoryId ? `/api/products?categoryId=${categoryId}` : '/api/products';
    allProducts = await apiFetch(url);

    grid.innerHTML = '';
    allProducts.forEach(p => {
        grid.innerHTML += `
            <div class="product-card">
                <img src="${p.imageUrl}" alt="${p.name}">
                <div class="card-body">
                    <div class="category">${p.categoryName}</div>
                    <h3>${p.name}</h3>
                    <p style="font-size:0.85rem;color:#666;margin-bottom:0.6rem">${p.description}</p>
                    <div class="price">₺${p.price.toLocaleString('tr-TR')}</div>
                    <div class="stock">${p.stock > 0 ? `Stokta: ${p.stock}` : '❌ Stokta yok'}</div>
                    <button class="btn btn-primary" 
                        onclick="addToCart(${p.id}, '${p.name}', ${p.price}, '${p.imageUrl}')"
                        ${p.stock === 0 ? 'disabled' : ''}>
                        Sepete Ekle
                    </button>
                </div>
            </div>`;
    });
}

function filterProducts(categoryId, btn) {
    document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
    btn.classList.add('active');
    loadProducts(categoryId);
}

async function addToCart(productId, productName, productPrice, productImageUrl) {
    if (!Auth.isLoggedIn()) {
        window.location.href = 'login.html';
        return;
    }

    try {
        await apiFetch('/api/cart/items', {
            method: 'POST',
            body: JSON.stringify({ productId, productName, productPrice, productImageUrl, quantity: 1 })
        });
        showToast('✅ Sepete eklendi!');
        updateCartCount();
    } catch (e) {
        showToast('❌ Hata: ' + e.message);
    }
}

async function updateCartCount() {
    if (!Auth.isLoggedIn()) return;
    try {
        const cart = await apiFetch('/api/cart');
        const el = document.getElementById('nav-cart-count');
        if (el) el.textContent = cart.totalItems > 0 ? `(${cart.totalItems})` : '';
    } catch { }
}

function showToast(msg) {
    const toast = document.getElementById('toast');
    toast.textContent = msg;
    toast.classList.add('show');
    setTimeout(() => toast.classList.remove('show'), 2500);
}

function updateNav() {
    const user = Auth.getUser();
    const loginLink = document.getElementById('nav-login');
    const logoutLink = document.getElementById('nav-logout');
    const navUser = document.getElementById('nav-user');

    if (user) {
        loginLink.style.display = 'none';
        logoutLink.style.display = 'inline';
        navUser.textContent = `👤 ${user.fullName}`;
    }
}

function logout() {
    Auth.removeToken();
    localStorage.removeItem('user');
    window.location.href = 'login.html';
}

// Başlat
updateNav();
updateCartCount();
loadCategories();
loadProducts();