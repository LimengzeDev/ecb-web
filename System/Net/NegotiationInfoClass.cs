using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000215 RID: 533
	internal class NegotiationInfoClass
	{
		// Token: 0x060013B5 RID: 5045 RVA: 0x000682C8 File Offset: 0x000664C8
		internal NegotiationInfoClass(SafeHandle safeHandle, int negotiationState)
		{
			if (safeHandle.IsInvalid)
			{
				return;
			}
			IntPtr ptr = safeHandle.DangerousGetHandle();
			if (negotiationState == 0 || negotiationState == 1)
			{
				IntPtr intPtr = Marshal.ReadIntPtr(ptr, SecurityPackageInfo.NameOffest);
				string text = null;
				if (intPtr != IntPtr.Zero)
				{
					text = Marshal.PtrToStringUni(intPtr);
				}
				if (string.Compare(text, "Kerberos", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "Kerberos";
					return;
				}
				if (string.Compare(text, "NTLM", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "NTLM";
					return;
				}
				if (string.Compare(text, "WDigest", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "WDigest";
					return;
				}
				this.AuthenticationPackage = text;
			}
		}

		// Token: 0x040015A0 RID: 5536
		internal const string NTLM = "NTLM";

		// Token: 0x040015A1 RID: 5537
		internal const string Kerberos = "Kerberos";

		// Token: 0x040015A2 RID: 5538
		internal const string WDigest = "WDigest";

		// Token: 0x040015A3 RID: 5539
		internal const string Negotiate = "Negotiate";

		// Token: 0x040015A4 RID: 5540
		internal string AuthenticationPackage;
	}
}
