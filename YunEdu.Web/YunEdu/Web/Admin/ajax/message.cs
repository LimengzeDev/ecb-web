using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000039 RID: 57
	public class message : IHttpHandler
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00012A10 File Offset: 0x00010C10
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (!(a == "GetMessageCount"))
				{
					return;
				}
				this.GetMessageCount(context);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00012A4C File Offset: 0x00010C4C
		private void GetMessageCount(HttpContext context)
		{
			Guid userId = new Guid(context.Request.QueryString["UserId"]);
			string text = context.Request.QueryString["SchoolColumnId"];
			string columnPath = context.Request.QueryString["SchoolColumnPath"];
			string messageTypeList = context.Request.QueryString["MessageTypes"];
			JC_Message jc_Message = new JC_Message();
			DataSet messageCount = jc_Message.GetMessageCount(userId, messageTypeList, columnPath);
			if (messageCount != null && messageCount.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(messageCount.Tables[0], "dt"));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00012AFD File Offset: 0x00010CFD
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
