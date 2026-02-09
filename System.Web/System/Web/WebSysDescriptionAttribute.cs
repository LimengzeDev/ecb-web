using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x0200010E RID: 270
	[AttributeUsage(AttributeTargets.All)]
	internal class WebSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060010AC RID: 4268 RVA: 0x0002E554 File Offset: 0x0002C754
		internal WebSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0002E55D File Offset: 0x0002C75D
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = SR.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0002E585 File Offset: 0x0002C785
		public override object TypeId
		{
			get
			{
				return typeof(DescriptionAttribute);
			}
		}

		// Token: 0x0400064A RID: 1610
		private bool replaced;
	}
}
