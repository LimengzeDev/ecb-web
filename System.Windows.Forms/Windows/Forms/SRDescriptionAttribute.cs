using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000443 RID: 1091
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06004CAB RID: 19627 RVA: 0x0013ABDB File Offset: 0x00138DDB
		public SRDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x0013ABE4 File Offset: 0x00138DE4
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

		// Token: 0x040027F1 RID: 10225
		private bool replaced;
	}
}
