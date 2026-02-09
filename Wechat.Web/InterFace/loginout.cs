using System;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000038 RID: 56
	public class loginout : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x0600014E RID: 334 RVA: 0x0001C9F4 File Offset: 0x0001ABF4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "loginout")
				{
					this.LoginOut(context);
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001CA4C File Offset: 0x0001AC4C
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
			catch (Exception ex)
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0001CC44 File Offset: 0x0001AE44
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
