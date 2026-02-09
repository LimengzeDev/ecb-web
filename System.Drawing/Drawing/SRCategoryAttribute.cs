using System;
using System.ComponentModel;

namespace System.Drawing
{
	// Token: 0x02000050 RID: 80
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060006F7 RID: 1783 RVA: 0x0001C439 File Offset: 0x0001A639
		public SRCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001C442 File Offset: 0x0001A642
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
