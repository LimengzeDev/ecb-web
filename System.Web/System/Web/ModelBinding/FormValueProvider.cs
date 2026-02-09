using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064E RID: 1614
	public sealed class FormValueProvider : NameValueCollectionValueProvider
	{
		// Token: 0x06004F98 RID: 20376 RVA: 0x001145D5 File Offset: 0x001127D5
		public FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06004F99 RID: 20377 RVA: 0x001145EE File Offset: 0x001127EE
		internal FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues) : base(modelBindingExecutionContext.HttpContext.Request.Form, unvalidatedValues.Form, CultureInfo.CurrentCulture)
		{
		}
	}
}
