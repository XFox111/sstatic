# Install sstatic

This page will show you how to deploy sstatic on your server and perform the initial configuration.

## Prerequisites

- Docker installed on your system
- Basic knowledge of Docker and containerization

## Basic configuration

To get started, you can use a simpler configuration that uses password authentication.

First, you need to generate a password hash for the admin user. You can do this by running the following command:

```bash
docker run -it --rm xfox111/sstatic:latest hash-password
```

Next, create a `config.ini` file with the following content:

```ini [config.ini]
[Auth:Password]
Username = admin
PasswordHash = ; YOUR_PASSWORD_HASH_HERE

; Specify paths under which each service will be available.
[App]
Prefix = /_

[App:Shortener]
Prefix = /s

[App:Files]
Prefix = /static
```

You can customize variables as needed. The `App:Prefix` option specifies the base path for the admin app, while
`App:Shortener:Prefix` and `App:Files:Prefix` specify paths for the shortener and file server, respectively. It is
recommended to use different paths for each service to avoid URL collision when serving under the same domain. See
[Route resolution](/reference/routes) for more information.

Alternatively, you can configure sstatic to serve each component under its own domain:

```ini [config.ini]
[Auth:Password]
Username = admin
PasswordHash = ; YOUR_PASSWORD_HASH_HERE

; Specify paths under which each service will be available.
[App]
Prefix = /_ ; [!code --]
Host = sstatic.example.com ; [!code ++]

[App:Shortener]
Prefix = /s ; [!code --]
Host = s.example.com ; [!code ++]

[App:Files]
Prefix = /static ; [!code --]
Host = files.example.com ; [!code ++]
```

Note that omitting any of the `Host` options will cause sstatic to serve that component under any domain, which may
cause URL collision unless a prefix is specified.

Finally, you can start sstatic using Docker or Docker Compose.

::: code-group

```bash [Docker ~vscode-icons:file-type-docker~]
docker run -d --name sstatic \
    -p 8080:8080 \
    -v data:/data \
    -v ./config.ini:/app/config.ini:ro \
    --restart unless-stopped \
    xfox111/sstatic:latest
```

```yaml [docker-compose.yaml  ~vscode-icons:file-type-dockertest~]
volumes:
    data:

services:
    app:
        image: xfox111/sstatic:latest
        restart: unless-stopped
        container_name: sstatic
        ports:
            - 8080:8080
        volumes:
            - data:/data
            - ./config.ini:/app/config.ini:ro
```

:::

## Full config template

If you already know your way around, you can use these templates to get you started:

::: code-group

```bash [Docker ~vscode-icons:file-type-docker~]
docker run -d --name sstatic \
    -p 8080:8080 \
    -v sstatic_data:/data \
    -v $(pwd)/config.ini:/app/config.ini:ro \
    # -v $(pwd)/appsettings.json:/app/appsettings.Production.json:ro \
    # --env-file .env \
    --restart unless-stopped \
    xfox111/sstatic:latest
```

```yaml [docker-compose.yaml  ~vscode-icons:file-type-dockertest~]
volumes:
    data:

services:
    app:
        image: xfox111/sstatic:latest
        restart: unless-stopped
        container_name: sstatic
        # env_file: .env
        ports:
            - 8080:8080
        volumes:
            - data:/data
            - config.ini:/app/config.ini:ro
            # - appsettings.json:/app/appsettings.Production.json:ro
```

```ini [config.ini]
<!--@include: @/../examples/config.ini.example-->
```

```jsonc [appsettings.json]
<!--@include: @/../examples/appsettings.example.json-->
```

```dotenv [.env]
<!--@include: @/../examples/.env.example-->
```

:::

## Next steps

- [Configure reverse proxy to serve sstatic under HTTPS](/get-started/reverse-proxy)
- [Configure OpenID authentication](/guides/openid-connect)
- [Adjust your configuration to your needs](/configuration/)
