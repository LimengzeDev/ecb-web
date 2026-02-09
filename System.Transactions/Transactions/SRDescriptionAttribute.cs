using System;
using System.ComponentModel;

namespace System.Transactions
{
	// Token: 0x02000082 RID: 130
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060003E1 RID: 993 RVA: 0x00014CD4 File Offset: 0x000140D4
		public SRDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00014CE8 File Offset: 0x000140E8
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

		// Token: 0x04000119 RID: 281
		private bool replaced;
	}
}
