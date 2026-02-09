using System;
using System.Globalization;
using System.Web.UI.Design;

namespace FredCK.FCKeditorV2
{
	// Token: 0x0200000D RID: 13
	public class FCKeditorDesigner : ControlDesigner
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00003FA8 File Offset: 0x00002FA8
		public override string GetDesignTimeHtml()
		{
			FCKeditor fckeditor = (FCKeditor)base.Component;
			return string.Format(CultureInfo.InvariantCulture, "<div><table width=\"{0}\" height=\"{1}\" bgcolor=\"#f5f5f5\" bordercolor=\"#c7c7c7\" cellpadding=\"0\" cellspacing=\"0\" border=\"1\"><tr><td valign=\"middle\" align=\"center\">FCKeditor V2 - <b>{2}</b></td></tr></table></div>", new object[]
			{
				fckeditor.Width,
				fckeditor.Height,
				fckeditor.ID
			});
		}
	}
}
