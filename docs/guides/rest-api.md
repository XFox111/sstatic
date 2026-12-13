# Using the REST API

The sstatic provides a complete set of REST API endpoints for managing your sstatic instance, as well as
interactive documentation to learn it.

This document will explain how you can use it.


## Learn URL of your instance

Throughout this guide we use `<base>` template that you will need to replace with absolute URL to your sstatic instance admin app (including its path).

For example, if you have set `App:Host` to `example.com` and `App:Prefix` to `/_`, you will need to replace `<base>` with `https://example.com/_`. And, for example, the result URL for `<base>/auth/login` should be `https://example.com/_/auth/login`.

## Enabling interactive documentation

This website provides a complete up-to-date <a href="/scalar.html" target="_blank">API reference documentation</a>.
However, if you want to call your actual API in an interactive playground, you can enable documentation endpoints on your instance:

::: code-group

```ini [config.ini]
[App]
EnableOpenApi = true
; ...
```

```jsonc [appsettings.json]
{
	"App": {
		"EnableOpenApi" true,
		// ...
	},
	// ...
}
```

```dotenv [.env]
App__EnableOpenApi=true
# ...
```

:::

This will expose following endpoints:

- `<base>/openapi.yaml` - OpenAPI specification in YAML format, containing information about your API endpoints.
- `<base>/scalar/` - Scalar UI that provides an interactive playground for your API.

## Authenticating with your sstatic instance

Depending on whether you have setup OIDC integration or not, you will need to use different methods to authenticate
with your sstatic instance before you can send any API requests.

### Password authentication

::: code-group

```http [Request]
POST <base>/auth/login
Host: <host>
Content-Type: application/json

{
	"username": "admin",
	"password": "admin"
}
```

```http [Response (success)]
204 No Content
Set-Cookie: sstatic.auth=<...>; path=/; samesite=lax; httponly
```

```http [Response (error)]
401 Unauthorized
Content-Type: application/problem+json
{
	"type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
	"title": "Unauthorized",
	"status": 401,
	"detail": "Incorrect username or password.",
	"traceId": "00-3239ccfacfba81d49e8c6a9b87cef3b4-f441654567194717-02"
}
```

:::

After a successful authentication you can use provided cookie to authenticate your API requests.

### OIDC authentication

When OIDC authentication is enabled, sstatic provides an option to authenticate your request with Bearer tokens:

::: code-group

```http [Request]
GET <base>/auth/user
Host: <host>
Authorization: Bearer <token>
```

```http [Response]
200 OK
Content-Type: application/json

{
	"subject": "1ed77600-f362-4f6a-847c-5eea26c44428",
	"displayName": "John Doe",
	"email": "john@example.com",
	"idpAvatar": "https://id.example.com/api/users/1ed77600-f362-4f6a-847c-5eea26c44428/profile-picture.png"
}
```

:::

However, to obtain your JWT you will need to refer to your Identity Provider documentation.
