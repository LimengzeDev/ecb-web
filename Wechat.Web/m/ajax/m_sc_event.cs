using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using SC.BLL;
using SC.Model;
using YunEdu.Authority;

namespace Wechat.Web.m.ajax
{
	// Token: 0x0200003F RID: 63
	public class m_sc_event : IHttpHandler
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0001F7FC File Offset: 0x0001D9FC
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				this.ac = new AdminCommonJC();
				context.Response.ContentType = "application/json";
				string text = context.Request.QueryString["action"];
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "getEventDetail")
						{
							this.getEventDetail(context);
						}
					}
				}
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"resault\":\"1\"}");
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001F894 File Offset: 0x0001DA94
		private void getEventDetail(HttpContext context)
		{
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_sc_event = this.bll_sc_event.GetModel(new Guid(text));
				if (this.model_sc_event != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("RemindTitle", this.model_sc_event.RemindTitle);
					dictionary.Add("SendContents", this.model_sc_event.SendContents);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0001F930 File Offset: 0x0001DB30
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400010B RID: 267
		private AdminCommonJC ac;

		// Token: 0x0400010C RID: 268
		private SC.Model.SC_Event model_sc_event = new SC.Model.SC_Event();

		// Token: 0x0400010D RID: 269
		private SC.BLL.SC_Event bll_sc_event = new SC.BLL.SC_Event();
	}
}
