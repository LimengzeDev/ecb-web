using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x0200010B RID: 267
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class WebCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600109E RID: 4254 RVA: 0x0002E2B2 File Offset: 0x0002C4B2
		internal WebCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0002E2BB File Offset: 0x0002C4BB
		public override object TypeId
		{
			get
			{
				return typeof(CategoryAttribute);
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0002E2C8 File Offset: 0x0002C4C8
		protected override string GetLocalizedString(string value)
		{
			string text = base.GetLocalizedString(value);
			if (text == null)
			{
				text = SR.GetString("Category_" + value);
			}
			return text;
		}
	}
}
