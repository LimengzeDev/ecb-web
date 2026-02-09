using System;

namespace System.Web
{
	// Token: 0x020000D1 RID: 209
	public interface IHttpModule
	{
		// Token: 0x06000DE9 RID: 3561
		void Init(HttpApplication context);

		// Token: 0x06000DEA RID: 3562
		void Dispose();
	}
}
