using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace OA.Web.oa.Admin.UserGroup
{
	// Token: 0x020000AB RID: 171
	public class UserGroup_detail_list : AdminCommonJC
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00042638 File Offset: 0x00040838
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.userid.Value = base.UserId;
				this.BindGroup();
				if (this.ddlGroup.Items.Count > 0)
				{
					this.ddlGroup.SelectedIndex = 1;
					this.hidGroupId.Value = this.ddlGroup.SelectedValue;
				}
				this.BindData();
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0004269F File Offset: 0x0004089F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000426B0 File Offset: 0x000408B0
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserGroup_detail a left join UserGroup b on a.GroupId=b.Id", where, DbHelperSQL.CommonConnection);
			DataSet list = GetRecordByPageOrder.GetList("UserGroup_detail a left join UserGroup b on a.GroupId=b.Id", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.GroupName,b.Creator", where, "a.UserCName", DbHelperSQL.CommonConnection);
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				this.gvGroups.Columns[2].Visible = true;
			}
			else
			{
				this.gvGroups.Columns[2].Visible = false;
			}
			this.gvGroups.DataSource = list;
			this.gvGroups.DataBind();
			if (this.AspNetPager1.RecordCount > 0)
			{
				this.currentDataCreator.Value = list.Tables[0].Rows[0]["Creator"].ToString();
				return;
			}
			this.currentDataCreator.Value = "";
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000427EC File Offset: 0x000409EC
		private void BindGroup()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlGroup, null, "", "GroupName", "Id", "请选择分组", "");
			DataTable dt = this.bll_group.GetList(string.Concat(new object[]
			{
				"(ColumnID=",
				base.modelAreaUser.ColumnID,
				" and Creator='",
				base.UserId,
				"') or IsDefault=1 order by OrderId"
			})).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGroup, dt, "", "GroupName", "Id", "请选择分组", "");
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0004289C File Offset: 0x00040A9C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.hidGroupId.Value))
			{
				stringBuilder.Append(" a.GroupId='" + this.hidGroupId.Value + "'");
			}
			else
			{
				stringBuilder.Append(" 1=2 ");
			}
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.UserCName like '{0}%'", DataSecurity.FilteSQLStr(this.txtName.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00042930 File Offset: 0x00040B30
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.currentDataCreator.Value == Guid.Empty.ToString())
			{
				if (this.isEditDefaultGroup.Value == "0")
				{
					MessageBox.Show(this, "无权限对系统默认分组进行删除操作！");
					return;
				}
			}
			else if (this.currentDataCreator.Value != base.UserId)
			{
				MessageBox.Show(this, "该默认分组不是你创建，无权限进行删除操作！");
				return;
			}
			int num = 0;
			int num2 = 0;
			this.bll_application.GetApplicationId("/");
			foreach (object obj in this.gvGroups.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					OA.Model.UserGroup_detail model = this.bll_userGroup_detail.GetModel(new Guid(this.gvGroups.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null)
					{
						OA.Model.UserGroup model2 = this.bll_group.GetModel(model.GroupId);
						if (model2.IsDefault)
						{
							DataTable dataTable = this.bll_userGroup_detail.GetList(" UserId='" + model.UserId + "'").Tables[0];
							int num3 = 0;
							if (dataTable.Rows.Count > 0)
							{
								for (int i = 0; i < dataTable.Rows.Count; i++)
								{
									string strWhere = string.Format(" Id='{0}' and IsSystem=1", dataTable.Rows[i]["GroupId"].ToString());
									DataTable dataTable2 = this.bll_group.GetList(strWhere).Tables[0];
									if (dataTable2.Rows.Count > 0)
									{
										num3++;
									}
								}
							}
							if (num3 < 2)
							{
								string roleName = "";
								if (model2.RoleLevel.Value == 3)
								{
									roleName = "xianshouwen";
								}
								if (model2.RoleLevel.Value == 4)
								{
									roleName = "xiaoshouwen";
								}
								YunEdu.Model.aspnet_Roles model3 = this.bll_roles.GetModel(roleName, model.ColumnID.Value);
								if (model3 != null && this.bll_usersInRoles.Exists(model.UserId, model3.RoleName, model.ColumnID.Value))
								{
									this.bll_usersInRoles.Delete(model.UserId, model3.RoleId, model.ColumnID.Value);
								}
							}
						}
						if (!this.bll_userGroup_detail.Delete(model.Id))
						{
							num++;
						}
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00042C60 File Offset: 0x00040E60
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00042C68 File Offset: 0x00040E68
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00042C70 File Offset: 0x00040E70
		protected void gvGroups_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblAreaName") as Label;
				if ((base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString())) && dataRowView != null && dataRowView["ColumnID"] != null && !string.IsNullOrEmpty(dataRowView["ColumnID"].ToString()))
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(dataRowView["ColumnID"].ToString()));
					if (this.modelArea != null)
					{
						label.Text = this.modelArea.AreaName;
					}
				}
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00042D60 File Offset: 0x00040F60
		protected void btnAddUser_Click(object sender, EventArgs e)
		{
			string text = "";
			if (!string.IsNullOrEmpty(this.hidAddUsers.Value) && !string.IsNullOrEmpty(this.hidGroupId.Value))
			{
				string[] array = this.hidAddUsers.Value.Split(new char[]
				{
					','
				});
				Guid guid = new Guid(this.hidGroupId.Value);
				Guid applicationId = this.bll_application.GetApplicationId("/");
				foreach (string text2 in array)
				{
					if (!string.IsNullOrEmpty(text2) && this.bll_userGroup_detail.GetRecordCount(string.Concat(new object[]
					{
						"GroupId='",
						guid,
						"' and UserId='",
						text2,
						"'"
					})) <= 0)
					{
						OA.Model.UserGroup_detail userGroup_detail = new OA.Model.UserGroup_detail();
						OA.Model.aspnet_Membership model = this.bll_membership.GetModel(new Guid(text2));
						userGroup_detail.ColumnID = new int?(model.ColumnID);
						userGroup_detail.ColumnPath = model.ColumnPath;
						userGroup_detail.GroupId = guid;
						userGroup_detail.UserId = model.UserId;
						userGroup_detail.UserCName = this.bll_users.GetCName(model.UserId);
						OA.Model.UserGroup model2 = this.bll_group.GetModel(guid);
						if (model2.IsDefault)
						{
							string roleName = "";
							if (model2.RoleLevel.Value == 3)
							{
								roleName = "xianshouwen";
							}
							if (model2.RoleLevel.Value == 4)
							{
								roleName = "xiaoshouwen";
							}
							YunEdu.Model.aspnet_Roles model3 = this.bll_roles.GetModel(applicationId, roleName, model.ColumnID);
							if (model3 != null)
							{
								this.bll_userGroup_detail.Add(userGroup_detail);
								if (!this.bll_usersInRoles.Exists(model.UserId, model3.RoleName, model.ColumnID))
								{
									YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();
									aspnet_UsersInRoles.RoleId = model3.RoleId;
									aspnet_UsersInRoles.UserId = model.UserId;
									aspnet_UsersInRoles.ColumnID = model3.ColumnID;
									aspnet_UsersInRoles.ColumnDepth = model3.ColumnDepth;
									aspnet_UsersInRoles.ColumnPath = model3.ColumnPath;
									this.bll_usersInRoles.Add(aspnet_UsersInRoles);
								}
							}
							else
							{
								text = text + userGroup_detail.UserCName + "|";
							}
						}
						else
						{
							this.bll_userGroup_detail.Add(userGroup_detail);
						}
					}
				}
				if (text == "")
				{
					MessageBox.Show(this, "添加成功！");
				}
				else
				{
					text = text.Remove(text.Length - 1, 1);
					MessageBox.Show(this, "用户:" + text + ",所在地区没有收文角色！");
				}
			}
			else
			{
				MessageBox.Show(this, "未选择用户！");
			}
			this.BindData();
		}

		// Token: 0x04000840 RID: 2112
		private OA.Model.BM_Areas modelArea = new OA.Model.BM_Areas();

		// Token: 0x04000841 RID: 2113
		private OA.BLL.BM_Areas bllArea = new OA.BLL.BM_Areas();

		// Token: 0x04000842 RID: 2114
		private OA.BLL.UserGroup bll_group = new OA.BLL.UserGroup();

		// Token: 0x04000843 RID: 2115
		private OA.BLL.aspnet_Membership bll_membership = new OA.BLL.aspnet_Membership();

		// Token: 0x04000844 RID: 2116
		private OA.BLL.aspnet_Applications bll_application = new OA.BLL.aspnet_Applications();

		// Token: 0x04000845 RID: 2117
		private YunEdu.BLL.aspnet_UsersInRoles bll_usersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x04000846 RID: 2118
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000847 RID: 2119
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x04000848 RID: 2120
		private OA.BLL.UserGroup_detail bll_userGroup_detail = new OA.BLL.UserGroup_detail();

		// Token: 0x04000849 RID: 2121
		protected HtmlForm form1;

		// Token: 0x0400084A RID: 2122
		protected Panel pnlAdminTop;

		// Token: 0x0400084B RID: 2123
		protected DropDownList ddlGroup;

		// Token: 0x0400084C RID: 2124
		protected TextBox txtName;

		// Token: 0x0400084D RID: 2125
		protected Button btnSearch;

		// Token: 0x0400084E RID: 2126
		protected GridView gvGroups;

		// Token: 0x0400084F RID: 2127
		protected Panel pnlPage;

		// Token: 0x04000850 RID: 2128
		protected AspNetPager AspNetPager1;

		// Token: 0x04000851 RID: 2129
		protected Panel pnlButtons;

		// Token: 0x04000852 RID: 2130
		protected Button btnDel;

		// Token: 0x04000853 RID: 2131
		protected HtmlInputButton btnAdd;

		// Token: 0x04000854 RID: 2132
		protected Button btnAddUser;

		// Token: 0x04000855 RID: 2133
		protected Button btnEditDefaultGroup;

		// Token: 0x04000856 RID: 2134
		protected HtmlInputHidden userid;

		// Token: 0x04000857 RID: 2135
		protected HtmlInputHidden currentDataCreator;

		// Token: 0x04000858 RID: 2136
		protected HtmlInputHidden isEditDefaultGroup;

		// Token: 0x04000859 RID: 2137
		protected HiddenField hidGroupId;

		// Token: 0x0400085A RID: 2138
		protected HiddenField hidAddUsers;
	}
}
