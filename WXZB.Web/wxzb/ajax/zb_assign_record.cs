using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;

namespace WXZB.Web.wxzb.ajax
{
	// Token: 0x02000008 RID: 8
	public class zb_assign_record : IHttpHandler
	{
		// Token: 0x06000020 RID: 32 RVA: 0x0000464C File Offset: 0x0000284C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "GetAssignSchools")
				{
					this.GetAssignSchools(context);
				}
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004690 File Offset: 0x00002890
		private void GetAssignSchools(HttpContext context)
		{
			List<string> value = new List<string>();
			BM_Areas bm_Areas = new BM_Areas();
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
			}
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000046E4 File Offset: 0x000028E4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
