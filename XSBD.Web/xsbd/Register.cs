using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000C RID: 12
	public class Register : Page
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00008B5C File Offset: 0x00006D5C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!base.Request.Url.Host.Equals("localhost"))
				{
					this._backGroundCss = this._backGroundCss + " " + base.Request.Url.Host.Replace('.', '_');
				}
			}
		}

		// Token: 0x0400005A RID: 90
		public string _backGroundCss = "bg";

		// Token: 0x0400005B RID: 91
		protected HtmlForm form1;

		// Token: 0x0400005C RID: 92
		protected HiddenField hidMianMao;

		// Token: 0x0400005D RID: 93
		protected HiddenField hidUploadFile;
	}
}
