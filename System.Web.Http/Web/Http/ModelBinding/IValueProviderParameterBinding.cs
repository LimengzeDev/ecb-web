using System;
using System.Collections.Generic;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000040 RID: 64
	public interface IValueProviderParameterBinding
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000179 RID: 377
		IEnumerable<ValueProviderFactory> ValueProviderFactories { get; }
	}
}
