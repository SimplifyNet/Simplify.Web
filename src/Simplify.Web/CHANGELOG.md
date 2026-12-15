# Changelog

## [5.8.1] - 2026-12-15

### Security

- Reject controllers with `[Authorize]` but no route attribute during metadata
  creation. Authorization is only enforced for routed controllers, so allowing
  the attribute on a global controller could expose its response to anonymous
  requests.

### Dependencies

- Microsoft.Extensions.Configuration.Binder bump to 10.0.16
- Microsoft.Extensions.Configuration.Json bump to 10.0.16
- Microsoft.AspNetCore.Http.Extensions bump to 2.3.15 for .NET Standard 2.0, .NET Standard 2.1, .NET Framework 4.8 targets

## [5.8.0] - 2026-09-23

### Added

- `Content-Length` response header for file responses. Previously the header was
  never set, so Kestrel fell back to `Transfer-Encoding: chunked`, which prevents
  clients from showing download progress, adds per-write framing overhead and
  blocks intermediaries from validating the payload size.
  - `Responses.File`: the header is set from the byte array length, or, for the
    stream-based constructor, from `Length - Position` when the stream is seekable.
    Non-seekable streams have an unknown size, so the header is omitted and chunked
    encoding still applies.
  - `StaticFiles.Handlers.NewFileHandler` and
    `StaticFiles.Handlers.InMemoryFilesCacheHandler` now set the header for served
    static files. `ClientCachedFileHandler` is intentionally left unchanged, since a
    `304 Not Modified` response must not carry a body length.
- `IStaticFile.GetSize` returning the file size in bytes.

- `IStaticFile` gained the `GetSize` member. Custom implementations of this
  interface must be updated.

## [5.7.1] - 2026-07-24

### Fixed

- `PreviousPageUrlUpdater`: use `IWebContextProvider` instead of resolving
  `IWebContext` directly from the container, fixing a resolution failure
  (`Error.UnableToResolveUnknownService`) at startup.

## [5.7.0] - 2026-07-24

### Added

- `EnablePreviousPageUrlUpdate` setting (default: `false`) to control automatic
  previous-page URL cookie tracking. The feature is disabled by default — the
  `PreviousPageUrlUpdater` decorator is not registered, eliminating both the cookie
  write and its entry in the controller-execution call stack.
  Set to `true` in `SimplifyWebSettings` to enable the previous-page tracking.
  Configure via `SimplifyWebSettings:EnablePreviousPageUrlUpdate` in appsettings.json.

### Fixed

- `StatusCode.ExecuteAsync()`: check `Response.HasStarted` before setting the status
  code and content type, preventing an `InvalidOperationException` when the response
  has already started (e.g. because an earlier middleware wrote to it).
- `PreviousPageUrlUpdater`: skip cookie setting when `Response.HasStarted` is true,
  preventing a crash when the response stream is already being written.

## [5.6.0] - 2026-07-06

### ⚠️ Bad Release — Do Not Use

This release introduced a `DisablePreviousPageUrlUpdate` setting with inverted
(default: off) semantics. The property was renamed to `EnablePreviousPageUrlUpdate`
and corrected in 5.7.0. See the 5.7.0 entry above.

## [5.5.0] - 2026-07-06

### Added

- MaxRequestBodySize setting (default: 100 MB) to cap request body reads during
  model binding, preventing memory-exhaustion DoS. Configurable via
  `SimplifyWebSettings:MaxRequestBodySize` in appsettings.json.

### Security

- Http500ErrorPageBuilder: HTML-encode exception text before rendering it in the
  error page, closing an XSS vector when HideExceptionDetails is false.

### Fixed

- StringToSpecifiedObjectParser: wrap Enum.Parse in a try/catch with a clear
  ModelBindingException message and pass ignoreCase: true so route parameter casing
  does not cause spurious binding failures.
- File response: use `await using` for the data stream so it is disposed correctly
  under all target frameworks.
- SimplifyWebRequestMiddleware: preserve the original exception when the OnException
  handler itself throws, instead of replacing it with the handler's exception.
