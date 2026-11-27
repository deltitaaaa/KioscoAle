using System;
using System.Drawing;
using System.IO;

namespace KioscoAle
{
    /// <summary>
    /// Páginas web que se abren en el teléfono. Cada canal (CAJA o AGREGAR)
    /// tiene su propia página y envía el código automáticamente al canal correcto.
    /// En HTTPS la cámara queda encendida y lee códigos en forma continua
    /// (BarcodeDetector nativo o ZXing local), sin pedir una foto. Por HTTP se
    /// mantiene el modo foto/OCR como respaldo.
    /// </summary>
    internal static class PaginasEscaneo
    {
        /// <summary>Logotipo incrustado, listo para usar en una etiqueta img.</summary>
        private static string Logo()
        {
            try
            {
                using (Bitmap imagen = Properties.Resources.logo)
                using (MemoryStream memoria = new MemoryStream())
                {
                    imagen.Save(memoria, System.Drawing.Imaging.ImageFormat.Png);
                    return "data:image/png;base64," + Convert.ToBase64String(memoria.ToArray());
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string Portal()
        {
            string https = EscaneoService.HttpsActivo
                ? EscaneoService.UrlBaseHttps
                : null;

            string aviso = https == null
                ? "<p class='aviso'>HTTPS no disponible: se usa el modo foto. Revisá <b>UltimoErrorHttps</b> al iniciar la aplicación.</p>"
                : "<p class='aviso'>Si el navegador muestra una advertencia de certificado, tocá <b>Avanzar</b> una vez. Es el certificado propio de Kiosco Ale.</p>";

            string caja = (https ?? string.Empty) + "caja";
            string agregar = (https ?? string.Empty) + "agregar";

            string html = @"<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'>
<meta name='viewport' content='width=device-width,initial-scale=1'>
<title>Kiosco Ale - Escanear</title><style>
body{font-family:Segoe UI,Arial,sans-serif;background:#F4F6FA;color:#1F2937;margin:0;padding:22px}
h1{font-size:22px;margin:0;color:#462E68}p{color:#6B7280;font-size:13px;line-height:1.5}
.logo{width:64px;height:64px;display:block;object-fit:contain;margin-bottom:10px}
.card{background:#fff;border-radius:14px;padding:18px;margin-top:14px;box-shadow:0 4px 14px rgba(15,23,42,.08)}
.opcion{display:block;width:100%;padding:18px;margin-bottom:12px;border:0;border-radius:12px;font-size:18px;font-weight:bold;text-decoration:none;text-align:center;color:#fff;background:#462E68}
.opcion.acento{background:#E74A5B}.opcion small{display:block;font-size:12px;font-weight:normal;opacity:.85;margin-top:6px}
.aviso{background:#FEF3C7;color:#92400E;border-radius:10px;padding:12px;font-size:13px}
</style></head><body>
<img class='logo' src='@LOGO@' alt='Kiosco Ale'>
<h1>Kiosco Ale</h1><p>Elegí qué querés hacer. En la pantalla siguiente la cámara se enciende sola y lee el código sin sacar foto.</p>
@AVISO@
<a class='opcion' href='@CAJA@'>CAJA - cobrar artículos<small>Cámara en vivo: el producto se suma a la venta</small></a>
<a class='opcion acento' href='@AGREGAR@'>AGREGAR - dar de alta productos<small>Cámara en vivo: se rellena el formulario en la PC</small></a>
</body></html>";
            return html.Replace("@LOGO@", Logo())
                       .Replace("@AVISO@", aviso)
                       .Replace("@CAJA@", caja)
                       .Replace("@AGREGAR@", agregar);
        }

        public static string Caja()
        {
            return Pagina("CAJA - cobrar", "caja", true,
                "La cámara se enciende sola: apuntá al código y el artículo aparece en la caja.");
        }

        public static string Agregar()
        {
            return Pagina("AGREGAR - productos", "agregar", false,
                "La cámara se enciende sola: apuntá al código y se rellena el formulario en la PC.");
        }

        private static string Pagina(string titulo, string destino, bool conTicket, string descripcion)
        {
            string banner = conTicket
                ? "<div class='banner' id='banner'>Tu ticket está listo<a href='/ticket' target='_blank'>Ver ticket</a></div>"
                : string.Empty;
            string scriptTicket = conTicket
                ? "setInterval(consultarTicket,2000);consultarTicket();"
                : string.Empty;
            bool vivo = EscaneoService.HttpsActivo;
            string modo = vivo ? "Camara en vivo" : "Modo foto (HTTP)";
            string notaModo = vivo
                ? "Cámara en vivo: se enciende al abrir esta página y lee el código sin sacar foto."
                : "HTTP no permite cámara en vivo. Tocá <b>Usar foto</b> o abrí el portal desde la dirección HTTPS.";

            string html = @"<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'>
<meta name='viewport' content='width=device-width,initial-scale=1'>
<title>@TITULO@</title><style>
*{box-sizing:border-box}body{font-family:Segoe UI,Arial,sans-serif;background:#F4F6FA;color:#1F2937;margin:0;padding:18px}
h1{font-size:21px;margin:0;color:#462E68}p{color:#6B7280;font-size:13px;line-height:1.45}
.logo{width:52px;height:52px;display:block;object-fit:contain;margin-bottom:8px}
.card{background:#fff;border-radius:12px;padding:16px;box-shadow:0 4px 14px rgba(15,23,42,.08);margin-bottom:14px}
input[type=text]{width:100%;font-size:18px;padding:12px;border:1px solid #CBD5E1;border-radius:10px}
button{width:100%;font-size:16px;padding:13px;border:0;border-radius:10px;background:#E74A5B;color:#fff;font-weight:bold;margin-top:10px}
button.secundario{background:#462E68;font-size:14px;padding:10px}
video{width:100%;height:auto;display:block;border-radius:10px;background:#111827;transform:scaleX(-1)}
#foto{position:absolute;left:-9999px;top:0;width:1px;height:1px;opacity:0}
.pista{color:#6B7280;font-size:13px;line-height:1.4;margin-top:8px}
#res{margin-top:12px;padding:12px;border-radius:10px;background:#F1F5F9;font-size:14px;white-space:pre-wrap;min-height:44px}
.ok{background:#D1FAE5;color:#065F46}.no{background:#FEE2E2;color:#991B1B}
.banner{display:none;padding:14px;border-radius:10px;background:#462E68;color:#fff;text-align:center;font-weight:bold}
.banner a{color:#FFC9CF;display:block;margin-top:8px;font-weight:bold;text-decoration:none}
.volver{display:block;text-align:center;color:#6B7280;font-size:13px;margin-top:14px;text-decoration:none}
.modo{display:inline-block;background:#EDE9FE;color:#462E68;border-radius:8px;padding:4px 8px;font-size:12px;font-weight:bold}
</style>
<script src='/zxing.min.js'></script>
</head><body>
<img class='logo' src='@LOGO@' alt='Kiosco Ale'>
<h1>Kiosco Ale · @TITULO@</h1><p>@DESCRIPCION@</p>
<div class='card'>
<span class='modo'>@MODO@</span>
<video id='camara' playsinline muted></video>
<div class='pista'>@NOTAMODO@</div>
<button id='detener' type='button' class='secundario' onclick='detenerCamara()' style='display:@BOTONDETENER@'>Detener cámara</button>
<button id='reanudar' type='button' class='secundario' onclick='iniciarCamara()' style='display:@BOTONREANUDAR@'>Encender cámara</button>
</div>
<div class='card'>
<button id='escanear' type='button' class='secundario' onclick='usarFoto()'>Usar foto (otra opción)</button>
<input id='foto' type='file' accept='image/*' capture='environment' onchange='leerFoto(this)'>
</div>
<div class='card'>
<div class='pista'>O escribí el código si la cámara no está disponible:</div>
<input id='c' type='text' inputmode='numeric' placeholder='Código de barras'>
<button type='button' class='secundario' onclick='enviarManual()'>Enviar código</button>
<div id='res'>Listo para escanear...</div>
</div>
@BANNER@
<a class='volver' href='/'>Cambiar de canal</a>
<script>
var destino='@DESTINO@';
var res=document.getElementById('res');
var camara=document.getElementById('camara');
var foto=document.getElementById('foto');
var versionTicket=0;
var activo=false;
var ultimo='';
var ultimoHora=0;
var lector=null;
var flujo=null;
var detectorNativo=null;

function estado(texto,clase){res.className=clase||'';res.textContent=texto;}

function textoCodigo(resultado){
  return (resultado.getText && resultado.getText()) || resultado.text || resultado;
}

function crearLector(){
  if(lector)return lector;
  if(typeof ZXing!=='undefined' && ZXing.BrowserMultiFormatReader){
    try{
      var pistas=new Map();
      if(ZXing.DecodeHintType){
        if(ZXing.DecodeHintType.TRY_HARDER!==undefined) pistas.set(ZXing.DecodeHintType.TRY_HARDER,true);
      }
      lector=pistas.size?new ZXing.BrowserMultiFormatReader(pistas):new ZXing.BrowserMultiFormatReader();
    }catch(e){}
  }
  return lector;
}

function codigoValido(texto){
  texto=String(texto||'').trim();
  if(!/^\d{6,20}$/.test(texto))return false;
  if(texto===ultimo && Date.now()-ultimoHora<4000)return false;
  ultimo=texto;ultimoHora=Date.now();
  return true;
}

/* Prioridad 1: BarcodeDetector del propio navegador (muy rápido). */
function iniciarDetectorNativo(){
  if(typeof BarcodeDetector==='undefined')return false;
  try{
    var formatos=(BarcodeDetector.getSupportedFormats?BarcodeDetector.getSupportedFormats():[]);
    var queridos=['ean_13','ean_8','code_128','code_39','qr_code','upc_a','itf'];
    var utiles=formatos.filter(function(f){return queridos.indexOf(f)>=0;});
    detectorNativo=new BarcodeDetector(utiles.length?{formats:utiles}:undefined);
    bucleNativo();
    return true;
  }catch(e){return false;}
}

function bucleNativo(){
  if(!activo||!detectorNativo||camara.readyState<2)return;
  detectorNativo.detect(camara).then(function(codigos){
    if(!activo)return;
    if(codigos && codigos.length){
      var valor=textoCodigo(codigos[0]);
      if(codigoValido(valor)){enviar(valor);return;}
    }
    requestAnimationFrame(bucleNativo);
  }).catch(function(){if(activo)requestAnimationFrame(bucleNativo);});
}

/* Prioridad 2: ZXing decodificando el video en el teléfono. */
function iniciarZxing(){
  var lector=crearLector();
  if(!lector)return false;
  try{
    lector.decodeFromVideoDevice(null,camara,function(resultado,error,control){
      if(!activo)return;
      if(resultado){
        var valor=textoCodigo(resultado);
        if(codigoValido(valor))enviar(valor);
      }
    });
    return true;
  }catch(e){return false;}
}

function iniciarCamara(){
  if(activo)return;
  if(!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia){
    estado('Este navegador no permite cámara en vivo. Usá Usar foto o escribí el código.','no');
    return;
  }
  estado('Encendiendo la cámara...');
  navigator.mediaDevices.getUserMedia({video:{facingMode:{ideal:'environment'},width:{ideal:1280},height:{ideal:720}},audio:false})
  .then(function(stream){
    flujo=stream;
    camara.srcObject=stream;
    return camara.play();
  }).then(function(){
    activo=true;
    document.getElementById('detener').style.display='block';
    document.getElementById('reanudar').style.display='none';
    estado('Cámara encendida. Apuntá al código de barras.');
    if(!iniciarDetectorNativo())iniciarZxing();
  }).catch(function(e){
    estado('No se pudo encender la cámara: '+e+'. Usá Usar foto o escribí el código.','no');
  });
}

function detenerCamara(){
  activo=false;
  try{if(lector && lector.stopContinuousDecode)lector.stopContinuousDecode();}catch(e){}
  try{if(lector && lector.reset)lector.reset();}catch(e){}
  lector=null;
  detectorNativo=null;
  try{if(flujo)flujo.getTracks().forEach(function(t){t.stop();});}catch(e){}
  flujo=null;
  camara.srcObject=null;
  document.getElementById('detener').style.display='none';
  document.getElementById('reanudar').style.display='block';
  estado('Cámara detenida.');
}

function usarFoto(){
  detenerCamara();
  estado('Abriendo la cámara para una foto...');
  try{foto.value='';foto.click();}
  catch(e){estado('No se pudo abrir la foto. Escribí el código abajo.','no');}
}

function girarImagen(imagen){
  return new Promise(function(resolve){
    var img=new Image();
    img.onload=function(){
      try{
        var c=document.createElement('canvas');
        c.width=img.height;c.height=img.width;
        var ctx=c.getContext('2d');
        ctx.translate(c.width,0);ctx.rotate(Math.PI/2);ctx.drawImage(img,0,0);
        resolve(c.toDataURL('image/png'));
      }catch(e){resolve(imagen);}
    };
    img.onerror=function(){resolve(imagen);};
    img.src=imagen;
  });
}

/* Respaldos cuando no hay cámara continua: la foto se lee primero en el teléfono. */
function leerFoto(input){
  var archivo=input.files && input.files[0];
  if(!archivo){estado('No se tomó ninguna foto. Tocá Usar foto e intentá otra vez.');return;}
  estado('Leyendo el código en el teléfono...');
  var lectorFoto=crearLector();
  var archivador=new FileReader();
  archivador.onload=function(){
    var imagen=archivador.result;
    var primera=lectorFoto?lectorFoto.decodeFromImageUrl(imagen):Promise.reject(new Error('sin lector'));
    primera.then(function(resultado){
      if(resultado){enviar(textoCodigo(resultado));return true;}
      return false;
    }).catch(function(){return false;}).then(function(ok){
      if(ok)return null;
      estado('Probando el código girado...');
      return girarImagen(imagen).then(function(girada){
        var otro=crearLector();
        if(!otro)return false;
        return otro.decodeFromImageUrl(girada).then(function(r){
          if(r){enviar(textoCodigo(r));return true;}
          return false;
        }).catch(function(){return false;});
      });
    }).then(function(ok){
      if(ok)return;
      leerNumeros(imagen);
    }).catch(function(){leerNumeros(imagen);})
    .then(function(){
      try{if(lectorFoto && lectorFoto.reset)lectorFoto.reset();}catch(e){}
      input.value='';
    });
  };
  archivador.onerror=function(){
    estado('No se pudo abrir la foto. Probá otra vez.','no');
    input.value='';
  };
  archivador.readAsDataURL(archivo);
}

function leerNumeros(imagen){
  estado('Buscando los números en la foto...');
  fetch('/scan-imagen',{method:'POST',headers:{'Content-Type':'application/json'},
    body:JSON.stringify({imagen:imagen,destino:destino})})
  .then(function(r){return r.json();})
  .then(function(d){
    if(d.ok){mostrarResultado(d);}
    else{estado((d.mensaje||'No se pudieron leer los números')+'\nEscribí el código abajo.','no');}
  })
  .catch(function(e){estado('No se pudo leer la foto: '+e+'. Escribí el código.','no');});
}

function mostrarResultado(d){
  var c=d.cajero||{};
  var nombre=(d.producto && d.producto.nombre)?d.producto.nombre:'';
  var mensaje=c.mensaje||d.mensaje||(d.encontrado?'Producto encontrado':'Código recibido');
  var ok=(c.ok!==undefined)?c.ok:(d.ok!==false && d.encontrado);
  if(nombre && mensaje.indexOf(nombre)<0) mensaje+='\n'+nombre;
  estado(mensaje,ok?'ok':'no');
}

function enviar(codigo){
  codigo=String(codigo||'').trim();
  if(!codigo){estado('No se recibió ningún código.','no');return;}
  estado('Enviando '+codigo+'...');
  fetch('/scan?codigo='+encodeURIComponent(codigo)+'&destino='+encodeURIComponent(destino))
  .then(function(r){return r.json();})
  .then(mostrarResultado)
  .catch(function(e){estado('Error al enviar: '+e,'no');});
}
function enviarManual(){enviar(document.getElementById('c').value);}
document.getElementById('c').addEventListener('keydown',function(e){if(e.key==='Enter')enviarManual();});

function consultarTicket(){
  fetch('/ticket/estado').then(function(r){return r.json();}).then(function(d){
    if(d.hayTicket && d.version!==versionTicket){versionTicket=d.version;document.getElementById('banner').style.display='block';}
  }).catch(function(){});
}

@INICIAR@
@SCRIPTTICKET@
</script></body></html>";

            return html
                .Replace("@LOGO@", Logo())
                .Replace("@TITULO@", titulo)
                .Replace("@DESCRIPCION@", descripcion)
                .Replace("@MODO@", modo)
                .Replace("@NOTAMODO@", notaModo)
                .Replace("@BOTONDETENER@", vivo ? "block" : "none")
                .Replace("@BOTONREANUDAR@", vivo ? "none" : "block")
                .Replace("@BANNER@", banner)
                .Replace("@DESTINO@", destino)
                .Replace("@INICIAR@", vivo ? "iniciarCamara();" : string.Empty)
                .Replace("@SCRIPTTICKET@", scriptTicket);
        }
    }
}
