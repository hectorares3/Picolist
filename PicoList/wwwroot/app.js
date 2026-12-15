// ---------- Elementos de la página ----------
const selectorUsuario = document.getElementById("usuario");
const listaPlaylists = document.getElementById("playlists");
const portadaGrande = document.getElementById("portada-grande");
const titulo = document.getElementById("titulo");
const subtitulo = document.getElementById("subtitulo");
const buscador = document.getElementById("buscador");
const botonBorrar = document.getElementById("borrar-playlist");
const contenido = document.getElementById("contenido");
const sonando = document.getElementById("sonando");
const controles = document.getElementById("controles");
const botonPausa = document.getElementById("pausa");
const controlVolumen = document.getElementById("control-volumen");
const botonSilenciar = document.getElementById("silenciar");
const volumen = document.getElementById("volumen");
const audio = document.getElementById("audio");
const aviso = document.getElementById("aviso");

// ---------- Estado: lo que la página necesita recordar ----------
let playlists = [];               // playlists del usuario elegido
let playlistAbierta = null;       // id de la playlist que se está viendo (o null)
let vistaActual = mostrarInicio;  // función que vuelve a dibujar la vista actual
let cancionActual = null;         // última canción reproducida
let cola = [];                    // lista de la que salió, para anterior y siguiente
let volumenAnterior = 1;          // volumen guardado antes de silenciar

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
async function mostrarInicio() {
    const top = await pedir("/canciones/top");
    const nombre = selectorUsuario.selectedOptions[0].text;

    dibujarCabecera("Hola, " + nombre, "¿Qué escuchamos hoy?");

    const tarjetasTop = top.map(c =>
        crearTarjeta(c.titulo, c.artista.nombre, c.portadaUrl, () => reproducir(c, top)));
    const tarjetasPlaylists = playlists.map(p =>
        crearTarjeta(p.nombre, contarCanciones(p.canciones), portadaDe(p), () => abrir(mostrarPlaylist, p.id)));

    contenido.replaceChildren(
        crearSeccion("Las más escuchadas", tarjetasTop, "Todavía no hay canciones."),
        crearSeccion("Tus playlists", tarjetasPlaylists, "Crea tu primera playlist desde el menú."));
}

async function mostrarTodas() {
    const texto = buscador.value;
    const canciones = await pedir("/canciones?titulo=" + encodeURIComponent(texto));

    // Si se ha seguido escribiendo mientras llegaba la respuesta, ya no sirve.
    if (texto !== buscador.value) return;

    dibujarCabecera("Todas las canciones", contarCanciones(canciones));
    dibujarLista(canciones);
}

async function mostrarTop() {
    const canciones = await pedir("/canciones/top");
    dibujarCabecera("Las más escuchadas", "El top 5 de PicoList");
    dibujarLista(canciones);
}

async function mostrarPlaylist() {
    const playlist = await pedir("/playlists/" + playlistAbierta);

    // reduce va sumando la duración de cada canción.
    const segundos = playlist.canciones.reduce((suma, c) => suma + c.duracionSegundos, 0);
    const minutos = Math.round(segundos / 60);

    dibujarCabecera(playlist.nombre, `${contarCanciones(playlist.canciones)}, ${minutos} min`);
    portadaGrande.replaceChildren(crearPortada(portadaDe(playlist), playlist.nombre));
    dibujarLista(playlist.canciones);
}

// Cambia de vista y la dibuja.
async function abrir(vista, playlistId = null) {
    vistaActual = vista;
    playlistAbierta = playlistId;
    await vista();
    dibujarPlaylists();
    document.querySelector("main").scrollTop = 0;
}

// ---------- Dibujar en la página ----------
// Crea un elemento HTML. Usa textContent para que un texto nunca se ejecute como código.
function crear(etiqueta, texto = "", clase = "") {
    const elemento = document.createElement(etiqueta);
    elemento.textContent = texto;
    elemento.className = clase;
    return elemento;
}

// La imagen de la portada. Si no hay o no carga, un cuadro con la inicial.
function crearPortada(url, texto) {
    const inicial = crear("span", texto[0].toUpperCase(), "portada");
    if (!url) return inicial;

    const imagen = crear("img", "", "portada");
    imagen.src = url;
    imagen.alt = "";
    imagen.onerror = () => imagen.replaceWith(inicial);
    return imagen;
}

// La portada de una playlist es la de su primera canción.
function portadaDe(playlist) {
    return playlist.canciones[0]?.portadaUrl;
}

function dibujarCabecera(textoTitulo, textoSubtitulo) {
    titulo.textContent = textoTitulo;
    subtitulo.textContent = textoSubtitulo;
    buscador.hidden = vistaActual !== mostrarTodas;
    botonBorrar.hidden = playlistAbierta === null;
    portadaGrande.hidden = playlistAbierta === null;
}

function crearSeccion(nombre, tarjetas, textoVacio) {
    const seccion = crear("section");
    const rejilla = crear("div", "", "rejilla");
    rejilla.append(...tarjetas);
    seccion.append(crear("h3", nombre), tarjetas.length > 0 ? rejilla : crear("p", textoVacio, "vacio"));
    return seccion;
}

function crearTarjeta(nombre, detalle, url, accion) {
    const tarjeta = crear("button", "", "tarjeta");
    tarjeta.append(crearPortada(url, nombre), crear("strong", nombre), crear("span", detalle));
    tarjeta.onclick = () => ejecutar(accion);
    return tarjeta;
}

