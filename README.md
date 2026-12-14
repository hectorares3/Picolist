<div align="center">

<img src="PicoList/wwwroot/logo.png" alt="Logo de PicoList: un colibrí con auriculares" width="180">

# PicoList

API REST en .NET 8 para gestionar música y playlists, con una web sencilla para usarla.

</div>

![Pantalla de inicio de PicoList con portadas y playlists](docs/captura.png)

## Qué se puede hacer

- Ver las canciones y buscarlas por título.
- Consultar las cinco más escuchadas.
- Escuchar una muestra de 30 segundos de cada canción, pausarla y pasar a la anterior o la siguiente. Cada reproducción suma una escucha.
- Crear y borrar playlists, y añadir o quitar canciones.
- Gestionar artistas, canciones y usuarios desde la API.

PicoList es un proyecto de clase: no reproduce canciones enteras y no tiene inicio de sesión.

## Cómo ejecutarlo

Necesitas el [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/hectorares3/Picolist.git
cd Picolist/PicoList
dotnet run
```

También puedes abrir `PicoList.sln` en Visual Studio 2022 o 2026 y pulsar **F5**.

| Dirección | Qué es |
|---|---|
| <http://localhost:5000> | La web |
| <http://localhost:5000/swagger> | Swagger, para probar la API |

La base de datos se crea sola la primera vez, con 104 canciones de ejemplo. Para volver a los datos iniciales, para la aplicación, borra `picolist.db` y arranca de nuevo.

> **Si falla con `no such column` después de descargar cambios**, tu base de datos es de una versión anterior. Borra `picolist.db` y arranca de nuevo.

> **Si falla con `Unable to load DLL 'e_sqlite3'`**, la ruta de la carpeta es demasiado larga para Windows. Mueve el proyecto a una más corta.

## Tecnologías

| Parte | Tecnología |
|---|---|
| API | ASP.NET Core 8 con controladores |
| Base de datos | SQLite con Entity Framework Core |
| Documentación | Swagger (Swashbuckle) |
| Web | HTML, CSS y JavaScript, sin frameworks |

## Cómo funciona

```mermaid
flowchart LR
    W["Web (app.js)"] -- "petición HTTP" --> C["Controladores"]
    S["Swagger"] -- "petición HTTP" --> C
    C --> E["Entity Framework"]
    E --> B[("SQLite")]
```

La web nunca accede a la base de datos: siempre pasa por la API. Por ejemplo, al crear una canción:

1. La API recibe un JSON y lo convierte en un **DTO**, que valida los datos.
2. El **controlador** comprueba que el artista existe y crea la canción.
3. **Entity Framework** la guarda en la base de datos.
4. La API responde `201 Created` con la canción creada.

### Modelo de datos

```mermaid
erDiagram
    ARTISTA ||--o{ CANCION : tiene
    USUARIO ||--o{ PLAYLIST : crea
    PLAYLIST }o--o{ CANCION : contiene
    ARTISTA {
        int Id
        string Nombre
        string Genero
    }
    CANCION {
        int Id
        string Titulo
        int DuracionSegundos
        int Reproducciones
        string PortadaUrl
        string AudioUrl
        int ArtistaId
    }
    USUARIO {
        int Id
        string Nombre
        string Email
    }
    PLAYLIST {
        int Id
        string Nombre
        int UsuarioId
    }
```

### Estructura del proyecto

```
PicoList.sln
PicoList/
├── Controllers/       Endpoints de la API
├── Models/            Clases que se convierten en tablas
├── Dtos/              Datos que puede enviar el cliente, con validaciones
├── Data/              Conexión con la base de datos y canciones iniciales
├── wwwroot/           La web
├── Program.cs         Configuración y arranque
└── appsettings.json   Cadena de conexión
```

## Endpoints

### Artistas

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/artistas` | Lista los artistas |
| GET | `/api/artistas/{id}` | Devuelve un artista |
| POST | `/api/artistas` | Crea un artista |
| PUT | `/api/artistas/{id}` | Modifica un artista |
| DELETE | `/api/artistas/{id}` | Borra un artista y sus canciones |

### Canciones

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/canciones?titulo=texto` | Lista las canciones; `titulo` es opcional |
| GET | `/api/canciones/top` | Las cinco más escuchadas |
| GET | `/api/canciones/{id}` | Devuelve una canción |
| POST | `/api/canciones` | Crea una canción |
| PUT | `/api/canciones/{id}` | Modifica una canción |
| DELETE | `/api/canciones/{id}` | Borra una canción |
| POST | `/api/canciones/{id}/reproducir` | Suma una escucha |

### Usuarios

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/usuarios` | Lista los usuarios |
| GET | `/api/usuarios/{id}` | Devuelve un usuario |
| GET | `/api/usuarios/{id}/playlists` | Devuelve sus playlists |
| POST | `/api/usuarios` | Crea un usuario |
| DELETE | `/api/usuarios/{id}` | Borra un usuario y sus playlists |

### Playlists

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/playlists/{id}` | Devuelve una playlist con sus canciones |
| POST | `/api/playlists` | Crea una playlist |
| DELETE | `/api/playlists/{id}` | Borra una playlist |
| POST | `/api/playlists/{id}/canciones/{cancionId}` | Añade una canción |
| DELETE | `/api/playlists/{id}/canciones/{cancionId}` | Quita una canción |

### Ejemplo

```http
POST /api/canciones
Content-Type: application/json

{
  "titulo": "Somebody to Love",
  "duracionSegundos": 296,
  "artistaId": 1,
  "portadaUrl": null,
  "audioUrl": null
}
```

### Códigos de respuesta

| Código | Significado |
|---|---|
| `200 OK` | Devuelve los datos pedidos |
| `201 Created` | Se ha creado el recurso |
| `204 No Content` | La operación ha ido bien y no hay nada que devolver |
| `400 Bad Request` | Los datos enviados no son válidos |
| `404 Not Found` | El recurso no existe |
| `409 Conflict` | Email repetido, o la canción ya está en la playlist |

## Datos de ejemplo

Incluye 100 canciones de la lista de más escuchadas de Apple Music en España del 12 de diciembre de 2026, además de tres clásicas y una de Brotoncio. Se guardan título, artista, género, duración y el enlace a la portada. Las imágenes se cargan desde los servidores de Apple y SoundCloud, así que hace falta internet para verlas; sin conexión aparece la inicial de la canción.

El audio son las muestras de 30 segundos de la [iTunes Search API](https://performance-partners.apple.com/search-api). PicoList solo guarda el enlace: se reproducen desde los servidores de Apple. «De otro lao» no tiene audio.

## Equipo

- [@hectorares3](https://github.com/hectorares3)
- [@Raultascon](https://github.com/Raultascon)
