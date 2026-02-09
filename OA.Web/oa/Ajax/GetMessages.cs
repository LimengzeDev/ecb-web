using System;
using System.Text;
using System.Web;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000CA RID: 202
	public class GetMessages : IHttpHandler
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x00058EA0 File Offset: 0x000570A0
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (!(type == "msg"))
				{
					return;
				}
				this.GetMessageTips(context);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00058F00 File Offset: 0x00057100
		private void GetMessageTips(HttpContext context)
		{
			this._strWhere = "(MessageID in (select MessageID from OA_MessageRead where ReadUser='" + this._adminCommon.UserId + "' and IsRead=0))";
			if (this.bllmessage.GetRecordCount(this._strWhere) > 0)
			{
				context.Response.Write("1");
				return;
			}
			context.Response.Write("0");
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00058F62 File Offset: 0x00057162
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009AA RID: 2474
		private OA.BLL.OA_Messages bllmessage = new OA.BLL.OA_Messages();

		// Token: 0x040009AB RID: 2475
		private OA.Model.OA_Messages modelmessage = new OA.Model.OA_Messages();

		// Token: 0x040009AC RID: 2476
		private string _type = "";

		// Token: 0x040009AD RID: 2477
		private string _strWhere = "1=1";

		// Token: 0x040009AE RID: 2478
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009AF RID: 2479
		private AdminCommonJC _adminCommon = new AdminCommonJC();
	}
}
