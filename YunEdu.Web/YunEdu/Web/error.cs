using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace YunEdu.Web
{
	// Token: 0x020001F4 RID: 500
	public class error : Page
	{
		// Token: 0x06000EA8 RID: 3752 RVA: 0x00136C08 File Offset: 0x00134E08
		protected void Page_Load(object sender, EventArgs e)
		{
			string key;
			if (base.Request.QueryString["id"] != null && (key = base.Request.QueryString["id"].ToString()) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000e9d-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000e9d-1 = new Dictionary<string, int>(7)
					{
						{
							"-1",
							0
						},
						{
							"-2",
							1
						},
						{
							"1",
							2
						},
						{
							"403",
							3
						},
						{
							"404",
							4
						},
						{
							"701",
							5
						},
						{
							"101",
							6
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000e9d-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.pl_action.Visible = true;
						break;
					case 1:
						this.pl_loginout.Visible = true;
						break;
					case 2:
						this.ltlMessage.Text = "错误代码1：Url参数错误!";
						break;
					case 3:
						this.ltlMessage.Text = "错误代码403";
						break;
					case 4:
						this.ltlMessage.Text = "错误代码404";
						break;
					case 5:
						this.ltlMessage.Text = "错误代码701:错误的密文！";
						break;
					case 6:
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

		// Token: 0x04001F10 RID: 7952
		protected HtmlForm form1;

		// Token: 0x04001F11 RID: 7953
		protected Literal ltlMessage;

		// Token: 0x04001F12 RID: 7954
		protected Panel pl_action;

		// Token: 0x04001F13 RID: 7955
		protected Panel pl_loginout;
	}
}
