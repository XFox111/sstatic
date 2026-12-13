# Configuration overview

sstatic can be configured with environment variables, `appsettings.json`, or `config.ini`.

## Configuration options

.NET configuration providers are applied in the following general order:

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. `config.ini`
4. environment variables

Last applied options will take precedence (i.e. environment variables will override file configs).

You can pick any of these, or use a combination of multiple. This page will help you understand how configuration works
in sstatic.

## Binding configuration file

If you chose to use a configuration file, you can bind it in volumes section:

::: code-group

```yaml [docker-compose.yaml  ~vscode-icons:file-type-dockertest~]

...
app:
    image: xfox111/sstatic:latest
    volumes:
        - appsettings.json:/app/appsettings.Production.json:ro
        # OR
        - config.ini:/app/config.ini:ro
...
```

:::

<!-- prettier-ignore -->
> [!NOTE]
> It is not recommended to bind configuration file to `/app/appsettings.json`, as it can override default settings.

## Configuration load order

Since sstatic's backend is using ASP.NET it can be configured using multiple configuration sources which take priority
in following order:

**Host configuration**

1. Environment variables prefixed with `ASPNETCORE_` (for example, `ASPNETCORE_ENVIRONMENT`)
1. Command-line arguments

**App configuration**

1. `appsettings.json` file
1. `appsettings{.Environment}.json` file (for example, `appsettings.Production.json`)
1. Environment variables
1. Command-line arguments
1. `config.ini` file

Host configuration refers to configuration of basic web application configuration options (like listening port, current
environment, etc.)

<!-- prettier-ignore -->
> [!NOTE]
> Refer to [Set Web Host configuration values](https://learn.microsoft.com/aspnet/core/fundamentals/host/web-host?view=aspnetcore-10.0#set-web-host-configuration-values)
> for a full list of available options.

## Configuration keys and values

Configuration keys:

- Are case-insensitive. For example, `ConnectionString` and `connectionstring` are treated as equivalent keys.
- If a key and value is set by more than one configuration provider, the value from the last provider added is used. For
  more information, see [Configuration load order](#configuration-load-order).
- Hierarchical keys
    - Within the Configuration API, a colon separator (`:`) works on all platforms.
    - In environment variables, a colon separator doesn't work on all platforms. A double underscore (`__`) is supported
      by all platforms and is automatically converted into a colon (`:`) when the configuration is read by the app.
- Arrays can be bound by using indices as keys (e.g. `App__AllowedProxies__0`, `App__AllowedProxies__0`, etc.)

Here's an example of how configuration can be set. All examples are equivalent.

::: code-group

```jsonc [appsettings.json]
<!--@include: @/../examples/appsettings.example.json-->
```

```ini [config.ini]
<!--@include: @/../examples/config.ini.example-->
```

```dotenv [.env]
<!--@include: @/../examples/.env.example-->
```

:::

For more information, please refer to
[Configuration in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0).

## Available options

You can refer to [Options reference](./options-reference.md) for a complete list of available options.
