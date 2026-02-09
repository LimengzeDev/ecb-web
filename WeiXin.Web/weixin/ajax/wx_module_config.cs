using System;
using System.Data;
using System.Web;
using JsonHelper;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x02000012 RID: 18
	public class wx_module_config : IHttpHandler
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000065E0 File Offset: 0x000047E0
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "GetList")
				{
					this.GetList(context);
					return;
				}
				if (a == "FreeModule")
				{
					this.FreeModule(context);
					return;
				}
				if (!(a == "UnFreeModule"))
				{
					return;
				}
				this.UnFreeModule(context);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006648 File Offset: 0x00004848
		private void GetList(HttpContext context)
		{
			try
			{
				Guid appId = Guid.Parse(context.Request.QueryString["AppId"]);
				int columnId = int.Parse(context.Request.QueryString["ColumnId"]);
				string text = context.Request.QueryString["ModulePath"];
				string[] array = text.Split(new char[]
				{
					'|'
				});
				DataSet list = this.bllModuleConfig.GetList(appId, columnId, array[0]);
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

		// Token: 0x06000068 RID: 104 RVA: 0x00006730 File Offset: 0x00004930
		private void FreeModule(HttpContext context)
		{
			try
			{
				Guid appId = Guid.Parse(context.Request.QueryString["AppId"]);
				int num = int.Parse(context.Request.QueryString["ColumnId"]);
				string moduleId = context.Request.QueryString["ModuleId"];
				WeiXin.Model.wx_module_config wx_module_config = this.bllModuleConfig.GetModel(appId, num, moduleId);
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(num);
				bool flag;
				if (wx_module_config == null)
				{
					wx_module_config = new WeiXin.Model.wx_module_config();
					wx_module_config.AppId = appId;
					wx_module_config.ColumnId = model.ColumnID;
					wx_module_config.ColumnPath = model.ColumnPath;
					wx_module_config.IsFree = true;
					wx_module_config.ModuleId = moduleId;
					flag = this.bllModuleConfig.Add(wx_module_config);
				}
				else
				{
					wx_module_config.IsFree = true;
					flag = this.bllModuleConfig.Update(wx_module_config);
				}
				context.Response.Write(flag.ToString().ToLower());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006850 File Offset: 0x00004A50
		private void UnFreeModule(HttpContext context)
		{
			bool flag = false;
			try
			{
				Guid appId = Guid.Parse(context.Request.QueryString["AppId"]);
				int num = int.Parse(context.Request.QueryString["ColumnId"]);
				string moduleId = context.Request.QueryString["ModuleId"];
				WeiXin.Model.wx_module_config model = this.bllModuleConfig.GetModel(appId, num, moduleId);
				this.bllArea.GetModel(num);
				if (model != null)
				{
					model.IsFree = false;
					flag = this.bllModuleConfig.Update(model);
				}
				context.Response.Write(flag.ToString().ToLower());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00006924 File Offset: 0x00004B24
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000092 RID: 146
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000093 RID: 147
		private WeiXin.BLL.aspnet_Modules_m bllModules = new WeiXin.BLL.aspnet_Modules_m();

		// Token: 0x04000094 RID: 148
		private WeiXin.BLL.wx_module_config bllModuleConfig = new WeiXin.BLL.wx_module_config();

		// Token: 0x04000095 RID: 149
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();
	}
}
