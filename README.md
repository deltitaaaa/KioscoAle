# Kiosco Ale — MariaDB + DBeaver + MVC

Proyecto de **Windows Forms (.NET Framework 4.7.2)** con **MariaDB** como base de
datos, **DBeaver Community** como administrador gráfico y **arquitectura MVC**
(Modelo – Vista – Controlador) en cada funcionalidad.

Los productos se dan de alta en **AGREGAR**, se consultan en **ALMACÉN** y se
venden en **CAJA**. Además, la app recibe **códigos de barras/QR escaneados desde
el teléfono** por la red local, con **dos canales independientes**:

- **CAJA** (`/caja`): el escaneo suma artículos a la venta.
- **AGREGAR** (`/agregar`): el escaneo rellena el formulario de alta de productos.

En la misma página del teléfono **la cámara se enciende sola**: lee el código en
vivo y lo **envía solo** al canal correspondiente, sin sacar foto ni copiar/pegar.
La lectura usa primero el **BarcodeDetector nativo** del navegador y, si no está,
**ZXing local** sobre el video. Todo pasa en el teléfono, así que el código se
detecta apenas entra en el cuadro. Para eso la app levanta también un canal
**HTTPS en el puerto 8443** con un certificado propio generado en memoria: la
primera vez el navegador muestra una advertencia, tocá **Avanzar / Aceptar** una
sola vez. El canal **HTTP en 8080** queda como respaldo *modo foto*: se usa el
botón **Usar foto**, se prueba ZXing en el teléfono (también con la imagen girada)
y, como último recurso, el **OCR de Windows** en la PC lee los números impresos.

El sistema usa el **logo del kiosco** en el login, en el menú y en las páginas web,
con la paleta del propio logo: **morado `#462E68`** y **rojo `#E74A5B`**.

El botón **CAJA** funciona como cajero de mercado: tabla ordenada, cantidades
editables, cobro y **ticket virtual** en el celular con la leyenda
**"Atendido por"**. El administrador (clave `1234`) puede dar de alta empleados
(nombre + DNI), activarlos/bajarlos y ver el informe de ventas con comisiones.

Cada producto puede tener una **foto** guardada en MariaDB (`LONGBLOB`, JPEG
redimensionado a 320 px). Se elige en **AGREGAR** y se muestra a un
costado en **ALMACÉN** y **CAJA**. Al cobrar, el stock del almacén se descuenta
en la **misma transacción** que la venta: si no hay unidades suficientes, no se
registra la venta, no se publica el ticket y el carrito se conserva.

---

## 1. Estructura MVC

| Capa | Archivos | Responsabilidad |
|---|---|---|
| **Modelo** | `Producto.cs`, `Venta.cs`, `ItemVenta.cs`, `EmpleadoInfo.cs`, `SesionActual.cs`, `ConfiguracionNegocio.cs`, `Models/FilaEmpleado.cs`, `Models/ResultadoOperacion.cs`, `Models/FotoProducto.cs` | Datos y reglas puras del negocio. IDs `long` (BIGINT). `FotoProducto` convierte la imagen a JPEG. |
| **Vista** | `Form1.cs`, `Inicio.cs`, `Agregar.cs`, `Almacen.cs`, `CAJA.cs`, `Empleado.cs` (+ sus `.Designer.cs`), `PaginasEscaneo.cs` | Solo interfaz: leen campos, muestran tablas/mensajes y se suscriben al escáner. **No acceden a la base.** |
| **Controlador** | `Controllers/LoginController.cs`, `ProductoController.cs`, `CarritoController.cs`, `EmpleadoController.cs`, `EscaneoController.cs` | Validan, deciden y devuelven resultados a la vista. Reparten los escaneos por canal. |
| **Datos** | `Data/ConexionMariaDB.cs`, `ProductoRepository.cs`, `EmpleadoRepository.cs`, `VentaRepository.cs` | Únicos que ejecutan SQL (`MySqlConnector`). |
| **Servicios** | `ServidorEscaneo.cs`, `ConsultaCodigoBarras.cs`, `Ticket.cs` | HTTP local + HTTPS con certificado propio, consulta pública de códigos y generación de ticket. El servidor recibe un `Func<string, Producto>` inyectado por `EscaneoController` (no conoce la base ni los formularios). |

Ejemplo de flujo: el teléfono envía un código → `EscaneoService` →
`EscaneoController` → `ProductoController`/`ProductoRepository` → MariaDB →
`EscaneoController` avisa solo a la vista del canal → `CAJA` agrega el item a
través de `CarritoController`.