- RequestPathExtensions: normalize multiple leading slashes in the request path
  to prevent path-traversal probes via "//" prefixed URLs.
- AuthorizeAttribute: treat empty or whitespace-only role strings as absent so that
  `[Authorize("")]` does not bypass authorization entirely.
- JsonModelBinder: use StartsWith (ordinal, ignore-case) instead of Contains for the
  Content-Type check to avoid matching unrelated media types.

### Changed

- StaticFile: add CopyToAsync(Stream, string) that streams file content directly to
  the target stream without loading it into memory first. NewFileHandler now uses
  this streaming path, reducing memory pressure for large static files.
- InMemoryFilesCacheHandler: use TryAdd instead of the indexer to avoid a race
  condition when multiple threads cache the same file concurrently.

## [5.4.0] - 2026-07-04

### Added

- HTTP QUERY method support via HttpMethod.Query and the [Query] controller route attribute.

### Security

- Redirector: reject relative redirect URLs containing control characters (e.g. tab) in
  IsSameSiteUrl, closing a bypass where browsers strip such characters when resolving a
  Location header, turning "/\t/evil.com" into a protocol-relative "//evil.com".

### Fixed

- MaxAttribute / MinAttribute / RangeAttribute: only throw the custom/string-table error
  message after the bounds check actually fails, instead of unconditionally whenever a
  custom message was configured.
- ValidationAttributesExecutor: IsGenericList now detects closed generic lists (e.g.
  List<string>), not just IList<T> itself, avoiding a TargetParameterCountException when
  validating models with populated List<T> properties.
- HeaderTimeExtensions: use DateTime.TryParseExact instead of ParseExact for the
  If-Modified-Since header so a malformed value is treated as absent instead of throwing
  an unhandled FormatException on static file requests.
- Controller2Executor: fall back to an empty route parameter set instead of a
  null-forgiving RouteParameters, turning a NullReferenceException into a clear
  InvalidOperationException for parameterized V2 controllers used as Global/Forbidden/NotFound
  handlers.
- StringToSpecifiedObjectParser: parse int/long/decimal/DateTime with
  CultureInfo.InvariantCulture to prevent silent data corruption under non-invariant server
  cultures (e.g. "1.234" misread as 1234 under de-DE).
- ListToModelParser: use ToLowerInvariant instead of ToLower for property/key matching to
  avoid the Turkish-I bug breaking form/query binding under tr-TR/az server culture.
- StringTable: replace the plain Dictionary-backed cache with ConcurrentDictionary to
  eliminate a read-while-write race when StringTableMemoryCache is enabled.

## [5.3.0] - 2026-06-26

### Added

