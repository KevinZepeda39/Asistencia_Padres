// Animaciones y efectos interactivos para el sistema

document.addEventListener('DOMContentLoaded', function() {
    // ===== INICIALIZAR ANIMACIONES =====
    initializeAnimations();
    
    // ===== CONFIGURAR OBSERVER PARA ANIMACIONES DE SCROLL =====
    setupScrollAnimations();
    
    // ===== CONFIGURAR EFECTOS HOVER =====
    setupHoverEffects();
    
    // ===== CONFIGURAR NOTIFICACIONES ANIMADAS =====
    setupAnimatedNotifications();
    
    // ===== CONFIGURAR FORMULARIOS INTERACTIVOS =====
    setupInteractiveForms();
    
    // ===== CONFIGURAR TABLAS DINÁMICAS =====
    setupDynamicTables();
});

// ===== FUNCIONES PRINCIPALES =====

function initializeAnimations() {
    // Aplicar animaciones de entrada a elementos principales
    const mainElements = document.querySelectorAll('.main-content, .card, .btn, .alert');
    mainElements.forEach((element, index) => {
        element.classList.add('animate-fadeInUp');
        element.style.animationDelay = `${index * 0.1}s`;
    });
    
    // Animar iconos
    const icons = document.querySelectorAll('.fas, .fa');
    icons.forEach(icon => {
        icon.classList.add('icon-animated');
    });
    
    // Animar badges
    const badges = document.querySelectorAll('.badge');
    badges.forEach(badge => {
        badge.classList.add('badge-animated');
    });
}

function setupScrollAnimations() {
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };
    
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('animate-fadeInUp');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);
    
    // Observar elementos que deben animarse al hacer scroll
    const animatedElements = document.querySelectorAll('.card, .table-responsive, .alert, .btn-group');
    animatedElements.forEach(element => {
        observer.observe(element);
    });
}

function setupHoverEffects() {
    // Efectos hover para cards
    const cards = document.querySelectorAll('.card');
    cards.forEach(card => {
        card.classList.add('card-hover');
    });
    
    // Efectos hover para botones
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(button => {
        button.classList.add('btn-hover');
    });
    
    // Efectos hover para enlaces de navegación
    const navLinks = document.querySelectorAll('.nav-link');
    navLinks.forEach(link => {
        link.classList.add('nav-link-animated');
    });
}

