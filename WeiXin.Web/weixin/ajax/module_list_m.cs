using System;
using System.Data;
using System.Web;
using JsonHelper;
using WeiXin.BLL;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x0200000B RID: 11
	public class module_list_m : IHttpHandler
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004998 File Offset: 0x00002B98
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

		// Token: 0x06000031 RID: 49 RVA: 0x00004A28 File Offset: 0x00002C28
		private void GetSelect(HttpContext context)
		{
			try
			{
				string strWhere = string.Format("ModuleDepth<=2", new object[0]);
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

		// Token: 0x06000032 RID: 50 RVA: 0x00004AC0 File Offset: 0x00002CC0
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = context.Request.QueryString["strWhere"];
				string strWhere = string.Format("{0}", arg);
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

		// Token: 0x06000033 RID: 51 RVA: 0x00004B68 File Offset: 0x00002D68
		private void MoveUp(HttpContext context)
		{
			try
			{
				string moduleId = context.Request.Form["ModuleId"];
				this.bllModules.MoveUp(Guid.Empty, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004BE8 File Offset: 0x00002DE8
		private void MoveDown(HttpContext context)
		{
			try
			{
				string moduleId = context.Request.Form["ModuleId"];
				this.bllModules.MoveDown(Guid.Empty, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004C68 File Offset: 0x00002E68
		private void Delete(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["ModuleId"];
				int recordCount = this.bllModules.GetRecordCount(string.Format("ParentModuleId='{0}'", text, Guid.Empty));
				string s;
				if (recordCount > 0)
				{
					s = "含有子节点，不能删除！";
				}
				else if (this.bllModules.Delete(Guid.Empty, text))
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00004D1C File Offset: 0x00002F1C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400007F RID: 127
		private aspnet_Modules_m bllModules = new aspnet_Modules_m();
	}
}
