using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x02000113 RID: 275
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06001141 RID: 4417 RVA: 0x0002E554 File Offset: 0x0002C754
		public SRDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0003069E File Offset: 0x0002E89E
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

		// Token: 0x040006BB RID: 1723
		private bool replaced;
	}
}
