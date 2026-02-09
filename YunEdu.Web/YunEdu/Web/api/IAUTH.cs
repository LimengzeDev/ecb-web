using System;
using System.Web;
using YunEdu.BLL;

namespace YunEdu.Web.api
{
	// Token: 0x020000E2 RID: 226
	public class IAUTH : IHttpHandler
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x00088094 File Offset: 0x00086294
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.Form["secretkey"] == null)
			{
				context.Response.Write(string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "需要参数：secretkey(接口密钥)"));
				return;
			}
			string a = context.Request.Form["secretkey"].Trim();
			if (!(a == "13400D67B933450EA7B17DFC4B0D789C"))
			{
				context.Response.Write(string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "接口密钥错误"));
				return;
			}
			if (context.Request.Form["action"] == null)
			{
				context.Response.Write(string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "需要参数：action(接口动作)"));
				return;
			}
			string text = context.Request.Form["action"].Trim();
			string a2;
			if ((a2 = text) != null && a2 == "Validate")
			{
				this.Validate(context);
				return;
			}
			context.Response.Write(string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "参数action不正确"));
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000881AC File Offset: 0x000863AC
		private void Validate(HttpContext context)
		{
			string s = string.Format("{{\"code\":\"1\",\"msg\":\"{0}\"}}", "OK");
			try
			{
				if (context.Request.Form["name"] != null && context.Request.Form["pwd"] != null)
				{
					string text = context.Request.Form["name"].Trim();
					string pwd = context.Request.Form["pwd"].Trim();
					aspnet_Membership aspnet_Membership = new aspnet_Membership();
					if (!aspnet_Membership.ValidateUserByIdCard(text, pwd) && !aspnet_Membership.ValidateUserByUserName(text, pwd))
					{
						s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "用户认证失败！");
					}
				}
				else
				{
					s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "需要参数：name(账号),pwd(密码)");
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x000882B8 File Offset: 0x000864B8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
