using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000045 RID: 69
	public class OA_GongWen_Outer_NoAudit_show : Page
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x00026438 File Offset: 0x00024638
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
				this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000264A8 File Offset: 0x000246A8
		private void Show()
		{
			if (this.model_gongwen_out != null)
			{
				this.litReciveNo.Text = this.model_gongwen_out.ReciveNo;
				this.litReciveUnit.Text = this.model_gongwen_out.ReciveUnit;
				this.litTitle.Text = this.model_gongwen_out.Title;
				this.litCreator.Text = this.bll_users.GetCName(this.model_gongwen_out.Creator) + "&nbsp;&nbsp;" + this.model_gongwen_out.CreateTime.ToString("yyyy年MM月dd日");
				this.litContent.Text = this.model_gongwen_out.Content;
				StringBuilder stringBuilder = new StringBuilder();
				DataSet list = this.bll_gongwen_file.GetList("GongWenId='" + this.model_gongwen_out.Id + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<dl>");
					stringBuilder.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
					{
						'.'
					}).Last<string>());
					stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
					stringBuilder.Append("</dl>");
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
				}
				this.litFiles.Text = stringBuilder.ToString();
				this.Bind();
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00026698 File Offset: 0x00024898
		public void Bind()
		{
			if (this.model_gongwen_out != null)
			{
				string text = "OA_GongWen_Outer_NoAudit_View a left join aspnet_Membership b on a.Viewer=b.UserId";
				string showField = "a.*,b.CName";
				string orderField = "a.ColumnId,a.IsRead desc";
				string text2 = "GongWenId='" + this.GongWenId + "'";
				if (this.model_gongwen_out.Creator != new Guid(this._ac.UserId))
				{
					if (this.model_gongwen_out.ColumnId != this._ac.modelAreaUser.ColumnID)
					{
						text2 = text2 + " and a.ColumnId=" + this._ac.modelAreaUser.ColumnID;
					}
					this.AspNetPager1.Visible = false;
				}
				else
				{
					this.AspNetPager1.Visible = true;
				}
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, text2, null);
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, text2, orderField, null);
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000267A0 File Offset: 0x000249A0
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
				if (num == this._ac.modelAreaUser.ColumnID && this._ac.modelAreaUser.ColumnDepth == 3)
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

		// Token: 0x060001C5 RID: 453 RVA: 0x00026909 File Offset: 0x00024B09
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000308 RID: 776
		private Guid GongWenId = Guid.Empty;

		// Token: 0x04000309 RID: 777
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400030A RID: 778
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400030B RID: 779
		private YunEdu.BLL.BM_Areas bll_area = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400030C RID: 780
		private YunEdu.BLL.JC_TeacherDept bll_teacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x0400030D RID: 781
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_out = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x0400030E RID: 782
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x0400030F RID: 783
		private OA.Model.OA_GongWen_Outer_NoAudit model_gongwen_out;

		// Token: 0x04000310 RID: 784
		protected HtmlForm form1;

		// Token: 0x04000311 RID: 785
		protected Literal litReciveNo;

		// Token: 0x04000312 RID: 786
		protected Literal litReciveUnit;

		// Token: 0x04000313 RID: 787
		protected Literal litTitle;

		// Token: 0x04000314 RID: 788
		protected Literal litCreator;

		// Token: 0x04000315 RID: 789
		protected GridView gvInfo;

		// Token: 0x04000316 RID: 790
		protected AspNetPager AspNetPager1;

		// Token: 0x04000317 RID: 791
		protected Literal litContent;

		// Token: 0x04000318 RID: 792
		protected Literal litFiles;
	}
}
