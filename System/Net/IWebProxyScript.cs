using System;

namespace System.Net
{
	// Token: 0x02000193 RID: 403
	public interface IWebProxyScript
	{
		// Token: 0x06000F92 RID: 3986
		bool Load(Uri scriptLocation, string script, Type helperType);

		// Token: 0x06000F93 RID: 3987
		string Run(string url, string host);

		// Token: 0x06000F94 RID: 3988
		void Close();
	}
}
