using System;
using System.ComponentModel;

namespace System.Xml
{
	// Token: 0x0200012B RID: 299
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060015EA RID: 5610 RVA: 0x00061567 File Offset: 0x0005F767
		public ResCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x00061570 File Offset: 0x0005F770
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
