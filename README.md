# Mauimazing.SignInWithGoogle

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.SignInWithGoogle)](https://www.nuget.org/packages/Com.Mauimazing.SignInWithGoogle)
[![CI](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/blob/main/LICENSE)

Sign in with Google for .NET MAUI, without Firebase. `IGoogleSignIn` shows the Google sign-in sheet on Android, with Credential Manager.
Learn more at [mauimazing.com/docs/plugins/sign-in-with-google](https://mauimazing.com/docs/plugins/sign-in-with-google).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.SignInWithGoogle/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Sign in with Google on Android.** `SignInAsync` shows the Google sign-in sheet of Credential Manager and returns the ID token for your server, with the email address, the name and the profile picture of the account.
- **Known accounts first.** `FilterByAuthorizedAccounts` offers only the accounts that have already authorized your app.
- **Availability detection.** `IsSupported` tells you whether Sign in with Google is available on the device, so you only show a sign-in button that works.
- **One API for every platform.** Shared code uses `IGoogleSignIn` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingSignInWithGoogle()` and inject `IGoogleSignIn`, or use `GoogleSignIn.Default`.
- **No Firebase.** The package depends only on .NET MAUI and, on Android, on Microsoft's bindings for Credential Manager, the Google ID library and Google Play services. It is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

Sign in with Google works on Android with Google Play services. On iOS, Mac Catalyst and Windows the package builds, and `IGoogleSignIn.IsSupported` is `false`.

For Sign in with Apple on iOS and Mac Catalyst, see [Mauimazing.SignInWithApple](https://github.com/mauimazing/Mauimazing.SignInWithApple). An app can use both plugins.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that signs in with Google and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.SignInWithGoogle/blob/main/samples/README.md) explains the Google Cloud setup that the sample needs before it can sign in.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/sign-in-with-google/installation), the package and the registration
- [Google Cloud setup](https://mauimazing.com/docs/plugins/sign-in-with-google/installation#3-set-up-google-cloud), the two OAuth clients that Google needs for an Android app
- [Sign a user in](https://mauimazing.com/docs/plugins/sign-in-with-google/sign-a-user-in), the result, the account filter and how your server verifies the ID token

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

Google needs two OAuth clients in a Google Cloud project: one of the type Web application, which stands for your server, and one of the type Android with the package name of your app and the SHA-1 fingerprint of the certificate that signs it. The Android manifest needs no changes.

## Usage

### Sign in with Google

Inject `IGoogleSignIn` and pass the client ID of your Web application client. Send the ID token to your server, which verifies it and only then trusts who the user is:

```csharp
public class LoginViewModel(IGoogleSignIn googleSignIn, IMyServer server)
{
    public bool ShowGoogleButton => googleSignIn.IsSupported;

    public async Task SignInWithGoogleAsync()
    {
        var options = new GoogleSignInOptions("1234567890-example.apps.googleusercontent.com");

        try
        {
            GoogleSignInResult result = await googleSignIn.SignInAsync(options);

            await server.SignInWithGoogleAsync(result.IdToken);
        }
        catch (OperationCanceledException)
        {
            // The user closed the sheet without signing in.
        }
    }
}
```

### Offer returning users their account first

Set `FilterByAuthorizedAccounts` to offer only the accounts that have already authorized your app, and sign in without the filter when there is none:

```csharp
try
{
    result = await googleSignIn.SignInAsync(options with { FilterByAuthorizedAccounts = true });
}
catch (GoogleSignInException exception) when (exception.Error == GoogleSignInError.NoAccountAvailable)
{
    result = await googleSignIn.SignInAsync(options);
}
```

### Use it without dependency injection

`GoogleSignIn.Default` is the same instance that dependency injection resolves:

```csharp
GoogleSignInResult result = await GoogleSignIn.Default.SignInAsync(options);
```

## Documentation

See [mauimazing.com/docs/plugins/sign-in-with-google](https://mauimazing.com/docs/plugins/sign-in-with-google) for the methods, the result and error types, the setup and the checks that your server makes.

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
