using System;
using System.ComponentModel;

namespace System.Transactions
{
	// Token: 0x02000083 RID: 131
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x00014D1C File Offset: 0x0001411C
		public SRCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00014D30 File Offset: 0x00014130
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
