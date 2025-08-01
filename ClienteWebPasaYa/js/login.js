document.addEventListener('DOMContentLoaded', () => {

  const togglePassword = document.querySelector('.toggle-password');
  const passwordInput = document.getElementById('clave');
  
  if (togglePassword && passwordInput) {
    togglePassword.addEventListener('click', () => {
      const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
      passwordInput.setAttribute('type', type);
      togglePassword.textContent = type === 'password' ? '👁️' : '👁️‍🗨️';
    });
  }
  
  const loginForm = document.getElementById('loginForm');
  const mensaje = document.getElementById('mensaje');
  
  loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    mensaje.textContent = '';
    mensaje.className = '';
    
    const correo = document.getElementById('correo').value.trim();
    const clave = document.getElementById('clave').value.trim();
    
    if (!correo || !clave) {
      mensaje.textContent = 'Por favor, completa todos los campos.';
      mensaje.className = 'error';
      return;
    }
    
    try {
      loginForm.querySelector('.btn-primary').innerHTML = '<span class="btn-loader"></span> Procesando...';
      
      const response = await fetch('http://localhost:5289/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ correo, password: clave })
      });
      
      loginForm.querySelector('.btn-primary').innerHTML = '<span class="btn-icon">→</span> Iniciar Sesión';
      
      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || 'Credenciales incorrectas');
      }
      
      const usuario = await response.json();
      localStorage.setItem('usuario', JSON.stringify(usuario));
      
      mensaje.textContent = '¡Inicio de sesión exitoso! Redirigiendo...';
      mensaje.className = 'success';
      
      setTimeout(() => {
        window.location.href = 'productos.html';
      }, 1500);
    } catch (error) {
      mensaje.textContent = error.message || 'Error al iniciar sesión. Intenta nuevamente.';
      mensaje.className = 'error';
      console.error('Error:', error);
    }
  });
  
  document.body.style.opacity = '0';
  setTimeout(() => {
    document.body.style.transition = 'opacity 0.5s ease';
    document.body.style.opacity = '1';
  }, 100);
});