> Los colores y estilos siguen siendo **propiedades directas en cada
> `*.Designer.cs`**, así se ven en el editor sin ejecutar la app. `Tema.cs` solo
> guarda la paleta de referencia y efectos opcionales de mouse/foco.

---

## 2. Preparar MariaDB y DBeaver

La PC ya tiene **MariaDB 10.4.32** (XAMPP) en `127.0.0.1:3306`, usuario `root` y
password vacía, y **DBeaver Community 26.2.5**.

1. Si MariaDB no está corriendo, ejecútalo:

   ```
   c:\xamp\mysql\bin\mysqld.exe --defaults-file="c:\xamp\mysql\bin\my.ini" --standalone
   ```

2. Haz doble clic en **`crear-base-mariadb.bat`**. Crea/verifica la base
   `KioscoAleDB` y las tablas `productos`, `empleados`, `ventas` y `venta_items`
   (el SQL está en `schema.sql`). La aplicación también las crea solita al
   arrancar (`ConexionMariaDB.Inicializar()`).
3. Haz doble clic en **`abrir-dbeaver.bat`** para abrir DBeaver Community.
   Conexión sugerida: `127.0.0.1:3306`, base `KioscoAleDB`, usuario `root`,
   password vacía. Prueba la conexión y explora las cuatro tablas.

---

## 3. Ejecutar la aplicación

1. Abre `KioscoAle.slnx` en Visual Studio y ejecuta (F5), o abre
   `KioscoAle\bin\Debug\KioscoAle.exe`.
2. Inicia sesión:
   - **Administrador:** clave `1234` en **NRO. Documento** (nombre vacío).
   - **Empleado:** su **DNI** y su **nombre** exactamente como lo dio de alta el
     administrador; debe estar activo.
3. **AGREGAR:** completa los datos y pulsa **Guardar**.
   - Unidad: `Unidad`, `Litros`, `Kilos`, `Gramos`, `Mililitros`.
   - Medida: cantidad en esa unidad (ej. `1,5` + `Litros`).
   - Si el código de barras ya existe, se **actualiza** (reposición de stock).
   - **Elegir foto** adjunta una imagen; **Quitar foto** la descarta. Si el
     producto ya existía y no elegís otra, conserva la foto anterior.
4. **ALMACÉN:** búsqueda parcial por nombre (**Buscar**) y **Actualizar** para ver
   todo. Al seleccionar una fila se ve su foto a un costado; **Cambiar foto** y
   **Quitar foto** la modifican en MariaDB.
5. **CAJA:** cajero (ver sección 5).
6. **EMPLEADO:** altas, estados e informe (ver sección 6).

---

## 4. Escaneo con el teléfono (dos canales)

La aplicación levanta dos servidores en todas las interfaces: **HTTPS `8443`**
(principal, con cámara en vivo) y **HTTP `8080`** (respaldo modo foto).
En el teléfono abre `https://<IP-DE-LA-PC>:8443/` y elige el canal, o entra
directamente en:

| Canal | Página | Efecto |
|---|---|---|
| **CAJA** | `https://<IP-DE-LA-PC>:8443/caja` | Agrega el producto a la venta abierta. |
| **AGREGAR** | `https://<IP-DE-LA-PC>:8443/agregar` | Rellena el formulario de alta. |

Si algún navegador no permite HTTPS con el certificado propio, las mismas rutas
en `http://<IP-DE-LA-PC>:8080/` siguen funcionando con el modo foto.

Los canales son independientes: un escaneo de `/caja` **no** toca `Agregar` y viceversa.

### Escanear sin sacar foto

1. Abrí `/caja` o `/agregar` desde la dirección **HTTPS**. La cámara se enciende
   sola; no hay que tocar ningún botón.
2. El navegador prueba **BarcodeDetector** y luego **ZXing** sobre el video. En
   cuanto lee un código (EAN-13, EAN-8, Code 128, QR, entre otros) lo envía al
   canal y muestra el resultado exacto de la PC. Hay un repeque de 4 segundos
   para no enviar dos veces el mismo código.
3. Podés **Detener cámara** y **Encender cámara** desde la propia página.

### Respaldo: modo foto / OCR

En HTTP (o con el botón **Usar foto**) se toma una foto: primero se lee con ZXing
en el teléfono (también se prueba girada) y, si falla, se envía a la PC donde el
**OCR de Windows** extrae los números; prefiere un código que ya esté en la base
y si no elige una secuencia de 8/12/13 dígitos. Queda además un campo manual y el
botón **Enviar código**. El OCR usa el paquete de idioma de Windows (`es-ES`).

