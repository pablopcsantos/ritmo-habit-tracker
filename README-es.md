# Ritmo_

*Otros idiomas: [Português](README.md) · [English](README-en.md)*

---

Registro de hábitos para Windows x64 en portugués, inglés y español. El panel y el widget comparten el historial local. La semana empieza el lunes y la fecha sigue el reloj del equipo.

![Panel semanal con datos de ejemplo](docs/painel.png)

## Primeros pasos

1. Ejecuta **Ritmo.exe** desde la carpeta donde quieras conservarlo.
2. Elige una sugerencia o pulsa **Nuevo hábito** (Ctrl+N). Selecciona días, icono y color. Para registrar días anteriores, indica la fecha en que empezaste.
3. Después del primer hábito, revisa **Iniciar con Windows** y **Crear acceso directo**. En la versión portátil, **Finalizar** crea los accesos seleccionados para tu cuenta. Actualízalos en **Configuración** si mueves el ejecutable.
4. Cierra la ventana para ver el widget del escritorio. Pulsa una casilla para marcar o desmarcar. Los guiones indican días sin objetivo. Las fechas futuras están bloqueadas.
5. Arrastra el encabezado para mover el widget. La flecha, el acceso directo y el icono de la bandeja vuelven a abrir el panel. En **Widget**, elige tamaño, tema y visualización de fechas.
6. Para cerrar todo, haz clic derecho en el icono de la bandeja y elige **Salir de Ritmo_**. Desactiva el inicio automático antes de eliminar el ejecutable portátil.

![Widget con datos de ejemplo](docs/widget.png)

El widget es una ventana independiente sin bordes que permanece detrás de los demás programas incluso al marcar una casilla. Si está oculto al iniciar sesión, Ritmo_ se abrirá solo en la bandeja.

## Alarmas

Al crear o editar un hábito, elige **Sin alarma** (opción inicial), **Una vez** o **Por intervalo**. Usa la hora local de 24 horas. Por ejemplo, cada 90 minutos entre las 08:00 y las 12:00, la alarma suena a las 08:00, 09:30 y 11:00. El intervalo debe caber en el período del mismo día. Los avisos siguen los días seleccionados incluso después de marcar el hábito.

Mantén el equipo activo y Ritmo_ abierto o en la bandeja. Las alarmas funcionan con el widget oculto. La ventana aparece sobre otros programas y el sonido se repite hasta pulsar **Apagar alarma**. Esto descarta solo el aviso actual y no modifica el registro. Los avisos simultáneos aparecen en orden. Archivar pausa las alarmas. Para cancelar los próximos avisos, elige **Sin alarma** y guarda.

## Idioma y apariencia

En **Configuración**, elige Português (Brasil), English o Español. Se usa el idioma de Windows si está disponible y, en los demás casos, el inglés. Los nombres se conservan tal como los escribiste.

**Títulos del widget** y **Encabezado del widget** permiten elegir entre cinco tamaños de texto y mostrar días de la semana o fechas. El widget adapta la columna al ancho de las letras y distribuye nombres de hasta 55 caracteres en dos líneas como máximo. Se conservan los nombres anteriores más largos.

## Hábitos y datos

- El gráfico muestra el porcentaje de objetivos cumplidos en los últimos siete días. La mejor racha solo cuenta días programados y conserva la de ayer mientras el objetivo de hoy siga pendiente.
- Usa el lápiz para editar o archivar. La nueva frecuencia se aplica desde hoy. **Historial** permite revisar y corregir registros mensuales. **Configuración** permite restaurar hábitos archivados o eliminarlos con confirmación.
- El programa funciona sin conexión, cuenta, telemetría ni sincronización externa. La versión portátil guarda en `%LOCALAPPDATA%\Ritmo\ritmo.json` y conserva la versión anterior en `ritmo.json.bak`. Windows puede redirigir el almacenamiento del MSIX.
- Usa **Configuración → Exportar** antes de cambiar de equipo, migrar al MSIX o desinstalar. El JSON en texto plano incluye alarmas, historial y apariencia del widget. La importación sustituye los datos tras la confirmación. Se excluyen los accesos directos de Windows.

## Compilación y pruebas

El proyecto usa C#, WPF y .NET Framework 4.8. Está dirigido a Windows 10 desde la versión 1903 y Windows 11, x64. Ejecuta en PowerShell desde la raíz del repositorio.

```powershell
.\build.ps1 -Test
.\bin\Tests.exe --smoke
.\bin\Ritmo.exe
```

El script usa el compilador de .NET Framework incluido en Windows. Los iconos están en `assets`. Para volver a crearlos, ejecuta `assets\Generate.ps1` en PowerShell STA. Las pruebas generan capturas con datos ficticios en `bin`. La prueba opcional `--smoke` muestra brevemente las ventanas, comprueba la bandeja y la alarma sonora y crea accesos de prueba solo en `bin`.

La [política de privacidad](PRIVACY.md) está disponible en los tres idiomas.

## Distribución

La [guía de publicación](docs/Loja.md) explica el MSIX, la identidad del producto y las comprobaciones previas al envío a Microsoft Store. La versión 1.2 utiliza el nombre reservado **Ritmo_**. El ejecutable sigue llamándose `Ritmo.exe` para conservar los accesos directos de la versión portátil.

## 👤 Autoría y desarrollo

Ritmo_ es una aplicación de escritorio desarrollada de forma independiente por Pablo Phillipe Cândido dos Santos para organizar hábitos personales en Windows. Permite consultar la semana en el panel o en el widget y programar alarmas para cada hábito.

El desarrollo contó con el apoyo de herramientas de inteligencia artificial generativa. El autor es responsable del diseño, la implementación, la integración y la verificación del proyecto.

Currículo Lattes: [http://lattes.cnpq.br/9500873674712528](http://lattes.cnpq.br/9500873674712528)
