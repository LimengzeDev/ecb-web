using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x0200010F RID: 271
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Event)]
	internal sealed class WebSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x0002E591 File Offset: 0x0002C791
		internal WebSysDisplayNameAttribute(string DisplayName) : base(DisplayName)
		{
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0002E59A File Offset: 0x0002C79A
		public override string DisplayName
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DisplayNameValue = SR.GetString(base.DisplayName);
				}
				return base.DisplayName;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0002E5C2 File Offset: 0x0002C7C2
		public override object TypeId
		{
			get
			{
				return typeof(DisplayNameAttribute);
			}
		}

		// Token: 0x0400064B RID: 1611
		private bool replaced;
	}
}