> Si un producto cargado no aparece, **no es un problema de la base**: la búsqueda
> es exacta por `codigo_barras`. Verificá que el código enviado por el teléfono
> tenga los mismos dígitos (sin espacios ni guiones). Probá
> `https://<IP-DE-LA-PC>:8443/scan?codigo=7790072002080&destino=caja`: si responde
> `"encontrado":true`, el lector debe apuntar mejor o usar el campo manual.

Si el producto ya está en MariaDB se rellenan nombre, categoría, unidad y medida;
si no, se consultan **Open Food Facts / Open Products Facts**. **Precio y cantidad
siempre quedan vacíos** para que los cargue el administrador.

### Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/ping` | Prueba de vida. |
| GET | `/scan?codigo=XXX&destino=caja` | Código para CAJA. |
| GET | `/scan?codigo=XXX&destino=agregar` | Código para AGREGAR. |
| GET | `/scan/XXX` | Código para `todos` (compatibilidad). |
| POST | `/scan` | Código en JSON, formulario o texto (admite `destino`). |
| POST | `/scan-imagen` | `{"imagen":"data:image/png;base64,...","destino":"caja\|agregar"}` → OCR. |
| GET | `/` · `/caja` · `/agregar` | Portal y páginas con cámara en vivo y botón **Usar foto**. |
| GET | `/zxing.min.js` | Lector ZXing servido al teléfono. |
| GET | `/ticket` · `/ticket.txt` · `/ticket.json` · `/ticket/estado` | Ticket virtual. |

Respuesta de ejemplo:

```json
{ "ok": true, "codigo": "7790072002080", "destino": "caja", "encontrado": true,
  "producto": { "nombre": "Sal Fina", "unidad": "Gramos", "medida": 500.0,
                "precio": 5678.0, "cantidad": 99 },
  "cajero": { "ok": true, "procesado": true,
              "mensaje": "Agregado: Sal Fina · Gramos 500 · $ 5.678,00 · stock en almacén: 99" },
  "mensaje": "Producto encontrado" }
```

`cajero.mensaje` y `cajero.ok` llegan desde la confirmación real del formulario:
el teléfono muestra **exactamente el mismo texto** y el mismo estado (verde/rojo)
que la PC. Si no hay ningún formulario abierto, el mensaje indica que el producto
existe y que hay que abrir CAJA o AGREGAR, en vez de decir falsamente que no está
registrado.

Prueba rápida desde la PC:

```
curl -k "https://localhost:8443/scan?codigo=7790072002080&destino=caja"
curl "http://localhost:8080/scan?codigo=7613287292872&destino=agregar"
```

> La primera vez Windows puede pedir permiso de red para `KioscoAle.exe`;
> elige **Permitir** (redes privadas).

---

## 5. CAJA (cajero de mercado)

Tabla con una fila por artículo: **Código · Producto · Categoría · Unidad ·
Peso/LTS · Precio · Cantidad · Subtotal**. Al seleccionar una fila se muestra la
foto del producto en el panel lateral derecho.

1. Escanea desde `/caja` (o escribe el código a mano y pulsa Enter).
2. Si está registrado, se agrega con cantidad 1; al escanear dos veces el mismo
   código la cantidad sube a 2, siempre que haya stock. Si no hay unidades, la
   caja y el teléfono muestran **SIN STOCK**.
3. Para cambiar la cantidad elegida por el comprador, seleccioná la fila y usá
   el panel **Cantidad del artículo**: `−`, `+` y **Aplicar** (también podés
   editar la celda directamente). El mínimo es **0**; no se aceptan negativos ni
   decimales.
4. Si no está registrado, aparece en rojo **PRODUCTO NO REGISTRADO** y el
   teléfono recibe el mismo aviso. Primero debe darse de alta en **AGREGAR**.
5. **Quitar** el artículo seleccionado, **Vaciar** la venta o **COBRAR**.
6. Al cobrar, `CarritoController` guarda la venta y sus ítems en MariaDB y
   descuenta el stock en la **misma transacción**. Si falta stock, se hace
   `rollback`: no se guarda la venta, no se publica el ticket y el carrito sigue
   igual para corregir la cantidad.

El ticket aparece solo en el teléfono (**"Tu ticket está listo"**) e incluye
número, fecha, productos, cantidades, total, **Atendido por** y la comisión cuando
corresponde. También se abre en `http://<IP-DE-LA-PC>:8080/ticket`.

---

## 6. Empleados e informes

Solo el **administrador** (clave `1234`) ve el panel de **EMPLEADO**:

- **Alta:** nombre + DNI. Con esos datos la persona ingresa.
- **Activar / bajar:** selecciona una fila; un empleado de baja no puede entrar.
- **Informe:** ventas, artículos, unidades, total vendido, comisión, última venta
  y ticket promedio por empleado. Se actualiza con **Actualizar**.