function setupAnimatedNotifications() {
    // Configurar alertas automáticas
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        alert.classList.add('alert-animated');
        
        // Auto-ocultar alertas después de 5 segundos
        setTimeout(() => {
            alert.style.animation = 'fadeOut 0.5s ease-out';
            setTimeout(() => {
                alert.remove();
            }, 500);
        }, 5000);
    });
    
    // Crear función para mostrar notificaciones toast
    window.showToast = function(message, type = 'info') {
        const toast = document.createElement('div');
        toast.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
        toast.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        toast.innerHTML = `
            <i class="fas fa-${getIconForType(type)}"></i> ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;
        
        document.body.appendChild(toast);
        
        // Auto-remover después de 4 segundos
        setTimeout(() => {
            toast.remove();
        }, 4000);
    };
}

function setupInteractiveForms() {
    // Mejorar campos de formulario
    const formControls = document.querySelectorAll('.form-control, .form-select');
    formControls.forEach(control => {
        control.classList.add('form-control-animated');
        
        // Efecto de focus mejorado
        control.addEventListener('focus', function() {
            this.parentElement.classList.add('focused');
        });
        
        control.addEventListener('blur', function() {
            this.parentElement.classList.remove('focused');
        });
    });
    
    // Validación en tiempo real
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            const submitBtn = form.querySelector('button[type="submit"]');
            if (submitBtn) {
                submitBtn.innerHTML = '<span class="spinner-animated"></span> Procesando...';
                submitBtn.disabled = true;
            }
        });
    });
}

function setupDynamicTables() {
    // Mejorar tablas
    const tables = document.querySelectorAll('.table');
    tables.forEach(table => {
        table.classList.add('table-animated');
        
        // Efecto hover en filas
        const rows = table.querySelectorAll('tbody tr');
        rows.forEach((row, index) => {
            row.style.animationDelay = `${index * 0.05}s`;
        });
    });
}

// ===== FUNCIONES AUXILIARES =====

function getIconForType(type) {
    const icons = {
        'success': 'check-circle',
        'danger': 'exclamation-circle',
        'warning': 'exclamation-triangle',
        'info': 'info-circle'
    };
    return icons[type] || 'info-circle';
}

// ===== EFECTOS ESPECIALES =====

// Efecto de partículas para botones especiales
function createParticleEffect(element) {
    const rect = element.getBoundingClientRect();
    const particle = document.createElement('div');
    particle.style.cssText = `
        position: fixed;
        width: 4px;
        height: 4px;
        background: #007bff;
        border-radius: 50%;
        pointer-events: none;
        z-index: 9999;
        left: ${rect.left + rect.width / 2}px;
        top: ${rect.top + rect.height / 2}px;
        animation: particleFloat 1s ease-out forwards;
    `;
    
    document.body.appendChild(particle);
    
    setTimeout(() => {
        particle.remove();
    }, 1000);
}

// Efecto de ripple para botones
function createRippleEffect(event) {
    const button = event.currentTarget;
    const ripple = document.createElement('span');
    const rect = button.getBoundingClientRect();
    const size = Math.max(rect.width, rect.height);
    const x = event.clientX - rect.left - size / 2;
    const y = event.clientY - rect.top - size / 2;
    
    ripple.style.cssText = `
        position: absolute;
        width: ${size}px;
        height: ${size}px;
        left: ${x}px;
        top: ${y}px;
        background: rgba(255, 255, 255, 0.3);
        border-radius: 50%;
        transform: scale(0);
        animation: ripple 0.6s ease-out;
        pointer-events: none;
    `;
    
    button.style.position = 'relative';
    button.style.overflow = 'hidden';
    button.appendChild(ripple);
    
    setTimeout(() => {
        ripple.remove();
    }, 600);
}

// ===== CONFIGURAR EFECTOS ESPECIALES =====

document.addEventListener('click', function(e) {
    // Efecto ripple en botones
    if (e.target.classList.contains('btn') || e.target.closest('.btn')) {
        const button = e.target.classList.contains('btn') ? e.target : e.target.closest('.btn');
        createRippleEffect(e);
    }
    
    // Efecto de partículas en botones especiales
    if (e.target.classList.contains('btn-primary') || e.target.closest('.btn-primary')) {
        createParticleEffect(e.target);
    }
});

// ===== ANIMACIONES CSS ADICIONALES =====

// Agregar estilos CSS dinámicamente
const additionalStyles = `
    @keyframes fadeOut {
        from { opacity: 1; transform: translateY(0); }
        to { opacity: 0; transform: translateY(-20px); }
    }
    
    @keyframes particleFloat {
        0% {
            transform: translate(0, 0) scale(0);
            opacity: 1;
        }
        100% {
            transform: translate(${Math.random() * 200 - 100}px, ${Math.random() * 200 - 100}px) scale(1);
            opacity: 0;
        }
    }
    
    @keyframes ripple {
        to {
            transform: scale(4);
            opacity: 0;
        }
    }
    
    .focused .form-label {
        color: #007bff;
        transform: translateY(-2px);
        transition: all 0.3s ease;
    }
    
    .loading {
        position: relative;
        overflow: hidden;
    }
    
    .loading::after {
        content: '';
        position: absolute;
        top: 0;
        left: -100%;
        width: 100%;
        height: 100%;
        background: linear-gradient(90deg, transparent, rgba(255, 255, 255, 0.2), transparent);
        animation: loading 1.5s infinite;
    }
    
    @keyframes loading {
        0% { left: -100%; }
        100% { left: 100%; }
    }
`;

// Inyectar estilos adicionales
const styleSheet = document.createElement('style');
styleSheet.textContent = additionalStyles;
document.head.appendChild(styleSheet);

// ===== FUNCIONES DE UTILIDAD =====

// Función para animar números (contadores)
function animateNumber(element, start, end, duration) {
    const startTime = performance.now();
    const difference = end - start;
    
    function updateNumber(currentTime) {
        const elapsed = currentTime - startTime;
        const progress = Math.min(elapsed / duration, 1);
        const current = Math.floor(start + (difference * progress));
        
        element.textContent = current.toLocaleString();
        
        if (progress < 1) {
            requestAnimationFrame(updateNumber);
        }
    }
    
    requestAnimationFrame(updateNumber);
}

// Función para crear efectos de typing
function typeWriter(element, text, speed = 50) {
    element.textContent = '';
    let i = 0;
    
    function type() {
        if (i < text.length) {
            element.textContent += text.charAt(i);
            i++;
            setTimeout(type, speed);
        }
    }
    
    type();
}

// ===== INICIALIZAR CONTADORES ANIMADOS =====

document.addEventListener('DOMContentLoaded', function() {
    const counters = document.querySelectorAll('[data-counter]');
    counters.forEach(counter => {
        const target = parseInt(counter.dataset.counter);
        animateNumber(counter, 0, target, 2000);
    });
});

// ===== CONFIGURAR EFECTOS DE CARGA =====

window.showLoading = function(element) {
    element.classList.add('loading');
    element.style.pointerEvents = 'none';
};

window.hideLoading = function(element) {
    element.classList.remove('loading');
    element.style.pointerEvents = 'auto';
};

// ===== EFECTOS DE NAVEGACIÓN =====

// Efecto de transición entre páginas
document.addEventListener('click', function(e) {
    const link = e.target.closest('a[href]');
    if (link && !link.target && !link.href.includes('#')) {
        e.preventDefault();
        document.body.style.opacity = '0.7';
        document.body.style.transition = 'opacity 0.3s ease';
        
        setTimeout(() => {
            window.location.href = link.href;
        }, 300);
    }
});

console.log('🎨 Sistema de animaciones cargado correctamente!');
