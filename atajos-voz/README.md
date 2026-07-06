# 🎯 Atajos de voz para Handy

Di una frase corta → se pega un texto largo. Ejemplos:

| Dices… | Se escribe… |
|---|---|
| "claude sin permisos" | `claude --dangerously-skip-permissions` |
| "mi correo" | `tucorreo@gmail.com` |
| "mi instagram" | `@tuusuario` |

El resto del dictado no se toca: si dices *"envíame la propuesta a mi correo"*, solo la parte "mi correo" se reemplaza por tu email real. Los atajos los defines tú en un archivo de texto (`snippets.txt`), sin límite.

---

## Instalación (una sola vez, ~2 minutos)

1. Descarga esta carpeta completa a un lugar fijo de tu PC, por ejemplo `Documentos\atajos-voz`.
   (Si descargaste el ZIP del repositorio completo, ya la tienes.)
2. Haz **doble clic en `instalar-atajos.bat`** → se compila `snippets.exe` usando herramientas que ya vienen incluidas en Windows. No instala nada nuevo.
3. Conecta Handy con el atajo. En **Handy → Ajustes**, busca el método de pegado (**Paste method**), elige **External script** y apunta a tu `snippets.exe`.

   Si no encuentras esa opción en la interfaz: cierra Handy (clic derecho en el ícono de la bandeja → salir) y abre este archivo con el Bloc de notas:

   ```
   C:\Users\TU_USUARIO\AppData\Roaming\com.pais.handy\settings_store.json
   ```

   Busca y deja así estas dos líneas (con TU ruta real, ojo con las barras dobles):

   ```json
   "paste_method": "external_script",
   "external_script_path": "C:\\Users\\TU_USUARIO\\Documents\\atajos-voz\\snippets.exe",
   ```

   Guarda y vuelve a abrir Handy.

---

## Crear tus propios atajos

Abre `snippets.txt` con el Bloc de notas. Una línea por atajo, con este formato:

```
frase que dices => texto que se pega
```

Reglas:

- No importan mayúsculas ni tildes ("Mi Correo" y "mi correo" funcionan igual).
- La puntuación pegada a la frase se descarta sola (útil para comandos).
- Las líneas que empiezan con `#` son comentarios.
- **No hace falta reiniciar Handy ni recompilar**: guarda el archivo y el atajo ya funciona.

---

## ¿Cómo funciona por dentro?

Handy le pasa el texto dictado a `snippets.exe`; este aplica los reemplazos de `snippets.txt` y pega el resultado con Ctrl+V, restaurando después tu portapapeles anterior. El código fuente completo está en `snippets.cs` (~120 líneas de C#) — puedes leerlo y modificarlo.

Para probar un atajo sin pegar nada, en PowerShell:

```
.\snippets.exe --test "claude sin permisos"
```

El resultado queda escrito en `test-output.txt`.
