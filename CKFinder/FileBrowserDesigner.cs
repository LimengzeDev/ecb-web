using System;
using System.Web.UI.Design;

namespace CKFinder
{
	// Token: 0x02000017 RID: 23
	public class FileBrowserDesigner : ControlDesigner
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000059AC File Offset: 0x000049AC
		public override string GetDesignTimeHtml()
		{
			FileBrowser fileBrowser = (FileBrowser)base.Component;
			return string.Concat(new object[]
			{
				"<table width=\"",
				fileBrowser.Width,
				"\" height=\"",
				fileBrowser.Height,
				"\" bgcolor=\"#f5f5f5\" bordercolor=\"#c7c7c7\" cellpadding=\"0\" cellspacing=\"0\" border=\"1\"><tr><td valign=\"middle\" align=\"center\">CKFinder - <b>",
				fileBrowser.ID,
				"</b></td></tr></table>"
			});
		}
	}
}
