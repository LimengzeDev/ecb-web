using System;
using System.Data;
using System.Linq;
using System.Web;
using JsonHelper;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000B7 RID: 183
	public class aspnet_role : IHttpHandler
	{
		// Token: 0x060004D8 RID: 1240 RVA: 0x00063D24 File Offset: 0x00061F24
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["Action"]) != null)
			{
				if (a == "SaveRole")
				{
					this.SaveRole(context);
					return;
				}
				if (a == "SaveSysRole")
				{
					this.SaveSysRole(context);
					return;
				}
				if (a == "GetRoles")
				{
					this.GetRoles(context);
					return;
				}
				if (!(a == "CopyRoleAuthority"))
				{
					return;
				}
				this.CopyRoleAuthority(context);
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00063DA0 File Offset: 0x00061FA0
		private void SaveRole(HttpContext context)
		{
			string s = "";
			try
			{
				YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
				YunEdu.Model.aspnet_Roles aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
				bool flag = false;
				if (string.IsNullOrEmpty(context.Request.Form["hid_UserColumnId"]) || string.IsNullOrEmpty(context.Request.Form["hid_UserColumnDepth"]))
				{
					throw new Exception("非法的操作，您没有权限！");
				}
				int num = int.Parse(context.Request.Form["hid_UserColumnId"]);
				int num2 = int.Parse(context.Request.Form["hid_UserColumnDepth"]);
				string text = context.Request.Form["hid_UserColumnPath"];
				Guid empty = Guid.Empty;
				string text2 = context.Request.Form["txtRoleName"];
				string description = context.Request.Form["txtDescription"];
				string text3 = context.Request.Form["hid_AppName"];
				bool flag2 = context.Request.Form["ddlIsSubX"] == "1";
				string a = context.Request.Form["IsCommon"];
				string text4 = context.Request.Form["hid_columnId_ddlS2"];
				string text5 = context.Request.Form["hid_columnId_ddlS3"];
				string text6 = context.Request.Form["hid_columnId_ddlS4"];
				string text7 = context.Request.Form["hid_columnId_ddlS5"];
				string text8 = context.Request.Form["hid_columnPath_ddlS2"];
				string text9 = context.Request.Form["hid_columnPath_ddlS3"];
				string text10 = context.Request.Form["hid_columnPath_ddlS4"];
				string text11 = context.Request.Form["hid_columnPath_ddlS5"];
				int num3 = 0;
				int num4 = 0;
				string text12 = "";
				int num5 = int.Parse(context.Request.Form["ddlAdminRoleLevel"]);
				if (a == "1")
				{
					Guid roleId = Guid.NewGuid();
					if (aspnet_Roles.Add(new YunEdu.Model.aspnet_Roles
					{
						ApplicationId = empty,
						RoleId = roleId,
						RoleName = text2,
						LoweredRoleName = text2.ToLower(),
						Description = description,
						ColumnID = num3,
						ColumnPath = text12,
						ColumnDepth = num5,
						IsSub = flag2
					}))
					{
						s = "增加角色成功！";
					}
				}
				else
				{
					if (num2 > num5)
					{
						throw new Exception("非法的操作，您没有权限！");
					}
					if (num2 != num5)
					{
						switch (num5)
						{
						case 2:
							if (text4 != "" && text8 != "")
							{
								num3 = int.Parse(text4);
								text12 = text8;
								goto IL_43E;
							}
							flag = true;
							num4 = 1;
							goto IL_43E;
						case 3:
							if (text4 == "" || text8 == "")
							{
								throw new Exception("请选择所在市！");
							}
							if (text5 != "" && text9 != "")
							{
								num3 = int.Parse(text5);
								text12 = text9;
								goto IL_43E;
							}
							flag = true;
							num4 = int.Parse(text4);
							goto IL_43E;
						case 4:
						case 6:
						case 7:
						case 8:
						case 9:
							if (text5 == "" || text9 == "")
							{
								throw new Exception("请选择所在区县！");
							}
							if (text7 != "" && text11 != "")
							{
								num3 = int.Parse(text7);
								text12 = text11;
								goto IL_43E;
							}
							if (text6 != "" && text10 != "")
							{
								num3 = int.Parse(text6);
								text12 = text10;
								goto IL_43E;
							}
							flag = true;
							num4 = int.Parse(text5);
							goto IL_43E;
						}
						throw new Exception("非法的操作，您没有权限！");
					}
					if (flag2)
					{
						num3 = num;
						text12 = text;
					}
					else if (num5 < 6)
					{
						throw new Exception("非法的操作，您没有权限！");
					}
					IL_43E:
					if (flag)
					{
						if (num4 <= 0)
						{
							throw new Exception("非法的操作，您没有权限！");
						}
						YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
						DataSet list = bm_Areas.GetList(string.Format(" ParentID={0} and IsDelete=0 and IsSub=0 ", num4));
						if (list == null)
						{
							throw new Exception("当前所选级别没有机构！");
						}
						foreach (object obj in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (aspnet_Roles.Exists(text2, (int)dataRow["ColumnID"]))
							{
								throw new Exception(string.Format("其中'{1}'已存在角色‘{0}’", text2, dataRow["AreaName"]));
							}
							aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
							Guid roleId2 = Guid.NewGuid();
							aspnet_Roles2.ApplicationId = empty;
							aspnet_Roles2.RoleId = roleId2;
							aspnet_Roles2.RoleName = text2;
							aspnet_Roles2.LoweredRoleName = text2.ToLower();
							aspnet_Roles2.Description = description;
							aspnet_Roles2.ColumnID = (int)dataRow["ColumnID"];
							aspnet_Roles2.ColumnPath = dataRow["ColumnPath"].ToString();
							if (num5 > 5)
							{
								aspnet_Roles2.ColumnDepth = num5;
							}
							else
							{
								aspnet_Roles2.ColumnDepth = (int)dataRow["ColumnDepth"];
							}
							aspnet_Roles2.IsSub = flag2;
							aspnet_Roles.Add(aspnet_Roles2);
						}
						s = "增加角色成功！";
					}
					else
					{
						if (aspnet_Roles.Exists(text2, num3))
						{
							throw new Exception(string.Format("角色‘{0}’已经存在", text2));
						}
						if (num3 <= 0 || !(text12 != ""))
						{
							throw new Exception("非法的操作，您没有权限！");
						}
						aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
						aspnet_Roles2.ApplicationId = empty;
						Guid roleId3 = Guid.NewGuid();
						aspnet_Roles2.RoleId = roleId3;
						aspnet_Roles2.RoleName = text2;
						aspnet_Roles2.LoweredRoleName = text2.ToLower();
						aspnet_Roles2.Description = description;
						aspnet_Roles2.ColumnID = num3;
						aspnet_Roles2.ColumnPath = text12;
						aspnet_Roles2.ColumnDepth = num5;
						aspnet_Roles2.IsSub = flag2;
						if (aspnet_Roles.Add(aspnet_Roles2))
						{
							s = "增加角色成功！";
						}
					}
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

		// Token: 0x060004DA RID: 1242 RVA: 0x00064478 File Offset: 0x00062678
		private void SaveSysRole(HttpContext context)
		{
			string s = "";
			try
			{
				YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
				YunEdu.Model.aspnet_Roles aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
				bool flag = false;
				if (string.IsNullOrEmpty(context.Request.Form["hid_UserColumnId"]) || string.IsNullOrEmpty(context.Request.Form["hid_UserColumnDepth"]))
				{
					throw new Exception("非法的操作，您没有权限！");
				}
				int.Parse(context.Request.Form["hid_UserColumnId"]);
				int num = int.Parse(context.Request.Form["hid_UserColumnDepth"]);
				string text = context.Request.Form["hid_UserColumnPath"];
				Guid empty = Guid.Empty;
				string text2 = context.Request.Form["txtRoleName"];
				string description = context.Request.Form["txtDescription"];
				string text3 = context.Request.Form["hid_AppName"];
				int num2 = (context.Request.Form["ddlIsSubX"] == "1") ? 1 : 0;
				string text4 = context.Request.Form["hid_columnId_ddlS2"];
				string text5 = context.Request.Form["hid_columnId_ddlS3"];
				string text6 = context.Request.Form["hid_columnId_ddlS4"];
				string text7 = context.Request.Form["hid_columnId_ddlS5"];
				string text8 = context.Request.Form["hid_columnPath_ddlS2"];
				string text9 = context.Request.Form["hid_columnPath_ddlS3"];
				string text10 = context.Request.Form["hid_columnPath_ddlS4"];
				string text11 = context.Request.Form["hid_columnPath_ddlS5"];
				int num3 = 0;
				int num4 = 0;
				string text12 = "";
				int num5 = int.Parse(context.Request.Form["ddlAdminRoleLevel"]);
				if (num > num5)
				{
					throw new Exception("非法的操作，您没有权限！");
				}
				if (num >= num5)
				{
					throw new Exception("非法的操作，您没有权限创建比自己（包括自己）更高级别的内置角色！");
				}
				switch (num5)
				{
				case 2:
					if (text4 != "" && text8 != "")
					{
						num3 = int.Parse(text4);
						text12 = text8;
						goto IL_383;
					}
					flag = true;
					num4 = 1;
					goto IL_383;
				case 3:
					if (text4 == "" || text8 == "")
					{
						throw new Exception("请选择所在市！");
					}
					if (text5 != "" && text9 != "")
					{
						num3 = int.Parse(text5);
						text12 = text9;
						goto IL_383;
					}
					flag = true;
					num4 = int.Parse(text4);
					goto IL_383;
				case 4:
				case 6:
				case 7:
				case 8:
				case 9:
					if (text5 == "" || text9 == "")
					{
						throw new Exception("请选择所在区县！");
					}
					if (text7 != "" && text11 != "")
					{
						num3 = int.Parse(text7);
						text12 = text11;
						goto IL_383;
					}
					if (text6 != "" && text10 != "")
					{
						num3 = int.Parse(text6);
						text12 = text10;
						goto IL_383;
					}
					flag = true;
					num4 = int.Parse(text5);
					goto IL_383;
				}
				throw new Exception("非法的操作，您没有权限！");
				IL_383:
				switch (num5)
				{
				case 1:
					text2 = "ProvinceAdmin";
					description = "省级管理员";
					break;
				case 2:
					text2 = "CityAdmin";
					description = "市级管理员";
					break;
				case 3:
					text2 = "CountyAdmin";
					description = "县级管理员";
					break;
				case 4:
					text2 = "SchoolAdmin";
					description = "校级管理员";
					break;
				case 6:
					text2 = "Teacher";
					description = "教师";
					break;
				case 7:
					text2 = "Students";
					description = "学生";
					break;
				case 8:
					text2 = "Parents";
					description = "家长";
					break;
				case 9:
					throw new Exception("这个级别角色没有系统内置角色！");
				}
				bool isSub = false;
				if (flag)
				{
					if (num4 <= 0)
					{
						throw new Exception("非法的操作，您没有权限！");
					}
					YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
					DataSet list = bm_Areas.GetList(string.Format(" ParentID={0} and IsDelete=0 and IsSub=0 ", num4));
					if (list == null)
					{
						throw new Exception("当前所选级别没有机构！");
					}
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!aspnet_Roles.Exists(text2, (int)dataRow["ColumnID"]))
						{
							Guid roleId = Guid.NewGuid();
							aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
							aspnet_Roles2.ApplicationId = empty;
							aspnet_Roles2.RoleId = roleId;
							aspnet_Roles2.RoleName = text2;
							aspnet_Roles2.LoweredRoleName = text2.ToLower();
							aspnet_Roles2.Description = description;
							aspnet_Roles2.ColumnID = (int)dataRow["ColumnID"];
							aspnet_Roles2.ColumnPath = dataRow["ColumnPath"].ToString();
							if (num5 > 5)
							{
								aspnet_Roles2.ColumnDepth = num5;
							}
							else
							{
								aspnet_Roles2.ColumnDepth = (int)dataRow["ColumnDepth"];
							}
							aspnet_Roles2.IsSub = isSub;
							aspnet_Roles.Add(aspnet_Roles2);
						}
					}
					s = "增加角色成功！";
				}
				else if (!aspnet_Roles.Exists(text2, num3))
				{
					if (num3 <= 0 || !(text12 != ""))
					{
						throw new Exception("非法的操作，您没有权限！");
					}
					Guid roleId2 = Guid.NewGuid();
					if (aspnet_Roles.Add(new YunEdu.Model.aspnet_Roles
					{
						ApplicationId = empty,
						RoleId = roleId2,
						RoleName = text2,
						LoweredRoleName = text2.ToLower(),
						Description = description,
						ColumnID = num3,
						ColumnPath = text12,
						ColumnDepth = num5,
						IsSub = isSub
					}))
					{
						s = "增加角色成功！";
					}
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

		// Token: 0x060004DB RID: 1243 RVA: 0x00064B1C File Offset: 0x00062D1C
		private void GetRoles(HttpContext context)
		{
			try
			{
				if (HttpContext.Current.Request.Cookies["RoleLevel"] == null)
				{
					throw new Exception("登录超时，请重新登录！");
				}
				string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
				string text = context.Request.QueryString["RoleId"];
				string text2 = context.Request.QueryString["CurrColumnId"];
				string text3 = context.Request.QueryString["SearchColumnPath"];
				string text4 = context.Request.QueryString["SearchRoleLevel"];
				string arg = context.Request.QueryString["UserColumnDepth"];
				string arg2 = context.Request.QueryString["UserColumnPath"];
				string text5 = context.Request.QueryString["key"];
				if (string.IsNullOrEmpty(text))
				{
					text = Guid.Empty.ToString();
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "0";
				}
				string text6 = string.Format(" 1={0} and ( RoleId<>'{1}' or a.ColumnId<>{2}) and [Description] like '%{3}%' ", new object[]
				{
					1,
					text,
					text2,
					text5
				});
				if (source.Contains(1.ToString()))
				{
					text6 += " ";
				}
				else if (source.Contains(2.ToString()))
				{
					text6 += string.Format("  and ((a.ColumnDepth>{0}) or (a.ColumnDepth={0} and a.IsSub=1)) ", 2);
				}
				else if (source.Contains(3.ToString()))
				{
					text6 += string.Format("  and ((a.ColumnDepth>{0}) or (a.ColumnDepth={0} and a.IsSub=1)) ", 3);
				}
				else if (source.Contains(4.ToString()))
				{
					text6 += string.Format("  and ((a.ColumnDepth>{0}) or (a.ColumnDepth={0} and a.IsSub=1)) ", 4);
				}
				else
				{
					text6 += string.Format("  and (a.ColumnDepth>={0}) ", 6);
				}
				if (!source.Contains(1.ToString()))
				{
					text6 += string.Format(" and ((a.IsSub=0 and a.ColumnDepth>{0} and a.ColumnPath+'|' like '{1}|%') or (a.IsSub=1 and a.ColumnDepth>={0} and a.ColumnPath like '{1}%'))", arg, arg2);
				}
				if (!string.IsNullOrEmpty(text4))
				{
					text6 += string.Format(" and a.ColumnDepth={0} ", text4);
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text6 += string.Format(" and a.ColumnPath+'|' like '{0}|%' ", text3);
				}
				YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
				DataSet roleList = aspnet_Roles.GetRoleList(0, text6, " a.ColumnDepth,a.ColumnID,a.IsSub ");
				if (roleList != null && roleList.Tables.Count > 0)
				{
					context.Response.Write(Json.DataTableToJSON(roleList.Tables[0], "dt"));
				}
			}
			catch (Exception ex)
			{
				string message = ex.Message;
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00064E18 File Offset: 0x00063018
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
							YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
							YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
							aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId, columnId);
							if (aspnet_RolesAuthority2 == null)
							{
								throw new Exception("被复制的角色没有配置权限！");
							}
							string appStr = aspnet_RolesAuthority2.AppStr;
							string moduleStr = aspnet_RolesAuthority2.ModuleStr;
							string moduleStrWelcome = aspnet_RolesAuthority2.ModuleStrWelcome;
							string moduleStrWelcomeSchool = aspnet_RolesAuthority2.ModuleStrWelcomeSchool;
							aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(roleId2, num);
							if (aspnet_RolesAuthority2 == null)
							{
								aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
							}
							string appStr2 = appStr;
							string moduleStr2 = moduleStr;
							string moduleStrWelcome2 = moduleStrWelcome;
							string moduleStrWelcomeSchool2 = moduleStrWelcomeSchool;
							aspnet_RolesAuthority2.AppId = Guid.Empty;
							aspnet_RolesAuthority2.RoleId = roleId2;
							aspnet_RolesAuthority2.AppStr = appStr2;
							aspnet_RolesAuthority2.ModuleStr = moduleStr2;
							aspnet_RolesAuthority2.ModuleStrWelcome = moduleStrWelcome2;
							aspnet_RolesAuthority2.ModuleStrWelcomeSchool = moduleStrWelcomeSchool2;
							aspnet_RolesAuthority2.LastEditDate = new DateTime?(DateTime.Now);
							aspnet_RolesAuthority2.LastEditBy = lastEditBy;
							aspnet_RolesAuthority2.ColumnID = num;
							aspnet_RolesAuthority2.ColumnDepth = columnDepth;
							aspnet_RolesAuthority2.ColumnPath = columnPath;
							if (aspnet_RolesAuthority.Update(aspnet_RolesAuthority2))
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000650F0 File Offset: 0x000632F0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
