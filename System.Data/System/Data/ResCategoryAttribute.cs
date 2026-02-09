using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x02000149 RID: 329
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06001354 RID: 4948 RVA: 0x0009B414 File Offset: 0x0009A814
		public ResCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0009B428 File Offset: 0x0009A828
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
