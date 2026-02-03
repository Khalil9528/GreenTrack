// Three.js Background Animation
let scene, camera, renderer, particles, particleSystem;

function initThreeJS() {
    scene = new THREE.Scene();
    camera = new THREE.PerspectiveCamera(75, window.innerWidth / window.innerHeight, 0.1, 1000);
    
    renderer = new THREE.WebGLRenderer({ alpha: true, antialias: true });
    renderer.setSize(window.innerWidth, window.innerHeight);
    renderer.setClearColor(0x000000, 0);
    document.getElementById('bg-canvas').appendChild(renderer.domElement);

    // Create particles
    const particleCount = 2000;
    const geometry = new THREE.BufferGeometry();
    const positions = new Float32Array(particleCount * 3);
    const colors = new Float32Array(particleCount * 3);
    const sizes = new Float32Array(particleCount);

    const color1 = new THREE.Color(0x4caf50); // Green
    const color2 = new THREE.Color(0x2196f3); // Blue
    const color3 = new THREE.Color(0x81c784); // Light green

    for (let i = 0; i < particleCount; i++) {
        const i3 = i * 3;
        
        // Position
        positions[i3] = (Math.random() - 0.5) * 100;
        positions[i3 + 1] = (Math.random() - 0.5) * 100;
        positions[i3 + 2] = (Math.random() - 0.5) * 100;

        // Color
        const colorChoice = Math.random();
        let color;
        if (colorChoice < 0.33) color = color1;
        else if (colorChoice < 0.66) color = color2;
        else color = color3;

        colors[i3] = color.r;
        colors[i3 + 1] = color.g;
        colors[i3 + 2] = color.b;

        // Size
        sizes[i] = Math.random() * 2 + 0.5;
    }

    geometry.setAttribute('position', new THREE.BufferAttribute(positions, 3));
    geometry.setAttribute('color', new THREE.BufferAttribute(colors, 3));
    geometry.setAttribute('size', new THREE.BufferAttribute(sizes, 1));

    // Shader material for glowing particles
    const material = new THREE.ShaderMaterial({
        uniforms: {
            time: { value: 0 },
            pixelRatio: { value: window.devicePixelRatio }
        },
        vertexShader: `
            attribute float size;
            varying vec3 vColor;
            uniform float time;
            
            void main() {
                vColor = color;
                vec3 pos = position;
                pos.y += sin(time * 0.5 + position.x * 0.1) * 2.0;
                pos.x += cos(time * 0.3 + position.z * 0.1) * 2.0;
                
                vec4 mvPosition = modelViewMatrix * vec4(pos, 1.0);
                gl_PointSize = size * (300.0 / -mvPosition.z);
                gl_Position = projectionMatrix * mvPosition;
            }
        `,
        fragmentShader: `
            varying vec3 vColor;
            
            void main() {
                float dist = length(gl_PointCoord - vec2(0.5));
                if (dist > 0.5) discard;
                
                float alpha = 1.0 - smoothstep(0.0, 0.5, dist);
                gl_FragColor = vec4(vColor, alpha * 0.8);
            }
        `,
        transparent: true,
        vertexColors: true,
        blending: THREE.AdditiveBlending,
        depthWrite: false
    });

    particleSystem = new THREE.Points(geometry, material);
    scene.add(particleSystem);

    // Add floating geometric shapes
    addFloatingShapes();

    camera.position.z = 50;

    animate();
}

function addFloatingShapes() {
    // Floating cubes
    const cubeGeometry = new THREE.BoxGeometry(3, 3, 3);
    const cubeMaterial = new THREE.MeshBasicMaterial({
        color: 0x4caf50,
        wireframe: true,
        transparent: true,
        opacity: 0.3
    });

    for (let i = 0; i < 10; i++) {
        const cube = new THREE.Mesh(cubeGeometry, cubeMaterial.clone());
        cube.position.set(
            (Math.random() - 0.5) * 80,
            (Math.random() - 0.5) * 80,
            (Math.random() - 0.5) * 80
        );
        cube.userData = {
            rotationSpeed: {
                x: (Math.random() - 0.5) * 0.02,
                y: (Math.random() - 0.5) * 0.02,
                z: (Math.random() - 0.5) * 0.02
            },
            floatSpeed: Math.random() * 0.5 + 0.5,
            floatOffset: Math.random() * Math.PI * 2
        };
        scene.add(cube);
    }

    // Floating icosahedrons
    const icoGeometry = new THREE.IcosahedronGeometry(2, 0);
    const icoMaterial = new THREE.MeshBasicMaterial({
        color: 0x2196f3,
        wireframe: true,
        transparent: true,
        opacity: 0.3
    });

    for (let i = 0; i < 8; i++) {
        const ico = new THREE.Mesh(icoGeometry, icoMaterial.clone());
        ico.position.set(
            (Math.random() - 0.5) * 80,
            (Math.random() - 0.5) * 80,
            (Math.random() - 0.5) * 80
        );
        ico.userData = {
            rotationSpeed: {
                x: (Math.random() - 0.5) * 0.015,
                y: (Math.random() - 0.5) * 0.015,
                z: (Math.random() - 0.5) * 0.015
            },
            floatSpeed: Math.random() * 0.3 + 0.3,
            floatOffset: Math.random() * Math.PI * 2
        };
        scene.add(ico);
    }

    // Floating torus
    const torusGeometry = new THREE.TorusGeometry(4, 1, 8, 20);
    const torusMaterial = new THREE.MeshBasicMaterial({
        color: 0x81c784,
        wireframe: true,
        transparent: true,
        opacity: 0.2
    });

    for (let i = 0; i < 5; i++) {
        const torus = new THREE.Mesh(torusGeometry, torusMaterial.clone());
        torus.position.set(
            (Math.random() - 0.5) * 100,
            (Math.random() - 0.5) * 100,
            (Math.random() - 0.5) * 100
        );
        torus.userData = {
            rotationSpeed: {
                x: (Math.random() - 0.5) * 0.01,
                y: (Math.random() - 0.5) * 0.01,
                z: (Math.random() - 0.5) * 0.01
            },
            floatSpeed: Math.random() * 0.2 + 0.2,
            floatOffset: Math.random() * Math.PI * 2
        };
        scene.add(torus);
    }
}

