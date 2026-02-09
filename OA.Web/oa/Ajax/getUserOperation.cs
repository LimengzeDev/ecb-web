using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000E3 RID: 227
	public class getUserOperation : IHttpHandler
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x00068F7C File Offset: 0x0006717C
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "user":
				this.GetUserList(context);
				return;
			case "deluser":
				this.DelUser(context);
				return;
			case "unlock":
				this.Operation("unlock", context);
				return;
			case "prove":
				this.Operation("prove", context);
				return;
			case "unprove":
				this.Operation("unprove", context);
				return;
			case "resetpwd":
				this.Operation("resetpwd", context);
				return;
			case "roles":
				this.GetRolesList(context);
				break;

				return;
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000690B4 File Offset: 0x000672B4
		private void GetUserList(HttpContext context)
		{
			this._strWhere = "ColumnPath like'" + this._ac.modelAreaUser.ColumnPath + "%'";
			if (!string.IsNullOrEmpty(context.Request.QueryString["searchName"]))
			{
				this._strWhere = this._strWhere + " and username like '%" + StringPlus.SQLSafe(context.Request.QueryString["searchName"]) + "%'";
			}
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["ro"]))
			{
				this._strWhere = this._strWhere + " and userid in (select userid from aspnet_UsersInRoles where roleid in (select roleid  from aspnet_Roles where rolename='" + StringPlus.SQLSafe(context.Request.QueryString["ro"]) + "'))";
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getUserOperation.UserList userList = new getUserOperation.UserList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_UserInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["UserId"].ToString()));
					if (this.modelUserinfo != null)
					{
						MembershipUser user = Membership.GetUser(this.modelUserinfo.UserID);
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["UserId"].ToString() + "\" /></td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["UserName"].ToString() + "</a></td>");
						this.sb.Append("<td class=\"hidden-xs\">" + this.modelUserinfo.CnName + "</td>");
						this.sb.Append("<td>" + this.bllUserinfo.getUserRole(dataRow["UserName"].ToString()) + "</td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(user.IsApproved.ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(user.IsLockedOut.ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td>" + DateTime.Parse(user.LastLoginDate.ToString()).ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Email"].ToString() + "</td>");
						this.sb.Append("<td>" + this.modelUserinfo.LoginCount + "</td>");
						if (!dataRow["UserName"].ToString().ToLower().Equals("admin"))
						{
							this.sb.Append("<td><a href=\"javascript:edit('" + dataRow["UserId"].ToString() + "');\">修改</a> | ");
							this.sb.Append("<a href=\"javascript:del('" + dataRow["UserId"].ToString() + "');\"> 删除</a></td>");
						}
						else
						{
							this.sb.Append("<td>-</td>");
						}
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["UserName"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"7\">未找到用户数据</td>");
						this.sb.Append("<td>");
						this.sb.Append("<a href=\"javascript:del('" + dataRow["UserId"].ToString() + "');\"> 删除</a></td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			userList.Content = this.sb.ToString();
			userList.totalCount = GetRecordByPageOrder.GetCount("OA_UserInfo", this._strWhere);
			userList.totalPages = (userList.totalCount + this._pageSize - 1) / this._pageSize;
			if (userList.totalPages == 0)
			{
				userList.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				userList.totalCount = 0;
				userList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(userList));
			context.Response.End();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00069694 File Offset: 0x00067894
		private void DelUser(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			if (!string.IsNullOrEmpty(context.Request.Form["val"]))
			{
				text = "";
				this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
				for (int i = 0; i < this._idlist.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text2 = this._idlist.Split(new char[]
					{
						','
					})[i];
					if (!string.IsNullOrWhiteSpace(text2) && DataSecurity.IsGuid(text2))
					{
						Guid guid = new Guid(text2);
						if (this._ac.RoleLevel.Contains(4.ToString()))
						{
							MembershipUser user = Membership.GetUser(guid);
							if (user != null)
							{
								if (!user.UserName.ToLower().Equals("admin"))
								{
									this.bllUserinfo.Delete(guid);
									Membership.DeleteUser(user.UserName, true);
									text += "1";
								}
								else
								{
									text += "3";
								}
							}
						}
						else
						{
							text += "2";
						}
					}
				}
			}
			if (text == "0")
			{
				operateResult.Result = "操作失败！请重新尝试或刷新页面。";
				operateResult.rType = "error";
			}
			else if (text.Contains("2"))
			{
				operateResult.Result = "部分操作失败！可能是因为权限不足导致。";
				operateResult.rType = "info";
			}
			else if (text.Contains("3"))
			{
				operateResult.Result = "部分操作失败！存在无法删除的信息(如admin帐号)。";
				operateResult.rType = "info";
			}
			else
			{
				operateResult.Result = "操作成功！";
				operateResult.rType = "success";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00069888 File Offset: 0x00067A88
		public void Operation(string type, HttpContext context)
		{
			string a = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			if (!string.IsNullOrEmpty(context.Request.Form["val"]))
			{
				this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
				for (int i = 0; i < this._idlist.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text = this._idlist.Split(new char[]
					{
						','
					})[i];
					if (!string.IsNullOrWhiteSpace(text) && DataSecurity.IsGuid(text))
					{
						Guid guid = new Guid(text);
						MembershipUser user = Membership.GetUser(guid);
						if (user != null && type != null)
						{
							if (!(type == "unlock"))
							{
								if (!(type == "prove"))
								{
									if (!(type == "unprove"))
									{
										if (type == "resetpwd")
										{
											this.ResetPassword(user);
										}
									}
									else
									{
										user.IsApproved = false;
										Membership.UpdateUser(user);
									}
								}
								else
								{
									user.IsApproved = true;
									Membership.UpdateUser(user);
								}
							}
							else
							{
								user.UnlockUser();
							}
						}
					}
				}
				a = "1";
			}
			if (a == "0")
			{
				operateResult.Result = "操作失败！请重新尝试或刷新页面。";
				operateResult.rType = "error";
			}
			else
			{
				operateResult.Result = "操作成功！";
				operateResult.rType = "success";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00069A30 File Offset: 0x00067C30
		private void ResetPassword(MembershipUser myMu)
		{
			string userName = myMu.UserName;
			if (this._ac.RoleLevel.Contains(4.ToString()) && this.bllUserinfo.ResetPassword(userName, "123456"))
			{
				string newpwd = DESEncrypt.Encrypt("123456");
				this.bllUserinfo.UpadtePwd(myMu.ProviderUserKey.ToString(), newpwd);
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00069A94 File Offset: 0x00067C94
		private void GetRolesList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("aspnet_Roles", this._pageSize, int.Parse(this._page), "*", this._strWhere, "RoleID").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["RoleId"].ToString() + "\" /></td>");
					this.sb.Append("<td><a href=\"#\">" + dataRow["RoleName"].ToString() + "</a></td>");
					this.sb.Append("<td class=\"hidden-xs\">" + dataRow["Description"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"admin_roles_manager.aspx?roleid=" + dataRow["RoleId"].ToString() + "\">角色权限</a> | ");
					this.sb.Append("<a href=\"admin_user.aspx?roleid=" + dataRow["RoleId"].ToString() + "\">成员管理</a>");
					if (dataRow["RoleName"].ToString() != "administrator")
					{
						this.sb.Append(" | <a href=\"javascript:del('" + dataRow["RoleId"].ToString() + "');\">删除</a></td>");
					}
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("aspnet_Roles", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00069D9C File Offset: 0x00067F9C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A64 RID: 2660
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000A65 RID: 2661
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000A66 RID: 2662
		private string _type = "";

		// Token: 0x04000A67 RID: 2663
		private string _idlist = "";

		// Token: 0x04000A68 RID: 2664
		private string _page = "1";

		// Token: 0x04000A69 RID: 2665
		private string _strWhere = "1=1";

		// Token: 0x04000A6A RID: 2666
		private int _pageSize = 15;

		// Token: 0x04000A6B RID: 2667
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000A6C RID: 2668
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000E4 RID: 228
		public class UserList
		{
			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000550 RID: 1360 RVA: 0x00069E13 File Offset: 0x00068013
			// (set) Token: 0x06000551 RID: 1361 RVA: 0x00069E1B File Offset: 0x0006801B
			public string Content { get; set; }

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000552 RID: 1362 RVA: 0x00069E24 File Offset: 0x00068024
			// (set) Token: 0x06000553 RID: 1363 RVA: 0x00069E2C File Offset: 0x0006802C
			public int totalPages { get; set; }

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000554 RID: 1364 RVA: 0x00069E35 File Offset: 0x00068035
			// (set) Token: 0x06000555 RID: 1365 RVA: 0x00069E3D File Offset: 0x0006803D
			public int totalCount { get; set; }
		}
	}
}