- Un empleado que no es administrador **no ve el informe**: solo sus datos y la
  hora de ingreso.

La comisión por defecto es **5 %** (`ComisionEmpleado` en `App.config`).

---

## 7. Tablas de MariaDB

| Tabla | Columnas principales |
|---|---|
| `productos` | `id` (PK), `nombre`, `codigo_barras` (único), `categoria`, `unidad`, `medida`, `precio`, `cantidad`, `foto` (`LONGBLOB`), `fecha_ingreso` |
| `empleados` | `id` (PK), `nombre`, `dni` (único), `activo`, `fecha_alta` |
| `ventas` | `id` (PK), `numero` (ticket), `fecha`, `total`, `cantidad_articulos`, `unidades`, `empleado_id` (FK), `empleado_nombre`, `comision` |
| `venta_items` | `id` (PK), `venta_id` (FK), `codigo_barras`, `id_producto`, `nombre`, `categoria`, `unidad`, `medida`, `precio_unitario`, `cantidad` |

Ejemplo de fila de `productos`:

| id | nombre | codigo_barras | categoria | unidad | medida | precio | cantidad | foto | fecha_ingreso |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Sal Fina | 7790072002080 | Otros | Gramos | 500.000 | 5678.00 | 99 | (JPEG o NULL) | 2026-11-15 23:06:31 |

Si la base ya existía sin la columna `foto`, `ConexionMariaDB.Inicializar()`
la agrega automáticamente al arrancar (`ALTER TABLE ... ADD COLUMN foto LONGBLOB`).

En DBeaver puedes ver y editar estas tablas, ejecutar
`SELECT * FROM KioscoAleDB.ventas ORDER BY numero;` y comprobar los cobros.

---

## 8. Configuración

`KioscoAle/App.config`:

```xml
<appSettings>
  <add key="MariaDbConnectionString"
       value="Server=127.0.0.1;Port=3306;Database=KioscoAleDB;Uid=root;Pwd=;CharSet=utf8mb4;" />
  <add key="MariaDbDatabase" value="KioscoAleDB" />
  <add key="EscaneoPuerto" value="8080" />
  <add key="EscaneoHttpsPuerto" value="8443" />
  <add key="ComisionEmpleado" value="5" />
</appSettings>
```

Paquetes NuGet: **MySqlConnector 3.0.0** y **Newtonsoft.Json 13.0.3** (ya no se
usa MongoDB).

---

## 9. Checklist del documento del profesor

| Requisito | Estado | Dónde se ve |
|---|---|---|
| Enfoque orientado a objetos | ✅ | Modelos, controladores, repositorios y servicios separados. |
| Lenguaje principal C# | ✅ | Todo el escritorio en C# / .NET Framework 4.7.2. |
| Desarrollo web complementario | ✅ | JavaScript (ZXing + `fetch`) solo para el escáner del teléfono. |
| Escritorio con acceso a base de datos | ✅ | MariaDB local en `127.0.0.1:3306`. |
| Base de datos implementada | ✅ | `KioscoAleDB` con 4 tablas relacionales y claves foráneas (FK). |
| Administrador **DBeaver Community** | ✅ | `abrir-dbeaver.bat`, versión 26.2.5. |
| Patrón **MVC en cada funcionalidad** | ✅ | `Controllers/` + vistas delgadas + `Data/`. |
| Documentación | ✅ | Este `README.md`. |
| Período de entrega | ⚠️ | El documento indicaba 20–24/11/2026; la fecha actual es 27/11/2026 (confirmar prórroga). |
| Condición necesaria pero no suficiente | ✅ | También hay que aprobar los exámenes del ciclo lectivo. |

---

## 10. Solución de problemas

**El diseñador dice "La clase base 'System.Void' no se puede diseñar".**
Cierra Visual Studio, borra la carpeta `.vs` junto a `KioscoAle.slnx`, vuelve a
abrir y ejecuta **Compilar > Recompilar solución**. Regla de oro: no tengas Visual
Studio abierto mientras se editan archivos desde afuera.

**No conecta con la base.** Verifica que `mysqld.exe` esté corriendo en el puerto
3306 y ejecuta `crear-base-mariadb.bat`. El detalle del error se muestra al
arrancar la app.

**El teléfono no ve la página.** La PC y el teléfono deben estar en la misma red;
usa la IP que muestra el menú (o `ipconfig`) y permite el acceso de
`KioscoAle.exe` al firewall en redes privadas.

**ZXing no lee el código.** Ya hay reintento con la imagen girada y fallback OCR;
si tampoco funciona, usa el campo manual del propio formulario.
