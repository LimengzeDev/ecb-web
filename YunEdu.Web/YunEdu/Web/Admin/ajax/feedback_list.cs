using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002E RID: 46
	public class feedback_list : IHttpHandler
	{
		// Token: 0x06000102 RID: 258 RVA: 0x0000E5D0 File Offset: 0x0000C7D0
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (!(a == "GetList"))
				{
					return;
				}
				this.BindList(context);
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000E60C File Offset: 0x0000C80C
		private void BindList(HttpContext context)
		{
			try
			{
				string text = Guid.Empty.ToString();
				string text2 = context.Request.Form["strWhere"];
				string text3 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text3))
				{
					text = text3;
				}
				string strWhere;
				if (text == Guid.Empty.ToString())
				{
					strWhere = string.Format("  {0}", text2);
				}
				else
				{
					strWhere = string.Format("AppId='{0}'   {1}", text, text2);
				}
				DataSet list = this.bll_Feedback.GetList(0, strWhere, "PostDate desc");
				DataTable dt = list.Tables[0];
				string s = Json.DataTableToJSON(dt, "tb");
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000E71C File Offset: 0x0000C91C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000261 RID: 609
		private aspnet_Feedback bll_Feedback = new aspnet_Feedback();
	}
}
