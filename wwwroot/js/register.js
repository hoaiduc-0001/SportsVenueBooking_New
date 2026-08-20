// Register Page - JavaScript
// Password toggle, strength checker, validation

// Toggle password visibility
document.getElementById('togglePassword')?.addEventListener('click', function() {
    const passwordInput = document.querySelector('input[name="Input.Password"]');
    const eyeIcon = document.getElementById('eyeIcon');
    togglePasswordVisibility(passwordInput, eyeIcon);
});

document.getElementById('toggleConfirmPassword')?.addEventListener('click', function() {
    const passwordInput = document.querySelector('input[name="Input.ConfirmPassword"]');
    const eyeIcon = document.getElementById('eyeIconConfirm');
    togglePasswordVisibility(passwordInput, eyeIcon);
});

function togglePasswordVisibility(input, icon) {
    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('bi-eye');
        icon.classList.add('bi-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('bi-eye-slash');
        icon.classList.add('bi-eye');
    }
}

// Password strength checker
const passwordInput = document.querySelector('input[name="Input.Password"]');
const strengthIndicator = document.getElementById('passwordStrength');
const strengthBar = document.getElementById('strengthBar');
const strengthText = document.getElementById('strengthText');

passwordInput?.addEventListener('input', function() {
    const password = this.value;
    
    if (password.length === 0) {
        strengthIndicator.style.display = 'none';
        return;
    }
    
    strengthIndicator.style.display = 'block';
    const strength = calculatePasswordStrength(password);
    updateStrengthIndicator(strength);
});

function calculatePasswordStrength(password) {
    let strength = 0;
    
    // Length
    if (password.length >= 6) strength += 25;
    if (password.length >= 10) strength += 25;
    
    // Character variety
    if (/[a-z]/.test(password) && /[A-Z]/.test(password)) strength += 25;
    if (/\d/.test(password)) strength += 15;
    if (/[^a-zA-Z0-9]/.test(password)) strength += 10;
    
    return Math.min(strength, 100);
}

function updateStrengthIndicator(strength) {
    strengthBar.style.width = strength + '%';
    
    if (strength < 40) {
        strengthBar.className = 'progress-bar bg-danger';
        strengthText.textContent = 'Y?u';
        strengthText.className = 'fw-semibold text-danger';
    } else if (strength < 70) {
        strengthBar.className = 'progress-bar bg-warning';
        strengthText.textContent = 'Trung bình';
        strengthText.className = 'fw-semibold text-warning';
    } else {
        strengthBar.className = 'progress-bar bg-success';
        strengthText.textContent = 'M?nh';
        strengthText.className = 'fw-semibold text-success';
    }
}

// Add floating animation to background icons
document.querySelectorAll('.football-animation i').forEach((icon, index) => {
    icon.style.animationDelay = `${index * 0.5}s`;
});

// Form validation feedback
const form = document.getElementById('registerForm');
form?.addEventListener('submit', function(e) {
    if (!form.checkValidity()) {
        e.preventDefault();
        e.stopPropagation();
    } else {
        // Add loading state to submit button
        const submitBtn = this.querySelector('button[type="submit"]');
        submitBtn.classList.add('loading');
        submitBtn.disabled = true;
    }
    form.classList.add('was-validated');
});

// Real-time password match validation
const confirmPasswordInput = document.querySelector('input[name="Input.ConfirmPassword"]');
confirmPasswordInput?.addEventListener('input', function() {
    if (this.value && passwordInput.value !== this.value) {
        this.setCustomValidity('M?t kh?u không kh?p');
    } else {
        this.setCustomValidity('');
    }
});

// Email validation
const emailInput = document.querySelector('input[name="Input.Email"]');
emailInput?.addEventListener('blur', function() {
    const email = this.value;
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    
    if (email && !emailRegex.test(email)) {
        this.setCustomValidity('Email không h?p l?');
    } else {
        this.setCustomValidity('');
    }
});
