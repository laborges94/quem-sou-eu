(function () {
    let promptInstalacao = null;
    let componenteDotNet = null;

    function estaInstalado() {
        return window.matchMedia('(display-mode: standalone)').matches ||
            window.navigator.standalone === true;
    }

    function ehDispositivoIos() {
        const ua = window.navigator.userAgent || '';
        return /iphone|ipad|ipod/i.test(ua) && !window.MSStream;
    }

    window.addEventListener('beforeinstallprompt', (e) => {
        e.preventDefault();
        promptInstalacao = e;
        if (componenteDotNet) {
            componenteDotNet.invokeMethodAsync('NotificarEstadoInstalacao', true);
        }
    });

    window.addEventListener('appinstalled', () => {
        promptInstalacao = null;
        if (componenteDotNet) {
            componenteDotNet.invokeMethodAsync('NotificarEstadoInstalacao', false);
        }
    });

    window.quemSouEuPwa = {
        registrarComponente: function (dotNetRef) {
            componenteDotNet = dotNetRef;
            return {
                instalado: estaInstalado(),
                podeInstalarNativo: promptInstalacao !== null && !estaInstalado(),
                ehIos: ehDispositivoIos() && !estaInstalado()
            };
        },
        desregistrarComponente: function () {
            componenteDotNet = null;
        },
        solicitarInstalacao: async function () {
            if (!promptInstalacao) {
                return false;
            }

            promptInstalacao.prompt();
            const resultado = await promptInstalacao.userChoice;
            if (resultado && resultado.outcome === 'accepted') {
                promptInstalacao = null;
                return true;
            }

            return false;
        }
    };
})();
