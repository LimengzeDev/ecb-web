using System;

namespace System.Net
{
	// Token: 0x020000C4 RID: 196
	[Flags]
	[__DynamicallyInvokable]
	public enum AuthenticationSchemes
	{
		// Token: 0x04000C7A RID: 3194
		[__DynamicallyInvokable]
		None = 0,
		// Token: 0x04000C7B RID: 3195
		[__DynamicallyInvokable]
		Digest = 1,
		// Token: 0x04000C7C RID: 3196
		[__DynamicallyInvokable]
		Negotiate = 2,
		// Token: 0x04000C7D RID: 3197
		[__DynamicallyInvokable]
		Ntlm = 4,
		// Token: 0x04000C7E RID: 3198
		[__DynamicallyInvokable]
		Basic = 8,
		// Token: 0x04000C7F RID: 3199
		[__DynamicallyInvokable]
		Anonymous = 32768,
		// Token: 0x04000C80 RID: 3200
		[__DynamicallyInvokable]
		IntegratedWindowsAuthentication = 6
	}
}
