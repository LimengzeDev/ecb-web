using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000664 RID: 1636
	public sealed class QueryStringValueProvider : NameValueCollectionValueProvider
	{
		// Token: 0x0600503F RID: 20543 RVA: 0x001151FB File Offset: 0x001133FB
		public QueryStringValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06005040 RID: 20544 RVA: 0x00115214 File Offset: 0x00113414
		internal QueryStringValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues) : base(modelBindingExecutionContext.HttpContext.Request.QueryString, unvalidatedValues.QueryString, CultureInfo.InvariantCulture)
		{
		}
	}
}
