using System;

namespace System.Web
{
	// Token: 0x020000AE RID: 174
	public interface ITlsTokenBindingInfo
	{
		// Token: 0x06000B27 RID: 2855
		byte[] GetProvidedTokenBindingId();

		// Token: 0x06000B28 RID: 2856
		byte[] GetReferredTokenBindingId();
	}
}
