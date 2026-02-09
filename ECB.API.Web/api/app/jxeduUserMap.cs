using System;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000032 RID: 50
	public class jxeduUserMap : IHttpHandler
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0002E654 File Offset: 0x0002C854
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "map")
				{
					this.UserMap(context);
				}
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002E698 File Offset: 0x0002C898
		private void UserMap(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.Form["userId"];
			string text = context.Request.Form["jxeduUserName"].Trim();
			string text2 = context.Request.Form["jxeduPwd"].Trim();
			Guid.TryParse(input, out empty);
			if (empty != Guid.Empty && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.Model.UserMapping userMapping = this.bll_userMapping.GetModelByUserId(empty, 0);
				if (userMapping == null)
				{
					userMapping = new ECB.API.Model.UserMapping();
					userMapping.UserId = empty;
					userMapping.MapUserId = string.Empty;
					userMapping.MapUserName = text;
					userMapping.MapPassword = text2;
					userMapping.CreateTime = new DateTime?(DateTime.Now);
					this.bll_userMapping.Add(userMapping);
				}
				else if (userMapping.MapUserName != text)
				{
					userMapping.MapUserId = string.Empty;
					userMapping.MapUserName = text;
					userMapping.MapPassword = text2;
					this.bll_userMapping.Update(userMapping);
				}
				actionResult.code = true;
			}
			else
			{
				actionResult.msg = "必要参数为空";
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0002E804 File Offset: 0x0002CA04
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000114 RID: 276
		private ECB.API.BLL.UserMapping bll_userMapping = new ECB.API.BLL.UserMapping();
	}
}
