using System;
using System.ComponentModel;

namespace System.Configuration.Install
{
	// Token: 0x02000019 RID: 25
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00005175 File Offset: 0x00003375
		public ResCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000517E File Offset: 0x0000337E
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
