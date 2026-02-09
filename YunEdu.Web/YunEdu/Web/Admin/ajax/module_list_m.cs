using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000C0 RID: 192
	public class module_list_m : IHttpHandler
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0006DD60 File Offset: 0x0006BF60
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
				if (a == "MoveUp")
				{
					this.MoveUp(context);
					return;
				}
				if (a == "MoveDown")
				{
					this.MoveDown(context);
					return;
				}
				if (a == "Delete")
				{
					this.Delete(context);
					return;
				}
				if (!(a == "GetSelect"))
				{
					return;
				}
				this.GetSelect(context);
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0006DDF0 File Offset: 0x0006BFF0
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
				string strWhere = string.Format("AppId='{0}' and ModuleDepth<=2", arg);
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

		// Token: 0x0600053F RID: 1343 RVA: 0x0006DEBC File Offset: 0x0006C0BC
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = Guid.Empty.ToString();
				string arg2 = context.Request.QueryString["strWhere"];
				string text = context.Request.QueryString["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					arg = text;
				}
				string strWhere = string.Format("AppId='{0}' {1}", arg, arg2);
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

		// Token: 0x06000540 RID: 1344 RVA: 0x0006DFA0 File Offset: 0x0006C1A0
		private void MoveUp(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string moduleId = context.Request.Form["ModuleId"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					empty = new Guid(text);
				}
				this.bllModules.MoveUp(empty, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0006E048 File Offset: 0x0006C248
		private void MoveDown(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string moduleId = context.Request.Form["ModuleId"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					empty = new Guid(text);
				}
				this.bllModules.MoveDown(empty, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0006E0F0 File Offset: 0x0006C2F0
		private void Delete(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.Form["ModuleId"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				int recordCount = this.bllModules.GetRecordCount(string.Format("ParentModuleId='{0}' and AppId='{1}'", text, empty));
				string s;
				if (recordCount > 0)
				{
					s = "含有子节点，不能删除！";
				}
				else if (this.bllModules.Delete(empty, text))
				{
					s = "1";
				}
				else
				{
					s = "删除失败！";
				}
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0006E1CC File Offset: 0x0006C3CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A83 RID: 2691
		private aspnet_Modules_m bllModules = new aspnet_Modules_m();
	}
}
