using System;
using System.ComponentModel;

namespace System.Design
{
	// Token: 0x02000285 RID: 645
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060018AF RID: 6319 RVA: 0x0008B105 File Offset: 0x00089305
		public SRCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0008B10E File Offset: 0x0008930E
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
