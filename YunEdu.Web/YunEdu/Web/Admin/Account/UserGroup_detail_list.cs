using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000018 RID: 24
	public class UserGroup_detail_list : AdminCommonJC
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00006D30 File Offset: 0x00004F30
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindGroup();
				if (this.ddlGroup.Items.Count > 0)
				{
					this.ddlGroup.SelectedIndex = 1;
					this.hidGroupId.Value = this.ddlGroup.SelectedValue;
				}
				this.BindData();
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006D86 File Offset: 0x00004F86
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006D90 File Offset: 0x00004F90
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserGroup_detail a left join UserGroup b on a.GroupId=b.Id", where, DbHelperSQL.CommonConnection);
			DataSet list = GetRecordByPageOrder.GetList("UserGroup_detail a left join UserGroup b on a.GroupId=b.Id", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.GroupName", where, "a.UserCName", DbHelperSQL.CommonConnection);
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
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006E7C File Offset: 0x0000507C
		private void BindGroup()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlGroup, null, "", "GroupName", "Id", "请选择分组", "");
			DataTable dt = this.bll_group.GetList(string.Concat(new object[]
			{
				"ColumnID=",
				base.modelAreaUser.ColumnID,
				" and Creator='",
				base.UserId,
				"'"
			})).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGroup, dt, "", "GroupName", "Id", "请选择分组", "");
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006F2C File Offset: 0x0000512C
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

		// Token: 0x0600007B RID: 123 RVA: 0x00006FC0 File Offset: 0x000051C0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			Guid applicationId = this.bll_application.GetApplicationId("/");
			foreach (object obj in this.gvGroups.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					YunEdu.Model.UserGroup_detail model = this.bll_userGroup_detail.GetModel(new Guid(this.gvGroups.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null)
					{
						YunEdu.Model.aspnet_Roles model2 = this.bll_roles.GetModel(applicationId, "GonWenReceiver", model.ColumnID.Value);
						if (model2 != null && this.bll_usersInRoles.Exists(model.UserId, model2.RoleName, model.ColumnID.Value))
						{
							this.bll_usersInRoles.Delete(model.UserId, model2.RoleId, model.ColumnID.Value);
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

		// Token: 0x0600007C RID: 124 RVA: 0x0000716C File Offset: 0x0000536C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00007174 File Offset: 0x00005374
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000717C File Offset: 0x0000537C
		protected void gvGroups_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblAreaName") as Label;
				if ((base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString())) && dataRowView != null && dataRowView["ColumnID"] != null && !string.IsNullOrEmpty(dataRowView["ColumnID"].ToString()))
				{
					label.Text = this.bllArea.GetModel(int.Parse(dataRowView["ColumnID"].ToString())).AreaName;
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00007258 File Offset: 0x00005458
		protected void btnAddUser_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidAddUsers.Value) && !string.IsNullOrEmpty(this.hidGroupId.Value))
			{
				string[] array = this.hidAddUsers.Value.Split(new char[]
				{
					','
				});
				Guid guid = new Guid(this.hidGroupId.Value);
				this.bll_application.GetApplicationId("/");
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text) && this.bll_userGroup_detail.GetRecordCount(string.Concat(new object[]
					{
						"GroupId='",
						guid,
						"' and UserId='",
						text,
						"'"
					})) <= 0)
					{
						YunEdu.Model.UserGroup_detail userGroup_detail = new YunEdu.Model.UserGroup_detail();
						YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(new Guid(text));
						userGroup_detail.ColumnID = new int?(model.ColumnID);
						userGroup_detail.ColumnPath = model.ColumnPath;
						userGroup_detail.GroupId = guid;
						userGroup_detail.UserId = model.UserId;
						userGroup_detail.UserCName = this.bll_users.GetCName(model.UserId);
						this.bll_userGroup_detail.Add(userGroup_detail);
					}
				}
			}
			MessageBox.Show(this, "添加成功！");
			this.BindData();
		}

		// Token: 0x0400014F RID: 335
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000150 RID: 336
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000151 RID: 337
		private YunEdu.BLL.UserGroup bll_group = new YunEdu.BLL.UserGroup();

		// Token: 0x04000152 RID: 338
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000153 RID: 339
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000154 RID: 340
		private YunEdu.BLL.aspnet_UsersInRoles bll_usersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x04000155 RID: 341
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000156 RID: 342
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000157 RID: 343
		private YunEdu.BLL.UserGroup_detail bll_userGroup_detail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000158 RID: 344
		protected HtmlForm form1;

		// Token: 0x04000159 RID: 345
		protected Panel pnlAdminTop;

		// Token: 0x0400015A RID: 346
		protected DropDownList ddlGroup;

		// Token: 0x0400015B RID: 347
		protected TextBox txtName;

		// Token: 0x0400015C RID: 348
		protected Button btnSearch;

		// Token: 0x0400015D RID: 349
		protected GridView gvGroups;

		// Token: 0x0400015E RID: 350
		protected Panel pnlPage;

		// Token: 0x0400015F RID: 351
		protected AspNetPager AspNetPager1;

		// Token: 0x04000160 RID: 352
		protected Panel pnlButtons;

		// Token: 0x04000161 RID: 353
		protected Button btnDel;

		// Token: 0x04000162 RID: 354
		protected HtmlInputButton btnAdd;

		// Token: 0x04000163 RID: 355
		protected Button btnAddUser;

		// Token: 0x04000164 RID: 356
		protected HiddenField hidGroupId;

		// Token: 0x04000165 RID: 357
		protected HiddenField hidAddUsers;
	}
}
