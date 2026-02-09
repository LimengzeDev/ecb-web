using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Common
{
	// Token: 0x02000009 RID: 9
	public class AdministratorBase : Page
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00004764 File Offset: 0x00003764
		public AdministratorBase()
		{
			base.PreInit += this.AdministratorBase_PreInit;
			base.Error += this.AdministratorBase_Error;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004794 File Offset: 0x00003794
		private void AdministratorBase_Error(object sender, EventArgs e)
		{
			this.Session["ErrMsg"] = base.Server.GetLastError().Message;
			base.Server.ClearError();
			base.Response.Write("<script>alert('您还没有输入');</script>");
			base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/default.aspx"));
			base.OnError(e);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004810 File Offset: 0x00003810
		private void AdministratorBase_PreInit(object sender, EventArgs e)
		{
			bool flag = !base.User.Identity.IsAuthenticated;
			if (flag)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
			else
			{
				bool flag2 = !base.User.IsInRole("Administrator");
				if (flag2)
				{
					this.Session["ErrMsg"] = "您不是超级管理员身份，无权访问！";
					base.Response.Redirect("/Error/error.aspx");
				}
			}
		}
	}
}
