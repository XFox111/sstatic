# Configuring a reverse proxy

Right now sstatic does not provide TLS termination options. A reverse proxy can allow you to serve sstatic under HTTPS.
sstatic is designed to work well with reverse proxies like Nginx, Caddy, etc.

## Configure trusted proxies

sstatic uses forwarded headers to determine the original client IP and protocol. Add the CIDR range of the proxy that
connects directly to sstatic to `App:AllowedProxies`. Use the narrowest range that covers your proxy; do not trust
networks that include untrusted clients.

By default, sstatic accepts headers only from loopback (`127.0.0.0/8`).

::: code-group

```ini [config.ini]
[App:AllowedProxies]
0 = 10.0.0.0/8
1 = 172.16.0.0/12
; 2 = ...
; ...
```

```jsonc [appsettings.json]
{
	"App": {
		"AllowedProxies": ["10.0.0.0/8", "172.16.0.0/12"]
		// ...
	}
	// ...
}
```

```dotenv [.env]
App__AllowedProxies__0=10.0.0.0/8
App__AllowedProxies__1=172.16.0.0/12
# App__AllowedProxies__2=...
# ...
```

:::

## Serving under sub-paths vs different domains

There is no difference between serving sstatic components under sub-paths or serving them under different domain names –
just point your reverse proxy to a sstatic instance:

::: code-group

```nginx [Single domain (nginx example)]
server {
	listen 443 ssl;
	server_name example.com;
	ssl_certificate /etc/letsencrypt/live/example.com/fullchain.pem;
	ssl_certificate_key /etc/letsencrypt/live/example.com/privkey.pem;

	proxy_set_header Host $host;
	proxy_set_header X-Real-IP $remote_addr;
	proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
	proxy_set_header X-Forwarded-Host $host;
	proxy_set_header X-Forwarded-Proto $scheme;

	location / {
		proxy_pass http://sstatic:8080;
	}
}
```

```nginx [Multiple domains (nginx example)]
server {
	listen 443 ssl;
	server_name sstatic.example.com; # [!code highlight]
	ssl_certificate /etc/letsencrypt/live/sstatic.example.com/fullchain.pem;
	ssl_certificate_key /etc/letsencrypt/live/sstatic.example.com/privkey.pem;

	proxy_set_header Host $host;
	proxy_set_header X-Real-IP $remote_addr;
	proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
	proxy_set_header X-Forwarded-Host $host;
	proxy_set_header X-Forwarded-Proto $scheme;

	location / {
		proxy_pass http://sstatic:8080;
	}
}

server {
	listen 443 ssl;
	server_name s.example.com; # [!code highlight]
	ssl_certificate /etc/letsencrypt/live/s.example.com/fullchain.pem;
	ssl_certificate_key /etc/letsencrypt/live/s.example.com/privkey.pem;

	proxy_set_header Host $host;
	proxy_set_header X-Real-IP $remote_addr;
	proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
	proxy_set_header X-Forwarded-Host $host;
	proxy_set_header X-Forwarded-Proto $scheme;

	location / {
		proxy_pass http://sstatic:8080;
	}
}

server {
	listen 443 ssl;
	server_name files.example.com; # [!code highlight]
	ssl_certificate /etc/letsencrypt/live/files.example.com/fullchain.pem;
	ssl_certificate_key /etc/letsencrypt/live/files.example.com/privkey.pem;

	proxy_set_header Host $host;
	proxy_set_header X-Real-IP $remote_addr;
	proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
	proxy_set_header X-Forwarded-Host $host;
	proxy_set_header X-Forwarded-Proto $scheme;

	location / {
		proxy_pass http://sstatic:8080;
	}
}
```

:::

## Adjusting request size limits

Most reverse proxies have small default limit for request sizes. If you plan to upload large files, you need to adjust
these limits in your reverse proxy configuration.

::: code-group

```nginx []
client_max_body_size 105m;
```

:::

<!-- prettier-ignore -->
> [!NOTE]
> It is recommended to set `App:Files:MaxFileUploadSize` option in sstatic configuration as well
> for additional client and server-side validation.

<!-- prettier-ignore -->
> [!NOTE]
> Ideally, set your proxy request size limit slightly higher than `App:Files:MaxFileUploadSize` (around `100 KiB`)
