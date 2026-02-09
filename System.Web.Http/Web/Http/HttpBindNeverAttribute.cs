using System;
using System.Web.Http.ModelBinding;

namespace System.Web.Http
{
	// Token: 0x02000095 RID: 149
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class HttpBindNeverAttribute : HttpBindingBehaviorAttribute
	{
		// Token: 0x06000333 RID: 819 RVA: 0x0000CC2B File Offset: 0x0000AE2B
		public HttpBindNeverAttribute() : base(HttpBindingBehavior.Never)
		{
		}
	}
}
