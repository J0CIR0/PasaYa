document.addEventListener('DOMContentLoaded', async function() {
  const usuario = JSON.parse(localStorage.getItem('usuario'));
  const navMenu = document.getElementById('navMenu');
  
  if(!usuario) {
    window.location.href = 'login.html';
    return;
  }
  
  navMenu.innerHTML = `
    <li><a href="productos.html" class="active">Productos</a></li>
    <li><a href="carrito.html">Carrito</a></li>
    <li><a href="perfil.html">Perfil</a></li>
    <li><a href="#" id="logout">Cerrar sesión</a></li>
  `;
  
  document.getElementById('logout').addEventListener('click', cerrarSesion);
  
  try {

    document.getElementById('featuredProducts').innerHTML = `
      <div class="loader-container">
        <div class="loader"></div>
        <p>Cargando productos...</p>
      </div>
    `;
    
    const response = await fetch("http://localhost:5289/api/productos");
    
    if (!response.ok) {
      throw new Error(`Error HTTP: ${response.status}`);
    }
    
    const productos = await response.json();
    const contenedor = document.getElementById("featuredProducts");
    contenedor.innerHTML = "";
    
    localStorage.setItem("productosDisponibles", JSON.stringify(productos));

    productos.forEach((p, index) => {
      const imagenSrc = p.imagenBase64 
        ? `data:image/jpeg;base64,${p.imagenBase64}`
        : "img/default-product.png";

      const div = document.createElement("div");
      div.classList.add("product-card");
      div.style.animationDelay = `${index * 0.1}s`;

      div.innerHTML = `
        <div class="product-image-container">
          <img src="${imagenSrc}" alt="${p.nombre}" class="product-image" />
        </div>
        <div class="product-info">
          <h3>${p.nombre}</h3>
          <p>${p.descripcion || "Producto de calidad"}</p>
          <span class="product-price">Bs. ${p.precio?.toFixed(2) || "0.00"}</span>
          <button onclick="agregarAlCarrito(${p.articuloID})" class="btn-primary">
            <span class="btn-icon">🛒</span> Agregar
          </button>
        </div>
      `;

      contenedor.appendChild(div);
    });

  } catch (error) {
    console.error("Error al cargar productos:", error);
    document.getElementById("featuredProducts").innerHTML = `
      <div class="error-message">
        <p>😕 No se pudieron cargar los productos. Por favor intente más tarde.</p>
        <button onclick="window.location.reload()">Reintentar</button>
      </div>
    `;
  }
});

function agregarAlCarrito(articuloID) {
  const usuario = JSON.parse(localStorage.getItem("usuario"));
  const claveCarrito = `carrito_${usuario.usuarioID}`;
  const productos = JSON.parse(localStorage.getItem("productosDisponibles")) || [];
  const carrito = JSON.parse(localStorage.getItem(claveCarrito)) || [];

  const producto = productos.find(p => p.articuloID === articuloID);
  if (!producto) return;

  const existente = carrito.find(item => item.articuloID === articuloID);
  if (existente) {
    existente.cantidad += 1;
  } else {
    carrito.push({
      articuloID: producto.articuloID,
      nombre: producto.nombre,
      precio: producto.precio,
      cantidad: 1,
      imagen: producto.imagenBase64 ? 
        `data:image/jpeg;base64,${producto.imagenBase64}` : 
        'img/default-product.png'
    });
  }

  localStorage.setItem(claveCarrito, JSON.stringify(carrito));
  
  const notification = document.createElement('div');
  notification.className = 'notification';
  notification.innerHTML = `
    <div class="notification-content">
      <span class="notification-icon">✓</span>
      <span>"${producto.nombre}" añadido al carrito</span>
    </div>
  `;
  document.body.appendChild(notification);
  
  setTimeout(() => {
    notification.classList.add('fade-out');
    setTimeout(() => notification.remove(), 500);
  }, 2000);
  
  const btn = event.target;
  btn.innerHTML = '<span class="btn-icon">✓</span> Agregado';
  btn.style.background = '#4BB543';
  
  setTimeout(() => {
    btn.innerHTML = '<span class="btn-icon">🛒</span> Agregar';
    btn.style.background = '#4361ee';
  }, 1500);
}

function cerrarSesion() {
  const usuario = JSON.parse(localStorage.getItem('usuario'));
  if (usuario) {
    localStorage.removeItem(`carrito_${usuario.usuarioID}`);
  }
  localStorage.removeItem('usuario');
  
  const notification = document.createElement('div');
  notification.className = 'notification';
  notification.innerHTML = `
    <div class="notification-content">
      <span class="notification-icon">👋</span>
      <span>Sesión cerrada correctamente</span>
    </div>
  `;
  document.body.appendChild(notification);
  
  setTimeout(() => {
    window.location.href = 'index.html';
  }, 1500);
}