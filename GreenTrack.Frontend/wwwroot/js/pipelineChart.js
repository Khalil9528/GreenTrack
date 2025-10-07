window.updatePipelineChart = (labels, data) => {
    const ctx = document.getElementById('pipelineChart');
    if (!ctx) return;

    // Supprime le graphique précédent s'il existe
    if (window.pipelineChartInstance) {
        window.pipelineChartInstance.destroy();
    }

    window.pipelineChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Émissions de CO₂ (kg)',
                data: data,
                backgroundColor: [
                    'rgba(75, 192, 192, 0.7)',
                    'rgba(54, 162, 235, 0.7)',
                    'rgba(255, 206, 86, 0.7)',
                    'rgba(255, 99, 132, 0.7)',
                    'rgba(153, 102, 255, 0.7)',
                    'rgba(255, 159, 64, 0.7)'
                ],
                borderColor: 'rgba(75, 192, 192, 1)',
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            animation: {
                duration: 1000,
                easing: 'easeOutQuart'
            },
            plugins: {
                legend: {
                    position: 'top',
                    labels: {
                        color: '#333',
                        font: {
                            size: 14
                        }
                    }
                },
                tooltip: {
                    callbacks: {
                        label: (context) => `${context.parsed.y.toFixed(3)} kg`
                    }
                },
                title: {
                    display: true,
                    text: 'Émissions de CO₂ par pipeline',
                    color: '#198754',
                    font: {
                        size: 18,
                        weight: 'bold'
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'CO₂ (kg)',
                        color: '#198754'
                    },
                    ticks: {
                        color: '#333'
                    }
                },
                x: {
                    title: {
                        display: true,
                        text: 'Pipelines',
                        color: '#198754'
                    },
                    ticks: {
                        color: '#333'
                    }
                }
            }
        }
    });
};
