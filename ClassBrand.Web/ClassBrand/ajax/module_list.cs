using System;
using System.Data;
using System.Web;
using ClassBrand.BLL;
using JsonHelper;

namespace ClassBrand.Web.ClassBrand.ajax
{
	// Token: 0x0200000E RID: 14
	public class module_list : IHttpHandler
	{
		// Token: 0x06000056 RID: 86 RVA: 0x000075EC File Offset: 0x000057EC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			if (text != null)
			{
				if (!(text == "GetList"))
				{
					if (!(text == "MoveUp"))
					{
						if (!(text == "MoveDown"))
						{
							if (!(text == "Delete"))
							{
								if (text == "GetSelect")
								{
									this.GetSelect(context);
								}
							}
							else
							{
								this.Delete(context);
							}
						}
						else
						{
							this.MoveDown(context);
						}
					}
					else
					{
						this.MoveUp(context);
					}
				}
				else
				{
					this.BindList(context);
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000768C File Offset: 0x0000588C
		private void GetSelect(HttpContext context)
		{
			try
			{
				int num = 0;
				int.TryParse(context.Request.QueryString["ColumnId"], out num);
				string strWhere = string.Format("ColumnId='{0}' and ModuleDepth<=2", num);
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

		// Token: 0x06000058 RID: 88 RVA: 0x0000774C File Offset: 0x0000594C
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = context.Request.QueryString["strWhere"];
				int num = 0;
				int.TryParse(context.Request.QueryString["ColumnId"], out num);
				string strWhere = string.Format("ColumnId='{0}' {1}", num, arg);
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

		// Token: 0x06000059 RID: 89 RVA: 0x00007824 File Offset: 0x00005A24
		private void MoveUp(HttpContext context)
		{
			try
			{
				int columnId = 0;
				string moduleId = context.Request.Form["ModuleId"];
				int.TryParse(context.Request.Form["ColumnId"], out columnId);
				this.bllModules.MoveUp(columnId, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000078C8 File Offset: 0x00005AC8
		private void MoveDown(HttpContext context)
		{
			try
			{
				int columnId = 0;
				string moduleId = context.Request.Form["ModuleId"];
				int.TryParse(context.Request.Form["ColumnId"], out columnId);
				this.bllModules.MoveDown(columnId, moduleId);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000796C File Offset: 0x00005B6C
		private void Delete(HttpContext context)
		{
			try
			{
				int num = 0;
				string text = context.Request.Form["ModuleId"];
				int.TryParse(context.Request.Form["ColumnId"], out num);
				int recordCount = this.bllModules.GetRecordCount(string.Format("ParentModuleId='{0}' and ColumnId='{1}'", text, num));
				string s;
				if (recordCount > 0)
				{
					s = "含有子节点，不能删除！";
				}
				else if (this.bllModules.Delete(num, text))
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00007A5C File Offset: 0x00005C5C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000A5 RID: 165
		private ecb_Modules bllModules = new ecb_Modules();
	}
}
