using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using WeiXin.BLL;
using WeiXin.Model;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x0200000C RID: 12
	public class WeiXinCommon : IHttpHandler
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00004D34 File Offset: 0x00002F34
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "GetAgent"))
				{
					return;
				}
				this.GetAgent(context);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004D7C File Offset: 0x00002F7C
		private void GetAgent(HttpContext context)
		{
			string g = context.Request.Form["ConfigId"];
			WeiXin.BLL.wx_agent_config wx_agent_config = new WeiXin.BLL.wx_agent_config();
			List<WeiXin.Model.wx_agent_config> value = new List<WeiXin.Model.wx_agent_config>();
			value = wx_agent_config.GetModelList(new Guid(g));
			string s = JsonConvert.SerializeObject(value);
			context.Response.Write(s);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00004DCB File Offset: 0x00002FCB
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
