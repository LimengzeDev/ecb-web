using System;
using System.ComponentModel;

namespace System.Design
{
	// Token: 0x02000284 RID: 644
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x0008B0D4 File Offset: 0x000892D4
		public SRDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x0008B0DD File Offset: 0x000892DD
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

		// Token: 0x04000E13 RID: 3603
		private bool replaced;
	}
}
