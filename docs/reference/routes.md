# Route resolution

sstatic separates requests by host and prefix for the admin app, short links, and static files.

This page will help you better understand sstatic's routing system and avoid route conflicts.

## Components

sstatic has 3 primary components, routes to which are controlled by `Host` and `Prefix` options:

| Component                    | Host option          | Prefix option          |
| ---------------------------- | -------------------- | ---------------------- |
| Admin app and management API | `App:Host`           | `App:Prefix`           |
| Static files                 | `App:Files:Host`     | `App:Files:Prefix`     |
| Short links                  | `App:Shortener:Host` | `App:Shortener:Prefix` |

A host of `*` matches any hostname. Prefixes should be distinct when components share a hostname.

## Resolution order

For a request, sstatic processes routing in this order:

| #   | Segment                                  | Matched host         |
| --- | ---------------------------------------- | -------------------- |
| 1   | API endpoints (`<app_prefix>/api/**`)    | `App:Host`           |
| 2   | `/robots.txt`                            | Any                  |
| 5   | SPA files (`<app_prefix>/**`)            | `App:Host`           |
| 3   | Static files (`<files_prefix>/**`)       | `App:Files:Host`     |
| 4   | Shortener links (`<shortener_prefix>/*`) | `App:Shortener:Host` |
| 5   | SPA fallback (`<app_prefix>/**`)         | `App:Host`           |

The first endpoint hit will be served to user. If request didn't hit any endpoint, `404 Not Found` will be sent.

As you can see, if `Host` and/or `Prefix` are left unset, some of these routes may overlap and "hide" each other from
being accessed by a user.
