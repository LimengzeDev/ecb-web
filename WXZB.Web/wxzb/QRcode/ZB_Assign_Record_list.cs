using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000013 RID: 19
	public class ZB_Assign_Record_list : AdminCommonJC
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00007630 File Offset: 0x00005830
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["projectId"], out this._projectId);
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				DataTable dt = this.bllArea.GetList("ParentID=" + base.modelAreaUser.ColumnID.ToString() + " and IsSub=0 and IsSchool=1").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSchools, dt, "", "AreaName", "ColumnId", "请选择", "");
				this.BindData();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000076DC File Offset: 0x000058DC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (this._projectId != Guid.Empty)
			{
				stringBuilder.Append(" and ProjectId='" + this._projectId + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlSchools.SelectedValue))
			{
				stringBuilder.Append(" and SchoolId=" + this.ddlSchools.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				stringBuilder.Append(" and CreateTime>=CONVERT(datetime, '" + DateTime.Parse(this.txtBegin.Text.Trim()).ToString("yyyy-MM-dd 00:00:00") + "',120)");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" and CreateTime<=CONVERT(datetime, '" + DateTime.Parse(this.txtEnd.Text.Trim()).ToString("yyyy-MM-dd 23:59:59") + "',120)");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00007834 File Offset: 0x00005A34
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_Assign_Record a left join BM_Areas b on a.ColumnId=b.ColumnId left join ZB_Project c on a.ProjectId=c.Id left join BM_Areas d on a.SchoolId=d.ColumnId", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_Assign_Record a left join BM_Areas b on a.ColumnId=b.ColumnId left join ZB_Project c on a.ProjectId=c.Id left join BM_Areas d on a.SchoolId=d.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName,c.ProjectName,c.ProjectNo,d.AreaName AssignAreaName", where, "CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000078A5 File Offset: 0x00005AA5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000078B0 File Offset: 0x00005AB0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblCreator") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (dataRowView != null)
				{
					label.Text = this.bllUsers.GetCName(new Guid(dataRowView["Creator"].ToString()));
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000792D File Offset: 0x00005B2D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000093 RID: 147
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000094 RID: 148
		private aspnet_Users bllUsers = new aspnet_Users();

		// Token: 0x04000095 RID: 149
		private ZB_Project bllProject = new ZB_Project();

		// Token: 0x04000096 RID: 150
		private Guid _projectId;

		// Token: 0x04000097 RID: 151
		protected HtmlForm form1;

		// Token: 0x04000098 RID: 152
		protected Panel pnlSelect;

		// Token: 0x04000099 RID: 153
		protected DropDownList ddlSchools;

		// Token: 0x0400009A RID: 154
		protected TextBox txtBegin;

		// Token: 0x0400009B RID: 155
		protected TextBox txtEnd;

		// Token: 0x0400009C RID: 156
		protected Button btnSearch;

		// Token: 0x0400009D RID: 157
		protected GridView gvInfo;

		// Token: 0x0400009E RID: 158
		protected AspNetPager AspNetPager1;
	}
}
