window.onload = () => {
  const usuario = JSON.parse(localStorage.getItem('usuario'));
  const navMenu = document.getElementById('navMenu');
  if (!usuario) {
    mostrarMensaje('Debes iniciar sesión', 'error');
    setTimeout(() => window.location.href = 'login.html', 1500);
    return;
  }
  navMenu.innerHTML = `
    <li><a href="productos.html">Productos</a></li>
    <li><a href="carrito.html">Carrito</a></li>
    <li><a href="perfil.html" class="active">Perfil</a></li>
    <li><a href="#" id="logout">Cerrar sesión</a></li>
  `;
  document.getElementById('logout').addEventListener('click', cerrarSesion);
  const infoDiv = document.getElementById('infoUsuario');
  infoDiv.innerHTML = `
    <p>
      <strong>Nombre completo:</strong>
      <span>${usuario.nombre} ${usuario.apellidoPaterno || ''} ${usuario.apellidoMaterno || ''}</span>
    </p>
    <p>
      <strong>Correo electrónico:</strong>
      <span>${usuario.correo}</span>
    </p>
    <p>
      <strong>Teléfono:</strong>
      <span>${usuario.telefono || 'No registrado'}</span>
    </p>
    <p>
      <strong>Saldo actual:</strong>
      <span>Bs. ${usuario.saldo?.toFixed(2) || '0.00'}</span>
    </p>
  `;
};
async function cargarSaldo() {
  const usuario = JSON.parse(localStorage.getItem('usuario'));
  const montoInput = document.getElementById('montoRecarga');
  const monto = parseFloat(montoInput.value);

  if (isNaN(monto) || monto <= 0) {
    mostrarMensaje('Ingresa un monto válido mayor a 0', 'error');
    montoInput.focus();
    return;
  }
  try {
    const response = await fetch(`http://localhost:5289/api/usuarios/recargar/${usuario.usuarioID}`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(monto)
    });
    if (!response.ok) {
      const errorData = await response.json();
      mostrarMensaje(errorData.mensaje || 'Error al recargar saldo', 'error');
      return;
    }
    const data = await response.json();
    usuario.saldo = data.nuevoSaldo;
    localStorage.setItem('usuario', JSON.stringify(usuario));
    document.getElementById('infoUsuario').innerHTML = `
      <p><strong>Nombre completo:</strong> <span>${usuario.nombre} ${usuario.apellidoPaterno || ''} ${usuario.apellidoMaterno || ''}</span></p>
      <p><strong>Correo electrónico:</strong> <span>${usuario.correo}</span></p>
      <p><strong>Teléfono:</strong> <span>${usuario.telefono || 'No registrado'}</span></p>
      <p><strong>Saldo actual:</strong> <span>Bs. ${usuario.saldo.toFixed(2)}</span></p>
    `;
    montoInput.value = '';
    mostrarMensaje(`¡Recarga exitosa de Bs. ${monto.toFixed(2)}!`, 'success');
  } catch (error) {
    console.error(error);
    mostrarMensaje('Error de conexión con el servidor', 'error');
  }
}
function cerrarSesion() {
  const usuario = JSON.parse(localStorage.getItem('usuario'));
  if (usuario) {
    localStorage.removeItem(`carrito_${usuario.usuarioID}`);
  }
  localStorage.removeItem('usuario');
  mostrarMensaje('Sesión cerrada correctamente', 'success');
  setTimeout(() => window.location.href = 'index.html', 1500);
}
function mostrarMensaje(texto, tipo = 'success') {
  const notification = document.createElement('div');
  notification.className = `notification ${tipo}`;
  notification.innerHTML = `
    <div class="notification-content">
      <span class="notification-icon">${tipo === 'success' ? '✓' : '⚠️'}</span>
      <span>${texto}</span>
    </div>
  `;
  document.body.appendChild(notification);
  setTimeout(() => {
    notification.classList.add('fade-out');
    setTimeout(() => notification.remove(), 500);
  }, 3000);
}