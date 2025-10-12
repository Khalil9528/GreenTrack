window.renderPipelineCharts = (labels, cpuData, memData, carbonData) => {
    const colors = ['#4CAF50', '#2196F3', '#FF9800'];

    const createOrUpdateChart = (ctxId, label, data, color) => {
        const ctx = document.getElementById(ctxId);
        if (!ctx) {
            console.error(`❌ Canvas introuvable : ${ctxId}`);
            return;
        }

        if (ctx.chart) ctx.chart.destroy();

        ctx.chart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: label,
                    data: data,
                    borderColor: color,
                    borderWidth: 2,
                    tension: 0.3,
                    fill: false
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: true } },
                scales: { y: { beginAtZero: true } }
            }
        });
    };

    createOrUpdateChart("cpuChart", "CPU Usage (%)", cpuData, colors[0]);
    createOrUpdateChart("memoryChart", "Memory (MB)", memData, colors[1]);
    createOrUpdateChart("carbonChart", "CO₂ (kg)", carbonData, colors[2]);
};
