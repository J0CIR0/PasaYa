  document.addEventListener("DOMContentLoaded", () => {
    const usuario = JSON.parse(localStorage.getItem("usuario"));
    const navMenu = document.getElementById("navMenu");
    if (!usuario) {
      mostrarMensaje("Debes iniciar sesión para ver el carrito", "error");
      setTimeout(() => window.location.href = "login.html", 1500);
      return;
    }
    navMenu.innerHTML = `
      <li><a href="productos.html">Productos</a></li>
      <li><a href="carrito.html" class="active">Carrito</a></li>
      <li><a href="perfil.html">Perfil</a></li>
      <li><a href="#" id="logout">Cerrar sesión</a></li>
    `;
    document.getElementById("logout").addEventListener("click", cerrarSesion);
    const claveCarrito = `carrito_${usuario.usuarioID}`;
    let carrito = JSON.parse(localStorage.getItem(claveCarrito)) || [];
    const contenedor = document.getElementById("carrito-container");
    const totalSpan = document.getElementById("total");
    function renderizarCarrito() {
      contenedor.innerHTML = "";
      let total = 0;
      if (carrito.length === 0) {
        contenedor.innerHTML = `
          <div class="empty-cart">
            <p>Tu carrito está vacío</p>
            <a href="productos.html">Explorar productos</a>
          </div>
        `;
        totalSpan.textContent = "Bs. 0.00";
        return;
      }
      carrito.forEach((item, index) => {
        const div = document.createElement("div");
        div.className = "carrito-item";
        div.style.animationDelay = `${index * 0.1}s`;
        total += item.precio * item.cantidad;
        div.innerHTML = `
          <div class="carrito-info">
            <img src="${item.imagen || 'img/default-product.png'}" alt="${item.nombre}" class="carrito-imagen">
            <div class="carrito-text">
              <h4>${item.nombre}</h4>
              <p class="carrito-precio">Bs. ${item.precio.toFixed(2)} c/u</p>
            </div>
          </div>
          <div class="carrito-acciones">
            <input type="number" min="1" value="${item.cantidad}" data-index="${index}">
            <button class="btn-eliminar" data-index="${index}">
              <span class="btn-icon">🗑️</span> Eliminar
            </button>
          </div>
        `;
        contenedor.appendChild(div);
      });
      totalSpan.textContent = `Bs. ${total.toFixed(2)}`;
    }
    contenedor.addEventListener("input", (e) => {
      if (e.target.tagName === "INPUT") {
        const index = e.target.dataset.index;
        const nuevaCantidad = parseInt(e.target.value);
        if (nuevaCantidad > 0) {
          carrito[index].cantidad = nuevaCantidad;
          localStorage.setItem(claveCarrito, JSON.stringify(carrito));
          renderizarCarrito();
          mostrarMensaje("Cantidad actualizada");
        } else if (e.target.value === "") {
          return;
        } else {
          e.target.value = carrito[index].cantidad;
        }
      }
    });
    contenedor.addEventListener("click", (e) => {
      if (e.target.classList.contains("btn-eliminar") || e.target.closest(".btn-eliminar")) {
        const index = e.target.dataset.index || e.target.closest(".btn-eliminar").dataset.index;
        const productoEliminado = carrito[index].nombre;
        carrito.splice(index, 1);
        localStorage.setItem(claveCarrito, JSON.stringify(carrito));
        renderizarCarrito();
        mostrarMensaje(`"${productoEliminado}" eliminado del carrito`);
      }
    });
document.getElementById("confirmarCompra").addEventListener("click", async () => {
  if (carrito.length === 0) {
    mostrarMensaje("Tu carrito está vacío", "error");
    return;
  }
  const payload = {
    usuarioID: usuario.usuarioID,
    items: carrito.map(p => ({
      articuloID: p.articuloID,
      cantidad: p.cantidad,
      precioUnitario: p.precio
    }))
  };
  try {
    const response = await fetch("http://localhost:5289/api/carrito/guardar", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
    if (!response.ok) {
      const error = await response.text();
      mostrarMensaje("Error al guardar el carrito: " + error, "error");
      return;
    }
    const resultado = await response.json();
    mostrarMensaje("¡Compra guardada con éxito! ID: " + resultado.carritoId, "success");
    localStorage.removeItem(claveCarrito);
    setTimeout(() => window.location.href = "productos.html", 2000);
  } catch (err) {
    console.error(err);
    mostrarMensaje("Error de conexión al guardar la compra", "error");
  }
});
    function mostrarMensaje(texto, tipo = "success") {
      const notification = document.createElement("div");
      notification.className = `notification ${tipo}`;  
      notification.innerHTML = `
        <div class="notification-content">
          <span class="notification-icon">${tipo === "success" ? "✓" : "⚠️"}</span>
          <span>${texto}</span>
        </div>
      `;
      document.body.appendChild(notification);
      
      setTimeout(() => {
        notification.classList.add("fade-out");
        setTimeout(() => notification.remove(), 500);
      }, 3000);
    }
    function cerrarSesion() {
      localStorage.removeItem(claveCarrito);
      localStorage.removeItem("usuario");
      mostrarMensaje("Sesión cerrada correctamente", "success");
      setTimeout(() => window.location.href = "index.html", 1500);
    }
    renderizarCarrito();
  });