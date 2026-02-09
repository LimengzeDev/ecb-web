using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace OA.Web.oa
{
	// Token: 0x020000E8 RID: 232
	public class error : Page
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0006A6C0 File Offset: 0x000688C0
		protected void Page_Load(object sender, EventArgs e)
		{
			string key;
			if (base.Request.QueryString["id"] != null && (key = base.Request.QueryString["id"].ToString()) != null)
			{
				if (<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x600054e-1 == null)
				{
					<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x600054e-1 = new Dictionary<string, int>(6)
					{
						{
							"-1",
							0
						},
						{
							"1",
							1
						},
						{
							"403",
							2
						},
						{
							"404",
							3
						},
						{
							"701",
							4
						},
						{
							"101",
							5
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x600054e-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.pl_action.Visible = true;
						break;
					case 1:
						this.ltlMessage.Text = "错误代码1：Url参数错误!";
						break;
					case 2:
						this.ltlMessage.Text = "错误代码403";
						break;
					case 3:
						this.ltlMessage.Text = "错误代码404";
						break;
					case 4:
						this.ltlMessage.Text = "错误代码701:错误的密文！";
						break;
					case 5:
						this.ltlMessage.Text = "错误代码101：错误的用户或密码！";
						break;
					}
				}
			}
			if (this.Session["SiteError"] != null)
			{
				this.ltlMessage.Text = this.Session["SiteError"].ToString();
				return;
			}
			this.ltlMessage.Text = "错误页面！";
		}

		// Token: 0x04000A7A RID: 2682
		protected HtmlForm form1;

		// Token: 0x04000A7B RID: 2683
		protected Literal ltlMessage;

		// Token: 0x04000A7C RID: 2684
		protected Panel pl_action;
	}
}
