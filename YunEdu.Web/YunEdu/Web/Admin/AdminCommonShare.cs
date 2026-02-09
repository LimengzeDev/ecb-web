using System;
using System.Web.Security;
using System.Web.UI;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000DA RID: 218
	public class AdminCommonShare : Page
	{
		// Token: 0x060005FD RID: 1533 RVA: 0x0008396C File Offset: 0x00081B6C
		public AdminCommonShare()
		{
			base.PreInit += this.AdminCommonShare_PreInit;
			base.Error += this.AdminCommonShare_Error;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00083998 File Offset: 0x00081B98
		private void AdminCommonShare_Error(object sender, EventArgs e)
		{
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0008399A File Offset: 0x00081B9A
		private void AdminCommonShare_PreInit(object sender, EventArgs e)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0008399C File Offset: 0x00081B9C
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00083A94 File Offset: 0x00081C94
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
