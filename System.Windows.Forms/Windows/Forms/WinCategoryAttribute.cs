using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000434 RID: 1076
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class WinCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06004B02 RID: 19202 RVA: 0x00135EC8 File Offset: 0x001340C8
		public WinCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x00135ED4 File Offset: 0x001340D4
		protected override string GetLocalizedString(string value)
		{
			string text = base.GetLocalizedString(value);
			if (text == null)
			{
				text = (string)SR.GetObject("WinFormsCategory" + value);
			}
			return text;
		}
	}
}