let time = 0;

function animate() {
    requestAnimationFrame(animate);
    
    time += 0.01;
    
    // Update particle shader time
    if (particleSystem.material.uniforms) {
        particleSystem.material.uniforms.time.value = time;
    }

    // Rotate particle system slowly
    particleSystem.rotation.y += 0.0005;
    particleSystem.rotation.x += 0.0002;

    // Animate floating shapes
    scene.children.forEach(child => {
        if (child.userData && child.userData.rotationSpeed) {
            child.rotation.x += child.userData.rotationSpeed.x;
            child.rotation.y += child.userData.rotationSpeed.y;
            child.rotation.z += child.userData.rotationSpeed.z;
            
            // Float animation
            child.position.y += Math.sin(time * child.userData.floatSpeed + child.userData.floatOffset) * 0.02;
        }
    });

    // Camera subtle movement based on mouse
    camera.position.x += (mouseX * 0.05 - camera.position.x) * 0.02;
    camera.position.y += (-mouseY * 0.05 - camera.position.y) * 0.02;
    camera.lookAt(scene.position);

    renderer.render(scene, camera);
}

// Mouse tracking
let mouseX = 0, mouseY = 0;

document.addEventListener('mousemove', (event) => {
    mouseX = (event.clientX - window.innerWidth / 2) / 100;
    mouseY = (event.clientY - window.innerHeight / 2) / 100;
});

// Handle resize
window.addEventListener('resize', () => {
    camera.aspect = window.innerWidth / window.innerHeight;
    camera.updateProjectionMatrix();
    renderer.setSize(window.innerWidth, window.innerHeight);
});

// Initialize Reveal.js
Reveal.initialize({
    hash: true,
    slideNumber: 'c/t',
    showSlideNumber: 'all',
    transition: 'convex',
    transitionSpeed: 'slow',
    backgroundTransition: 'zoom',
    center: true,
    width: 1400,
    height: 800,
    margin: 0.04,
    autoAnimate: true,
    autoAnimateDuration: 1.0,
    autoAnimateEasing: 'ease-out',
    viewDistance: 3,
    parallaxBackgroundImage: '',
    parallaxBackgroundSize: '',
    plugins: []
});

// Add slide change effects
Reveal.on('slidechanged', event => {
    // Pulse effect on slide change
    if (particleSystem) {
        const originalScale = particleSystem.scale.x;
        particleSystem.scale.set(1.2, 1.2, 1.2);
        
        setTimeout(() => {
            particleSystem.scale.set(originalScale, originalScale, originalScale);
        }, 300);
    }
    
    // Change particle colors based on slide
    const slideIndex = event.indexh;
    const colors = [
        [0x4caf50, 0x81c784], // Green theme
        [0x2196f3, 0x64b5f6], // Blue theme
        [0xff9800, 0xffb74d], // Orange theme
        [0x9c27b0, 0xba68c8], // Purple theme
    ];
    
    const colorPair = colors[slideIndex % colors.length];
    
    // Animate color change
    scene.children.forEach(child => {
        if (child.material && child.material.color) {
            child.material.color.setHex(colorPair[Math.random() > 0.5 ? 0 : 1]);
        }
    });
});

// Initialize Three.js when DOM is ready
document.addEventListener('DOMContentLoaded', initThreeJS);

// Add interactive hover effects
document.querySelectorAll('.card-3d, .sommaire-item, .docker-card, .workflow-step, .result-card').forEach(el => {
    el.addEventListener('mouseenter', () => {
        el.style.transform = el.style.transform + ' scale(1.05)';
    });
    el.addEventListener('mouseleave', () => {
        el.style.transform = el.style.transform.replace(' scale(1.05)', '');
    });
});

// Keyboard navigation hints
document.addEventListener('keydown', (e) => {
    if (e.key === 'f' || e.key === 'F') {
        // Toggle fullscreen
        if (!document.fullscreenElement) {
            document.documentElement.requestFullscreen();
        } else {
            document.exitFullscreen();
        }
    }
});

console.log('🌱 GreenTrack 3D Presentation Loaded');
console.log('Navigation: Arrow keys or Space');
console.log('Fullscreen: Press F');
console.log('Overview: Press ESC');
