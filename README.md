test1 related1
# FakeNewsWebsite — Condivisione su LinkedIn

> ### Disclaimer
> Questo progetto è un esempio tecnico realizzato esclusivamente a scopo dimostrativo e didattico per illustrare alcuni meccanismi di condivisione su LinkedIn, inclusa l'integrazione tramite OAuth 2.0 e Posts API.
>
> Il codice è fornito "così com'è", senza garanzie, e non costituisce un prodotto ufficiale Microsoft o LinkedIn, né comporta impegni di supporto o manutenzione da parte delle rispettive aziende. Non è destinato all'utilizzo in produzione senza un'adeguata revisione di sicurezza, privacy, gestione delle credenziali e gestione degli errori.
>
> L'utilizzo delle API è soggetto ai termini, alle autorizzazioni, ai limiti e alle versioni stabiliti da LinkedIn. I comportamenti descritti possono variare in base all'ambiente e cambiare nel tempo; i meccanismi non documentati sono presentati esclusivamente a fini esplorativi. Questo documento non sostituisce la documentazione ufficiale dei servizi.
>
> **Attenzione:** la demo può pubblicare post reali con visibilità pubblica sul profilo LinkedIn dell'utente che autorizza l'applicazione. Nel flusso OAuth, la pubblicazione avviene dal server dopo l'autorizzazione, senza un ulteriore passaggio nel compositore LinkedIn. I contenuti del sito sono fittizi e destinati alla dimostrazione: verificarli prima di avviare la condivisione e non utilizzare dati personali o riservati nei test.

Un'applicazione web **ASP.NET Core Razor Pages** (.NET 10) che simula un sito di notizie fittizie a scopo dimostrativo. Il suo scopo principale è esplorare e confrontare **5 diversi meccanismi di condivisione su LinkedIn** (Share Offsite URL, Feed+Text, Web Share API, Deep Link, OAuth 2.0 + Posts API), evidenziandone compatibilità e limiti su desktop e mobile. Include un esempio di integrazione server-side con LinkedIn tramite OAuth 2.0 Authorization Code Flow e Posts API. L'utilizzo di API ufficiali non implica che la demo sia supportata o pronta per la produzione.

---

Questo documento descrive i meccanismi di condivisione su LinkedIn valutati durante lo sviluppo e l'integrazione tramite API implementata nella demo. Le indicazioni di compatibilità non costituiscono una certificazione: il comportamento deve essere verificato sulle versioni di browser, sistemi operativi e app utilizzate dal destinatario.

---

## Indice

