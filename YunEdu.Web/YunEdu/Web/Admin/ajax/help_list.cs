using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200010A RID: 266
	public class help_list : IHttpHandler
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x000984A0 File Offset: 0x000966A0
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "GetList")
				{
					this.BindList(context);
					return;
				}
				if (!(a == "GetSelect"))
				{
					return;
				}
				this.GetSelect(context);
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000984F0 File Offset: 0x000966F0
		private void GetSelect(HttpContext context)
		{
			try
			{
				string arg = Guid.Empty.ToString();
				string text = context.Request.QueryString["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					arg = text;
				}
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				string strWhere = string.Format("AppId='{0}' and ColumnId={1} and ModuleType=1 and ModuleDepth<=2", arg, num);
				DataSet list = this.bllModules.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x06000713 RID: 1811 RVA: 0x000985FC File Offset: 0x000967FC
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
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				string strWhere = string.Format("AppId='{0}' and ColumnId={2} and ModuleType=1 and IsButton=0 and ModuleDepth<=3  {1}", arg, arg2, num);
				DataSet list = this.bllModules.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00098724 File Offset: 0x00096924
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D6C RID: 3436
		private aspnet_Modules bllModules = new aspnet_Modules();
	}
}