- File Response with Stream (#327)
- Explicit .NET 10 Support

### Removed

- Explicit .NET 6 Support

### Fixed

- StatusCode cannot be set because the response has already started (#288)
- Skip error page write when response has already started in SimplifyWebRequestMiddleware

### Changed

- Handle partial reads in StaticFile.GetDataAsync and add NET7_0_OR_GREATER branch using ReadExactlyAsync

### Dependencies

- Microsoft.Extensions.Configuration.Binder bump to 10.0.9
- Microsoft.Extensions.Configuration.Json bump to 10.0.9
- Simplify.DI bump to 4.3
- Simplify.Templates to 2.0.3
- Simplify.System bump to 1.6.3
- Simplify.String.Sources internal bump to 1.2.3
- Simplify.Xml.Sources internal bump to 1.4.1

## [5.2.0] - 2026-06-01

### Security

- StaticFiles: prevent path traversal by normalizing the resolved path with
  Path.GetFullPath, rejecting '..' / NUL sequences, and verifying containment
  inside the configured site root (case-insensitive on Windows/macOS).
  Both IsValidPath() and the data-reading methods now use the safe resolver.

- FilesInMemoryCache / InMemoryFilesCacheHandler: bound the in-memory cache
  (MaxItems, default 1024), normalize keys case-insensitively to defeat
  path case-variant OOM DoS, and invalidate stale entries based on the
  file's last-modification timestamp.

- Redirector: harden Redirect(string) - accept same-origin relative paths
  only when they start with '/' (rejecting '//' and '/' scheme-spoofs)
  and compare absolute URLs by scheme+host+port instead of substring
  StartsWith. All redirect/login/previous-page cookies are now HttpOnly,
  SameSite=Lax, Secure.

- SimplifyWebSettings: default HideExceptionDetails to true so unhandled
  exception stack traces are no longer leaked to anonymous users by default.

- LanguageManager: language cookie switched from SameSite=None to Lax.

### Fixed

- WebContext: pass leaveOpen:true to the StreamReader used to consume the
  request body so subsequent middleware/model binders can still read it;
  add double-check inside semaphore-guarded sections; implement IDisposable
  so per-scope semaphores release their kernel handles.

- ControllerMetadata: detect [Authorize] on base controllers (inherit:true)
  so derived controllers don't silently become anonymous.

- AuthRedirectExtensions: only issue the 401->redirect when the response
  has not started, avoiding InvalidOperationException 500s when upstream
  authentication middleware already flushed a challenge.

- FileReader: replace static Dictionary caches guarded by an external lock
  with ConcurrentDictionary to eliminate read-while-write corruption.

- TemplateFactory: replace Dictionary + dual lock/semaphore primitives with
  a ConcurrentDictionary cache and unify sync/async paths on a single
  SemaphoreSlim to avoid duplicate-add races.

### Dependencies

- Microsoft.Extensions.Configuration.Binder bump to 8.0.2
- Simplify.DI bump to 4.2.11

## [5.1.0] - 2024-07-28

### Added

- Static files in-memory cache (#267)

### Fixed

- Web context is not available on WriteErrorResponseAsync causing NRE

## [5.0.0] - 2024-06-05

### Breaking

- Internal framework restructure and rewrite (http request and response handling related functionality and metadata rewritten from scratch). Can affect any customizations to related functionality

### Added

- Version 2 controllers
- Built-in Json response using System.Text.Json
- Built-in JSON model binder (enabled by default)
- Switchable measurements (StopwatchProvider), disabled by default

### Removed

- .NET Framework 4.8 explicit support
- `UseSimplifyWebWithoutRegistrations` and  `UseSimplifyWebNonTerminalWithoutRegistrations` `IApplicationBuilder` methods
- `ISimplifyWebSettings` override via `RegisterSimplifyWebSettings`
- `IConfiguration` override via `OverrideConfiguration` or `RegisterConfiguration`
- 400 special controller attribute

### Changed

- `UseSimplifyWeb` and `UseSimplifyWebNoNTerminal` now require passing `true` to automatically register it's own bootstrapper registrations
- `RegisterSimplifyWeb` now extension method of`IDIRegistrator` instead of `IDIContainerProvider`, custom internal `IDIContainerProvider` can be passed via method parameter, if required
- Internal `IConfiguration` registration override via `RegisterSimplifyWeb`
- Static files disabled by default (when disabled, static files IOC container registrations will be skipped)
- `Environment` split to `Environment` and `DynamicEnvironment`
- V1 controllers RouteParameters defaulted to empty ExpandoObject to avoid NRE
- `SimplifyWebSettings` loading thru binder
- Controllers search on execution optimized
- XML comments revisited/updated

### Fixed

- Multiple one route controllers handling
- Multiple middlewares having same `IsTerminal` status

### Dependencies

- Switched to explicit Simplify.System 1.6.2 instead of internal Simplify.System.Sources
- Microsoft.Extensions.Configuration.Json bump to 8.0.0
- Microsoft.Extensions.Configuration.Binder 8.0.1 added
- Simplify.Templates bump to 2.0.2
- Internal Simplify.Xml.Sources bump to 1.4

## [4.9.1] - 2024-04-16

### Fixed

- Model Validation Attribute For Range Of Numbers (#257)
- Model Validation Attributes For Min Max (#256)

## [4.9.0] - 2024-01-08

### Added

- Add Model Validation Attribute For Range Of Numbers (#236)
- Add Model Validation Attributes For Min Max (#251)

## [4.8.1] - 2023-12-20

### Fixed

- Missing Set content type `text/plain` for all string responses by default for shortcut methods (#247)

## [4.8.0] - 2023-12-20

### Changed

- ***!Important!*** Setting language from cookie on requests disabled by default, to enable set `AcceptCookieLanguage` setting to `true` in `SimplifyWebSettings` (#246)
- `AcceptBrowserLanguage` setting renamed to `AcceptHeaderLanguage` (#246)
- The way framework checks that applying language is valid

### Fixed

- Invariant language setting and check

### Added

- Set content type `text/plain` for all string responses by default (#247)
- `AcceptCookieLanguage` setting

## [4.7.1] - 2022-11-07

### Fixed

- Controller with `IList<T>` model validation exception (#240)

## [4.7.0] - 2022-08-20

### Removed

- .NET 5 support
- .NET Core 3.1 support
- .NET Framework 4.6.2 support

### Added

- .NET Standard 2.1 support
- `Created` response with HTTP 201 status (#226)
- Additional comments

### Dependencies

- Simplify.DI bump to 4.2.10
- Simplify.Templates bump to 2.0.1
- Internal Simplify.Sting.Sources bump to 1.2.2
- Internal Simplify.System.Sources bump to 1.6.2
- Internal Simplify.Xml.Sources bump to 1.3.1

#### For target frameworks .NET Standard 2.1, .NET Standard 2.0, .NET Framework 4.8

- Microsoft.Extensions.Configuration.Json bump to 3.1.32

- Microsoft.AspNetCore.Http dependency removed
- Microsoft.AspNetCore.Hosting.Abstractions dependency removed

## [4.6.0] - 2022-05-17

### Added

- Changing framework modules via lambda expression in `RegisterSimplifyWeb` (#191)

### Changed

- `RegisterSimplifyWeb` moved to `Simplify.Web` namespace

### Fixed

- `Content` controller response should have 'text/plain' type by default (#192)

### Security

- URL redirection from remote source (#189)
- Log entries created from user input (#190)

### Dependencies

- `Simplify.DI` bump to 4.2.1

## [4.5.1] - 2022-04-27

### Dependencies

- Simplify.DI bump to 4.2 (PR#187)
- Microsoft.Extensions.Configuration.Json bump to 3.1.24 for .NET Standard 2.0 and .NET 4.6.2

## [4.5.0] - 2021-11-23

### Added

- Possibility to use base class between user controller and controller base class (#167)

## [4.4.3] - 2021-10-19

### Fixed

- Controllers sorting by run priority

### Dependencies

- Simplify.DI bump to 4.1.1

## [4.4.2] - 2021-07-18

### Dependencies

- Simplify.DI bump to 4.1
- Microsoft.Extensions.Configuration.Json bump to 3.1.17 and moved to .NET Standard 2.0 and .NET 4.6.2 dependencies

## [4.4.1] - 2021-06-07

### Fixed

- Nullable controllers responses (#155)

### Dependencies

- Simplify.DI bump to 4.0.20
- Microsoft.Extensions.Configuration.Json bump to 3.1.16

## [4.4.0] - 2021-04-25

### New

- Possibility to reuse model between controllers in same scope (#145)

## [4.3.0] - 2021-04-22

### New

- New built-in exception page design (#140)
- Built-in exception page light/dark design switch option (#142)
- Display minimal text exception page in case of WebContext.IsAjax (#141)
- .NET 5.0 explicit support
- Refactoring to nullable

### Changed

- String table items without name ignore

### Fixed

- Context.User.Identity check for null
- Assembly.FullName null check added

### Dependencies

- Microsoft.Extensions.Configuration.Json bump to 3.1.14
- Simplify.System.Sources bump to 1.6.1
- Simplify.Xml.Sources bump to 1.3
