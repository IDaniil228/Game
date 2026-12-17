const API_BASE = 'https://cozily-skilled-savor.ngrok-free.dev';

const HUB_URL = API_BASE + '/hubs/game';
const signalR = window.signalR;

const state = {
    accessToken: localStorage.getItem('accessToken'),
    refreshToken: localStorage.getItem('refreshToken'),
    userId: null,
    username: null,
    connection: null,
    currentGameId: null,
    currentGame: null,
};

const $ = (s) => document.querySelector(s);
const $$ = (s) => document.querySelectorAll(s);

function showScreen(id) {
    $$('.screen').forEach(s => s.classList.toggle('active', s.id === id));
}

function parseJwt(token) {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    return JSON.parse(decodeURIComponent(escape(atob(base64))));
}

async function api(path, method = 'GET', body) {
    const headers = { 'Content-Type': 'application/json' };
    if (state.accessToken) headers['Authorization'] = `Bearer ${state.accessToken}`;

    const res = await fetch(API_BASE + path, {
        method,
        headers,
        body: body ? JSON.stringify(body) : undefined,
    });

    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    if (res.status === 204) return null;
    return res.json();
}

async function handleLogin(e) {
    e.preventDefault();
    try {
        const data = await api('/api/auth/login', 'POST', {
            emailOrUsername: $('#login-email').value,
            password: $('#login-password').value,
        });
        setSession(data);
        await goToLobby();
    } catch (err) {
        $('#auth-error').textContent = 'Ошибка входа: неверные данные';
    }
}

async function handleRegister(e) {
    e.preventDefault();
    try {
        const data = await api('/api/auth/register', 'POST', {
            username: $('#reg-username').value,
            email: $('#reg-email').value,
            password: $('#reg-password').value,
        });
        setSession(data);
        await goToLobby();
    } catch (err) {
        $('#auth-error').textContent = 'Ошибка: логин или email уже заняты';
    }
}

function setSession(tokens) {
    state.accessToken = tokens.accessToken;
    state.refreshToken = tokens.refreshToken;
    localStorage.setItem('accessToken', state.accessToken);
    localStorage.setItem('refreshToken', state.refreshToken);

    const payload = parseJwt(state.accessToken);
    state.userId = payload.sub;
    state.username = payload.unique_name || payload.name || 'Player';
}

function logout() {
    state.accessToken = state.refreshToken = null;
    state.userId = state.username = null;
    localStorage.clear();
    if (state.connection) state.connection.stop();
    showScreen('auth-screen');
}

async function connectHub() {
    if (state.connection && state.connection.state === signalR.HubConnectionState.Connected) return;

    state.connection = new signalR.HubConnectionBuilder()
        .withUrl(HUB_URL, { accessTokenFactory: () => state.accessToken })
        .withAutomaticReconnect()
        .build();

    state.connection.on('GameUpdated', (game) => {
        if (game.id === state.currentGameId) {
            state.currentGame = game;
            renderGame();
        }
    });

    state.connection.on('Error', (msg) => {
        $('#game-error').textContent = msg;
        setTimeout(() => $('#game-error').textContent = '', 3000);
    });

    await state.connection.start();
}

let lobbyInterval = null;

async function goToLobby() {
    showScreen('lobby-screen');
    $('#me-username').textContent = state.username;
    $('#my-avatar').textContent = state.username[0].toUpperCase();

    await connectHub();
    await loadGames();

    if (lobbyInterval) clearInterval(lobbyInterval);
    lobbyInterval = setInterval(loadGames, 3000);
}

async function loadGames() {
    try {
        const games = await api('/api/games/active');
        const list = $('#games-list');
        list.innerHTML = '';

        if (!games.length) {
            list.innerHTML = '<li style="justify-content:center; color: #94a3b8">Нет активных игр. Создайте свою!</li>';
            return;
        }

        games.forEach(g => {
            const li = document.createElement('li');

            const info = document.createElement('div');
            const isWait = g.status === 'WaitingForPlayers';
            info.innerHTML = `
        <span class="${isWait ? 'status-wait' : 'status-play'}">
          ${isWait ? 'Ожидание' : 'В процессе'}
        </span>
        <span style="font-size: 13px; color: #94a3b8">Игра #${g.id.slice(0, 5).toUpperCase()}</span>
      `;
            li.appendChild(info);

            const iAmInGame = g.playerXId === state.userId || g.playerOId === state.userId;

            if (isWait && g.playerXId !== state.userId) {
                const btn = document.createElement('button');
                btn.className = 'primary-btn';
                btn.style.padding = '8px 16px';
                btn.textContent = 'Войти';
                btn.onclick = () => openGame(g.id);
                li.appendChild(btn);
            } else if (iAmInGame) {
                const btn = document.createElement('button');
                btn.className = 'secondary-btn';
                btn.textContent = 'Вернуться';
                btn.onclick = () => openGame(g.id);
                li.appendChild(btn);
            } else if (g.playerXId === state.userId) {
                const btn = document.createElement('button');
                btn.className = 'secondary-btn';
                btn.textContent = 'Открыть';
                btn.onclick = () => openGame(g.id);
                li.appendChild(btn);
            }

            list.appendChild(li);
        });
    } catch (e) { console.error(e); }
}

