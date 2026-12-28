# Mauimazing.SignInWithGoogle sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows how to use Mauimazing.SignInWithGoogle and what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Availability:** whether Sign in with Google is available on the device (`IGoogleSignIn.IsSupported`), with a reason, for example "Google Play services are missing, turned off or out of date".
- **Sign in with Google:** a button that shows the Google sign-in sheet of Android with `IGoogleSignIn.SignInAsync`. The app then shows the email address, the name and the profile picture address of the account, and the start of the ID token, or the reason the sign-in failed. The button stays disabled until you [set the client ID of your server](#sign-in-with-google).
- **API:** the calls the app makes and what they return on this device: the injected `IGoogleSignIn`, the static `GoogleSignIn.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in two files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.SignInWithGoogle.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingSignInWithGoogle()` |
| [`MainViewModel.cs`](Mauimazing.SignInWithGoogle.Sample/MainViewModel.cs) | Gets `IGoogleSignIn` injected, reads `IsSupported` and calls `SignInAsync`. `GoogleServerClientId` at the top is where your client ID goes |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

On Android, Sign in with Google needs Google Play services. Use an emulator image that includes Google Play, or a physical phone.

### Sign in with Google

Sign in with Google works on Android and needs a Google Cloud project of your own with two OAuth clients, as the [documentation](https://mauimazing.com/docs/plugins/sign-in-with-google/installation#3-set-up-google-cloud) describes:

1. Create a client of the type **Web application** and paste its client ID into `GoogleServerClientId` at the top of [`MainViewModel.cs`](Mauimazing.SignInWithGoogle.Sample/MainViewModel.cs). While the constant is empty, the button is disabled and the card says what to set.
2. Create a client of the type **Android** with the package name `com.mauimazing.signinwithgoogle.sample` and the SHA-1 fingerprint of the debug keystore on your machine. .NET for Android creates this keystore the first time you build an Android app, and signs the sample with it. Print the fingerprint with `keytool` from the JDK.

   On a Mac:

   ```shell
   keytool -list -v -keystore "$HOME/Library/Application Support/Xamarin/Mono for Android/debug.keystore" -alias androiddebugkey -storepass android
   ```

   On Windows:

   ```shell
   keytool -list -v -keystore "%LocalAppData%\Xamarin\Mono for Android\debug.keystore" -alias androiddebugkey -storepass android
   ```

   Copy the value after `SHA1:` into the Android client.

The phone or emulator needs Google Play services and a Google Account that is signed in. Without an account, the sign-in fails with `GoogleSignInError.NoAccountAvailable`.

## Run it

Run these commands from the repository root. You can also open `Mauimazing.SignInWithGoogle.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.SignInWithGoogle.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.SignInWithGoogle.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.SignInWithGoogle.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.SignInWithGoogle.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.SignInWithGoogle.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **Android: Sign in with Google fails or is canceled every time.** Check that `GoogleServerClientId` is the ID of the Web application client and not of the Android client, and that the package name and the SHA-1 fingerprint of the Android client match the app on the device. The status line shows what Android reported.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.SignInWithGoogle
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
