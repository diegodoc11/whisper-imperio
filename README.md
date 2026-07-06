# 🎙️ Dictado con IA — gratis, ilimitado y privado

**Bonus de la comunidad Imperio.** Escribe con tu voz en **cualquier aplicación** de tu computadora: WhatsApp Web, ChatGPT, Claude, Gmail, Word, Instagram… Mantienes presionada una tecla, hablas, la sueltas, y el texto aparece donde tengas el cursor.

Esta guía usa **Handy**, una app open source y gratuita que corre 100% en tu computadora:

- ✅ **Gratis para siempre** — sin suscripción (las apps equivalentes cuestan ~$15 USD/mes, como Wispr Flow)
- ✅ **Ilimitado** — dicta todo lo que quieras
- ✅ **Privado** — tu voz nunca sale de tu computadora
- ✅ **En español** — entiende perfecto (y otros idiomas también)
- ✅ **Sin GPU** — funciona en cualquier laptop moderna

> ⏱️ Tiempo de instalación: ~10 minutos, aunque no seas técnico.

---

## 1. Instalar Handy (Windows)

**Opción A — un solo comando (recomendada):**

1. Presiona la tecla Windows, escribe `powershell` y ábrelo.
2. Pega esto y presiona Enter:

   ```
   winget install cjpais.Handy
   ```

**Opción B — descarga manual:** entra a [github.com/cjpais/Handy/releases/latest](https://github.com/cjpais/Handy/releases/latest), descarga el archivo que termina en `x64-setup.exe` y ábrelo.

> ⚠️ **Si Windows muestra un aviso azul** de "Windows protegió tu PC": haz clic en **"Más información" → "Ejecutar de todas formas"**. Es normal en apps open source (no pagan la firma comercial de Microsoft). Handy es seguro: su código es público y auditable.

**¿Mac?** Abre la Terminal y pega: `brew install --cask handy` (o descarga el `.dmg` desde la misma página de releases).

---

## 2. Configuración recomendada (5 minutos)

Abre Handy (queda junto al reloj, en la bandeja del sistema) y ajusta:

| Ajuste | Valor recomendado |
|---|---|
| **Modelo** | **Parakeet V3** — rápido en cualquier laptop, sin GPU, detecta español automáticamente |
| **Idioma** | Español (solo aplica a modelos Whisper; Parakeet lo detecta solo) |
| **Atajo de dictado** | `Ctrl + Espacio` en modo push-to-talk (mantener presionado) |
| **Iniciar con Windows** | Activado |
| **Micrófono** | El que uses (el de la laptop funciona bien) |

La primera vez, el modelo se descarga (~1 GB). Dale unos minutos.

### ⚡ ¿Tienes GPU NVIDIA y quieres máxima precisión?

Elige el modelo **Whisper Large v3 Turbo** y en los ajustes avanzados pon el acelerador en **GPU**.

> 🎯 **Truco importante en laptops con doble tarjeta (Intel + NVIDIA):** elige explícitamente el device de la **NVIDIA**. Si Handy queda en la Intel integrada, cada dictado tarda ~4 segundos; con la NVIDIA baja a menos de 1 segundo. En nuestras pruebas este único ajuste multiplicó la velocidad ×5.

---

## 3. Cómo se usa

1. Pon el cursor donde quieras escribir (WhatsApp, ChatGPT, un documento…).
2. **Mantén presionado** `Ctrl + Espacio` y habla con naturalidad.
3. **Suelta** la tecla → en ~1 segundo el texto se pega solo.

Consejos:

- Puedes dictar la puntuación: "coma", "punto", "signo de interrogación"… (aunque los modelos suelen ponerla solos bastante bien).
- Funciona mejor por frases o párrafos (5–30 segundos) que con monólogos de 3 minutos.
- ¿Te equivocaste a media frase? Presiona `Escape` para cancelar ese dictado.

---

## 4. Diccionario de marketing (recomendado)

Los modelos a veces escriben mal nombres propios como "ChatGPT" o "ROAS". Handy tiene un diccionario (**Custom Words**) que corrige esas palabras automáticamente. En los ajustes de Handy, busca **Custom Words** y pega esta lista (agrega tus propias marcas):

```
Claude, Claude Code, Anthropic, ChatGPT, OpenAI, Gemini, Whisper, Groq, Cloudflare, Kie AI, Nano Banana, Nano Banana Pro, Pexels, Pixabay, Midjourney, Meta Ads, Facebook Ads, TikTok, Instagram, YouTube, Reels, VSL, CTA, copywriting, hook, lead magnet, funnel, landing page, storytelling, branding, engagement, retargeting, ROAS, CPM, CPC, CTR, A/B testing, SEO, e-commerce, webinar, masterclass, high ticket, influencer, hashtag, thumbnail
```

---

## 5. Bonus avanzado: atajos de voz 🎯

¿Quieres decir **"mi correo"** y que se pegue tu email completo? ¿O decir **"claude sin permisos"** y que se escriba `claude --dangerously-skip-permissions`?

Eso hace nuestro mini-sistema de atajos de voz. Está en la carpeta [`atajos-voz/`](atajos-voz/) con su propia guía de instalación (2 minutos, doble clic).

---

## 6. Problemas comunes

| Problema | Solución |
|---|---|
| Aviso azul al instalar | "Más información" → "Ejecutar de todas formas" |
| El primer dictado tarda mucho | Es la descarga y carga inicial del modelo; solo pasa la primera vez |
| Siempre tarda 3–4 segundos | Usa Parakeet V3. Si usas Whisper con GPU, revisa que el device sea la **NVIDIA** (no la Intel) |
| No se pega el texto en una app | Haz clic dentro del campo de texto antes de dictar |
| Escribe en otro idioma | En ajustes, pon Idioma: Español (con modelos Whisper) |
| El micrófono no capta | Revisa en Windows: Configuración → Privacidad → Micrófono |

¿Sigues trabado? Pregunta en la comunidad **Imperio** y lo resolvemos juntos.

---

## Créditos y licencia

- [Handy](https://handy.computer) es un proyecto open source (licencia MIT) creado por [CJ Pais](https://github.com/cjpais/Handy) y su comunidad de contribuidores. Todo el mérito de la app es de ellos. 🙏
- Esta guía en español y el sistema de atajos de voz: **comunidad Imperio**.
- Este repositorio se comparte bajo licencia MIT — úsalo y compártelo libremente.
