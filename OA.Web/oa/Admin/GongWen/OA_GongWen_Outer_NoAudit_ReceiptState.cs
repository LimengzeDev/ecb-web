using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000042 RID: 66
	public class OA_GongWen_Outer_NoAudit_ReceiptState : AdminCommonJC
	{
		// Token: 0x060001AF RID: 431 RVA: 0x00025604 File Offset: 0x00023804
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this._gongwenId);
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0002565C File Offset: 0x0002385C
		private void BindData()
		{
			string text = "OA_GongWen_Outer_NoAudit_View a left join aspnet_Membership b on a.Viewer=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.ColumnId,a.IsRead desc";
			string strWhere = "GongWenId='" + this._gongwenId + "'";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, strWhere, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, strWhere, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000256DF File Offset: 0x000238DF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000256E8 File Offset: 0x000238E8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblArea");
				Label label2 = (Label)e.Row.FindControl("lblIsRead");
				int num = int.Parse(dataRowView["ColumnId"].ToString());
				int num2 = int.Parse(dataRowView["IsRead"].ToString());
				label2.Text = ((num2 == 1) ? "已签收" : "未签收");
				if (num == base.modelAreaUser.ColumnID && base.modelAreaUser.ColumnDepth == 3)
				{
					DataSet orgUserInfos = this.bll_teacherDept.GetOrgUserInfos("b.UserID='" + dataRowView["Viewer"].ToString() + "'");
					if (orgUserInfos != null && orgUserInfos.Tables.Count > 0 && orgUserInfos.Tables[0].Rows.Count > 0)
					{
						label.Text = orgUserInfos.Tables[0].Rows[0]["DeptName"].ToString();
						return;
					}
				}
				else
				{
					label.Text = this.bll_area.GetModel(num).AreaName;
				}
			}
		}

		// Token: 0x040002E5 RID: 741
		private Guid _gongwenId = Guid.Empty;

		// Token: 0x040002E6 RID: 742
		private BM_Areas bll_area = new BM_Areas();

		// Token: 0x040002E7 RID: 743
		private JC_TeacherDept bll_teacherDept = new JC_TeacherDept();

		// Token: 0x040002E8 RID: 744
		protected HtmlForm form1;

		// Token: 0x040002E9 RID: 745
		protected GridView gvInfo;

		// Token: 0x040002EA RID: 746
		protected AspNetPager AspNetPager1;
	}
}
