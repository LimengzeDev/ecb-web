using System;
using System.ComponentModel;

namespace System.IO
{
	// Token: 0x02000401 RID: 1025
	[AttributeUsage(AttributeTargets.All)]
	public class IODescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06002690 RID: 9872 RVA: 0x000B16AA File Offset: 0x000AF8AA
		public IODescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x000B16B3 File Offset: 0x000AF8B3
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

		// Token: 0x040020C3 RID: 8387
		private bool replaced;
	}
}
