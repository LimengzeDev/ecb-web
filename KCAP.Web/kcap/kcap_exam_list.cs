using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000A RID: 10
	public class kcap_exam_list : AdminCommonJC
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000052F8 File Offset: 0x000034F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Basic.CurrentColumnPath = base.modelAreaUser.ColumnPath;
				this.BindGrade();
				this.Bind();
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00005350 File Offset: 0x00003550
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00005474 File Offset: 0x00003674
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("kcap_exam");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "CreatTime DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00005510 File Offset: 0x00003710
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ColumnId='" + this.Area_Basic.CurrentColumnId + "' ");
			if (!string.IsNullOrEmpty(this.txtSta.Text.Trim()))
			{
				stringBuilder.Append(" AND TimeBegin>='" + this.txtSta.Text.Trim() + "'");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" AND TimeEnd<='" + this.txtEnd.Text.Trim() + "'");
			}
			if (this.ddlGrade.SelectedValue != "-1" && this.ddlGrade.SelectedValue != "")
			{
				stringBuilder.Append(" AND GradeId='" + this.ddlGrade.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',ExamName)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000566C File Offset: 0x0000386C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00005676 File Offset: 0x00003876
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005680 File Offset: 0x00003880
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_exam = this.bll_exam.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_exam != null)
				{
					Label label = (Label)e.Row.FindControl("lblGrade");
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_exam.GradeId);
					if (model != null)
					{
						label.Text = model.GradeName;
					}
					Label label2 = (Label)e.Row.FindControl("lblTerm");
					YunEdu.Model.JC_TermInfos modelByCache = new YunEdu.BLL.JC_TermInfos().GetModelByCache(this.model_exam.TermId);
					if (modelByCache != null)
					{
						label2.Text = modelByCache.TermName;
					}
					Label label3 = (Label)e.Row.FindControl("lblCreater");
					YunEdu.Model.aspnet_Membership modelByCache2 = new YunEdu.BLL.aspnet_Membership().GetModelByCache(this.model_exam.Creater);
					if (modelByCache2 != null)
					{
						label3.Text = modelByCache2.CName;
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005818 File Offset: 0x00003A18
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_exam.Delete(new Guid(g)))
				{
					this.Bind();
					MessageBox.Show(this, "删除成功!");
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
		}

		// Token: 0x0400004F RID: 79
		private KCAP.BLL.kcap_exam bll_exam = new KCAP.BLL.kcap_exam();

		// Token: 0x04000050 RID: 80
		private KCAP.Model.kcap_exam model_exam = new KCAP.Model.kcap_exam();

		// Token: 0x04000051 RID: 81
		protected HtmlForm form1;

		// Token: 0x04000052 RID: 82
		protected Panel Panel1;

		// Token: 0x04000053 RID: 83
		protected Area_Basic Area_Basic;

		// Token: 0x04000054 RID: 84
		protected Label lblDate;

		// Token: 0x04000055 RID: 85
		protected TextBox txtSta;

		// Token: 0x04000056 RID: 86
		protected TextBox txtEnd;

		// Token: 0x04000057 RID: 87
		protected Label lblSerch;

		// Token: 0x04000058 RID: 88
		protected DropDownList ddlGrade;

		// Token: 0x04000059 RID: 89
		protected TextBox txtSearch;

		// Token: 0x0400005A RID: 90
		protected Button btnSearch;

		// Token: 0x0400005B RID: 91
		protected HtmlInputButton btnAdd;

		// Token: 0x0400005C RID: 92
		protected GridView gvInfo;

		// Token: 0x0400005D RID: 93
		protected AspNetPager AspNetPager1;
	}
}
