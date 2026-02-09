using System;
using System.Web;
using Newtonsoft.Json;
using WJDC.Model;

namespace WJDC.Web.WJDC.ajax
{
	// Token: 0x02000002 RID: 2
	public class getWJDC_Surveys : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			WJDC_RangeUsers wjdc_RangeUsers = new WJDC_RangeUsers();
			int num = Convert.ToInt32(context.Request.Form["ID"]);
			if (num == 1)
			{
				wjdc_RangeUsers.UserId = default(Guid);
			}
			string s = JsonConvert.SerializeObject(wjdc_RangeUsers);
			context.Response.Write(s);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000002B4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
