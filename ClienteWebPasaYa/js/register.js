document.addEventListener('DOMContentLoaded', () => {
  const togglePassword = document.querySelector('.toggle-password');
  const passwordInput = document.getElementById('password');
    if (togglePassword && passwordInput) {
    togglePassword.addEventListener('click', () => {
      const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
      passwordInput.setAttribute('type', type);
      togglePassword.textContent = type === 'password' ? '👁️' : '👁️‍🗨️';
    });
  }
  const registroForm = document.getElementById('formRegistro');
  const mensaje = document.getElementById('mensaje');
    registroForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    mensaje.textContent = '';
    mensaje.className = '';
    
    const datos = {
      nombre: document.getElementById('nombre').value.trim(),
      apellidoPaterno: document.getElementById('apellidoPaterno').value.trim(),
      apellidoMaterno: document.getElementById('apellidoMaterno').value.trim(),
      cedulaIdentidad: document.getElementById('ci').value.trim(),
      fechaNacimiento: document.getElementById('fechaNacimiento').value,
      telefono: document.getElementById('telefono').value.trim(),
      correo: document.getElementById('correo').value.trim(),
      passwordHash: document.getElementById('password').value.trim()
    };
    
    if (Object.values(datos).some(x => !x && x !== '')) {
      mensaje.textContent = 'Por favor completa todos los campos requeridos.';
      mensaje.className = 'error';
      return;
    }
    
    if (datos.passwordHash.length < 6) {
      mensaje.textContent = 'La contraseña debe tener al menos 6 caracteres.';
      mensaje.className = 'error';
      return;
    }
    
    try {
      registroForm.querySelector('.btn-primary').innerHTML = '<span class="btn-loader"></span> Registrando...';
      
      const response = await fetch('http://localhost:5289/api/auth/register', {
        method: 'POST',
        headers: { 
          'Content-Type': 'application/json',
          'Accept': 'application/json'
        },
        body: JSON.stringify(datos)
      });
      
      registroForm.querySelector('.btn-primary').innerHTML = '<span class="btn-icon">✓</span> Registrarse';
      
      const text = await response.text();
      let data;
      
      try {
        data = text ? JSON.parse(text) : {};
      } catch {
        throw new Error(text || 'Error en el registro');
      }
      
      if (!response.ok) {
        throw new Error(data.message || text || 'Error en el registro');
      }
      
      mensaje.textContent = '¡Registro exitoso! Redirigiendo...';
      mensaje.className = 'success';
      
      setTimeout(() => {
        window.location.href = 'login.html';
      }, 1500);
    } catch (error) {
      console.error('Error en registro:', error);
      mensaje.textContent = error.message.includes('El correo') 
        ? 'El correo electrónico ya está registrado' 
        : (error.message || 'Error al registrar. Intenta nuevamente.');
      mensaje.className = 'error';
    }
  });
});