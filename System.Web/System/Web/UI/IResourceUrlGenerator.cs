using System;

namespace System.Web.UI
{
	// Token: 0x020002B2 RID: 690
	public interface IResourceUrlGenerator
	{
		// Token: 0x06001FB1 RID: 8113
		string GetResourceUrl(Type type, string resourceName);
	}
}
