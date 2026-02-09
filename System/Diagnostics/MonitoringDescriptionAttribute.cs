using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004DA RID: 1242
	[AttributeUsage(AttributeTargets.All)]
	public class MonitoringDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06002EE4 RID: 12004 RVA: 0x000D261F File Offset: 0x000D081F
		public MonitoringDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x000D2628 File Offset: 0x000D0828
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

		// Token: 0x04002783 RID: 10115
		private bool replaced;
	}
}
