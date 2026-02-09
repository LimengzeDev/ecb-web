using System;
using System.Data;
using System.Text;
using System.Web;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;

namespace OA.Web.oa.Handler
{
	// Token: 0x020000F5 RID: 245
	public class authority_config : IHttpHandler
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x00071F8C File Offset: 0x0007018C
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (a == "GetModuleList")
				{
					this.GetModuleList(context);
					return;
				}
				if (a == "SaveAuthorityConfig")
				{
					this.SaveAuthorityConfig(context);
					return;
				}
				if (a == "GetAuthority")
				{
					this.GetAuthority(context);
					return;
				}
				if (!(a == "GetMenuByAuthority"))
				{
					return;
				}
				this.GetMenuByAuthority(context);
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00072008 File Offset: 0x00070208
		private void GetModuleList(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			string userId = context.Request.QueryString["RoleId"];
			string text = new Guid(context.Request.QueryString["AppId"]).ToString();
			string text2 = "";
			StringBuilder stringBuilder = new StringBuilder();
			if (a == "user")
			{
				OA.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new OA.BLL.aspnet_RolesAuthority();
				text2 = aspnet_RolesAuthority.GetRoleAuthorityByUser(text, userId);
			}
			else if (a == "role")
			{
				string text3 = DESEncrypt.Decrypt(context.Request.Cookies["RolesName"].Value);
				if (!text3.Contains("admin"))
				{
					text2 = DESEncrypt.Decrypt(context.Session["AuthorityStr"].ToString());
				}
			}
			stringBuilder.AppendFormat("AppId='{0}'", text);
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.AppendFormat(" and charindex('|'+ModuleId+'|','{0}')>0", text2);
			}
			OA.BLL.aspnet_Modules aspnet_Modules = new OA.BLL.aspnet_Modules();
			DataSet moduleTree = aspnet_Modules.GetModuleTree(stringBuilder.ToString());
			if (moduleTree != null && moduleTree.Tables.Count > 0)
			{
				context.Response.Write(Json.DataTableToJSON(moduleTree.Tables[0], "dt"));
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00072160 File Offset: 0x00070360
		private string GetRoleAuthorityByUser(string userId)
		{
			string result = "";
			string text = "";
			OA.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new OA.BLL.aspnet_RolesAuthority();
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

		// Token: 0x060005BC RID: 1468 RVA: 0x0007224C File Offset: 0x0007044C
		private void GetAuthority(HttpContext context)
		{
			string a = context.Request.QueryString["Type"];
			Guid guid = new Guid(context.Request.QueryString["RoleId"]);
			Guid appId = new Guid(context.Request.QueryString["AppId"]);
			OA.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new OA.BLL.aspnet_RolesAuthority();
			OA.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new OA.Model.aspnet_RolesAuthority();
			if (!(a == "role"))
			{
				if (a == "user")
				{
					OA.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new OA.BLL.aspnet_UsersAuthority();
					OA.Model.aspnet_UsersAuthority aspnet_UsersAuthority2 = new OA.Model.aspnet_UsersAuthority();
					if (aspnet_UsersAuthority.Exists(appId, guid))
					{
						aspnet_UsersAuthority2 = aspnet_UsersAuthority.GetModel(appId, guid);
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
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(appId.ToString(), guid.ToString());
						context.Response.Write(roleAuthorityByUser);
					}
				}
				return;
			}
			aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(appId, guid);
			if (aspnet_RolesAuthority2 != null)
			{
				context.Response.Write(aspnet_RolesAuthority2.ModuleStr);
				return;
			}
			context.Response.Write("");
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0007237C File Offset: 0x0007057C
		private void SaveAuthorityConfig(HttpContext context)
		{
			string a = context.Request.Form["Type"];
			string moduleStr = context.Request.Form["ModuleStr"];
			Guid guid = new Guid(context.Request.Form["RoleId"]);
			Guid guid2 = new Guid(context.Request.Form["AppId"]);
			string s = "保存成功！";
			if (context.Request.Cookies["UserId"] == null)
			{
				s = "登录超时，请重新登录！";
			}
			else
			{
				try
				{
					OA.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new OA.BLL.aspnet_UsersAuthority();
					OA.Model.aspnet_UsersAuthority aspnet_UsersAuthority2 = new OA.Model.aspnet_UsersAuthority();
					if (a == "role")
					{
						OA.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new OA.BLL.aspnet_RolesAuthority();
						if (aspnet_RolesAuthority.Update(new OA.Model.aspnet_RolesAuthority
						{
							AppId = guid2,
							RoleId = guid,
							ModuleStr = moduleStr,
							LastEditDate = new DateTime?(DateTime.Now),
							LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value))
						}))
						{
							OA.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new OA.BLL.aspnet_UsersInRoles();
							DataSet list = aspnet_UsersInRoles.GetList(string.Format(" RoleId='{0}' and UserId in (select UserId from aspnet_UsersAuthority where AppId='{1}')", guid, guid2));
							if (list != null && list.Tables.Count > 0)
							{
								DataTable dataTable = list.Tables[0];
								for (int i = 0; i < dataTable.Rows.Count; i++)
								{
									string text = "";
									string text2 = dataTable.Rows[i]["UserId"].ToString();
									aspnet_UsersAuthority2 = aspnet_UsersAuthority.GetModel(guid2, new Guid(text2));
									if (aspnet_UsersAuthority2 != null)
									{
										string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid2.ToString(), text2);
										string[] array = aspnet_UsersAuthority2.ModuleStr.Split(new char[]
										{
											'|'
										});
										for (int j = 0; j < array.Length; j++)
										{
											if (array[j] != "" && roleAuthorityByUser.Contains(string.Format("|{0}|", array[j])))
											{
												text = text + array[j] + "|";
											}
										}
										if (text != "")
										{
											text = "|" + text;
										}
										aspnet_UsersAuthority2.ModuleStr = text;
										aspnet_UsersAuthority.Update(aspnet_UsersAuthority2);
									}
								}
							}
						}
					}
					else if (a == "user")
					{
						aspnet_UsersAuthority2.AppId = guid2;
						aspnet_UsersAuthority2.UserId = guid;
						aspnet_UsersAuthority2.ModuleStr = moduleStr;
						aspnet_UsersAuthority2.LastEditDate = new DateTime?(DateTime.Now);
						aspnet_UsersAuthority2.LastEditBy = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
						aspnet_UsersAuthority.Update(aspnet_UsersAuthority2);
					}
				}
				catch (Exception ex)
				{
					s = "保存失败：" + ex.Message;
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000726BC File Offset: 0x000708BC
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
			Guid userId = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
			OA.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new OA.BLL.aspnet_RolesAuthority();
			OA.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new OA.BLL.aspnet_UsersAuthority();
			OA.BLL.aspnet_Modules aspnet_Modules = new OA.BLL.aspnet_Modules();
			Guid guid = new Guid(context.Request.QueryString["AppId"]);
			string arg;
			if (aspnet_UsersAuthority.Exists(guid, userId))
			{
				arg = aspnet_UsersAuthority.GetModel(guid, userId).ModuleStr;
			}
			else
			{
				arg = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid.ToString(), userId.ToString());
			}
			string strWhere = string.Format(" AppId='{2}' and ModuleType={1} and charindex('|'+ModuleId+'|','{0}')>0", arg, 1, guid);
			DataSet list = aspnet_Modules.GetList(0, strWhere, "SortId");
			if (list != null && list.Tables.Count > 0)
			{
				stringBuilder4.Clear();
				stringBuilder.Append("[");
				DataTable dataTable = list.Tables[0];
				dataTable.DefaultView.RowFilter = "ModuleDepth=1";
				DataTable dataTable2 = dataTable.DefaultView.ToTable();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder3.Clear();
					if (dataRow["ModuleId"].ToString() == "12")
					{
						stringBuilder4.AppendFormat("{{ 'id': '{0}','homePage':'120101','collapsed' : true, 'menu': [", dataRow["ModuleId"].ToString());
					}
					else
					{
						stringBuilder4.AppendFormat("{{ 'id': '{0}', 'menu': [", dataRow["ModuleId"].ToString());
					}
					dataTable.DefaultView.RowFilter = string.Format("ModuleDepth=2 and ParentModuleId='{0}'", dataRow["ModuleId"].ToString());
					DataTable dataTable3 = dataTable.DefaultView.ToTable();
					foreach (object obj2 in dataTable3.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder2.Clear();
						stringBuilder3.AppendFormat("{{ 'text': '{0}', 'items': [", dataRow2["ModuleName"].ToString());
						dataTable.DefaultView.RowFilter = string.Format("ModuleDepth=3 and ParentModuleId='{0}'", dataRow2["ModuleId"].ToString());
						DataTable dataTable4 = dataTable.DefaultView.ToTable();
						foreach (object obj3 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string arg2 = DESEncrypt.Encrypt(dataRow3["ModuleId"].ToString());
							string arg3;
							if (dataRow3["ModuleUrl"].ToString().Contains("?"))
							{
								arg3 = string.Format("{0}&MenuId={1}", dataRow3["ModuleUrl"].ToString(), arg2);
							}
							else
							{
								arg3 = string.Format("{0}?MenuId={1}", dataRow3["ModuleUrl"].ToString(), arg2);
							}
							stringBuilder2.AppendFormat("\r\n{{ 'id': '{0}', 'text': '{1}', 'href': '{2}' }},", dataRow3["ModuleId"].ToString(), dataRow3["ModuleName"].ToString(), arg3);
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00072B84 File Offset: 0x00070D84
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
