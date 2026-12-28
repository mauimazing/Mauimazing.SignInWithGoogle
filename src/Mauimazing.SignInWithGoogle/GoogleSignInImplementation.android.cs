using Android.Gms.Common;

namespace Mauimazing.SignInWithGoogle;

internal sealed partial class GoogleSignInImplementation
{
	public bool IsSupported
	{
		get
		{
			try
			{
				return Android.App.Application.Context is { } context
					&& GoogleApiAvailabilityLight.Instance.IsGooglePlayServicesAvailable(context) == ConnectionResult.Success;
			}
			catch (Java.Lang.Throwable)
			{
				return false;
			}
		}
	}
}
