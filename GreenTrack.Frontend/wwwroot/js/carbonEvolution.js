// Carbon Evolution Chart
window.renderCarbonEvolution = function(labels, carbonData) {
    const ctx = document.getElementById('carbonEvolutionChart');
    if (!ctx) {
        console.error('Canvas carbonEvolutionChart not found');
        return;
    }

    // Destroy existing chart if any
    if (window.carbonEvolutionChartInstance) {
        window.carbonEvolutionChartInstance.destroy();
    }

    window.carbonEvolutionChartInstance = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'Empreinte Carbone (kg CO2e)',
                data: carbonData,
                borderColor: 'rgb(75, 192, 192)',
                backgroundColor: 'rgba(75, 192, 192, 0.2)',
                tension: 0.4,
                fill: true,
                pointRadius: 5,
                pointHoverRadius: 7
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    display: true,
                    position: 'top'
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return 'CO₂: ' + context.parsed.y.toFixed(6) + ' kg';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'kg CO2e'
                    },
                    ticks: {
                        callback: function(value) {
                            return value.toFixed(6);
                        }
                    }
                },
                x: {
                    title: {
                        display: true,
                        text: 'Date d\'exécution'
                    }
                }
            }
        }
    });
};

// Resource Evolution Charts
window.renderResourceEvolution = function(labels, cpuData, memoryData) {
    // CPU Chart
    const cpuCtx = document.getElementById('cpuEvolutionChart');
    if (cpuCtx) {
        if (window.cpuEvolutionChartInstance) {
            window.cpuEvolutionChartInstance.destroy();
        }

        window.cpuEvolutionChartInstance = new Chart(cpuCtx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'CPU (Watts)',
                    data: cpuData,
                    borderColor: 'rgb(255, 99, 132)',
                    backgroundColor: 'rgba(255, 99, 132, 0.2)',
                    tension: 0.4,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        display: true
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: {
                            display: true,
                            text: 'Watts'
                        }
                    }
                }
            }
        });
    }

    // Memory Chart
    const memCtx = document.getElementById('memoryEvolutionChart');
    if (memCtx) {
        if (window.memoryEvolutionChartInstance) {
            window.memoryEvolutionChartInstance.destroy();
        }

        window.memoryEvolutionChartInstance = new Chart(memCtx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Mémoire (Watts)',
                    data: memoryData,
                    borderColor: 'rgb(54, 162, 235)',
                    backgroundColor: 'rgba(54, 162, 235, 0.2)',
                    tension: 0.4,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        display: true
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: {
                            display: true,
                            text: 'Watts'
                        }
                    }
                }
            }
        });
    }
};
