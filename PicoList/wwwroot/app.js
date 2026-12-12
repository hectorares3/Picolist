// ---------- Elementos de la página ----------
const selectorUsuario = document.getElementById("usuario");
const listaPlaylists = document.getElementById("playlists");
const listaCanciones = document.getElementById("canciones");
const titulo = document.getElementById("titulo");
const buscador = document.getElementById("buscador");
const botonBorrar = document.getElementById("borrar-playlist");
const sonando = document.getElementById("sonando");
const aviso = document.getElementById("aviso");

// ---------- Estado: lo que la página necesita recordar ----------
let playlists = [];              // playlists del usuario elegido
let playlistAbierta = null;      // id de la playlist que se está viendo (o null)
let vistaActual = mostrarTodas;  // función que vuelve a dibujar la vista actual

// ---------- Comunicación con la API ----------
// Todas las peticiones pasan por aquí.
async function pedir(ruta, metodo = "GET", datos = null) {
    const opciones = { method: metodo };
    if (datos) {
        opciones.headers = { "Content-Type": "application/json" };
        opciones.body = JSON.stringify(datos);
    }

    const respuesta = await fetch("/api" + ruta, opciones);

    if (!respuesta.ok) {
        // Nuestros errores (400, 404, 409) llegan como texto; el resto, como JSON.
        const tipo = respuesta.headers.get("Content-Type") || "";
        const mensaje = tipo.includes("text/plain") ? await respuesta.text() : "Error " + respuesta.status;
        throw new Error(mensaje);
    }

    // 204 No Content: ha ido bien, pero no hay nada que leer.
    return respuesta.status === 204 ? null : respuesta.json();
}

// Ejecuta una acción y, si falla, muestra el error en la barra inferior.
async function ejecutar(accion) {
    aviso.textContent = "";
    try {
        await accion();
    } catch (error) {
        aviso.textContent = error.message;
    }
}

// ---------- Vistas ----------
async function mostrarTodas() {
    const texto = buscador.value;
    const canciones = await pedir("/canciones?titulo=" + encodeURIComponent(texto));

    // Si se ha seguido escribiendo mientras llegaba la respuesta, ya no sirve.
    if (texto !== buscador.value) return;

    dibujarVista("Todas las canciones", canciones);
}

async function mostrarTop() {
    dibujarVista("Las más escuchadas", await pedir("/canciones/top"));
}

async function mostrarPlaylist() {
    const playlist = await pedir("/playlists/" + playlistAbierta);
    dibujarVista(playlist.nombre, playlist.canciones);
}

// Cambia de vista y la dibuja.
async function abrir(vista, playlistId = null) {
    vistaActual = vista;
    playlistAbierta = playlistId;
    await vista();
    dibujarPlaylists();
}

// ---------- Dibujar en la página ----------
// Crea un elemento HTML. Usa textContent para que un texto nunca se ejecute como código.
function crear(etiqueta, texto = "", clase = "") {
    const elemento = document.createElement(etiqueta);
    elemento.textContent = texto;
    elemento.className = clase;
    return elemento;
}

function dibujarVista(nombre, canciones) {
    titulo.textContent = nombre;
    buscador.hidden = vistaActual !== mostrarTodas;
    botonBorrar.hidden = playlistAbierta === null;

    listaCanciones.replaceChildren(...canciones.map(crearFila));
    if (canciones.length === 0) {
        listaCanciones.append(crear("p", "No hay canciones aquí.", "vacio"));
    }
}

function crearFila(cancion) {
    const fila = crear("li");

    const play = crear("button", "▶", "play");
    play.setAttribute("aria-label", "Reproducir " + cancion.titulo);
    play.onclick = () => ejecutar(() => reproducir(cancion.id));

    const datos = crear("div", "", "datos");
    datos.append(crear("strong", cancion.titulo), crear("span", cancion.artista.nombre));

    const veces = cancion.reproducciones === 1 ? " escucha" : " escuchas";

    fila.append(
        play,
        datos,
        crear("span", cancion.reproducciones + veces, "escuchas"),
        crear("span", formatearDuracion(cancion.duracionSegundos), "duracion"),
        playlistAbierta === null ? crearSelectorPlaylist(cancion) : crearBotonQuitar(cancion)
    );
    return fila;
}

