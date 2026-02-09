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
	// Token: 0x0200001A RID: 26
	public class UserGroup_list : AdminCommonJC
	{
		// Token: 0x06000086 RID: 134 RVA: 0x000077EC File Offset: 0x000059EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000077FC File Offset: 0x000059FC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00007808 File Offset: 0x00005A08
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" a.ColumnID={0} and Creator='{1}'", base.modelAreaUser.ColumnID, base.UserId);
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.GroupName like '{0}%'", DataSecurity.FilteSQLStr(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000787C File Offset: 0x00005A7C
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserGroup a", where, DbHelperSQL.CommonConnection);
			DataSet list = GetRecordByPageOrder.GetList("UserGroup a", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*", where, "a.ColumnId", DbHelperSQL.CommonConnection);
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				this.gvGroups.Columns[1].Visible = true;
			}
			else
			{
				this.gvGroups.Columns[1].Visible = false;
			}
			this.gvGroups.DataSource = list;
			this.gvGroups.DataBind();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00007966 File Offset: 0x00005B66
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000796E File Offset: 0x00005B6E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007978 File Offset: 0x00005B78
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
					YunEdu.Model.UserGroup model = this.bll_group.GetModel(new Guid(this.gvGroups.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null)
					{
						DataSet listByGroupId = this.bll_userGroup_detail.GetListByGroupId(model.Id);
						if (listByGroupId != null && listByGroupId.Tables.Count > 0 && listByGroupId.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listByGroupId.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								Guid userId = new Guid(dataRow["UserId"].ToString());
								YunEdu.Model.aspnet_Roles model2 = this.bll_roles.GetModel(applicationId, "GonWenReceiver", model.ColumnID.Value);
								if (model2 != null && this.bll_usersInRoles.Exists(userId, model2.RoleName, int.Parse(dataRow["ColumnID"].ToString())))
								{
									this.bll_usersInRoles.Delete(userId, model2.RoleId, model.ColumnID.Value);
								}
								this.bll_userGroup_detail.Delete(new Guid(dataRow["Id"].ToString()));
							}
						}
						if (!this.bll_group.Delete(model.Id))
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

		// Token: 0x0600008D RID: 141 RVA: 0x00007C0C File Offset: 0x00005E0C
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

		// Token: 0x04000172 RID: 370
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000173 RID: 371
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000174 RID: 372
		private YunEdu.BLL.UserGroup bll_group = new YunEdu.BLL.UserGroup();

		// Token: 0x04000175 RID: 373
		private YunEdu.BLL.UserGroup_detail bll_userGroup_detail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000176 RID: 374
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000177 RID: 375
		private YunEdu.BLL.aspnet_UsersInRoles bll_usersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x04000178 RID: 376
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000179 RID: 377
		protected HtmlForm form1;

		// Token: 0x0400017A RID: 378
		protected Panel pnlAdminTop;

		// Token: 0x0400017B RID: 379
		protected TextBox txtSearch;

		// Token: 0x0400017C RID: 380
		protected Button btnSearch;

		// Token: 0x0400017D RID: 381
		protected GridView gvGroups;

		// Token: 0x0400017E RID: 382
		protected Panel pnlPage;

		// Token: 0x0400017F RID: 383
		protected AspNetPager AspNetPager1;

		// Token: 0x04000180 RID: 384
		protected Panel pnlButtons;

		// Token: 0x04000181 RID: 385
		protected Button btnDel;

		// Token: 0x04000182 RID: 386
		protected HtmlInputButton btnAdd;
	}
}
