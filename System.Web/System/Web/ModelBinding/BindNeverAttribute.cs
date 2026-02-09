using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062F RID: 1583
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindNeverAttribute : BindingBehaviorAttribute
	{
		// Token: 0x06004EE4 RID: 20196 RVA: 0x001124F3 File Offset: 0x001106F3
		public BindNeverAttribute() : base(BindingBehavior.Never)
		{
		}
	}
}