// Desplegable "Añadir a..." con las playlists del usuario.
function crearSelectorPlaylist(cancion) {
    const selector = crear("select");
    selector.setAttribute("aria-label", "Añadir " + cancion.titulo + " a una playlist");
    selector.append(new Option("Añadir a…", ""));
    playlists.forEach(p => selector.append(new Option(p.nombre, p.id)));

    selector.onchange = () => ejecutar(async () => {
        const playlistId = selector.value;
        selector.value = "";
        await pedir(`/playlists/${playlistId}/canciones/${cancion.id}`, "POST");
        await cargarPlaylists();
        aviso.textContent = "Canción añadida";
    });
    return selector;
}

function crearBotonQuitar(cancion) {
    const boton = crear("button", "Quitar");
    boton.setAttribute("aria-label", "Quitar " + cancion.titulo + " de la playlist");
    boton.onclick = () => ejecutar(async () => {
        await pedir(`/playlists/${playlistAbierta}/canciones/${cancion.id}`, "DELETE");
        await cargarPlaylists();
        await vistaActual();
    });
    return boton;
}

function dibujarPlaylists() {
    const botones = playlists.map(p => {
        const boton = crear("button", `${p.nombre} (${p.canciones.length})`);
        if (p.id === playlistAbierta) boton.className = "activo";
        boton.onclick = () => ejecutar(() => abrir(mostrarPlaylist, p.id));
        return boton;
    });
    listaPlaylists.replaceChildren(...botones);

    document.getElementById("ver-todas").className = vistaActual === mostrarTodas ? "activo" : "";
    document.getElementById("ver-top").className = vistaActual === mostrarTop ? "activo" : "";
}

// 209 -> "3:29"
function formatearDuracion(segundos) {
    const minutos = Math.floor(segundos / 60);
    const resto = String(segundos % 60).padStart(2, "0");
    return minutos + ":" + resto;
}

// ---------- Acciones ----------
async function reproducir(id) {
    const cancion = await pedir(`/canciones/${id}/reproducir`, "POST");
    sonando.textContent = `Sonando: ${cancion.titulo}, de ${cancion.artista.nombre}`;
    await vistaActual();
}

async function cargarPlaylists() {
    playlists = await pedir(`/usuarios/${selectorUsuario.value}/playlists`);
    dibujarPlaylists();
}

// ---------- Eventos ----------
document.getElementById("ver-todas").onclick = () => ejecutar(() => {
    buscador.value = ""; // quita la búsqueda anterior
    return abrir(mostrarTodas);
});
document.getElementById("ver-top").onclick = () => ejecutar(() => abrir(mostrarTop));
buscador.oninput = () => ejecutar(mostrarTodas);

selectorUsuario.onchange = () => ejecutar(async () => {
    await cargarPlaylists();
    await abrir(mostrarTodas);
});

document.getElementById("nueva-playlist").onsubmit = evento => {
    evento.preventDefault(); // evita que el formulario recargue la página
    ejecutar(async () => {
        const campo = document.getElementById("nombre-playlist");
        const nueva = await pedir("/playlists", "POST", {
            nombre: campo.value,
            usuarioId: Number(selectorUsuario.value)
        });
        campo.value = "";
        await cargarPlaylists();
        await abrir(mostrarPlaylist, nueva.id);
    });
};

botonBorrar.onclick = () => ejecutar(async () => {
    if (!confirm("¿Borrar esta playlist?")) return;
    await pedir("/playlists/" + playlistAbierta, "DELETE");
    await cargarPlaylists();
    await abrir(mostrarTodas);
});

// ---------- Inicio ----------
ejecutar(async () => {
    const usuarios = await pedir("/usuarios");
    if (usuarios.length === 0) throw new Error("No hay usuarios. Crea uno desde Swagger.");

    usuarios.forEach(u => selectorUsuario.append(new Option(u.nombre, u.id)));
    await cargarPlaylists();
    await abrir(mostrarTodas);
});
