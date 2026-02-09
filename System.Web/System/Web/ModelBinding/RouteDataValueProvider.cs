using System;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.ModelBinding
{
	// Token: 0x02000684 RID: 1668
	public sealed class RouteDataValueProvider : DictionaryValueProvider<object>
	{
		// Token: 0x060050F4 RID: 20724 RVA: 0x00116F8B File Offset: 0x0011518B
		public RouteDataValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : base(RouteDataValueProvider.GetRouteValues(modelBindingExecutionContext), CultureInfo.InvariantCulture)
		{
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x00116FA0 File Offset: 0x001151A0
		private static RouteValueDictionary GetRouteValues(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			RouteData service = modelBindingExecutionContext.GetService<RouteData>();
			if (service != null)
			{
				return service.Values;
			}
			return new RouteValueDictionary();
		}
	}
}