function dibujarLista(canciones) {
    const lista = crear("ol");
    lista.append(...canciones.map(c => crearFila(c, canciones)));
    contenido.replaceChildren(canciones.length > 0 ? lista : crear("p", "No hay canciones aquí.", "vacio"));
}

function crearFila(cancion, lista) {
    const fila = crear("li", "", cancion.id === cancionActual?.id ? "actual" : "");

    const play = crear("button", "▶", "play");
    play.setAttribute("aria-label", "Reproducir " + cancion.titulo);
    play.onclick = () => ejecutar(() => reproducir(cancion, lista));

    const veces = cancion.reproducciones === 1 ? " escucha" : " escuchas";

    fila.append(
        play,
        crearPortada(cancion.portadaUrl, cancion.titulo),
        crearDatos(cancion),
        crear("span", cancion.reproducciones + veces, "escuchas"),
        crear("span", formatearDuracion(cancion.duracionSegundos), "duracion"),
        playlistAbierta === null ? crearSelectorPlaylist(cancion) : crearBotonQuitar(cancion)
    );
    return fila;
}

// Título y artista, uno encima del otro.
function crearDatos(cancion) {
    const datos = crear("div", "", "datos");
    datos.append(crear("strong", cancion.titulo), crear("span", cancion.artista.nombre));
    return datos;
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

    document.getElementById("ver-inicio").className = vistaActual === mostrarInicio ? "activo" : "";
    document.getElementById("ver-todas").className = vistaActual === mostrarTodas ? "activo" : "";
    document.getElementById("ver-top").className = vistaActual === mostrarTop ? "activo" : "";
}

// 209 -> "3:29"
function formatearDuracion(segundos) {
    const minutos = Math.floor(segundos / 60);
    const resto = String(segundos % 60).padStart(2, "0");
    return minutos + ":" + resto;
}

function contarCanciones(canciones) {
    return canciones.length + (canciones.length === 1 ? " canción" : " canciones");
}

// ---------- Acciones ----------
async function reproducir(cancion, lista) {
    cancionActual = await pedir(`/canciones/${cancion.id}/reproducir`, "POST");
    cola = lista;

    sonando.replaceChildren(crearPortada(cancionActual.portadaUrl, cancionActual.titulo), crearDatos(cancionActual));
    controles.hidden = false;

    sonar(cancionActual.audioUrl);
    await vistaActual();
}

// Hace sonar un enlace de audio. Si la canción no tiene, solo para la anterior.
function sonar(url) {
    audio.pause();
    botonPausa.hidden = !url;
    if (!url) {
        aviso.textContent = "Esta canción no tiene audio";
        return;
    }

    audio.src = url;
    audio.play().catch(() => {}); // si el enlace falla, avisa audio.onerror
}

// paso vale 1 (siguiente) o -1 (anterior). Al llegar al final, vuelve a empezar.
async function saltar(paso) {
    const posicion = cola.findIndex(c => c.id === cancionActual.id);
    const nueva = (posicion + paso + cola.length) % cola.length;
    await reproducir(cola[nueva], cola);
}

async function cargarPlaylists() {
    playlists = await pedir(`/usuarios/${selectorUsuario.value}/playlists`);
    dibujarPlaylists();
}

// ---------- Eventos ----------
document.getElementById("ver-inicio").onclick = () => ejecutar(() => abrir(mostrarInicio));
document.getElementById("ver-todas").onclick = () => ejecutar(() => {
    buscador.value = ""; // quita la búsqueda anterior
    return abrir(mostrarTodas);
});
document.getElementById("ver-top").onclick = () => ejecutar(() => abrir(mostrarTop));
document.getElementById("anterior").onclick = () => ejecutar(() => saltar(-1));
document.getElementById("siguiente").onclick = () => ejecutar(() => saltar(1));

botonPausa.onclick = () => audio.paused ? audio.play() : audio.pause();
audio.onplay = audio.onpause = () => controles.classList.toggle("en-pausa", audio.paused);
volumen.oninput = () => {
    const valor = Number(volumen.value);
    audio.volume = valor;
    audio.muted = valor === 0;
    if (valor > 0) volumenAnterior = valor;
};
botonSilenciar.onclick = () => {
    if (audio.muted || audio.volume === 0) {
        audio.muted = false;
        audio.volume = volumenAnterior > 0 ? volumenAnterior : 1;
    } else {
        volumenAnterior = audio.volume;
        audio.muted = true;
    }
};
audio.onvolumechange = () => {
    const silenciado = audio.muted || audio.volume === 0;
    controlVolumen.classList.toggle("silenciado", silenciado);
    volumen.value = silenciado ? 0 : audio.volume;
    botonSilenciar.setAttribute("aria-label", silenciado ? "Activar sonido" : "Silenciar");
};
audio.onerror = () => aviso.textContent = "No se ha podido cargar el audio";
audio.onended = () => ejecutar(async () => {
    // Al terminar pasa a la siguiente, salvo que sea la última de la lista.
    if (cancionActual.id !== cola[cola.length - 1].id) await saltar(1);
});

buscador.oninput = () => ejecutar(mostrarTodas);

selectorUsuario.onchange = () => ejecutar(async () => {
    await cargarPlaylists();
    await abrir(mostrarInicio);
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
    await abrir(mostrarInicio);
});

// ---------- Inicio ----------
ejecutar(async () => {
    const usuarios = await pedir("/usuarios");
    if (usuarios.length === 0) throw new Error("No hay usuarios. Crea uno desde Swagger.");

    usuarios.forEach(u => selectorUsuario.append(new Option(u.nombre, u.id)));
    await cargarPlaylists();
    await abrir(mostrarInicio);
});
