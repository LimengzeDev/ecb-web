using System;
using System.Web.Http.ModelBinding;

namespace System.Web.Http
{
	// Token: 0x02000096 RID: 150
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class HttpBindRequiredAttribute : HttpBindingBehaviorAttribute
	{
		// Token: 0x06000334 RID: 820 RVA: 0x0000CC34 File Offset: 0x0000AE34
		public HttpBindRequiredAttribute() : base(HttpBindingBehavior.Required)
		{
		}
	}
}
