using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Common
{
	// Token: 0x02000031 RID: 49
	public class StudentBase : Page
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00010A28 File Offset: 0x0000FA28
		public StudentBase()
		{
			base.PreInit += this.StudentBase_PreInit;
			base.Error += this.StudentBase_Error;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00010A58 File Offset: 0x0000FA58
		private void StudentBase_Error(object sender, EventArgs e)
		{
			this.Session["ErrMsg"] = base.Server.GetLastError().Message;
			base.Server.ClearError();
			base.Response.Write("<script>alert('您还没有输入');</script>");
			base.Response.Redirect("/Error/error.aspx?ReturnUrl=" + base.Server.UrlEncode("/default.aspx"), false);
			base.OnError(e);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00010AD4 File Offset: 0x0000FAD4
		private void StudentBase_PreInit(object sender, EventArgs e)
		{
			bool flag = !base.User.Identity.IsAuthenticated;
			if (flag)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
		}
	}
}
