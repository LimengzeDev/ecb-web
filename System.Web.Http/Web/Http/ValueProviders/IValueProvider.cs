using System;

namespace System.Web.Http.ValueProviders
{
	// Token: 0x0200010E RID: 270
	public interface IValueProvider
	{
		// Token: 0x060006AC RID: 1708
		bool ContainsPrefix(string prefix);

		// Token: 0x060006AD RID: 1709
		ValueProviderResult GetValue(string key);
	}
}
