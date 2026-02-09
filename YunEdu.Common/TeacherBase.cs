using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Common
{
	// Token: 0x02000032 RID: 50
	public class TeacherBase : Page
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00010B05 File Offset: 0x0000FB05
		public TeacherBase()
		{
			base.PreInit += this.TeacherBase_PreInit;
			base.Error += this.TeacherBase_Error;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00010B38 File Offset: 0x0000FB38
		private void TeacherBase_Error(object sender, EventArgs e)
		{
			this.Session["ErrMsg"] = base.Server.GetLastError().Message;
			base.Server.ClearError();
			base.Response.Write("<script>alert('您还没有输入');</script>");
			base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/default.aspx"));
			base.OnError(e);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00010BB4 File Offset: 0x0000FBB4
		private void TeacherBase_PreInit(object sender, EventArgs e)
		{
			bool flag = !base.User.Identity.IsAuthenticated;
			if (flag)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
			else
			{
				bool flag2 = !base.User.IsInRole("Teacher");
				if (flag2)
				{
					this.Session["ErrMsg"] = "您还不是教师身份，无法操作该项；您可以通过如下流程申请成为教师：1.先进行<a href=\"http://kc.taozhi63.com/Courses/account.aspx?returnUrl=account_Certification\" >实名认证</a>，2.再<a href=\"http://www.taozhi63.com/openshop.aspx\" >申请开店</a>，3.审核通过即可成为教师。";
					base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/"));
				}
				else
				{
					bool flag3 = base.Request.Cookies["ShopId"] == null || base.Request.Cookies["ShopId"].Value == "";
					if (flag3)
					{
					}
				}
			}
		}
	}
}
