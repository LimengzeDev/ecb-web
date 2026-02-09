using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001E0 RID: 480
	public class AdminCommonBase : Page
	{
		// Token: 0x06000DD0 RID: 3536 RVA: 0x00128C87 File Offset: 0x00126E87
		public AdminCommonBase()
		{
			base.PreInit += this.AdminCommonBase_PreInit;
			base.Error += this.AdminCommonBase_Error;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00128CB3 File Offset: 0x00126EB3
		private void AdminCommonBase_Error(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00128CB8 File Offset: 0x00126EB8
		private void AdminCommonBase_PreInit(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				if (!base.User.IsInRole("Administrator") && !base.User.IsInRole("Admin") && !base.User.IsInRole("Visitors") && !base.User.IsInRole("Teacher"))
				{
					if (base.User.IsInRole("Organizations"))
					{
						return;
					}
					Type type = base.GetType();
					base.ClientScript.RegisterStartupScript(type, "User No Access", "<script language=JavaScript>alert('无权访问');top.location='/admin/login.aspx';</script>");
					return;
				}
			}
			else
			{
				Type type2 = base.GetType();
				base.ClientScript.RegisterStartupScript(type2, "User No Login", "<script language=JavaScript>alert('请登录');top.location='/admin/login.aspx';</script>");
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00128D70 File Offset: 0x00126F70
		public string UserId
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.ProviderUserKey.ToString();
					}
					return "00000000-0000-0000-0000-000000000000";
				}
				else if (this.Session["UserId"] != null)
				{
					if (this.Session["UserId"].ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return this.Session["UserId"].ToString();
				}
				else
				{
					if (base.Request.Cookies["UserId"] == null)
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					if (base.Request.Cookies["UserId"].Value.ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return base.Request.Cookies["UserId"].Value.ToString();
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00128E68 File Offset: 0x00127068
		public string UserName
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.UserName;
					}
					return "";
				}
				else if (this.Session["UserName"] != null)
				{
					if (this.Session["UserName"].ToString().Equals(""))
					{
						return "";
					}
					return this.Session["UserName"].ToString();
				}
				else
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						return "";
					}
					if (base.Request.Cookies["UserName"].Value.ToString().Equals(""))
					{
						return "";
					}
					return base.Request.Cookies["UserName"].Value.ToString();
				}
			}
		}
	}
}
