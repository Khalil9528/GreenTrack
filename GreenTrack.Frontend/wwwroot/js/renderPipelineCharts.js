window.renderPipelineCharts = (labels, cpuData, memData, carbonData) => {
    const colors = ['#4CAF50', '#2196F3', '#FF9800'];

    const createChart = (ctxId, label, data, color) => {
        const ctx = document.getElementById(ctxId);
        if (!ctx) return;
        new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: label,
                    data: data,
                    borderColor: color,
                    fill: false,
                    tension: 0.2
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: { beginAtZero: true }
                }
            }
        });
    };

    createChart("cpuChart", "CPU Usage (%)", cpuData, colors[0]);
    createChart("memoryChart", "Memory (MB)", memData, colors[1]);
    createChart("carbonChart", "CO₂ (kg)", carbonData, colors[2]);
};
