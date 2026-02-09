using System;
using System.Collections.Generic;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;

namespace System.Web.Http
{
	// Token: 0x0200010C RID: 268
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public sealed class FromUriAttribute : ModelBinderAttribute
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00018960 File Offset: 0x00016B60
		public override IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			foreach (ValueProviderFactory f in base.GetValueProviderFactories(configuration))
			{
				if (f is IUriValueProviderFactory)
				{
					yield return f;
				}
			}
			yield break;
		}
	}
}
