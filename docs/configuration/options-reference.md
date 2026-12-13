# Configuration options reference

This page contains all configuration options for sstatic.

[[toc]]

## App configuration

### `Logging`

- **Type:** `Object`

Log level configurations for the sstatic app and its individual components. Refer to
[Configure logging](https://learn.microsoft.com/aspnet/core/fundamentals/logging/#configure-logging) for more
information.

#### `App:DataRoot`

- **Type:** `Path`
- **Default value:** `/data`

Directory used for sstatic's persistent data. The SQLite database is stored here, along with uploaded files and the
shortener's link files.

---

#### `App:Host`

- **Type:** `HostString`
- **Default value:** `*`

Host name or pattern that serves the admin application and its API. Use `*` to serve them for every host.

---

#### `App:Prefix`

- **Type:** `Path`
- **Default value:** `/`

URL path prefix for the admin application and its API routes. When set, sstatic admin app will be served under that path
(e.g. `/admin/`).

---

#### `App:EnableOpenApi`

- **Type:** `boolean`
- **Default value:** `false`[^1]

[^1]: By default, OpenAPI endpoints will be disabled, unless `ASPNETCORE_ENVIRONMENT` variable is set to `Development`.

Enables or disables the OpenAPI specification and Scalar endpoints.

---

#### `App:AllowedProxies`

- **Type:** `CIDR[]`
- **Default value:** `[]`

CIDR ranges of trusted reverse proxies. Forwarded headers are accepted only from these proxy addresses to determine
original request details, including the client IP address. If no ranges are configured, only loopback proxies are
trusted (`127.0.0.0/8`). To enable forwarded headers behind a reverse proxy, explicitly set `App:AllowedProxies` to the
proxy CIDR ranges.

---

### Shortener configuration

#### `App:Shortener:Host`

- **Type:** `HostString`
- **Default value:** `*`

Host name or pattern on which short-link routes are handled. Use `*` to serve them for every host.

---

#### `App:Shortener:Prefix`

- **Type:** `Path`
- **Default value:** `/`

URL path prefix for short links. For example, `/s` makes a slug such as `abc123` available at `/s/abc123`.

---

#### `App:Shortener:CaseInsensitiveSlugs`

- **Type:** `boolean`
- **Default value:** `false`

Whether short-link slugs are matched without regard to letter case. When enabled, differently cased versions of a slug
resolve to the same link (e.g. `https://example.com/s/my-profile` and `https://example.com/s/MY-PROFILE` would resolve
to the same URL).

<!-- prettier-ignore -->
> [!IMPORTANT]
> Even when `CaseInsensitiveSlugs` is set to `false`, creating the same slug with different casing will result in duplicate error.

---

#### `App:Shortener:DefaultSlugLength`

- **Type:** `integer`
- **Default value:** `8`

Default length for randomly generated short-link slugs.

---

### Static files configuration

#### `App:Files:Host`

- **Type:** `HostString`
- **Default value:** `*`

Host name or pattern on which static files are served. Use `*` to serve them for every host.

---

#### `App:Files:Prefix`

- **Type:** `Path`
- **Default value:** `/`

URL path prefix for serving uploaded files. For example, `/static` makes a file `presentation.pdf` available at
`/static/presentation.pdf`.

---

#### `App:Files:MaxFileUploadSize`

- **Type:** `integer`
- **Default value:** `0`

Maximum uploaded file size in bytes.

## Authentication configuration

### OpenID Connect configuration

Configure this section to use an OpenID Connect provider for sign-in. When configured, sstatic ignores password
configuration.

#### `Auth:Oidc:Configuration`

- **Type:** `URL`

URL of the provider's OpenID Connect metadata document, commonly its `/.well-known/openid-configuration` endpoint.
sstatic uses it to discover the provider's authorization and token endpoints and signing keys.

---

#### `Auth:Oidc:ClientId`

- **Type:** `string`

Client identifier assigned to sstatic by the OpenID Connect provider.

---

#### `Auth:Oidc:ClientSecret`

- **Type:** `string`

Client secret assigned to sstatic by the OpenID Connect provider.

---

### Password configuration

Use this section when authenticating with a username and password instead of OIDC. Configure either `Password` or
`PasswordHash`, not both.

#### `Auth:Password:Username`

- **Type:** `string`

Username accepted by the password sign-in form.

---

#### `Auth:Password:Password`

- **Type:** `string`

Plain-text password accepted by the password sign-in form. Prefer `PasswordHash` so the stored configuration does not
contain the password itself.

---

#### `Auth:Password:PasswordHash`

- **Type:** `string`

Password hash used to verify sign-in attempts. See [Installation](/get-started/installation).

## Analytics configuration

Each configured provider reports visits to its corresponding analytics service. Configure only the providers you want to
use.

### Google Analytics

#### `Analytics:GoogleAnalytics:Endpoint`

- **Type:** `URL`
- **Default value:** `https://www.google-analytics.com/mp/collect`

Google Analytics Measurement Protocol collection URL. Change this when sending events through a regional or proxy
endpoint.

---

#### `Analytics:GoogleAnalytics:MeasurementId`

- **Type:** `string`

Google Analytics 4 measurement ID for the property that should receive visit events, typically in the form
`G-XXXXXXXXXX`.

---

#### `Analytics:GoogleAnalytics:ApiSecret`

- **Type:** `string`

Measurement Protocol API secret for the selected Google Analytics data stream.

---

### Plausible

#### `Analytics:Plausible:Endpoint`

- **Type:** `URL`
- **Default value:** `https://plausible.io/api/event`

Plausible event API URL. Change this when using a self-hosted or otherwise non-default Plausible instance.

---

#### `Analytics:Plausible:DomainName`

- **Type:** `string`

Domain name configured in Plausible for the site whose statistics should receive visit events.

---

### Custom webhook

#### `Analytics:Webhook:Endpoint`

- **Type:** `URL`

URL to call for each visit report. The URL is rendered as a Scriban template and can contain template variables. See
[Webhook](/guides/analytics#webhook).

---

#### `Analytics:Webhook:Method`

- **Type:** `HttpMethod`
- **Default value:** `GET`

HTTP method used for the webhook request. Use a method appropriate for the receiving endpoint.

---

#### `Analytics:Webhook:BodyTemplateFile`

- **Type:** `Path`

Path to a file containing a Scriban template for the request body. See [Webhook](/guides/analytics#webhook).

<!-- prettier-ignore -->
> [!NOTE]
> Configuring `GET` webhook with body, or non-`GET` webhook without body will produce a warning.

---

#### `Analytics:Webhook:Headers`

- **Type:** `Dictionary<string, string>`

Additional HTTP request headers sent to the webhook. Header values are rendered as Scriban templates and can use
template variables. See [Webhook](/guides/analytics#webhook).

## Data types

### `Path`

A file-system path or URL path, depending on the option. Should not contain host or query parts. May be absolute or
relative path (not recommended). Trailing slash (`/`) is optional. Leading slash (`/`) is optional for URL paths.

### `HostString`

A host name, optionally with a port. May contain wildcards (`*`). The value `*` matches all hosts.

- `*`
- `example.com`
- `example.local:8080`
- `*.example.com`

### `CIDR`

A network address written in CIDR notation: an IP address followed by `/` and the prefix length, such as
`192.168.1.0/24`.

### `HttpMethod`

An HTTP request method. Possible values are `GET`, `POST`, `PUT`, `DELETE`, `PATCH`.
