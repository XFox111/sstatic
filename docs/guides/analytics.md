# Connecting analytics providers

sstatic can report successful and failed short-link visits to various analytics providers or a custom webhook.

You can configure multiple analytics providers at once.

## Table of Contents

[[toc]]

## Google Analytics

### Setup

1. Go to https://analytics.google.com/
1. Go to `Admin` -> `+ Create` -> `Property` ![ga-1](/assets/analytics/ga-1.png)
1. Fill out details about your website
1. On `Data collection` step in `Choose platform` section click `Web` ![ga-2](/assets/analytics/ga-2.png)
1. Fill in your shortener website URL, protocol and friendly name (e.g. "URL shortener")
1. Turn **OFF** `Enhanced measurement` and click `Create & continue` ![ga-3](/assets/analytics/ga-3.png)
1. Click on created data stream and copy `Measurement ID`
1. Go to `Measurement Protocol API secrets` and create new secret ![ga-4](/assets/analytics/ga-4.png)
1. Copy secret value ![ga-5](/assets/analytics/ga-5.png)
1. Add copied `Measurement ID` and `API secret` into your sstatic configuration:

::: code-group

```ini [config.ini]
[Analytics:GoogleAnalytics]
MeasurementId = G-XXXXXXXXXX
ApiSecret = your-api-secret
; Endpoint = https://www.google-analytics.com/mp/collect	; Default endpoint
; Endpoint = https://www.google-analytics.com/mp/collect	; EU data collection
; ...
```

```jsonc [appsettings.json]
{
	"Analytics": {
		"GoogleAnalytics": {
			"MeasurementId": "G-XXXXXXXXXX",
			"ApiSecret": "your-api-secret"
			// "Endpoint": "https://www.google-analytics.com/mp/collect",	// Default endpoint
			// "Endpoint": "https://region1.google-analytics.com/mp/collect"	// EU data collection
		}
		// ...
	}
	// ...
}
```

```dotenv [.env]
Analytics__GoogleAnalytics__MeasurementId=G-XXXXXXXXXX
Analytics__GoogleAnalytics__ApiSecret=your-api-secret
# Analytics__GoogleAnalytics__Endpoint=https://www.google-analytics.com/mp/collect	# Default endpoint
# Analytics__GoogleAnalytics__Endpoint=https://www.google-analytics.com/mp/collect	# EU data collection
# ...
```

:::

<!-- prettier-ignore -->
> [!IMPORTANT]
> If you want your data to be collected in the EU, set `Analytics:GoogleAnalytics:Endpoint` to `https://region1.google-analytics.com/mp/collect`

