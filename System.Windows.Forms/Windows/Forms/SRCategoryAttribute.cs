using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000444 RID: 1092
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06004CAD RID: 19629 RVA: 0x00135EC8 File Offset: 0x001340C8
		public SRCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x0013AC0C File Offset: 0x00138E0C
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
