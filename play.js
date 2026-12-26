const { build, game } = document.currentScript.dataset;
const canvas = document.querySelector('#game');
const overlay = document.querySelector('#overlay');
const full = document.querySelector('#full');
const path = 'Build/' + build;
const loader = document.createElement('script');

function failed(error) {
  console.error(error);
  overlay.innerHTML = 'Не удалось запустить Unity. Проверь подключение и поддержку WebGL 2 в браузере.<a href="./">Попробовать ещё раз</a>';
}

loader.src = path + '.loader.js';
loader.onerror = failed;
loader.onload = async () => {
  try {
    const progress = overlay.querySelector('progress');
    const instance = await createUnityInstance(canvas, {
      dataUrl: path + '.data.unityweb',
      frameworkUrl: path + '.framework.js.unityweb',
      codeUrl: path + '.wasm.unityweb',
      streamingAssetsUrl: 'StreamingAssets',
      companyName: 'DefaultCompany',
      productName: game,
      productVersion: '1.0',
      devicePixelRatio: Math.min(1.5, window.devicePixelRatio || 1)
    }, value => { progress.value = value; });
    overlay.remove();
    canvas.focus({preventScroll: true});
    full.disabled = false;
    full.onclick = () => instance.SetFullscreen(1);
  } catch (error) {
    failed(error);
  }
};
document.head.append(loader);
