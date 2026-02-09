using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200001F RID: 31
	public class user_list : AdminCommonJC
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000082C4 File Offset: 0x000064C4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.hlDownload.Text = "";
			this.hlDownload.NavigateUrl = "";
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				throw new Exception("当前角色没有权限!");
			}
			this._UserColumnId = base.modelAreaUser.ColumnID;
			this._UserColumnDepth = base.modelAreaUser.ColumnDepth;
			this._UserColumnPath = base.modelAreaUser.ColumnPath;
			this.hid_UserColumnDepth.Value = this._UserColumnDepth.ToString();
			this.hid_UserColumnId.Value = this._UserColumnId.ToString();
			this.hid_UserColumnPath.Value = this._UserColumnPath;
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this.btnGetPwd.Enabled = true;
				this.btnGetPwd.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.BindRoleLevel();
				this.AspNetPager1.CurrentPageIndex = 1;
				this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
				this.gvOnlineUsers.Attributes.Add("SortExpression", "CreateDate");
				this.gvOnlineUsers.Attributes.Add("SortDirection", "ASC");
				this.BindApps();
				this.GetUsers();
				return;
			}
			this.GetWhereAndCondition();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00008472 File Offset: 0x00006672
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000847C File Offset: 0x0000667C
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			CodeTable.BindDropDownList(this.ddlRoleRoleLevel, typeof(CodeTable.AdminRoleLevel));
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				int i = 0;
				while (i < this.ddlSearchRoleLevel.Items.Count)
				{
					if (int.Parse(this.ddlSearchRoleLevel.Items[i].Value) < this._UserColumnDepth)
					{
						this.ddlSearchRoleLevel.Items.RemoveAt(i);
						i = 0;
					}
					else
					{
						i++;
					}
				}
				int j = 0;
				while (j < this.ddlRoleRoleLevel.Items.Count)
				{
					if (int.Parse(this.ddlRoleRoleLevel.Items[j].Value) < this._UserColumnDepth)
					{
						this.ddlRoleRoleLevel.Items.RemoveAt(j);
						j = 0;
					}
					else
					{
						j++;
					}
				}
			}
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
			this.ddlRoleRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000085B4 File Offset: 0x000067B4
		private void GetUsers()
		{
			string empty = string.Empty;
			if (base.modelAreaUser != null)
			{
				string columnPath = base.modelAreaUser.ColumnPath;
			}
			string where = this.getWhere();
			string text = " aspnet_Membership a";
			string showField = " a.* ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.CreateDate desc", DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataBind();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008644 File Offset: 0x00006844
		protected void gvOnlineUsers_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblCreateDate");
				Label label2 = (Label)e.Row.FindControl("lblLastLoginDate");
				Label label3 = (Label)e.Row.FindControl("lblRoles");
				Guid userId = new Guid(this.gvOnlineUsers.DataKeys[e.Row.RowIndex][0].ToString());
				label3.Text = this.bll_roles.GetRoleDesciption(userId);
				Label label4 = (Label)e.Row.FindControl("lblArea");
				string value = ((HiddenField)e.Row.FindControl("hid_ColumnId")).Value;
				bm_Areas2 = bm_Areas.GetModel(int.Parse(value));
				if (bm_Areas2 != null)
				{
					if (bm_Areas2.IsSub.ToString() == "1")
					{
						bm_Areas2 = bm_Areas.GetModel(bm_Areas2.ParentID.Value);
						if (bm_Areas2 != null)
						{
							label4.Text = bm_Areas2.AreaName;
						}
					}
					else
					{
						label4.Text = bm_Areas2.AreaName;
					}
				}
				label2.Text = DateTime.Parse(label2.Text).AddHours(8.0).ToString();
				label.Text = DateTime.Parse(label.Text).AddHours(8.0).ToString();
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=\"\"");
				e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor=\"#eeeeee\"");
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008824 File Offset: 0x00006A24
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.GetUsers();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000882C File Offset: 0x00006A2C
		private void GetWhereAndCondition()
		{
			if (this.Session["admin_aspnet_users_order"] != null)
			{
				this._strOrderCondition = this.Session["admin_aspnet_users_order"].ToString();
				return;
			}
			this._strOrderCondition = "CreateDate desc";
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00008868 File Offset: 0x00006A68
		private string getWhere()
		{
			string text = string.Format(" a.ColumnPath+'|' like '{0}|%' ", base.modelAreaUser.ColumnPath);
			string[] array = this.ddlViewByRoles.SelectedValue.Split(new char[]
			{
				'$'
			});
			if (!this.ddlViewByRoles.SelectedValue.Equals(""))
			{
				if (this.ddlSearchRoleLevel.SelectedValue != "")
				{
					text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth={2} and roleid in (select roleid  from aspnet_Roles where rolename='{0}' and ColumnId={1} ))", array[0], array[1], this.ddlSearchRoleLevel.SelectedValue);
				}
				else
				{
					text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where roleid in (select roleid  from aspnet_Roles where rolename='{0}' and ColumnId={1} ))", array[0], array[1]);
				}
			}
			else if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth={0} )", this.ddlSearchRoleLevel.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				text += string.Format(" and a.ColumnPath+'|' like '{0}|%' ", this.hid_search_columnPath.Value);
			}
			string selectedValue2;
			if (this.chkSearh.Checked)
			{
				string selectedValue;
				if (!this.txtUserName.Text.Trim().Equals("") && (selectedValue = this.ddlSearchType.SelectedValue) != null)
				{
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-1 == null)
					{
						<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-1 = new Dictionary<string, int>(7)
						{
							{
								"1",
								0
							},
							{
								"2",
								1
							},
							{
								"3",
								2
							},
							{
								"4",
								3
							},
							{
								"5",
								4
							},
							{
								"6",
								5
							},
							{
								"7",
								6
							}
						};
					}
					int num;
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-1.TryGetValue(selectedValue, out num))
					{
						switch (num)
						{
						case 0:
							text = text + " and UserName='" + this.txtUserName.Text.Trim() + "'";
							break;
						case 1:
							text = text + " and CName='" + this.txtUserName.Text.Trim() + "'";
							break;
						case 2:
							text = text + "  and AliasAccount='" + this.txtUserName.Text.Trim() + "'";
							break;
						case 3:
							text = text + " and MobilePhone='" + DESEncrypt.Encrypt(this.txtUserName.Text.Trim()) + "'";
							break;
						case 4:
							text = text + " and IDCardNo='" + this.txtUserName.Text.Trim() + "'";
							break;
						case 5:
							text = text + " and TeacherNo='" + this.txtUserName.Text.Trim() + "'";
							break;
						case 6:
							text = text + " and StudentCode='" + this.txtUserName.Text.Trim() + "'";
							break;
						}
					}
				}
			}
			else if (!this.txtUserName.Text.Trim().Equals("") && (selectedValue2 = this.ddlSearchType.SelectedValue) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-2 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-2 = new Dictionary<string, int>(7)
					{
						{
							"1",
							0
						},
						{
							"2",
							1
						},
						{
							"3",
							2
						},
						{
							"4",
							3
						},
						{
							"5",
							4
						},
						{
							"6",
							5
						},
						{
							"7",
							6
						}
					};
				}
				int num2;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x60000a1-2.TryGetValue(selectedValue2, out num2))
				{
					switch (num2)
					{
					case 0:
						text = text + " and UserName='" + this.txtUserName.Text.Trim() + "'";
						break;
					case 1:
						text = text + " and CName='" + this.txtUserName.Text.Trim() + "'";
						break;
					case 2:
						text = "  and AliasAccount='" + this.txtUserName.Text.Trim() + "'";
						break;
					case 3:
						text = text + " and MobilePhone='" + DESEncrypt.Encrypt(this.txtUserName.Text.Trim()) + "'";
						break;
					case 4:
						text = text + " and IDCardNo='" + this.txtUserName.Text.Trim() + "'";
						break;
					case 5:
						text = text + " and TeacherNo='" + this.txtUserName.Text.Trim() + "'";
						break;
					case 6:
						text = text + " and StudentCode='" + this.txtUserName.Text.Trim() + "'";
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00008D48 File Offset: 0x00006F48
		private string getRoleWhere()
		{
			string text;
			if (base.RoleLevel.Contains(1.ToString()))
			{
				text = " 1 = 1 ";
			}
			else if (base.RoleLevel.Contains(2.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 2);
			}
			else if (base.RoleLevel.Contains(3.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 3);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 4);
			}
			else
			{
				text = string.Format("  (ColumnDepth>={0}) ", 6);
			}
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				text += string.Format(" and ((IsSub=0 and ColumnDepth>{0} and ColumnPath+'|' like '{1}|%') or (IsSub=1 and ColumnDepth>={0} and ColumnPath like '{1}%'))", base.modelAreaUser.ColumnDepth, base.modelAreaUser.ColumnPath);
			}
			return text;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00008E4D File Offset: 0x0000704D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.GetUsers();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008E55 File Offset: 0x00007055
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			this.GetUsers();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00008E78 File Offset: 0x00007078
		protected void gvOnlineUsers_Sorting(object sender, GridViewSortEventArgs e)
		{
			string text = e.SortExpression.ToString();
			string text2 = "ASC";
			if (text == this.gvOnlineUsers.Attributes["SortExpression"])
			{
				text2 = ((this.gvOnlineUsers.Attributes["SortDirection"].ToString().ToUpper() == text2) ? "DESC" : "ASC");
			}
			this.gvOnlineUsers.Attributes["SortExpression"] = text;
			this.gvOnlineUsers.Attributes["SortDirection"] = text2;
			string sortExpression;
			switch (sortExpression = e.SortExpression)
			{
			case "LastLoginDate":
				this._strOrderCondition = "LastLoginDate " + text2;
				goto IL_1B1;
			case "UserName":
				this._strOrderCondition = "UserName  " + text2;
				goto IL_1B1;
			case "CreateDate":
				this._strOrderCondition = "CreateDate  " + text2;
				goto IL_1B1;
			case "IsApproved":
				this._strOrderCondition = "IsApproved  " + text2;
				goto IL_1B1;
			case "IsLockedOut":
				this._strOrderCondition = "IsLockedOut  " + text2;
				goto IL_1B1;
			case "RoleName":
				this._strOrderCondition = "RoleName  " + text2;
				goto IL_1B1;
			}
			this._strOrderCondition = "CreateDate  " + text2;
			IL_1B1:
			this.Session["admin_aspnet_users_order"] = this._strOrderCondition;
			this.GetWhereAndCondition();
			this.GetUsers();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00009058 File Offset: 0x00007258
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid guid = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
					string roleLevel = this.bll_roles.GetRoleLevel(guid);
					MembershipUser user = Membership.GetUser(guid);
					if (user != null && !user.UserName.ToLower().Equals("admin"))
					{
						if (roleLevel.Contains(6.ToString()))
						{
							this.bllUsers.DeleteTeacher(guid);
						}
						if (roleLevel.Contains(7.ToString()))
						{
							this.bllUsers.DeleteStudent(guid);
						}
						if (roleLevel.Contains(8.ToString()))
						{
							this.bllUsers.DeleteFamily(guid);
						}
						if (!roleLevel.Contains(6.ToString()) && !roleLevel.Contains(7.ToString()) && !roleLevel.Contains(8.ToString()))
						{
							this.bllUsers.Delete(guid);
						}
						stringBuilder.AppendFormat("<li>用户：{0} 删除成功！", user.UserName);
					}
				}
			}
			if (num == 0)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.GetUsers();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00009250 File Offset: 0x00007450
		protected void btnAddRoles_Click(object sender, EventArgs e)
		{
			try
			{
				int num = 0;
				this.lblMessage.Text = "";
				foreach (object obj in this.gvOnlineUsers.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						Guid userId = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("hid_ColumnId");
						HiddenField hiddenField2 = (HiddenField)gridViewRow.FindControl("hid_ColumnPath");
						int.Parse(hiddenField.Value);
						string value = hiddenField2.Value;
						this.modelUsers = this.bllUsers.GetModel(userId);
						if (this.modelUsers != null)
						{
							string value2 = this.hid_role_SelectedRole.Value;
							string value3 = this.hid_role_SelectedRoleName.Value;
							if (string.IsNullOrEmpty(value2))
							{
								throw new Exception("请选择角色！");
							}
							string[] array = value2.Split(new char[]
							{
								'$'
							});
							if (!this.bll_UsersInRoles.Exists(userId, array[0], int.Parse(array[1])))
							{
								if (this.bll_roles.IsAreaRange(array[0], array[1], value))
								{
									this.model_roles = this.bll_roles.GetModel(array[0], int.Parse(array[1]));
									this.model_UsersInRoles.RoleId = this.model_roles.RoleId;
									this.model_UsersInRoles.UserId = userId;
									this.model_UsersInRoles.ColumnID = this.model_roles.ColumnID;
									this.model_UsersInRoles.ColumnDepth = this.model_roles.ColumnDepth;
									this.model_UsersInRoles.ColumnPath = this.model_roles.ColumnPath;
									if (this.bll_UsersInRoles.Add(this.model_UsersInRoles))
									{
										Label label = this.lblMessage;
										string text = label.Text;
										label.Text = string.Concat(new string[]
										{
											text,
											"授予用户：",
											this.modelUsers.UserName,
											" 角色：",
											value3,
											" 成功!<br/>"
										});
									}
								}
								else
								{
									Label label2 = this.lblMessage;
									string text2 = label2.Text;
									label2.Text = string.Concat(new string[]
									{
										text2,
										"用户：",
										this.modelUsers.UserName,
										" 与角色：",
										value3,
										" 不在一个地区范围内!<br/>"
									});
								}
							}
							else
							{
								Label label3 = this.lblMessage;
								label3.Text = label3.Text + "用户的角色已经是：" + value3 + " 角色<br/>";
							}
						}
						else
						{
							Label label4 = this.lblMessage;
							label4.Text += "用户不存在!";
						}
					}
				}
				if (num == 0)
				{
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
				}
				this.GetUsers();
			}
			catch (Exception ex)
			{
				this.lblMessage.Text = ex.Message;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000095DC File Offset: 0x000077DC
		protected void btnCancelRoles_Click(object sender, EventArgs e)
		{
			try
			{
				this.lblMessage.Text = "";
				int num = 0;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.gvOnlineUsers.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						Guid userId = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("hid_ColumnId");
						int columnId = int.Parse(hiddenField.Value);
						this.modelUsers = this.bllUsers.GetModel(userId);
						if (this.modelUsers != null)
						{
							string value = this.hid_role_SelectedRole.Value;
							string value2 = this.hid_role_SelectedRoleName.Value;
							if (string.IsNullOrEmpty(value))
							{
								throw new Exception("请选择角色！");
							}
							string[] array = value.Split(new char[]
							{
								'$'
							});
							if (base.RoleLevel.Contains(1.ToString()))
							{
								if (this.bll_UsersInRoles.Exists(userId, array[0], int.Parse(array[1])))
								{
									this.bll_UsersInRoles.Delete(userId, array[0], int.Parse(array[1]));
									stringBuilder.Append(string.Concat(new string[]
									{
										"取消用户：",
										this.modelUsers.UserName,
										" 角色：",
										value2,
										" 成功!<br/>"
									}));
								}
								else
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>",
										this.modelUsers.UserName,
										" 不存在：",
										value2,
										" 角色!"
									}));
								}
							}
							else if (this.bll_UsersInRoles.Exists(userId, "Admin", columnId) || this.bll_UsersInRoles.Exists(userId, "Administrator", columnId) || this.bll_UsersInRoles.Exists(userId, "Administrators", columnId))
							{
								stringBuilder.Append("<li>" + this.modelUsers.UserName + " 的角色级别等于或高于当前用户</li>");
							}
							else if (this.bll_UsersInRoles.Exists(userId, array[0], int.Parse(array[1])))
							{
								this.bll_UsersInRoles.Delete(userId, array[0], int.Parse(array[1]));
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>",
									this.modelUsers.UserName,
									" 不存在：",
									value2,
									" 角色!"
								}));
							}
						}
					}
				}
				if (num == 0)
				{
					ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
				}
				this.lblMessage.Text = stringBuilder.ToString();
				this.GetUsers();
			}
			catch (Exception ex)
			{
				this.lblMessage.Text = ex.Message;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00009968 File Offset: 0x00007B68
		protected void btnUnLock_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			int num = 0;
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					MembershipUser user = Membership.GetUser(new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (user != null)
					{
						user.UnlockUser();
					}
				}
			}
			if (num == 0)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
			}
			this.GetUsers();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00009A58 File Offset: 0x00007C58
		protected void btnIsProve_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					MembershipUser user = Membership.GetUser(new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (user != null)
					{
						user.IsApproved = true;
						Membership.UpdateUser(user);
					}
				}
			}
			if (num == 0)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
			}
			this.GetUsers();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00009B40 File Offset: 0x00007D40
		protected void btnIsProveNo_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			int num = 0;
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					MembershipUser user = Membership.GetUser(new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (user != null)
					{
						user.IsApproved = false;
						Membership.UpdateUser(user);
					}
				}
			}
			if (num == 0)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
			}
			this.GetUsers();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00009C38 File Offset: 0x00007E38
		protected void btnResetPassword_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				HyperLink hyperLink = (HyperLink)gridViewRow.FindControl("hlUserName");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid guid = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
					string text = hyperLink.Text;
					string text2 = this.txtNewPassword.Text.Trim();
					if (this.bll_roles.GetUserIsUnder(guid, base.modelAreaUser.ColumnPath, new Guid(base.UserId)))
					{
						if (this.bllUsers.ResetPassword(text, text2))
						{
							aspnet_Membership2 = aspnet_Membership.GetModel(guid);
							aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
							aspnet_Membership.Update(aspnet_Membership2);
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>重置用户",
								text,
								"密码成功! 新密码为:",
								text2,
								"</li>"
							}));
						}
						else
						{
							stringBuilder.Append("<li>重置用户" + text + "密码失败!</li>");
						}
					}
					else
					{
						stringBuilder.Append("<li>" + text + " 的角色级别等于或高于当前用户</li>");
					}
				}
			}
			if (num == 0)
			{
				ScriptManager.RegisterStartupScript(this.UpdatePanel1, base.GetType(), "MyScript", "alert(\"请选择要操作的项目！\");", true);
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.GetUsers();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00009E58 File Offset: 0x00008058
		private void BindApps()
		{
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			DataSet list = aspnet_Applications.GetList("");
			this.ddlViewApps.DataSource = list;
			this.ddlViewApps.DataTextField = "Description";
			this.ddlViewApps.DataValueField = "ApplicationId";
			this.ddlViewApps.DataBind();
			this.ddlApps.DataSource = list;
			this.ddlApps.DataTextField = "Description";
			this.ddlApps.DataValueField = "ApplicationId";
			this.ddlApps.DataBind();
			this.ddlUserAuthorityApps.DataSource = list;
			this.ddlUserAuthorityApps.DataTextField = "Description";
			this.ddlUserAuthorityApps.DataValueField = "ApplicationId";
			this.ddlUserAuthorityApps.DataBind();
			this.ddlUserAuthorityApps.Items.Insert(0, new ListItem("==所有子系统权限==", ""));
			this.bindDDLRoles();
			this.bindDDLlViewByRoles();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00009F48 File Offset: 0x00008148
		protected void ddlViewByRoles_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetUsers();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00009F50 File Offset: 0x00008150
		protected void ddlViewApps_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.bindDDLlViewByRoles();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00009F58 File Offset: 0x00008158
		private void bindDDLlViewByRoles()
		{
			string text = this.getRoleWhere();
			if (!this.ddlViewApps.SelectedValue.Equals(""))
			{
				text += string.Format(" and  ApplicationId='{0}'", this.ddlViewApps.SelectedValue);
			}
			DataSet list = this.bll_roles.GetList(0, text, "ColumnDepth,ColumnID,IsSub");
			this.ddlViewByRoles.DataSource = list;
			this.ddlViewByRoles.DataTextField = "Description";
			this.ddlViewByRoles.DataValueField = "RoleNameColumnIdPathDelpth";
			this.ddlViewByRoles.DataBind();
			ListItem item = new ListItem("所有角色", "");
			this.ddlViewByRoles.Items.Insert(0, item);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000A00B File Offset: 0x0000820B
		protected void ddlApps_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.bindDDLRoles();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000A013 File Offset: 0x00008213
		private void bindDDLRoles()
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000A018 File Offset: 0x00008218
		protected void btnClearUserAuthority_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				Label label = (Label)gridViewRow.FindControl("lblCnName");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid userId = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
					YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
					if (aspnet_UsersAuthority.Delete(userId))
					{
						stringBuilder.AppendFormat("<li>清除用户：{0} 所在子系统：{1} 的用户权限成功！</li>", label.Text, this.ddlUserAuthorityApps.SelectedItem.Text);
					}
					else
					{
						stringBuilder.AppendFormat("<li>清除用户：{0} 所在子系统：{1} 的用户权限失败，可能子系统没有配置用户权限！</li>", label.Text, this.ddlUserAuthorityApps.SelectedItem.Text);
					}
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this, "请选择要操作的项目！");
				return;
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000A170 File Offset: 0x00008370
		protected void btnExport_Click(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				this.lblMessage.Text = "只有超级管理员才具有该权限！";
				return;
			}
			if (this.hid_search_columnPath.Value.Split(new char[]
			{
				'|'
			}).Length < 4)
			{
				this.lblMessage.Text = "请选择学校！";
				return;
			}
			DataSet dataSet = new DataSet();
			if (this.ddlSearchRoleLevel.SelectedValue == "8")
			{
				string where = this.getWhere();
				string vwName = " aspnet_Membership a  inner JOIN JC_FamilyInfos c ON a.UserId=c.UserId ";
				string fldName = "'' as '姓名',a.UserName as '帐号','' as '微信号',c.TelPhone as '手机号',a.UserId,a.DPassword 密码";
				dataSet = GetRecordByPageOrder.GetListByVW(vwName, 0, fldName, where + " and c.TelPhone<>''", "a.CreateDate desc", DbHelperSQL.CommonConnection);
			}
			else
			{
				string where2 = this.getWhere();
				string vwName2 = " aspnet_Membership a ";
				string fldName2 = "'' as '姓名',a.UserName as '帐号','' as '微信号',a.MobilePhone as '手机号',a.UserId,a.DPassword 密码";
				dataSet = GetRecordByPageOrder.GetListByVW(vwName2, 0, fldName2, where2, "a.CreateDate desc", DbHelperSQL.CommonConnection);
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["姓名"] = this.bllUsers.GetCName(new Guid(dataRow["UserId"].ToString()));
					if (!string.IsNullOrEmpty(dataRow["手机号"].ToString()) && this.ddlSearchRoleLevel.SelectedValue != "8")
					{
						dataRow["手机号"] = DESEncrypt.Decrypt(dataRow["手机号"].ToString());
					}
					if (!string.IsNullOrEmpty(dataRow["密码"].ToString()))
					{
						dataRow["密码"] = DESEncrypt.Decrypt(dataRow["密码"].ToString(), "t@oZh1#888~");
					}
				}
				dataSet.Tables[0].Columns.Remove("UserId");
				dataSet.Tables[0].Columns.Add("邮箱", typeof(string));
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = "所在部门";
				dataColumn.DataType = typeof(int);
				dataSet.Tables[0].Columns.Add(dataColumn);
				dataSet.Tables[0].Columns.Add("职位", typeof(string));
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "通讯录数据.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				this.hlDownload.NavigateUrl = text;
				this.hlDownload.Text = "通讯录数据.xls";
				return;
			}
			this.lblMessage.Text = "未找到用户！";
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000A4C8 File Offset: 0x000086C8
		protected void btnGetPwd_Click(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvOnlineUsers.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem");
				Label label = (Label)gridViewRow.FindControl("lblCnName");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid userId = new Guid(this.gvOnlineUsers.DataKeys[gridViewRow.RowIndex][0].ToString());
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(userId);
					if (model != null)
					{
						try
						{
							if (string.IsNullOrWhiteSpace(model.DPassword))
							{
								stringBuilder.AppendFormat("<li>用户 {0} 的密码未知，请先重置密码！</li>", label.Text);
							}
							else
							{
								stringBuilder.AppendFormat("<li>用户 {0} 的密码是：{1} </li>", label.Text, DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~"));
							}
							continue;
						}
						catch (Exception ex)
						{
							stringBuilder.AppendFormat("<li>用户 {0} 的密码数据错误：{1}！</li>", label.Text, ex.Message);
							continue;
						}
					}
					stringBuilder.AppendFormat("<li>用户 {0} 信息不存在！", label.Text);
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this, "请选择要操作的项目！");
				return;
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x040001A6 RID: 422
		private string api_key = "7ad11060c7480f366c2e2c54b5fb35e2";

		// Token: 0x040001A7 RID: 423
		private string secret = "a25ddd77813d797c44f56d9a8e002e05";

		// Token: 0x040001A8 RID: 424
		private string url = "http://localhost/bbs/";

		// Token: 0x040001A9 RID: 425
		private int totalUsers;

		// Token: 0x040001AA RID: 426
		private string _strOrderCondition = "CreateDate desc";

		// Token: 0x040001AB RID: 427
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040001AC RID: 428
		private YunEdu.Model.aspnet_Users modelUsers = new YunEdu.Model.aspnet_Users();

		// Token: 0x040001AD RID: 429
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040001AE RID: 430
		private YunEdu.Model.aspnet_Roles model_roles = new YunEdu.Model.aspnet_Roles();

		// Token: 0x040001AF RID: 431
		private YunEdu.BLL.aspnet_UsersInRoles bll_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x040001B0 RID: 432
		private YunEdu.Model.aspnet_UsersInRoles model_UsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();

		// Token: 0x040001B1 RID: 433
		protected int _UserColumnId;

		// Token: 0x040001B2 RID: 434
		protected int _UserColumnDepth;

		// Token: 0x040001B3 RID: 435
		protected string _UserColumnPath = "";

		// Token: 0x040001B4 RID: 436
		protected HtmlForm form1;

		// Token: 0x040001B5 RID: 437
		protected ScriptManager ScriptManager1;

		// Token: 0x040001B6 RID: 438
		protected Panel pnSearch;

		// Token: 0x040001B7 RID: 439
		protected DropDownList ddlPageSize;

		// Token: 0x040001B8 RID: 440
		protected UpdatePanel UpdatePanel2;

		// Token: 0x040001B9 RID: 441
		protected DropDownList ddlViewApps;

		// Token: 0x040001BA RID: 442
		protected DropDownList ddlViewByRoles;

		// Token: 0x040001BB RID: 443
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x040001BC RID: 444
		protected DropDownList ddlA2;

		// Token: 0x040001BD RID: 445
		protected DropDownList ddlA3;

		// Token: 0x040001BE RID: 446
		protected DropDownList ddlA4;

		// Token: 0x040001BF RID: 447
		protected DropDownList ddlA5;

		// Token: 0x040001C0 RID: 448
		protected DropDownList ddlSearchType;

		// Token: 0x040001C1 RID: 449
		protected TextBox txtUserName;

		// Token: 0x040001C2 RID: 450
		protected CheckBox chkSearh;

		// Token: 0x040001C3 RID: 451
		protected Button btnSearch;

		// Token: 0x040001C4 RID: 452
		protected UpdatePanel UpdatePanel1;

		// Token: 0x040001C5 RID: 453
		protected GridView gvOnlineUsers;

		// Token: 0x040001C6 RID: 454
		protected AspNetPager AspNetPager1;

		// Token: 0x040001C7 RID: 455
		protected Panel pnlAdminCommon;

		// Token: 0x040001C8 RID: 456
		protected Button btnDel;

		// Token: 0x040001C9 RID: 457
		protected Button btnUnLock;

		// Token: 0x040001CA RID: 458
		protected Button btnIsProve;

		// Token: 0x040001CB RID: 459
		protected Button btnIsProveNo;

		// Token: 0x040001CC RID: 460
		protected Button btnGetPwd;

		// Token: 0x040001CD RID: 461
		protected Panel pnlPwd;

		// Token: 0x040001CE RID: 462
		protected Button btnResetPassword;

		// Token: 0x040001CF RID: 463
		protected TextBox txtNewPassword;

		// Token: 0x040001D0 RID: 464
		protected Button btnExport;

		// Token: 0x040001D1 RID: 465
		protected Panel pnlUserAuthority;

		// Token: 0x040001D2 RID: 466
		protected Button btnClearUserAuthority;

		// Token: 0x040001D3 RID: 467
		protected DropDownList ddlUserAuthorityApps;

		// Token: 0x040001D4 RID: 468
		protected Button btnFindAccount;

		// Token: 0x040001D5 RID: 469
		protected Panel pnlRole;

		// Token: 0x040001D6 RID: 470
		protected DropDownList ddlApps;

		// Token: 0x040001D7 RID: 471
		protected DropDownList ddlRoleRoleLevel;

		// Token: 0x040001D8 RID: 472
		protected DropDownList ddlR2;

		// Token: 0x040001D9 RID: 473
		protected DropDownList ddlR3;

		// Token: 0x040001DA RID: 474
		protected DropDownList ddlR4;

		// Token: 0x040001DB RID: 475
		protected DropDownList ddlR5;

		// Token: 0x040001DC RID: 476
		protected DropDownList ddlRoles;

		// Token: 0x040001DD RID: 477
		protected Button btnAddRoles;

		// Token: 0x040001DE RID: 478
		protected Button btnCancelRoles;

		// Token: 0x040001DF RID: 479
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001E0 RID: 480
		protected UpdatePanel UpdatePanel3;

		// Token: 0x040001E1 RID: 481
		protected Label lblMessage;

		// Token: 0x040001E2 RID: 482
		protected HyperLink hlDownload;

		// Token: 0x040001E3 RID: 483
		protected HiddenField hid_UserColumnId;

		// Token: 0x040001E4 RID: 484
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x040001E5 RID: 485
		protected HiddenField hid_UserColumnPath;

		// Token: 0x040001E6 RID: 486
		protected HiddenField hid_search_columnId;

		// Token: 0x040001E7 RID: 487
		protected HiddenField hid_search_columnPath;

		// Token: 0x040001E8 RID: 488
		protected HiddenField hid_role_columnId;

		// Token: 0x040001E9 RID: 489
		protected HiddenField hid_role_columnPath;

		// Token: 0x040001EA RID: 490
		protected HiddenField hid_role_SelectedRole;

		// Token: 0x040001EB RID: 491
		protected HiddenField hid_role_SelectedRoleName;
	}
}
