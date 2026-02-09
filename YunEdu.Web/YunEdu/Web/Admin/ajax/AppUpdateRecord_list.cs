using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002A RID: 42
	public class AppUpdateRecord_list : IHttpHandler
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x0000C8BC File Offset: 0x0000AABC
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

		// Token: 0x060000E7 RID: 231 RVA: 0x0000C8F8 File Offset: 0x0000AAF8
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = Guid.Empty.ToString();
				string arg2 = context.Request.Form["strWhere"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					arg = text;
				}
				string strWhere = string.Format("AppId='{0}'   {1}", arg, arg2);
				DataSet list = this.bll_AppUpdateRecords.GetList(0, strWhere, "UpdateTime desc");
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000259 RID: 601
		private aspnet_AppUpdateRecords bll_AppUpdateRecords = new aspnet_AppUpdateRecords();
	}
}
