using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000652 RID: 1618
	public interface IUnvalidatedValueProvider : IValueProvider
	{
		// Token: 0x06004FA4 RID: 20388
		ValueProviderResult GetValue(string key, bool skipValidation);
	}
}