async function createGame() {
    try {
        const game = await api('/api/games', 'POST');
        await openGame(game.id);
    } catch (e) {
        console.error(e);
        if (e.message.includes('401')) {
            alert('Сессия устарела. Войдите заново.');
            logout();
        } else {
            alert('Ошибка создания игры: ' + e.message);
        }
    }
}

async function openGame(id) {
    if (lobbyInterval) { clearInterval(lobbyInterval); lobbyInterval = null; }

    showScreen('game-screen');
    state.currentGameId = id;
    state.currentGame = null;

    const board = $('#board');
    board.innerHTML = '';
    for (let i = 0; i < 9; i++) {
        const cell = document.createElement('div');
        cell.className = 'cell';
        board.appendChild(cell);
    }

    $('#game-error').textContent = '';
    $('#game-status').textContent = 'Загрузка...';
    $('#player-x span').textContent = 'Игрок 1';
    $('#player-o span').textContent = 'Игрок 2';
    $('#player-x').classList.remove('active-turn');
    $('#player-o').classList.remove('active-turn');

    await connectHub();

    try {
        const game = await state.connection.invoke('JoinGame', id);

        if (game) {
            state.currentGame = game;
            renderGame(); 
        } else {
            $('#game-error').textContent = 'Не удалось войти в игру';
        }
    } catch (e) {
        console.error("JoinGame error:", e);
        $('#game-error').textContent = 'Ошибка подключения к игре';
    }
}

function renderGame() {
    const g = state.currentGame;
    if (g.playerXName) {
        $('#player-x span').textContent = g.playerXName;
    }
    $('#player-o span').textContent = g.playerOName ? g.playerOName : 'Ожидание...';
    if (!g) return;

    const board = $('#board');
    board.innerHTML = '';

    for (let i = 0; i < 9; i++) {
        const ch = g.board[i];
        const cell = document.createElement('div');
        cell.className = 'cell';

        if (ch === 'X') { cell.textContent = 'X'; cell.classList.add('taken', 'x'); }
        else if (ch === 'O') { cell.textContent = 'O'; cell.classList.add('taken', 'o'); }
        else { cell.onclick = () => makeMove(i); }

        board.appendChild(cell);
    }

    const statusEl = $('#game-status');
    const xPanel = $('#player-x');
    const oPanel = $('#player-o');

    xPanel.classList.remove('active-turn');
    oPanel.classList.remove('active-turn');

    if (g.status === 'WaitingForPlayers') {
        statusEl.textContent = 'Ждём соперника...';
    }
    else if (g.status === 'InProgress') {
        const mySymbol = g.playerXId === state.userId ? 'X' : 'O';
        const isMyTurn = (g.currentTurn === 'X' && mySymbol === 'X') || (g.currentTurn === 'O' && mySymbol === 'O');

        statusEl.textContent = isMyTurn ? 'Твой ход' : 'Ход соперника';
        statusEl.style.color = isMyTurn ? '#34d399' : '#94a3b8';

        if (g.currentTurn === 'X') xPanel.classList.add('active-turn');
        else oPanel.classList.add('active-turn');
    }
    else {
        let winText = 'Ничья';
        if (g.status === 'XWon' || g.status === 'OWon') {
            const winner = g.status === 'XWon' ? 'X' : 'O';
            winText = g.winnerId === state.userId ? 'Победа!' : 'Поражение';
        }
        statusEl.textContent = winText;
        statusEl.style.color = g.winnerId === state.userId ? '#fbbf24' : '#ef4444';
    }
}

async function makeMove(position) {
    try {
        await state.connection.invoke('MakeMove', state.currentGameId, position);
    } catch (e) { console.error(e); }
}

function backToLobby() {
    if (state.currentGameId) {
        state.connection.invoke('LeaveGame', state.currentGameId).catch(() => { });
    }
    state.currentGameId = null;
    state.currentGame = null;
    goToLobby();
}

function init() {
    $$('.tab').forEach(tab => {
        tab.onclick = () => {
            $$('.tab').forEach(t => t.classList.toggle('active', t === tab));
            $$('.form').forEach(f => f.classList.toggle('active', f.id === tab.dataset.tab + '-form'));
        };
    });

    $('#login-form').onsubmit = handleLogin;
    $('#register-form').onsubmit = handleRegister;
    $('#logout-btn').onclick = logout;
    $('#create-game-btn').onclick = createGame;
    $('#refresh-btn').onclick = loadGames;
    $('#back-btn').onclick = backToLobby;

    if (state.accessToken) {
        try {
            const payload = parseJwt(state.accessToken);
            state.userId = payload.sub;
            state.username = payload.unique_name || payload.name;
            goToLobby().catch(() => logout());
        } catch { logout(); }
    } else {
        showScreen('auth-screen');
    }
}

init();