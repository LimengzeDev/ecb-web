using System;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000208 RID: 520
	public class loginout : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000F28 RID: 3880 RVA: 0x0013F6DC File Offset: 0x0013D8DC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "loginout"))
				{
					return;
				}
				this.LoginOut(context);
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0013F72C File Offset: 0x0013D92C
		public void LoginOut(HttpContext context)
		{
			string s = string.Empty;
			try
			{
				if (context.User.Identity.IsAuthenticated)
				{
					string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
					YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
					site_Logs.Add(new YunEdu.Model.Site_Logs
					{
						TbName = "无",
						PrimaryKeyValue = "无",
						OtherKeyValue = "无",
						ModifyFields = "无",
						BeforeValue = "无",
						ModifiedValue = "无",
						UserID = new Guid(g),
						Module = "退出登录",
						UserIP = context.Request.UserHostAddress
					});
				}
				FormsAuthentication.SignOut();
				context.Session.Clear();
				int count = context.Request.Cookies.Count;
				for (int i = 0; i < count; i++)
				{
					string name = context.Request.Cookies[i].Name;
					HttpCookie httpCookie = new HttpCookie(name);
					httpCookie.Expires = DateTime.Now.AddDays(-1.0);
					context.Response.Cookies.Add(httpCookie);
				}
				s = "{\"code\":\"ok\"}";
			}
			catch (Exception)
			{
				s = "{\"code\":\"error\",\"msg\":\"非法退出请求！\"}";
			}
			finally
			{
				FormsAuthentication.SignOut();
				context.Session["AuthorityStr"] = null;
				context.Session.Clear();
				context.Session.Abandon();
				context.Response.Write(s);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0013F8F8 File Offset: 0x0013DAF8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
