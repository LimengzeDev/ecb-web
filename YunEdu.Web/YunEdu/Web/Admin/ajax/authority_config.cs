using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.SessionState;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BA RID: 186
	public class authority_config : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00066464 File Offset: 0x00064664
		public void ProcessRequest(HttpContext context)
		{
			string key;
			switch (key = context.Request.QueryString["Action"])
			{
			case "GetModuleListNew":
				this.GetModuleListNew(context);
				return;
			case "GetModuleList":
				this.GetModuleList(context);
				return;
			case "GetWelcomeList":
				this.GetWelcomeList(context);
				return;
			case "GetMobileList":
				this.GetMobileList(context);
				return;
			case "SaveAuthorityConfig":
				this.SaveAuthorityConfig(context);
				return;
			case "GetAuthority":
				this.GetAuthority(context);
				return;
			case "GetMenuByAuthority":
				this.GetMenuByAuthority(context);
				return;
			case "GetAppMenuByAuthority":
				this.GetAppMenuByAuthority(context);
				return;
			case "GetSchoolWelcomeAuthority":
				this.GetSchoolWelcomeAuthority(context);
				return;
			case "SaveSchoolWelcomeAuthority":
				this.SaveSchoolWelcomeAuthority(context);
				return;
			case "GetUserAppAuthority":
				this.GetUserAppAuthority(context);
				return;
			case "SaveUserAppAuthority":
				this.SaveUserAppAuthority(context);
				return;
			case "GetArea":
				this.GetArea(context);
				return;
			case "AddAuthority":
				this.AddAuthority(context);
				return;
			case "CancelAuthority":
				this.CancelAuthority(context);
				break;

				return;
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00066630 File Offset: 0x00064830
		private void GetArea(HttpContext context)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			string arg = context.Request.QueryString["ParentID"];
			string arg2 = context.Request.QueryString["ColumnDepth"];
			DataSet list = bm_Areas.GetList(0, string.Format(" IsDelete=0 and IsSub=0 and ParentID={0} and ColumnDepth={1} ", arg, arg2), "ColumnOrder");
			if (list != null && list.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(list.Tables[0], "dt"));
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000666BC File Offset: 0x000648BC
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

		// Token: 0x060004F1 RID: 1265 RVA: 0x000667B4 File Offset: 0x000649B4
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

		// Token: 0x060004F2 RID: 1266 RVA: 0x00066A70 File Offset: 0x00064C70
		private void GetWelcomeList(HttpContext context)
		{
			string text = context.Request.QueryString["Type"];
			int.Parse(context.Request.QueryString["ColumnId"]);
			string arg = context.Request.QueryString["ColumnPath"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ModuleType>1 ");
			YunEdu.BLL.aspnet_Welcome aspnet_Welcome = new YunEdu.BLL.aspnet_Welcome();
			DataSet moduleTree = aspnet_Welcome.GetModuleTree(stringBuilder.ToString(), 0);
			if (moduleTree != null && moduleTree.Tables.Count > 0)
			{
				DataTable dataTable = moduleTree.Tables[0];
				string text2 = "";
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=2 and ( '|{0}|'  like  '|'+ColumnPath+'|%' or ColumnId=0 ) ", arg);
				text2 += Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dtWelcome");
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=3 and ('|{0}|'  like '|'+ColumnPath+'|%' or ColumnId=0 ) ", arg);
				text2 += Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dtWelcomeSchool");
				context.Response.Write(text2.Replace("}{", ","));
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00066BA0 File Offset: 0x00064DA0
		private void GetMobileList(HttpContext context)
		{
			string text = context.Request.QueryString["Type"];
			int.Parse(context.Request.QueryString["ColumnId"]);
			string arg = context.Request.QueryString["ColumnPath"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ModuleType=4 ");
			YunEdu.BLL.aspnet_Welcome aspnet_Welcome = new YunEdu.BLL.aspnet_Welcome();
			DataSet moduleTree = aspnet_Welcome.GetModuleTree(stringBuilder.ToString(), 0);
			if (moduleTree != null && moduleTree.Tables.Count > 0)
			{
				DataTable dataTable = moduleTree.Tables[0];
				string text2 = "";
				dataTable.DefaultView.RowFilter = string.Format("ModuleType=4 and ('|{0}|'  like '|'+ColumnPath+'|%' or ColumnId=0 ) ", arg);
				text2 += Json.DataTableToJSON(dataTable.DefaultView.ToTable(), "dtMobileList");
				context.Response.Write(text2.Replace("}{", ","));
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00066C94 File Offset: 0x00064E94
		private string GetRoleAuthorityByUser(string userId)
		{
			string result = "";
			string text = "";
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			string strWhere = string.Format("RoleId in (select RoleId from aspnet_UsersInRoles where UserId='{0}')", userId);
			DataSet list = aspnet_RolesAuthority.GetList(strWhere);
			if (list != null && list.Tables.Count > 0)
			{
				DataTable dataTable = list.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["ModuleStr"].ToString()))
					{
						text += dataRow["ModuleStr"].ToString();
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00066D80 File Offset: 0x00064F80
		private void GetAuthority(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			Guid guid = new Guid(context.Request.QueryString["RoleId"]);
			int columnId = int.Parse(context.Request.QueryString["ColumnId"]);
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
			if (!(a == "role"))
			{
				if (a == "user")
				{
					YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
					YunEdu.Model.aspnet_UsersAuthority aspnet_UsersAuthority2 = new YunEdu.Model.aspnet_UsersAuthority();
					if (aspnet_UsersAuthority.Exists(guid))
					{
						aspnet_UsersAuthority2 = aspnet_UsersAuthority.GetModel(guid);
						if (aspnet_UsersAuthority2 != null)
						{
							context.Response.Write(aspnet_UsersAuthority2.ModuleStr);
							return;
						}
						context.Response.Write("");
						return;
					}
					else
					{
						string columnPath = context.Request.QueryString["ColumnPath"];
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid, columnPath, 3);
						context.Response.Write(roleAuthorityByUser);
					}
				}
				return;
			}
			aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(guid, columnId);
			if (aspnet_RolesAuthority2 != null)
			{
				context.Response.Write(string.Format("{{\"dt\":\"{0}\",\"dtWelcome\":\"{1}\",\"dtWelcomeSchool\":\"{2}\",\"dtMobile\":\"{3}\"}}", new object[]
				{
					aspnet_RolesAuthority2.AppStr + aspnet_RolesAuthority2.ModuleStr,
					aspnet_RolesAuthority2.ModuleStrWelcome,
					aspnet_RolesAuthority2.ModuleStrWelcomeSchool,
					aspnet_RolesAuthority2.MobileStr
				}));
				return;
			}
			context.Response.Write("");
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00066EF4 File Offset: 0x000650F4
		private void SaveAuthorityConfig(HttpContext context)
		{
			string a = context.Request.Form["Type"];
			string appStr = context.Request.Form["AppStr"];
			string text = context.Request.Form["ModuleStr"];
			string moduleStrWelcome = context.Request.Form["ModuleStrWelcome"];
			string moduleStrWelcomeSchool = context.Request.Form["ModuleStrWelcomeSchool"];
			string mobileStr = context.Request.Form["ModuleStrMobile"];
			Guid roleId = new Guid(context.Request.Form["RoleId"]);
			Guid empty = Guid.Empty;
			int columnId = 0;
			if (!string.IsNullOrEmpty(context.Request.Form["ColumnId"]))
			{
				columnId = int.Parse(context.Request.Form["ColumnId"]);
			}
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else
			{
				try
				{
					new YunEdu.BLL.aspnet_UsersAuthority();
					new YunEdu.Model.aspnet_UsersAuthority();
					if (a == "role")
					{
						YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
						YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
						aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, columnId);
						text.Split(new char[]
						{
							'|'
						});
						if (aspnet_RolesAuthority2 != null)
						{
							string moduleStr = aspnet_RolesAuthority2.ModuleStr;
						}
						else
						{
							aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
						}
						aspnet_RolesAuthority2.AppId = empty;
						aspnet_RolesAuthority2.RoleId = roleId;
						aspnet_RolesAuthority2.ModuleStr = text;
						aspnet_RolesAuthority2.AppStr = appStr;
						aspnet_RolesAuthority2.ModuleStrWelcome = moduleStrWelcome;
						aspnet_RolesAuthority2.ModuleStrWelcomeSchool = moduleStrWelcomeSchool;
						aspnet_RolesAuthority2.MobileStr = mobileStr;
						aspnet_RolesAuthority2.LastEditDate = new DateTime?(DateTime.Now);
						aspnet_RolesAuthority2.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(roleId, columnId);
						if (model != null)
						{
							aspnet_RolesAuthority2.ColumnID = model.ColumnID;
							aspnet_RolesAuthority2.ColumnDepth = model.ColumnDepth;
							aspnet_RolesAuthority2.ColumnPath = model.ColumnPath;
						}
						else
						{
							new Exception("角色不存在！");
						}
						if (aspnet_RolesAuthority.Update(aspnet_RolesAuthority2))
						{
						}
					}
					else
					{
						a == "user";
					}
				}
				catch (Exception ex)
				{
					s = "保存失败：" + ex.Message;
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00067194 File Offset: 0x00065394
		private void AddAuthority(HttpContext context)
		{
			string text = context.Request.Form["Type"];
			string[] array = context.Request.Form["AppStr"].Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = context.Request.Form["ModuleStr"].Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			Guid roleId = Guid.Empty;
			string[] array3 = context.Request.Form["RoleIds"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array4 = context.Request.Form["ColumnIds"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else
			{
				try
				{
					YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
					for (int i = 0; i < array3.Length; i++)
					{
						roleId = new Guid(array3[i]);
						int columnId = int.Parse(array4[i]);
						YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, columnId);
						string text2;
						string text3;
						if (aspnet_RolesAuthority2 != null)
						{
							text2 = aspnet_RolesAuthority2.AppStr;
							text3 = aspnet_RolesAuthority2.ModuleStr;
							if (array2.Length > 0)
							{
								for (int j = 0; j < array2.Length; j++)
								{
									text3 = text3.Replace(string.Format("|{0}|", array2[j]), "|");
								}
								text3 += context.Request.Form["ModuleStr"];
								text3 = text3.Replace("||", "|");
							}
							if (array.Length > 0)
							{
								for (int k = 0; k < array.Length; k++)
								{
									text2 = text2.Replace(string.Format("|{0}|", array[k]), "|");
								}
								text2 += context.Request.Form["AppStr"];
								text2 = text2.Replace("||", "|");
							}
						}
						else
						{
							text2 = context.Request.Form["AppStr"];
							text3 = context.Request.Form["ModuleStr"];
							aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
						}
						aspnet_RolesAuthority2.AppId = Guid.Empty;
						aspnet_RolesAuthority2.RoleId = roleId;
						aspnet_RolesAuthority2.AppStr = text2;
						aspnet_RolesAuthority2.ModuleStr = text3;
						aspnet_RolesAuthority2.LastEditDate = new DateTime?(DateTime.Now);
						aspnet_RolesAuthority2.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(roleId, columnId);
						if (model != null)
						{
							aspnet_RolesAuthority2.ColumnID = model.ColumnID;
							aspnet_RolesAuthority2.ColumnDepth = model.ColumnDepth;
							aspnet_RolesAuthority2.ColumnPath = model.ColumnPath;
						}
						aspnet_RolesAuthority.Update(aspnet_RolesAuthority2);
					}
				}
				catch (Exception ex)
				{
					s = "保存失败：" + ex.Message;
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000674F8 File Offset: 0x000656F8
		private void CancelAuthority(HttpContext context)
		{
			string text = context.Request.Form["Type"];
			string[] array = context.Request.Form["AppStr"].Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = context.Request.Form["ModuleStr"].Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			Guid roleId = Guid.Empty;
			string[] array3 = context.Request.Form["RoleIds"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array4 = context.Request.Form["ColumnIds"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else
			{
				try
				{
					YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
					for (int i = 0; i < array3.Length; i++)
					{
						roleId = new Guid(array3[i]);
						int columnId = int.Parse(array4[i]);
						YunEdu.Model.aspnet_RolesAuthority model = aspnet_RolesAuthority.GetModel(roleId, columnId);
						if (model != null)
						{
							string text2 = model.AppStr;
							string text3 = model.ModuleStr;
							if (array2.Length > 0)
							{
								for (int j = 0; j < array2.Length; j++)
								{
									text3 = text3.Replace(string.Format("|{0}|", array2[j]), "|");
								}
							}
							if (array.Length > 0)
							{
								for (int k = 0; k < array.Length; k++)
								{
									if (!text3.Contains("|" + array[k]))
									{
										text2 = text2.Replace(string.Format("|{0}|", array[k]), "|");
									}
								}
							}
							model.AppStr = text2;
							model.ModuleStr = text3;
							model.LastEditDate = new DateTime?(DateTime.Now);
							model.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
							YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
							YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(roleId, columnId);
							if (model2 != null)
							{
								model.ColumnID = model2.ColumnID;
								model.ColumnDepth = model2.ColumnDepth;
								model.ColumnPath = model2.ColumnPath;
							}
							aspnet_RolesAuthority.Update(model);
						}
					}
				}
				catch (Exception ex)
				{
					s = "保存失败：" + ex.Message;
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000677C4 File Offset: 0x000659C4
		private void GetSchoolWelcomeAuthority(HttpContext context)
		{
			string text = context.Request.QueryString["SchoolColumnId"];
			string arg = context.Request.QueryString["UserSchoolWelcomeAuthority"];
			string arg2 = context.Request.QueryString["AllSchoolWelcomeAuthority"];
			YunEdu.BLL.aspnet_Welcome aspnet_Welcome = new YunEdu.BLL.aspnet_Welcome();
			DataSet list = aspnet_Welcome.GetList(string.Format(" ModuleType={0} and  charindex(convert(varchar(50),'|'+ModuleId +'|'),'{1}')>0 and  charindex(convert(varchar(50),'|'+ModuleId +'|'),'{2}')<=0 ", 3, arg2, arg));
			if (list != null && list.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(list.Tables[0], "dt"));
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00067864 File Offset: 0x00065A64
		private void SaveSchoolWelcomeAuthority(HttpContext context)
		{
			string s = string.Format("{{\"code\":\"1\",\"msg\":\"{0}\"}}", "保存成功！");
			try
			{
				Guid userId = new Guid(context.Request.Form["UserId"]);
				int columnId = int.Parse(context.Request.Form["SchoolColumnId"]);
				string columnPath = context.Request.Form["SchoolColumnPath"];
				string text = context.Request.Form["UserSchoolWelcomeAuthority"];
				text = text.Replace("||", "|");
				YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
				YunEdu.Model.aspnet_UsersAuthority model = aspnet_UsersAuthority.GetModel(userId);
				if (model != null)
				{
					model.WelcomeSchoolMenu = text;
					model.LastEditDate = new DateTime?(DateTime.Now);
					model.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
					if (!aspnet_UsersAuthority.Update(model))
					{
						s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "保存失败！");
					}
				}
				else if (!aspnet_UsersAuthority.Add(new YunEdu.Model.aspnet_UsersAuthority
				{
					AppId = Guid.Empty,
					UserId = userId,
					ColumnId = columnId,
					ColumnPath = columnPath,
					WelcomeSchoolMenu = text,
					LastEditDate = new DateTime?(DateTime.Now),
					LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value))
				}))
				{
					s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "保存失败！");
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00067A5C File Offset: 0x00065C5C
		private void GetUserAppAuthority(HttpContext context)
		{
			string text = context.Request.QueryString["SchoolColumnId"];
			string arg = context.Request.QueryString["UserSchoolWelcomeAuthority"];
			string arg2 = context.Request.QueryString["AllSchoolWelcomeAuthority"];
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			DataSet list = aspnet_Applications.GetList(string.Format(" IsEnable=1 and charindex(convert(varchar(50),'|'+AppCode +'|'),'{0}')>0 and  charindex(convert(varchar(50),'|'+AppCode +'|'),'{1}')<=0 ", arg2, arg));
			if (list != null && list.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(list.Tables[0], "dt"));
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00067AF8 File Offset: 0x00065CF8
		private void SaveUserAppAuthority(HttpContext context)
		{
			string s = string.Format("{{\"code\":\"1\",\"msg\":\"{0}\"}}", "保存成功！");
			try
			{
				Guid guid = new Guid(context.Request.Form["UserId"]);
				int columnId = int.Parse(context.Request.Form["SchoolColumnId"]);
				string columnPath = context.Request.Form["SchoolColumnPath"];
				string text = context.Request.Form["UserAppAuthority"];
				text = text.Replace("||", "|");
				YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
				YunEdu.Model.aspnet_UsersAuthority model = aspnet_UsersAuthority.GetModel(guid);
				if (model != null)
				{
					model.AppStr = text;
					model.LastEditDate = new DateTime?(DateTime.Now);
					model.LastEditBy = guid;
					if (!aspnet_UsersAuthority.Update(model))
					{
						s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "保存失败！");
					}
				}
				else if (!aspnet_UsersAuthority.Add(new YunEdu.Model.aspnet_UsersAuthority
				{
					AppId = Guid.Empty,
					UserId = guid,
					ColumnId = columnId,
					ColumnPath = columnPath,
					AppStr = text,
					LastEditDate = new DateTime?(DateTime.Now),
					LastEditBy = guid
				}))
				{
					s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", "保存失败！");
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00067CA4 File Offset: 0x00065EA4
		private void GetMenuByAuthority(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			if (context.Request.Cookies["UserId"] == null)
			{
				return;
			}
			new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
			new YunEdu.BLL.aspnet_RolesAuthority();
			new YunEdu.BLL.aspnet_UsersAuthority();
			YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
			string arg = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
			string strWhere;
			if (string.IsNullOrWhiteSpace(context.Request.QueryString["AppId"]))
			{
				strWhere = string.Format(" ModuleType={1} and IsShow=1 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", arg, 1);
			}
			else
			{
				Guid guid = new Guid(context.Request.QueryString["AppId"]);
				strWhere = string.Format(" AppId='{2}' and ModuleType={1} and IsShow=1 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", arg, 1, guid);
			}
			DataSet listNew = aspnet_Modules.GetListNew(0, strWhere, "SortId");
			if (listNew != null && listNew.Tables.Count > 0)
			{
				string text = "09";
				string arg2 = DESEncrypt.Encrypt(text);
				stringBuilder4.Clear();
				stringBuilder.Append("[");
				DataTable dataTable = listNew.Tables[0];
				dataTable.DefaultView.RowFilter = "ModuleDepth=1";
				DataTable dataTable2 = dataTable.DefaultView.ToTable();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder3.Clear();
					stringBuilder4.AppendFormat("{{ 'id': '{0}','text':'功能引导', 'homePage':'/admin/help/help.aspx?MenuId={1}&ModuleId={0}', 'menu': [", dataRow["ModuleId"].ToString(), arg2);
					dataTable.DefaultView.RowFilter = string.Format(" IsShow=1 and ModuleDepth=2 and ParentModuleId='{0}'", dataRow["ModuleId"].ToString());
					DataTable dataTable3 = dataTable.DefaultView.ToTable();
					foreach (object obj2 in dataTable3.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder2.Clear();
						stringBuilder3.AppendFormat("{{ 'text': '{0}', 'items': [", dataRow2["ModuleName"].ToString());
						dataTable.DefaultView.RowFilter = string.Format(" IsShow=1 and ModuleDepth=3 and ParentModuleId='{0}'", dataRow2["ModuleId"].ToString());
						DataTable dataTable4 = dataTable.DefaultView.ToTable();
						foreach (object obj3 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string arg3 = DESEncrypt.Encrypt(dataRow3["ModuleId"].ToString());
							string arg4;
							if (dataRow3["ModuleUrl"].ToString().Contains("?"))
							{
								arg4 = string.Format("{0}&MenuId={1}", dataRow3["ModuleUrl"].ToString(), arg3);
							}
							else
							{
								arg4 = string.Format("{0}?MenuId={1}", dataRow3["ModuleUrl"].ToString(), arg3);
							}
							stringBuilder2.AppendFormat("\r\n{{ 'id': '{0}', 'text': '{1}', 'href': '{2}' }},", dataRow3["ModuleId"].ToString(), dataRow3["ModuleName"].ToString(), arg4);
						}
						stringBuilder3.AppendLine(stringBuilder2.ToString().TrimEnd(new char[]
						{
							','
						}));
						stringBuilder3.Append("]},");
					}
					stringBuilder4.AppendLine(stringBuilder3.ToString().TrimEnd(new char[]
					{
						','
					}));
					stringBuilder4.Append("]},");
				}
				stringBuilder.AppendLine(stringBuilder4.ToString().TrimEnd(new char[]
				{
					','
				}));
				stringBuilder.Append("];");
				context.Response.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00068148 File Offset: 0x00066348
		private void GetAppMenuByAuthority(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			if (context.Request.Cookies["UserId"] == null)
			{
				return;
			}
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			YunEdu.Model.aspnet_Applications aspnet_Applications2 = new YunEdu.Model.aspnet_Applications();
			new YunEdu.BLL.aspnet_RolesAuthority();
			new YunEdu.BLL.aspnet_UsersAuthority();
			YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
			new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
			string text = context.Request.QueryString["AppId"];
			Guid guid = new Guid(DESEncrypt.Decrypt(text));
			string arg = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
			aspnet_Applications2 = aspnet_Applications.GetModel(guid);
			string strWhere = string.Format(" AppId='{2}' and ModuleType={1} and IsShow=1 and IsButton=0 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", arg, 1, guid);
			DataSet list = aspnet_Modules.GetList(0, strWhere, "SortId");
			if (list != null && list.Tables.Count > 0)
			{
				string text2 = "09";
				string arg2 = DESEncrypt.Encrypt(text2);
				stringBuilder4.Clear();
				stringBuilder.AppendFormat("[{{ 'id': '{0}','text':'功能说明','collapsed':false, 'homePage':'/admin/help/helpIndex.aspx?MenuId={1}&AppId={2}&ModuleId={0}', 'menu': [", aspnet_Applications2.AppCode, arg2, text);
				DataTable dataTable = list.Tables[0];
				dataTable.DefaultView.RowFilter = "ModuleDepth=1 ";
				DataTable dataTable2 = dataTable.DefaultView.ToTable();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder3.Clear();
					if (dataTable2.Rows.IndexOf(dataRow) == 0)
					{
						stringBuilder4.AppendFormat("{{'text': '{0}', 'items': [", dataRow["ModuleName"].ToString());
					}
					else
					{
						stringBuilder4.AppendFormat("{{'text': '{0}', 'collapsed':true,'items': [", dataRow["ModuleName"].ToString());
					}
					dataTable.DefaultView.RowFilter = string.Format("  ModuleDepth=2 and ParentModuleId='{0}'", dataRow["ModuleId"].ToString());
					DataTable dataTable3 = dataTable.DefaultView.ToTable();
					foreach (object obj2 in dataTable3.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder2.Clear();
						string arg3 = DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString());
						string arg4;
						if (dataRow2["ModuleUrl"].ToString().Contains("?"))
						{
							arg4 = string.Format("{0}&MenuId={1}", dataRow2["ModuleUrl"].ToString(), arg3);
						}
						else
						{
							arg4 = string.Format("{0}?MenuId={1}", dataRow2["ModuleUrl"].ToString(), arg3);
						}
						stringBuilder3.AppendFormat("\r\n{{'id': '{0}', 'text': '{1}', 'href': '{2}' }},", dataRow2["ModuleId"].ToString(), dataRow2["ModuleName"].ToString(), arg4);
					}
					stringBuilder4.AppendLine(stringBuilder3.ToString().TrimEnd(new char[]
					{
						','
					}));
					stringBuilder4.Append("]},");
				}
				stringBuilder.AppendLine(stringBuilder4.ToString().TrimEnd(new char[]
				{
					','
				}));
				stringBuilder.AppendLine("]}");
				stringBuilder.Append("];");
				context.Response.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00068544 File Offset: 0x00066744
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
