using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x02000114 RID: 276
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06001143 RID: 4419 RVA: 0x0002E2B2 File Offset: 0x0002C4B2
		public SRCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x000306C6 File Offset: 0x0002E8C6
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
