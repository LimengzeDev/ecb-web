using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Common
{
	// Token: 0x02000008 RID: 8
	public class AdminBase : Page
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0000461B File Offset: 0x0000361B
		public AdminBase()
		{
			base.PreInit += this.AdminBase_PreInit;
			base.Error += this.AdminBase_Error;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000464C File Offset: 0x0000364C
		private void AdminBase_Error(object sender, EventArgs e)
		{
			this.Session["ErrMsg"] = base.Server.GetLastError().Message;
			base.Server.ClearError();
			base.Response.Write("<script>alert('您还没有输入');</script>");
			base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/default.aspx"));
			base.OnError(e);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000046C8 File Offset: 0x000036C8
		private void AdminBase_PreInit(object sender, EventArgs e)
		{
			bool flag = !base.User.Identity.IsAuthenticated;
			if (flag)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
			else
			{
				bool flag2 = base.User.IsInRole("Admin") || base.User.IsInRole("Administrator");
				if (!flag2)
				{
					this.Session["ErrMsg"] = "您不是管理员身份，无权访问！";
					base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/"));
				}
			}
		}
	}
}
