using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using WeiXin.BLL;
using WeiXin.Model;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x02000010 RID: 16
	public class WeiXin_Menu : IHttpHandler
	{
		// Token: 0x06000057 RID: 87 RVA: 0x0000575C File Offset: 0x0000395C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "GetModuleDesc"))
				{
					return;
				}
				this.GetModuleDesc(context);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000057A4 File Offset: 0x000039A4
		private void GetModuleDesc(HttpContext context)
		{
			Guid.Parse(context.Request.QueryString["AppId"]);
			string moduleId = context.Request.QueryString["ModuleId"];
			WeiXin.Model.aspnet_Modules_m model = this.bll_modules_m.GetModel(moduleId);
			if (model != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("ModuleName", model.ModuleName);
				dictionary.Add("ModuleUrl", model.ModuleUrl);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000582B File Offset: 0x00003A2B
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008C RID: 140
		private WeiXin.BLL.aspnet_Modules_m bll_modules_m = new WeiXin.BLL.aspnet_Modules_m();
	}
}
