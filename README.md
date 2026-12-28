# Mauimazing.SignInWithGoogle

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.SignInWithGoogle)](https://www.nuget.org/packages/Com.Mauimazing.SignInWithGoogle)
[![CI](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/blob/main/LICENSE)

Sign in with Google for .NET MAUI, without Firebase. `IGoogleSignIn` tells you whether a device can show Google's sign-in sheet, from one API for Android, iOS, Mac Catalyst and Windows.
Learn more at [mauimazing.com/docs/plugins/sign-in-with-google](https://mauimazing.com/docs/plugins/sign-in-with-google).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.SignInWithGoogle/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Availability detection.** `IsSupported` tells you whether Sign in with Google is available on the device, so you only show a sign-in button that works.
- **One API for every platform.** Shared code uses `IGoogleSignIn` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingSignInWithGoogle()` and inject `IGoogleSignIn`, or use `GoogleSignIn.Default`.
- **No Firebase.** The package depends only on .NET MAUI and, on Android, on Microsoft's binding for Google Play services. It is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

On Android, `IGoogleSignIn.IsSupported` is `true` when Google Play services are installed, turned on and up to date. On iOS, Mac Catalyst and Windows the package builds, and `IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/sign-in-with-google/installation), the package and the registration

## Installation

```shell
dotnet add package Com.Mauimazing.SignInWithGoogle
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.SignInWithGoogle;

builder
    .UseMauiApp<App>()
    .UseMauimazingSignInWithGoogle();
```

## Usage

### Check for support

Inject `IGoogleSignIn` and read `IsSupported` before you show a sign-in button:

```csharp
public class LoginViewModel(IGoogleSignIn googleSignIn)
{
    public bool ShowGoogleButton => googleSignIn.IsSupported;
}
```

### Use it without dependency injection

`GoogleSignIn.Default` is the same instance that dependency injection resolves:

```csharp
var isSupported = GoogleSignIn.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/sign-in-with-google](https://mauimazing.com/docs/plugins/sign-in-with-google) for the members and types, and for the value of `IsSupported` on each platform.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.SignInWithGoogle.slnx
dotnet test --project tests/Mauimazing.SignInWithGoogle.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/blob/main/LICENSE).
