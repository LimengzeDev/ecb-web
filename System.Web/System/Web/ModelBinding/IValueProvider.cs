using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000653 RID: 1619
	public interface IValueProvider
	{
		// Token: 0x06004FA5 RID: 20389
		bool ContainsPrefix(string prefix);

		// Token: 0x06004FA6 RID: 20390
		ValueProviderResult GetValue(string key);
	}
}
