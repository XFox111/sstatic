# robots.txt

sstatic comes with a built-in `robots.txt` file that is designed to prevent search engines and AI systems from indexing
the content of your sstatic instance.

<!-- prettier-ignore -->
> [!IMPORTANT]
> The `robots.txt` file does not guarantee that web crawlers will respect its rules.

This file is served at the root path on any host, and ignores `Host` and `Prefix` variables.

Default `robots.txt` file contains the following text:

::: details robots.txt (click to open) <<< @/../app/public/robots.txt :::

## Overriding `robots.txt`

If you want to override the default `robots.txt` file, you can create a new `robots.txt` file in the root folder of your
static files. The new file will be served instead of the default one.
