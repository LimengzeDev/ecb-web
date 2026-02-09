using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002C RID: 44
	public class aspnet_role_default : IHttpHandler
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.Cookies["UserId"] == null)
			{
				context.Response.Write("登录超时，请重新登录！");
				return;
			}
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (a == "SaveRole")
				{
					this.SaveRole(context);
					return;
				}
				if (a == "CreateSysDefaultRole")
				{
					this.CreateSysDefaultRole(context);
					return;
				}
				if (a == "GetModuleList")
				{
					this.GetModuleList(context);
					return;
				}
				if (a == "GetAuthority")
				{
					this.GetAuthority(context);
					return;
				}
				if (a == "GetModuleListNew")
				{
					this.GetModuleListNew(context);
					return;
				}
				if (!(a == "SaveAuthorityConfig"))
				{
					return;
				}
				this.SaveAuthorityConfig(context);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		private void SaveRole(HttpContext context)
		{
			string s = "";
			try
			{
				YunEdu.BLL.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new YunEdu.BLL.aspnet_RolesAuthorityDefault();
				YunEdu.Model.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault2 = new YunEdu.Model.aspnet_RolesAuthorityDefault();
				int roleDepth = int.Parse(context.Request.Form["ddlAdminRoleLevel"]);
				string text = context.Request.Form["txtRoleName"];
				string description = context.Request.Form["txtDescription"];
				if (Enum.IsDefined(typeof(CodeTable.AdminRoleLevel), text))
				{
					s = "角色标识不能和内置默认角色相同！";
				}
				else if (!aspnet_RolesAuthorityDefault.Exists(text, roleDepth))
				{
					Guid applicationId = Guid.Empty;
					if (context.Request.Form["AppId"] != null)
					{
						applicationId = Guid.Parse(context.Request.Form["AppId"]);
					}
					aspnet_RolesAuthorityDefault2.ApplicationId = applicationId;
					aspnet_RolesAuthorityDefault2.RoleId = Guid.NewGuid();
					aspnet_RolesAuthorityDefault2.RoleName = text;
					aspnet_RolesAuthorityDefault2.LoweredRoleName = text.ToLower();
					aspnet_RolesAuthorityDefault2.Description = description;
					aspnet_RolesAuthorityDefault2.RoleDepth = roleDepth;
					if (aspnet_RolesAuthorityDefault.Add(aspnet_RolesAuthorityDefault2))
					{
						s = "新增默认角色成功！";
					}
				}
				else
				{
					s = "当前角色级别已经存在相同的角色标识！";
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000DD20 File Offset: 0x0000BF20
		private void CreateSysDefaultRole(HttpContext context)
		{
			string s = "";
			try
			{
				YunEdu.BLL.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new YunEdu.BLL.aspnet_RolesAuthorityDefault();
				Guid appId = Guid.Empty;
				if (context.Request.Form["AppId"] != null)
				{
					appId = Guid.Parse(context.Request.Form["AppId"]);
				}
				if (aspnet_RolesAuthorityDefault.CreateSysDefaultRole(appId))
				{
					s = "生成系统内置默认角色成功！";
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		private void GetModuleListNew(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  t.ModuleType <=1 ");
			if (!(a == "user") && a == "role")
			{
				string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
				if (!source.Contains(1.ToString()))
				{
					text = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendFormat(" and ( charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0 )", text);
			}
			YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
			DataSet moduleTreeNew = aspnet_Modules.GetModuleTreeNew(stringBuilder.ToString(), 0);
			context.Response.Write(JsonConvert.SerializeObject(moduleTreeNew));
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		private void GetModuleList(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			Guid guid = new Guid(context.Request.QueryString["AppId"]);
			int num = int.Parse(context.Request.QueryString["ColumnId"]);
			string text = context.Request.QueryString["ColumnPath"];
			string text2 = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("AppId='{0}' ", guid);
			if (a == "user")
			{
				Guid userId = new Guid(context.Request.QueryString["RoleId"]);
				YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
				text2 = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid, userId, text);
			}
			else if (a == "role")
			{
				string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
				if (!source.Contains(1.ToString()))
				{
					text2 = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
					if (int.Parse(source.Min<string>()) < 4)
					{
						stringBuilder.AppendFormat(" and (ColumnId={0} or ColumnId=0) ", num);
					}
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.AppendFormat(" and ((ModuleType=1 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0 ) or ModuleType<>1)", text2);
			}
			YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
			DataSet moduleTree = aspnet_Modules.GetModuleTree(stringBuilder.ToString(), 0);
			if (num == 1)
			{
				num = 0;
			}
			if (moduleTree != null && moduleTree.Tables.Count > 0)
			{
				DataTable dataTable = moduleTree.Tables[0];
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=1 and ('|'+ColumnPath+'|' like '|{0}|%' or ColumnId={1} ) ", text, num);
				if (dataTable.DefaultView.ToTable().Rows.Count <= 0)
				{
					dataTable.DefaultView.RowFilter = string.Format("ModuleType=1 and ('|'+ColumnPath+'|' like '|{0}|%' or ColumnId=0 ) ", text);
				}
				string text3 = Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dt");
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=2 and ('|'+ColumnPath+'|' like '|{0}|%' or ColumnId=0 ) ", text);
				text3 += Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dtWelcome");
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=3 and ('|'+ColumnPath+'|' like '|{0}|%' or ColumnId=0 ) ", text);
				text3 += Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dtWelcomeSchool");
				context.Response.Write(text3.Replace("}{", ","));
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000E16C File Offset: 0x0000C36C
		private void GetAuthority(HttpContext context)
		{
			Guid roleId = new Guid(context.Request.QueryString["RoleId"]);
			YunEdu.BLL.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new YunEdu.BLL.aspnet_RolesAuthorityDefault();
			YunEdu.Model.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault2 = new YunEdu.Model.aspnet_RolesAuthorityDefault();
			aspnet_RolesAuthorityDefault2 = aspnet_RolesAuthorityDefault.GetModel(roleId);
			if (aspnet_RolesAuthorityDefault2 != null)
			{
				context.Response.Write(string.Format("{{\"dt\":\"{0}\",\"dtWelcome\":\"{1}\",\"dtWelcomeSchool\":\"{2}\"}}", aspnet_RolesAuthorityDefault2.AppStr + aspnet_RolesAuthorityDefault2.ModuleStr, aspnet_RolesAuthorityDefault2.ModuleStrWelcome, aspnet_RolesAuthorityDefault2.ModuleStrWelcomeSchool));
				return;
			}
			context.Response.Write("");
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000E1F0 File Offset: 0x0000C3F0
		private void SaveAuthorityConfig(HttpContext context)
		{
			string appStr = context.Request.Form["AppStr"];
			string moduleStr = context.Request.Form["ModuleStr"];
			Guid roleId = new Guid(context.Request.Form["RoleId"]);
			Guid empty = Guid.Empty;
			string s = "保存失败！";
			try
			{
				YunEdu.BLL.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new YunEdu.BLL.aspnet_RolesAuthorityDefault();
				YunEdu.Model.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault2 = new YunEdu.Model.aspnet_RolesAuthorityDefault();
				aspnet_RolesAuthorityDefault2 = aspnet_RolesAuthorityDefault.GetModel(roleId);
				aspnet_RolesAuthorityDefault2.ModuleStr = moduleStr;
				aspnet_RolesAuthorityDefault2.AppStr = appStr;
				if (aspnet_RolesAuthorityDefault.Update(aspnet_RolesAuthorityDefault2))
				{
					s = "保存成功！";
				}
			}
			catch (Exception ex)
			{
				s = "保存失败：" + ex.Message;
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
