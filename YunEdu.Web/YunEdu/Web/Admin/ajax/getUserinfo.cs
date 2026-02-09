using System;
using System.Web;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000037 RID: 55
	public class getUserinfo : IHttpHandler
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00012770 File Offset: 0x00010970
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GetUserInfo"))
					{
						return;
					}
					this.GetUserInfo(context);
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000127D4 File Offset: 0x000109D4
		private void GetUserInfo(HttpContext context)
		{
			string text = "";
			string text2 = "";
			if (context.Request.Cookies["tokenCookie"] != null)
			{
				text = context.Request.Cookies["tokenCookie"].Value;
			}
			if (context.Request.Cookies["UserCName"] != null)
			{
				text2 = DESEncrypt.Decrypt(context.Request.Cookies["UserCName"].Value);
			}
			context.Response.Write(string.Concat(new string[]
			{
				"{\"token\":\"",
				text,
				"\",\"name\":\"",
				text2,
				"\"}"
			}));
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0001288E File Offset: 0x00010A8E
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400029A RID: 666
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
