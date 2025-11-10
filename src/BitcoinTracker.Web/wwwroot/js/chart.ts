// Bitcoin Tracker - TypeScript Chart Module
// Dark Hacker Crypto Theme

// Bitcoin orange/gold color - matching app border
const CRYPTO_ACCENT = '#ff9500';
const CRYPTO_TEXT = '#e0e0e0';
const CRYPTO_BORDER = '#1a1a1a';

/**
 * Renders Bitcoin price chart using Chart.js
 */
(window as any).renderBitcoinChart = function (labels: string[], prices: number[]): void {
    console.log('renderBitcoinChart called with', labels.length, 'data points');

    const canvas = document.getElementById('bitcoinChart') as HTMLCanvasElement | null;

    if (!canvas) {
        console.error('Canvas element #bitcoinChart not found in DOM');
        return;
    }

    const ctx = canvas.getContext('2d');

    if (!ctx) {
        console.error('Could not get 2D context from canvas');
        return;
    }

    // Destroy existing chart if it exists
    if ((window as any).bitcoinChartInstance) {
        (window as any).bitcoinChartInstance.destroy();
    }

    // Calculate min and max for better Y-axis scaling
    const minPrice = Math.min(...prices);
    const maxPrice = Math.max(...prices);
    const padding = (maxPrice - minPrice) * 0.1; // 10% padding

    // Create gradient with crypto orange/gold
    const gradient = ctx.createLinearGradient(0, 0, 0, 400);
    gradient.addColorStop(0, 'rgba(255, 149, 0, 0.3)');
    gradient.addColorStop(1, 'rgba(255, 149, 0, 0.0)');

    // Create new chart
    (window as any).bitcoinChartInstance = new (window as any).Chart(canvas, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'BTC/CZK',
                data: prices,
                borderColor: CRYPTO_ACCENT,
                backgroundColor: gradient,
                borderWidth: 3,
                tension: 0.3,
                fill: true,
                pointRadius: 5,
                pointHoverRadius: 7,
                pointBackgroundColor: CRYPTO_ACCENT,
                pointBorderColor: '#000000',
                pointBorderWidth: 2,
                pointHoverBackgroundColor: '#ffaa00',
                pointHoverBorderColor: CRYPTO_ACCENT
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            interaction: {
                intersect: false,
                mode: 'index'
            },
            plugins: {
                legend: {
                    display: true,
                    position: 'top',
                    labels: {
                        font: {
                            family: "'Courier New', 'Consolas', monospace",
                            size: 14,
                            weight: 'bold'
                        },
                        color: CRYPTO_ACCENT,
                        padding: 15
                    }
                },
                title: {
                    display: false
                },
                tooltip: {
                    backgroundColor: 'rgba(0, 0, 0, 0.95)',
                    padding: 12,
                    titleFont: {
                        family: "'Courier New', 'Consolas', monospace",
                        size: 14
                    },
                    bodyFont: {
                        family: "'Courier New', 'Consolas', monospace",
                        size: 13
                    },
                    titleColor: CRYPTO_ACCENT,
                    bodyColor: CRYPTO_TEXT,
                    borderColor: CRYPTO_ACCENT,
                    borderWidth: 2,
                    callbacks: {
                        label: function(context: any) {
                            let label = context.dataset.label || '';
                            if (label) {
                                label += ': ';
                            }
                            if (context.parsed.y !== null) {
                                label += new Intl.NumberFormat('cs-CZ', {
                                    style: 'currency',
                                    currency: 'CZK',
                                    minimumFractionDigits: 2,
                                    maximumFractionDigits: 2
                                }).format(context.parsed.y);
                            }
                            return label;
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: false,
                    min: minPrice - padding,
                    max: maxPrice + padding,
                    ticks: {
                        font: {
                            family: "'Courier New', 'Consolas', monospace",
                            size: 12
                        },
                        color: CRYPTO_TEXT,
                        callback: function(value: any) {
                            return new Intl.NumberFormat('cs-CZ', {
                                style: 'currency',
                                currency: 'CZK',
                                minimumFractionDigits: 0,
                                maximumFractionDigits: 0
                            }).format(value);
                        }
                    },
                    grid: {
                        color: CRYPTO_BORDER
                    }
                },
                x: {
                    ticks: {
                        font: {
                            family: "'Courier New', 'Consolas', monospace",
                            size: 11
                        },
                        color: CRYPTO_TEXT,
                        maxRotation: 45,
                        minRotation: 45
                    },
                    grid: {
                        color: CRYPTO_BORDER
                    }
                }
            },
            animation: {
                duration: 1000,
                easing: 'easeInOutQuart'
            }
        }
    });

    console.log('Bitcoin chart rendered successfully with ' + prices.length + ' data points');
};

/**
 * Shows Bootstrap modal by ID
 */
(window as any).showModal = function (modalId: string): void {
    const modalElement = document.getElementById(modalId);
    if (modalElement) {
        const modal = new (window as any).bootstrap.Modal(modalElement);
        modal.show();
    } else {
        console.error('Modal element not found:', modalId);
    }
};

/**
 * Hides Bootstrap modal by ID
 */
(window as any).hideModal = function (modalId: string): void {
    const modalElement = document.getElementById(modalId);
    if (modalElement) {
        const modal = (window as any).bootstrap.Modal.getInstance(modalElement);
        if (modal) {
            modal.hide();
        }
    } else {
        console.error('Modal element not found:', modalId);
    }
};

export {};
