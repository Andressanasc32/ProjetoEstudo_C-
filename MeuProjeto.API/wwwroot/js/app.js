const tabLogin = document.getElementById("tabLogin");
const tabRegister = document.getElementById("tabRegister");
const formLogin = document.getElementById("formLogin");
const formRegister = document.getElementById("formRegister");
const alertBox = document.getElementById("alertBox");

/**
 * @param {string} message
 * @param {boolean} isSuccess
 */
function mostrarAlerta(message, isSuccess) {
    if (!alertBox) return;
    alertBox.textContent = message;
    alertBox.className = "show " + (isSuccess ? "success" : "error");
}

function limparAlerta() {
    if (!alertBox) return;
    alertBox.textContent = "";
    alertBox.className = "";
}

/**
 * @param {"login" | "register"} tab
 */
function alternarTab(tab) {
    limparAlerta();
    const isLogin = tab === "login";
    if (tabLogin) tabLogin.classList.toggle("active", isLogin);
    if (tabRegister) tabRegister.classList.toggle("active", !isLogin);
    if (formLogin) formLogin.classList.toggle("active", isLogin);
    if (formRegister) formRegister.classList.toggle("active", !isLogin);
}

if (tabLogin) {
    tabLogin.addEventListener("click", () => alternarTab("login"));
}

if (tabRegister) {
    tabRegister.addEventListener("click", () => alternarTab("register"));
}

if (formLogin) {
    formLogin.addEventListener("submit", async (event) => {
        event.preventDefault();
        limparAlerta();

        const emailInput = /** @type {HTMLInputElement | null} */ (document.getElementById("loginEmail"));
        const senhaInput = /** @type {HTMLInputElement | null} */ (document.getElementById("loginSenha"));

        const email = emailInput ? emailInput.value.trim() : "";
        const password = senhaInput ? senhaInput.value : "";

        if (!email || !password) {
            mostrarAlerta("Preenche o e-mail e a palavra-passe.", false);
            return;
        }

        mostrarAlerta("Dados de login validados com sucesso.", true);
    });
}

if (formRegister) {
    formRegister.addEventListener("submit", async (event) => {
        event.preventDefault();
        limparAlerta();

        const nomeInput = /** @type {HTMLInputElement | null} */ (document.getElementById("registerNome"));
        const emailInput = /** @type {HTMLInputElement | null} */ (document.getElementById("registerEmail"));
        const senhaInput = /** @type {HTMLInputElement | null} */ (document.getElementById("registerSenha"));

        const name = nomeInput ? nomeInput.value.trim() : "";
        const email = emailInput ? emailInput.value.trim() : "";
        const password = senhaInput ? senhaInput.value : "";

        if (!name || !email || password.length < 6) {
            mostrarAlerta("Preenche o nome, um e-mail válido e uma palavra-passe com pelo menos 6 caracteres.", false);
            return;
        }

        mostrarAlerta("Dados de registo validados com sucesso.", true);
    });
}