using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using JsonHelper;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x0200000A RID: 10
	public class authority_config_m : IHttpHandler
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000035D8 File Offset: 0x000017D8
		public void ProcessRequest(HttpContext context)
		{
			string key;
			switch (key = context.Request.QueryString["Action"])
			{
			case "GetModuleList":
				this.GetModuleList(context);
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
			case "GetArea":
				this.GetArea(context);
				return;
			case "AddAuthority":
				this.AddAuthority(context);
				return;
			case "CancelAuthority":
				this.CancelAuthority(context);
				return;
			case "CopyRoleAuthority":
				this.CopyRoleAuthority(context);
				break;

				return;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000036F0 File Offset: 0x000018F0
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

		// Token: 0x06000026 RID: 38 RVA: 0x0000377C File Offset: 0x0000197C
		private void GetModuleList(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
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
				stringBuilder.AppendFormat(" and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", text);
			}
			WeiXin.BLL.aspnet_Modules_m aspnet_Modules_m = new WeiXin.BLL.aspnet_Modules_m();
			DataSet moduleTree = aspnet_Modules_m.GetModuleTree(stringBuilder.ToString());
			if (moduleTree != null && moduleTree.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(moduleTree.Tables[0], "dt"));
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003888 File Offset: 0x00001A88
		private string GetRoleAuthorityByUser(string userId)
		{
			string result = "";
			string text = "";
			WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
			string strWhere = string.Format("RoleId in (select RoleId from aspnet_UsersInRoles where UserId='{0}')", userId);
			DataSet list = aspnet_RolesAuthority_m.GetList(strWhere);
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

		// Token: 0x06000028 RID: 40 RVA: 0x00003974 File Offset: 0x00001B74
		private void GetAuthority(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			Guid roleId = new Guid(context.Request.QueryString["RoleId"]);
			int columnId = int.Parse(context.Request.QueryString["ColumnId"]);
			WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
			WeiXin.Model.aspnet_RolesAuthority_m aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
			if (a == "role")
			{
				aspnet_RolesAuthority_m2 = aspnet_RolesAuthority_m.GetModel(roleId, columnId);
				if (aspnet_RolesAuthority_m2 != null)
				{
					context.Response.Write(aspnet_RolesAuthority_m2.ModuleStr);
					return;
				}
				context.Response.Write("");
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003A1C File Offset: 0x00001C1C
		private void SaveAuthorityConfig(HttpContext context)
		{
			string a = context.Request.Form["Type"];
			string text = context.Request.Form["ModuleStr"];
			Guid roleId = new Guid(context.Request.Form["RoleId"]);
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
					if (a == "role")
					{
						WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
						WeiXin.Model.aspnet_RolesAuthority_m aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
						aspnet_RolesAuthority_m2 = aspnet_RolesAuthority_m.GetModel(roleId, columnId);
						string text2 = "";
						string text3 = "";
						string text4 = "";
						string[] array = text.Split(new char[]
						{
							'|'
						});
						if (aspnet_RolesAuthority_m2 != null)
						{
							text2 = aspnet_RolesAuthority_m2.ModuleStr;
						}
						else
						{
							aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
						}
						if (!string.IsNullOrEmpty(text2))
						{
							if (!string.IsNullOrEmpty(text))
							{
								string[] array2 = text2.Split(new char[]
								{
									'|'
								});
								for (int i = 0; i < array.Length; i++)
								{
									if (array[i] != "" && !text2.Contains(string.Format("|{0}|", array[i])))
									{
										text3 = text3 + array[i] + "|";
									}
								}
								if (text3 != "")
								{
									text3 = "|" + text3;
								}
								for (int j = 0; j < array2.Length; j++)
								{
									if (array2[j] != "" && !text.Contains(string.Format("|{0}|", array2[j])))
									{
										text4 = text4 + array2[j] + "|";
									}
								}
								if (text4 != "")
								{
									text4 = "|" + text4;
								}
							}
						}
						aspnet_RolesAuthority_m2.AppId = Guid.Empty;
						aspnet_RolesAuthority_m2.RoleId = roleId;
						aspnet_RolesAuthority_m2.ModuleStr = text;
						aspnet_RolesAuthority_m2.LastEditDate = new DateTime?(DateTime.Now);
						aspnet_RolesAuthority_m2.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(roleId, columnId);
						if (model != null)
						{
							aspnet_RolesAuthority_m2.ColumnID = model.ColumnID;
							aspnet_RolesAuthority_m2.ColumnDepth = model.ColumnDepth;
							aspnet_RolesAuthority_m2.ColumnPath = model.ColumnPath;
						}
						else
						{
							new Exception("角色不存在！");
						}
						if (aspnet_RolesAuthority_m.Update(aspnet_RolesAuthority_m2))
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003D50 File Offset: 0x00001F50
		private void AddAuthority(HttpContext context)
		{
			string a = context.Request.Form["Type"];
			string[] array = context.Request.Form["ModuleStr"].Split(new char[]
			{
				'|'
			});
			Guid roleId = Guid.Empty;
			Guid appId = new Guid(context.Request.Form["AppId"]);
			string[] array2 = context.Request.Form["RoleIds"].Split(new char[]
			{
				','
			});
			string[] array3 = context.Request.Form["ColumnIds"].Split(new char[]
			{
				','
			});
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else if (array.Length > 0)
			{
				try
				{
					new YunEdu.BLL.aspnet_UsersAuthority();
					new YunEdu.Model.aspnet_UsersAuthority();
					if (a == "role")
					{
						for (int i = 0; i < array2.Length; i++)
						{
							roleId = new Guid(array2[i]);
							int columnId = int.Parse(array3[i]);
							WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
							WeiXin.Model.aspnet_RolesAuthority_m aspnet_RolesAuthority_m2 = aspnet_RolesAuthority_m.GetModel(appId, roleId, columnId);
							string text;
							if (aspnet_RolesAuthority_m2 != null)
							{
								text = aspnet_RolesAuthority_m2.ModuleStr;
								for (int j = 0; j < array.Length; j++)
								{
									text = text.Replace(string.Format("|{0}|", array[j]), "|");
								}
								text += context.Request.Form["ModuleStr"];
								text = text.Replace("||", "|");
							}
							else
							{
								aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
								text = context.Request.Form["ModuleStr"];
							}
							aspnet_RolesAuthority_m2.AppId = appId;
							aspnet_RolesAuthority_m2.RoleId = roleId;
							aspnet_RolesAuthority_m2.ModuleStr = text;
							aspnet_RolesAuthority_m2.LastEditDate = new DateTime?(DateTime.Now);
							aspnet_RolesAuthority_m2.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
							YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
							YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(roleId, columnId);
							if (model != null)
							{
								aspnet_RolesAuthority_m2.ColumnID = model.ColumnID;
								aspnet_RolesAuthority_m2.ColumnDepth = model.ColumnDepth;
								aspnet_RolesAuthority_m2.ColumnPath = model.ColumnPath;
							}
							aspnet_RolesAuthority_m.Update(aspnet_RolesAuthority_m2);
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

		// Token: 0x0600002B RID: 43 RVA: 0x00004024 File Offset: 0x00002224
		private void CancelAuthority(HttpContext context)
		{
			string a = context.Request.Form["Type"];
			string[] array = context.Request.Form["ModuleStr"].Split(new char[]
			{
				'|'
			});
			Guid roleId = Guid.Empty;
			Guid appId = new Guid(context.Request.Form["AppId"]);
			string[] array2 = context.Request.Form["RoleIds"].Split(new char[]
			{
				','
			});
			string[] array3 = context.Request.Form["ColumnIds"].Split(new char[]
			{
				','
			});
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else if (array.Length > 0)
			{
				try
				{
					new YunEdu.BLL.aspnet_UsersAuthority();
					new YunEdu.Model.aspnet_UsersAuthority();
					if (a == "role")
					{
						for (int i = 0; i < array2.Length; i++)
						{
							roleId = new Guid(array2[i]);
							int columnId = int.Parse(array3[i]);
							WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
							WeiXin.Model.aspnet_RolesAuthority_m model = aspnet_RolesAuthority_m.GetModel(appId, roleId, columnId);
							if (model != null)
							{
								string text = model.ModuleStr;
								for (int j = 0; j < array.Length; j++)
								{
									text = text.Replace(string.Format("|{0}|", array[j]), "|");
								}
								model.ModuleStr = text;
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
								aspnet_RolesAuthority_m.Update(model);
							}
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

		// Token: 0x0600002C RID: 44 RVA: 0x00004294 File Offset: 0x00002494
		private void CopyRoleAuthority(HttpContext context)
		{
			string s = "保存成功！";
			try
			{
				Guid roleId = new Guid(context.Request.Form["RoleId"]);
				int columnId = int.Parse(context.Request.Form["ColumnId"]);
				string[] array = context.Request.Form["Roles"].Split(new char[]
				{
					'*'
				});
				string text = context.Request.Form["SearchRoleLevel"];
				string a = context.Request.Form["Type"];
				if (context.Request.Cookies["UserId"] == null)
				{
					throw new Exception("登录超时，请重新登录！");
				}
				foreach (string text2 in array)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						string[] array3 = text2.Split(new char[]
						{
							'@'
						});
						Guid roleId2 = new Guid(array3[0]);
						int num = int.Parse(array3[1]);
						string columnPath = array3[2];
						int columnDepth = int.Parse(array3[3]);
						Guid lastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
						if (a == "role")
						{
							WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
							WeiXin.Model.aspnet_RolesAuthority_m aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
							aspnet_RolesAuthority_m2 = aspnet_RolesAuthority_m.GetModel(roleId, columnId);
							if (aspnet_RolesAuthority_m2 == null)
							{
								throw new Exception("被复制的角色没有配置权限！");
							}
							string moduleStr = aspnet_RolesAuthority_m2.ModuleStr;
							moduleStr.Split(new char[]
							{
								'|'
							});
							aspnet_RolesAuthority_m2 = aspnet_RolesAuthority_m.GetModel(roleId2, num);
							if (aspnet_RolesAuthority_m2 == null)
							{
								aspnet_RolesAuthority_m2 = new WeiXin.Model.aspnet_RolesAuthority_m();
							}
							string moduleStr2 = moduleStr;
							aspnet_RolesAuthority_m2.AppId = Guid.Empty;
							aspnet_RolesAuthority_m2.RoleId = roleId2;
							aspnet_RolesAuthority_m2.ModuleStr = moduleStr2;
							aspnet_RolesAuthority_m2.LastEditDate = new DateTime?(DateTime.Now);
							aspnet_RolesAuthority_m2.LastEditBy = lastEditBy;
							aspnet_RolesAuthority_m2.ColumnID = num;
							aspnet_RolesAuthority_m2.ColumnDepth = columnDepth;
							aspnet_RolesAuthority_m2.ColumnPath = columnPath;
							if (aspnet_RolesAuthority_m.Update(aspnet_RolesAuthority_m2))
							{
								s = "复制成功！";
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				s = "保存失败：" + ex.Message;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004518 File Offset: 0x00002718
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
			new WeiXin.BLL.aspnet_RolesAuthority_m();
			new YunEdu.BLL.aspnet_UsersAuthority();
			WeiXin.BLL.aspnet_Modules_m aspnet_Modules_m = new WeiXin.BLL.aspnet_Modules_m();
			new YunEdu.BLL.JC_Helps();
			Guid guid = new Guid(context.Request.QueryString["AppId"]);
			string arg = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
			string strWhere = string.Format(" AppId='{2}' and ModuleType={1} and IsShow=1 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", arg, 1, guid);
			DataSet list = aspnet_Modules_m.GetList(0, strWhere, "SortId");
			if (list != null && list.Tables.Count > 0)
			{
				string arg2 = DESEncrypt.Encrypt("09");
				stringBuilder4.Clear();
				stringBuilder.Append("[");
				DataTable dataTable = list.Tables[0];
				dataTable.DefaultView.RowFilter = "ModuleDepth=1";
				DataTable dataTable2 = dataTable.DefaultView.ToTable();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder3.Clear();
					stringBuilder4.AppendFormat("{{ 'id': '{0}', 'homePage':'/admin/help/help.aspx?MenuId={1}&ModuleId={0}', 'menu': [", dataRow["ModuleId"].ToString(), arg2);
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

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000498C File Offset: 0x00002B8C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