Before you send production traffic,
[validate your events](https://developers.google.com/analytics/devguides/collection/protocol/ga4/validating-events?client_type=gtag)
and
[verify your implementation](https://developers.google.com/analytics/devguides/collection/protocol/ga4/verify-implementation?client_type=gtag).

Please refer to
[Measurement Protocol documentation](https://developers.google.com/analytics/devguides/collection/protocol/ga4) for more
information.

### What is being transmitted

- Visited URL[^1]
- User language (inferred from `Accept-Language` header)
- If a dead link (resulted in `404 Not Found` or was handled by catch-all)
- Referrer URL (from `Referer` header)
- Associated tags
- Provided UTM tags
- Country code (resolved from visitor's IP address)
- City (resolved from visitor's IP address)
- Device information (resolved from `User-Agent` header):
    - Category (`tablet`, `mobile`, or `desktop`)
    - Device language
    - Operating system (name and version)
    - Browser (name and version)
    - Device model and brand (if available)

<!-- prettier-ignore -->
> [!CAUTION]
> Make sure you comply with your local law regarding personal data handling!

## Plausible

### Setup

Set following options in your sstatic configuration:

::: code-group

```ini [config.ini]
[Analytics:Plausible]
DomainName = example.com	; Domain name of the site in Plausible
; Endpoint = https://plausible.io/api/event
; ...
```

```jsonc [appsettings.json]
{
	"Analytics": {
		"Plausible": {
			"DomainName": "example.com" // Domain name of the site in Plausible
			// "Endpoint": "https://plausible.io/api/event"
		}
		// ...
	}
	// ...
}
```

```dotenv [.env]
Analytics__Plausible__DomainName=example.com	# Domain name of the site in Plausible
# Analytics__Plausible__Endpoint=https://plausible.io/api/event
# ...
```

:::

<!-- prettier-ignore -->
> [!NOTE]
> If you use Plausible CE, set `Analytics:Plausible:Endpoint` to point to your self-hosted Plausible instance instead (e.g. `https://example.com/api/event`)

Please refer to [Plausible documentation](https://plausible.io/docs) for more information.

### What is being transmitted

- Visited URL[^1]
- `User-Agent` header
- :warning: **Visitor's IP address**
- User language (inferred from `Accept-Language` header)
- If a dead link (resulted in `404 Not Found` or was handled by catch-all)
- Referrer URL (from `Referer` header)
- Associated tags
- Provided UTM tags
- Country code (resolved from visitor's IP address)
- City (resolved from visitor's IP address)
- Device information (resolved from `User-Agent` header):
    - Category (`tablet`, `mobile`, or `desktop`)
    - Device language
    - Operating system (name and version)
    - Browser (name and version)
    - Device model and brand (if available)

<!-- prettier-ignore -->
> [!CAUTION]
> Make sure you comply with your local law regarding personal data handling!

## Custom webhook

### Setup

::: code-group

```ini [config.ini]
[Analytics:Webhook]
Endpoint = https://example.com/analytics/collect?url={{url}}
Method = POST
BodyTemplateFile = /webhook.json

[Analytics:Webhook:Headers]
Content-Type = application/json
Referrer = "{{referer}}"
User-Agent = "{{user_agent}}"
# ...
```

```jsonc [appsettings.json]
{
	"Analytics": {
		"Webhook": {
			"Endpoint": "https://example.com?url={{url}}",
			"Method": "POST",
			"BodyTemplateFile": "/webhook.json",
			"Headers": {
				"Content-Type": "application/json",
				"Referrer": "{{referer}}",
				"User-Agent": "{{user_agent}}"
			}
		}
		// ...
	}
	// ...
}
```

```dotenv [.env]
Analytics__Webhook__Endpoint=https://example.com/analytics/collection?url={{url}}
Analytics__Webhook__Method=POST
Analytics__Webhook__BodyTemplateFile=/webhook.json

Analytics__Webhook__Headers__Content-Type=application/json
Analytics__Webhook__Headers__Referrer={{referer}}
Analytics__Webhook__Headers__User-Agent={{user_agent}}
# ...
```

:::

Set `Analytics:Webhook:Endpoint` to the HTTP URL that should receive each visit report. Configure
`Analytics:Webhook:Method` with the HTTP verb expected by that endpoint; it defaults to `GET`.

Use `Analytics:Webhook:Headers` for additional request headers.

Both endpoint and headers may contain template variables.

Use `BodyTemplateFile` to set the path of a template file for the request body. The path must be accessible from inside
the sstatic process or container.

<!-- prettier-ignore -->
> [!NOTE]
> Configuring a body template with `GET` produces a warning.
> Likewise, using a method other than `GET` without a body template produces a warning.

### Template engine

Webhook endpoint URLs, header values, and body template files use [Scriban](https://scriban.github.io/) scripting
engine. This allows to create flexible webhook requests that suit your need.

You can reference a variable using double curly-braces:

```liquid
{{url}}
{{timestamp | date.to_string '%FT%T%Z'}}
```

The body template can use the same options and Scriban control-flow expressions. For example, this renders a JSON array
from the associated tags:

```liquid
"tags": [
	{{~ for $tag in tags ~}}
	"{{tag}}"{{ if !for.last }},{{ end }}
	{{~ end ~}}
]
```

Full example:

::: code-group

```liquid [Template]
<!--@include: @/../examples/webhook.example-->
```

```json [Result 1]
{
	"timestamp": "2026-12-12T12:57:33+00:00",
	"url": "https://link.example.com/brand-affiliate",
	"dead_link": false,
	"ip": "127.0.0.1",
	"is_crawler": false,
	"user_agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/127.0.0.0 Safari/537.36 Edg/127.0.0.0",
	"lang": "en-CA",
	"referer": "https://blog.example.com/post/12345",
	"tags": ["blog", "personal", "promo"],
	"has_geodata": true,
	"geodata": {
		"country_code": "ca",
		"city": "Toronto",
		"state": "Ontario"
	},
	"device": {
		"name": "",
		"operating_system": "Windows",
		"os_version": "10",
		"browser": "Edge",
		"browser_version": "127.0"
	},
	"utm": {
		"utm_source": "blog.example.com",
		"utm_medium": "website",
		"utm_campaign": "affiliate",
		"utm_term": ""
	}
}
```

```json [Result 2]
{
	"timestamp": "2026-12-12T12:57:33+00:00",
	"url": "https://link.example.com/blog",
	"dead_link": false,
	"ip": "127.0.0.1",
	"is_crawler": false,
	"user_agent": "Mozilla/5.0 (iPhone; CPU iPhone OS 17_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Mobile/15E148 Safari/604.1",
	"lang": "en-CA",
	"referer": "",
	"tags": ["blog", "personal"],
	"has_geodata": false,
	"geodata": null,
	"device": {
		"name": "Apple iPhone",
		"operating_system": "iOS",
		"os_version": "17.5",
		"browser": "Mobile Safari",
		"browser_version": "17.5"
	},
	"utm": {
		"utm_source": "",
		"utm_medium": "",
		"utm_campaign": "",
		"utm_term": ""
	}
}
```

:::

Make sure the rendered template is valid for the receiving endpoint. In particular, JSON templates must correctly escape
string values and produce valid JSON.

Please refer to [Scriban documentation](https://scriban.github.io/docs/) for more information.

### Template options

| Key                | Type       | Description                                                                          |
| ------------------ | ---------- | ------------------------------------------------------------------------------------ |
| `timestamp`        | `DateTime` | Date and time of the visit                                                           |
| `url`              | `string`   | Visited URL[^1]                                                                      |
| `dead_link`        | `boolean`  | Whether the visited link resulted in `404 Not Found` or was handled by catch-all     |
| `ip`               | `string`   | :warning: **Visitor's IP address**                                                   |
| `user_agent`       | `string`   | `User-Agent` header value                                                            |
| `lang`             | `string`   | Language code provided by user's browser (e.g. `en`, `en-CA`)                        |
| `referer`          | `string`   | `Referer` header value                                                               |
| `tags`             | `string[]` | List of associated tags                                                              |
| `has_geodata`      | `boolean`  | Whether sstatic could obtain geographic data for this visit                          |
| `country_code`     | `string`   | 2-letter country code the visit originates from (e.g. `CA`)                          |
| `city`             | `string`   | City name the visit originates from (e.g. `Toronto`)                                 |
| `state`            | `string`   | State/Province name the visit originates from (e.g. `Ontario`)                       |
| `is_crawler`       | `boolean`  | Whether the visit was from a crawler bot                                             |
| `device`           | `string`   | User's device brand family and name (e.g. `Apple IPhone 12`). May be an empty string |
| `operating_system` | `string`   | User's operating system name (e.g. `Windows`)                                        |
| `os_version`       | `string`   | User's OS version                                                                    |
| `browser`          | `string`   | User's browser name                                                                  |
| `browser_version`  | `string`   | User's browser version                                                               |
| `utm_*`            | `string`   | UTM tag's value. (e.g. `utm_source`, `utm_medium`, etc.)                             |

<!-- prettier-ignore -->
> [!CAUTION]
> Make sure you comply with your local law regarding personal data handling!

[^1]:
    Visited URL transmitted to analytics provider is stripped from query and hash data parts and contains only protocol,
    host, and path. No query or hash data is transmitted (except UTM tags, which are sent separately)