1. [Meccanismi valutati](#meccanismi-valutati)
   - [Share Offsite URL](#1-share-offsite-url)
   - [Feed con shareActive e testo precompilato](#2-feed-con-shareactive-e-testo-precompilato)
   - [Web Share API del browser](#3-web-share-api-del-browser)
   - [Deep Link `linkedin://`](#4-deep-link-linkedin)
   - [OAuth 2.0 + Posts API (soluzione implementata)](#5-oauth-20--posts-api-soluzione-implementata)
2. [Tabella riepilogativa](#tabella-riepilogativa)
3. [Soluzione implementata](#soluzione-implementata)
4. [Istruzioni di configurazione](#istruzioni-di-configurazione)
5. [Struttura dei file](#struttura-dei-file)
6. [Riferimenti documentazione](#riferimenti-documentazione)

---

## Meccanismi valutati

### 1. Share Offsite URL

```
https://www.linkedin.com/sharing/share-offsite/?url={URL_ENCODED}
```

**Descrizione:** URL dell'interfaccia web LinkedIn usato per aprire la condivisione di un link. L'utente può aggiungere un commento prima di pubblicare. L'uso diretto di questo URL non va equiparato a un contratto API documentato.

| Piattaforma | Comportamento indicativo | Limiti da verificare |
|---|---|---|
| Desktop (browser) | Apre la finestra di condivisione LinkedIn | Sessione e comportamento dell'interfaccia web |
| Mobile (browser, app non installata) | Apre LinkedIn nel browser mobile | Compatibilità del browser e autenticazione |
| Mobile (browser, app installata) | Può restare nel browser | L'apertura dell'app non è garantita |

**Valutazione:** Meccanismo di condivisione tramite interfaccia web, da verificare sui dispositivi di interesse. Non garantisce l'apertura dell'app nativa né un comportamento invariato nel tempo.

**Limiti:**
- Il formato mostrato passa il link, non il testo del post
- L'apertura dell'app LinkedIn su mobile non è garantita

**📚 Documentazione:**
- Questo README non riporta un contratto API ufficiale per l'uso diretto dell'URL `share-offsite`.
- [Share on LinkedIn — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/share-on-linkedin) e [Share Plugin — LinkedIn](https://www.linkedin.com/developers/tools/share) sono riferimenti distinti per l'integrazione e il pulsante di condivisione; non vanno interpretati come garanzia sul comportamento dell'URL diretto.

---

### 2. Feed con shareActive e testo precompilato

```
https://www.linkedin.com/feed/?shareActive=true&text={TESTO_ENCODED}
```

**Descrizione:** Formato URL esplorativo che tenta di aprire il feed LinkedIn con il compositore di post attivo e il testo precompilato. Non è presentato qui come API documentata.

| Piattaforma | Comportamento indicativo | Limiti da verificare |
|---|---|---|
| Desktop (browser) | Può aprire il compositore con testo precompilato | Parametri non garantiti |
| Mobile (browser, app non installata) | Può aprire il feed nel browser | Comportamento variabile |
| Mobile (browser, app installata) | L'app può intercettare l'URL e ignorare i parametri | Precompilazione non garantita |

**Valutazione:** Metodo esplorativo senza un contratto documentato nei riferimenti di questo README. Non va usato come dipendenza affidabile per un'integrazione di produzione.

**Limiti:**
- Nessun contratto ufficiale riportato per questi parametri
- Su mobile l'app può ignorare i parametri
- Può smettere di funzionare in qualsiasi momento

**📚 Documentazione ufficiale:**
- Per l'integrazione tramite API, consultare [Share on LinkedIn](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/share-on-linkedin). Questo riferimento non costituisce un contratto per il formato URL esplorativo mostrato sopra.

---

### 3. Web Share API del browser

```javascript
navigator.share({ title: '...', text: '...', url: '...' })
```

**Descrizione:** API web standard che, nei browser e sistemi compatibili, apre il pannello di condivisione del dispositivo. L'utente sceglie una delle destinazioni disponibili.

| Piattaforma | Comportamento indicativo | Limiti da verificare |
|---|---|---|
| Desktop (browser) | Pannello di condivisione, dove supportato | Browser, sistema operativo e destinazioni disponibili |
| Mobile (Android/iOS) | Foglio di condivisione nativo, dove supportato | Presenza di LinkedIn tra le destinazioni e gestione dei contenuti |

**Valutazione:** Meccanismo standard del browser, **non specifico per LinkedIn**. L'utente deve scegliere LinkedIn se disponibile; né la presenza di tale destinazione né la pubblicazione del post sono garantite.

**Limiti:**
- Richiede un passaggio in più (scelta dell'app)
- Richiede un contesto sicuro (normalmente HTTPS) e un'azione dell'utente
- Disponibilità dipendente da browser e sistema operativo
- L'app destinataria può gestire diversamente testo, titolo e link
- Il completamento della chiamata non costituisce conferma di pubblicazione su LinkedIn

**📚 Documentazione di riferimento:**
- [Web Share API — MDN Web Docs](https://developer.mozilla.org/en-US/docs/Web/API/Web_Share_API) — Documentazione completa dell'API `navigator.share()` con browser compatibility table.
- [Web Share API — W3C Specification](https://w3c.github.io/web-share/) — Specifica W3C ufficiale.
- [navigator.share() — MDN](https://developer.mozilla.org/en-US/docs/Web/API/Navigator/share) — Reference dettagliato del metodo con esempi.
- ⚠️ Nota: questa è un'API del browser, non un'API LinkedIn. LinkedIn non la documenta perché non ne è il gestore.

---

### 4. Deep Link `linkedin://`

```
linkedin://shareArticle?mini=true&url={URL}&title={TITLE}&summary={SUMMARY}
```

**Descrizione:** Tentativo di apertura dell'app mobile tramite schema URL personalizzato. La demo esplora anche il formato Android `intent://` con fallback, senza garanzia che LinkedIn gestisca il percorso o i parametri richiesti.

| Piattaforma | Comportamento | Funziona? |
|---|---|---|
| Desktop | Non applicabile (schema non riconosciuto) | ❌ N/A |
| Mobile (app installata) | Dovrebbe aprire l'app sulla schermata di condivisione | ⚠️ Non documentato, comportamento imprevedibile |
| Mobile (app non installata) | Errore o nessuna azione (necessario fallback manuale) | ❌ Richiede fallback |

**Valutazione:** Il percorso di condivisione mostrato non ha un contratto ufficiale riportato in questo README. Il comportamento può variare tra versioni dell'app e sistemi operativi; non è garantito che il percorso o i parametri vengano interpretati correttamente.

**Limiti:**
- Nessun contratto ufficiale riportato per questo percorso di condivisione
- Non funziona su desktop
- Comportamento imprevedibile tra versioni dell'app
- Richiede logica di fallback complessa per iOS/Android
- Può smettere di funzionare senza preavviso

**📚 Documentazione di riferimento:**
- I riferimenti seguenti descrivono i meccanismi delle piattaforme, non il supporto LinkedIn al percorso `linkedin://shareArticle`.
- [Android Intents with Chrome — Google Developers](https://developer.chrome.com/docs/android/intents) — Documentazione Google sul formato `intent://` usato come fallback Android.
- [Navigating to native applications from the browser — Apple Developer](https://developer.apple.com/documentation/xcode/defining-a-custom-url-scheme-for-your-app) — Documentazione Apple sugli schemi URL custom per iOS.
- Per l'integrazione tramite API, consultare [Share on LinkedIn](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/share-on-linkedin).

---

### 5. OAuth 2.0 + Posts API (soluzione implementata)

**Descrizione:** Integrazione server-side con LinkedIn tramite il flusso OAuth 2.0 Authorization Code e la Posts API ufficiale. L'utente si autentica su LinkedIn, autorizza l'applicazione, e il server pubblica il post per conto dell'utente.

| Piattaforma | Flusso previsto | Condizioni |
|---|---|---|
| Desktop (browser) | Redirect OAuth, callback e richiesta di pubblicazione dal server | Configurazione valida, consenso, permessi e API disponibili |
| Mobile (browser, app non installata) | Stesso flusso server-side, avviato dal browser mobile | Da verificare sui browser di interesse |
| Mobile (browser, app installata) | Flusso OAuth con ritorno alla callback della demo | L'apertura dell'app nativa non è un requisito né una garanzia |

**Valutazione:** È l'integrazione tramite API ufficiali implementata nella demo. Il funzionamento dipende dalle autorizzazioni concesse, dall'accesso ai prodotti LinkedIn, dai limiti del servizio e dalla versione API utilizzata. Non garantisce compatibilità universale né il successo di ogni pubblicazione.

**Vantaggi:**
- Utilizza un flusso OAuth e un endpoint di pubblicazione documentati da LinkedIn
- La richiesta di pubblicazione parte dal server, senza dipendere dai parametri di condivisione dell'app mobile
- La demo invia testo e, se presente, un link con titolo e descrizione, nei limiti dello schema API; non implementa il caricamento di immagini né garantisce la resa grafica del post
- Dopo l'autorizzazione, il server tenta la pubblicazione senza aprire il compositore LinkedIn: verificare il contenuto prima di avviare il flusso

**📚 Documentazione ufficiale:**
- [Authorization Code Flow — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/shared/authentication/authorization-code-flow) — Flusso OAuth 2.0 completo per ottenere un access token da LinkedIn.
- [Posts API — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/marketing/community-management/shares/posts-api) — API ufficiale per creare post su LinkedIn (endpoint `POST /rest/posts`).
- [Sign In with LinkedIn using OpenID Connect — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/sign-in-with-linkedin-v2) — Autenticazione utente tramite OpenID Connect.
- [LinkedIn API Getting Started — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/shared/authentication/getting-access) — Panoramica su come ottenere accesso alle API LinkedIn.
- [Token Introspection — Microsoft Learn](https://learn.microsoft.com/en-us/linkedin/shared/authentication/token-introspection) — Verifica e validazione degli access token.
- [LinkedIn Developer Portal](https://www.linkedin.com/developers/) — Portale per creare e gestire le applicazioni LinkedIn.
- [LinkedIn API Versioning](https://learn.microsoft.com/en-us/linkedin/marketing/versioning) — Schema di versionamento delle API (header `LinkedIn-Version`).

---

## Tabella riepilogativa

| Metodo | Natura dell'integrazione | Desktop e mobile | Apertura app LinkedIn | Gestione del testo |
|---|---|---|---|---|
| Share Offsite URL | Interfaccia web, non equiparata a un contratto API | Da verificare su browser e dispositivi scelti | Non garantita | Il formato mostrato passa solo il link |
| Feed shareActive + text | Parametri esplorativi, senza contratto riportato | Comportamento variabile | Possibile, ma i parametri possono essere ignorati | Precompilazione non garantita |
| Web Share API | Standard del browser, non API LinkedIn | Richiede browser e sistema compatibili | Solo se disponibile e scelta dall'utente | Dipende dall'app destinataria |
| Deep Link `linkedin://` | Percorso esplorativo, senza contratto riportato | Pensato per mobile, comportamento variabile | Non garantita | Non garantita |
| **OAuth 2.0 + Posts API** | **API LinkedIn documentate** | **Flusso server-side soggetto a configurazione, permessi e limiti** | **Non necessaria** | **Testo inviato via API nei limiti previsti** |

---

## Soluzione implementata

Il flusso implementato è **OAuth 2.0 Authorization Code + LinkedIn Posts API**:

Il diagramma illustra il percorso in caso di successo. Il consenso può essere negato e le richieste possono fallire; l'autorizzazione OAuth non equivale alla conferma di pubblicazione. La demo configura i post con visibilità `PUBLIC` e stato `PUBLISHED`.

```
Utente clicca "Condividi su LinkedIn"
        │
        ▼
GET /api/linkedin/share/{newsId}
        │
        ▼
Server genera URL OAuth LinkedIn
        │
        ▼
Redirect a linkedin.com/oauth/v2/authorization
(Utente fa login e autorizza l'app)
        │
        ▼
LinkedIn reindirizza a /LinkedIn/Callback?code=xxx&state=newsId
        │
        ▼
Server scambia il code per un access token
        │
        ▼
Server recupera il profilo utente (person URN)
        │
        ▼
Server pubblica il post via POST /rest/posts
        │
        ▼
Utente vede la conferma di avvenuta pubblicazione
```

---

## Istruzioni di configurazione

### 1. Creare un'applicazione LinkedIn

1. Accedere al [LinkedIn Developer Portal](https://www.linkedin.com/developers/)
2. Cliccare **"Create App"**
3. Compilare i dati richiesti:
   - **App name**: nome dell'applicazione
   - **LinkedIn Page**: associare una pagina aziendale LinkedIn
   - **Logo**: caricare un logo
4. Dopo la creazione, annotare **Client ID** e **Client Secret** dalla tab "Auth"

### 2. Attivare i prodotti necessari

Dalla tab **"Products"** dell'applicazione, richiedere l'accesso a:

- **Sign In with LinkedIn using OpenID Connect** — per autenticare gli utenti
- **Share on LinkedIn** — per pubblicare post per conto degli utenti (richiede lo scope `w_member_social`)

> **Nota:** L'approvazione di "Share on LinkedIn" potrebbe richiedere una review da parte di LinkedIn.

### 3. Configurare il Redirect URI

Dalla tab **"Auth"**, nella sezione "OAuth 2.0 settings", aggiungere il redirect URI:

- Per sviluppo locale: `https://localhost:7000/LinkedIn/Callback`
- Per un ambiente di demo ospitato: `https://tuodominio.com/LinkedIn/Callback`

Gli URL sono esempi: usare schema, host e porta effettivi dell'applicazione e registrare lo stesso redirect URI nel portale LinkedIn. L'esposizione della demo su un dominio pubblico non la rende pronta per la produzione.

### 4. Configurare l'applicazione

La configurazione attesa ha la struttura seguente. I valori sono segnaposto: **non inserire il Client Secret reale nei file versionati**. `appsettings.Development.json` non è un archivio sicuro e può essere incluso nel repository come qualsiasi altro file. Per lo sviluppo locale, impostare il segreto tramite User Secrets.

```json
{
  "LinkedIn": {
    "ClientId": "IL_TUO_CLIENT_ID",
    "ClientSecret": "IL_TUO_CLIENT_SECRET",
    "RedirectUri": "https://tuodominio.com/LinkedIn/Callback",
    "Scopes": "openid profile w_member_social"
  }
}
```

#### Uso di User Secrets (raccomandato per sviluppo)

```bash
cd NewsWebsite
dotnet user-secrets init
dotnet user-secrets set "LinkedIn:ClientId" "IL_TUO_CLIENT_ID"
dotnet user-secrets set "LinkedIn:ClientSecret" "IL_TUO_CLIENT_SECRET"
dotnet user-secrets set "LinkedIn:RedirectUri" "https://localhost:7000/LinkedIn/Callback"
```

User Secrets evita di inserire i segreti nei file del progetto, ma non li cifra e non è una soluzione per la produzione. Non condividere Client Secret o access token, né inserirli nei log o negli screenshot della demo. Per ambienti ospitati, utilizzare un meccanismo di gestione dei segreti adeguato e sottoposto a revisione.

### 5. Scopes OAuth

Gli scopes configurati di default sono:

| Scope | Descrizione |
|---|---|
| `openid` | Autenticazione OpenID Connect |
| `profile` | Accesso al profilo base (nome, foto) |
| `w_member_social` | Pubblicazione post per conto dell'utente |

---

## Struttura dei file

```
NewsWebsite/
├── Models/
│   ├── LinkedInConfig.cs          # Configurazione OAuth (ClientId, Secret, RedirectUri, Scopes)
│   └── NewsItem.cs                # Modello notizia
├── Services/
│   └── LinkedInOAuthService.cs    # Servizio OAuth + Posts API
├── Pages/
│   ├── Index.cshtml               # Lista news con 5 bottoni di condivisione per ogni notizia
│   ├── News.cshtml                # Dettaglio news con 5 bottoni di condivisione
│   └── LinkedIn/
│       ├── Callback.cshtml        # Pagina di callback (conferma/errore)
│       └── Callback.cshtml.cs     # Logica callback: token exchange + pubblicazione
├── wwwroot/js/
│   └── site.js                    # 5 funzioni di condivisione: shareOffsite, shareFeedText, shareWebApi, shareDeepLink, shareOAuth
├── Program.cs                     # Registrazione servizi + endpoint /api/linkedin/share/{newsId}
└── appsettings.json               # Configurazione LinkedIn
```

---

## Riferimenti documentazione

Raccolta completa di tutti i link alla documentazione ufficiale citati in questo README.

### LinkedIn / Microsoft Learn

| Risorsa | Link |
|---|---|
| Share on LinkedIn (guida all'integrazione) | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/share-on-linkedin) |
| Authorization Code Flow (OAuth 2.0) | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/shared/authentication/authorization-code-flow) |
| Posts API (creazione post) | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/marketing/community-management/shares/posts-api) |
| Sign In with LinkedIn (OpenID Connect) | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/consumer/integrations/self-serve/sign-in-with-linkedin-v2) |
| Getting Access (panoramica API) | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/shared/authentication/getting-access) |
| Token Introspection | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/shared/authentication/token-introspection) |
| API Versioning | [learn.microsoft.com](https://learn.microsoft.com/en-us/linkedin/marketing/versioning) |
| LinkedIn Developer Portal | [linkedin.com/developers](https://www.linkedin.com/developers/) |
| LinkedIn Share Button Generator (tool) | [linkedin.com/developers/tools/share](https://www.linkedin.com/developers/tools/share) |

### Web Standard (per Web Share API)

| Risorsa | Link |
|---|---|
| Web Share API — MDN | [developer.mozilla.org](https://developer.mozilla.org/en-US/docs/Web/API/Web_Share_API) |
| navigator.share() — MDN | [developer.mozilla.org](https://developer.mozilla.org/en-US/docs/Web/API/Navigator/share) |
| Web Share — W3C Spec | [w3c.github.io](https://w3c.github.io/web-share/) |

### Mobile Deep Link (per riferimento)

| Risorsa | Link |
|---|---|
| Android Intents with Chrome | [developer.chrome.com](https://developer.chrome.com/docs/android/intents) |
| Apple Custom URL Schemes | [developer.apple.com](https://developer.apple.com/documentation/xcode/defining-a-custom-url-scheme-for-your-app) |
