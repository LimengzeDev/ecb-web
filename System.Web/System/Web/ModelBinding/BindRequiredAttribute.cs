using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000630 RID: 1584
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindRequiredAttribute : BindingBehaviorAttribute
	{
		// Token: 0x06004EE5 RID: 20197 RVA: 0x001124FC File Offset: 0x001106FC
		public BindRequiredAttribute() : base(BindingBehavior.Required)
		{
		}
	}
}
