using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000F RID: 15
	public class jspj_survey_list : AdminCommonJC
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00008038 File Offset: 0x00006238
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			if (base.modelAreaUser.ColumnDepth < 4)
			{
				throw new Exception("你不是学校级别用户，没有权限");
			}
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlModel, new JSSurvey.BLL.jspj_model().GetList("").Tables[0], "", "name", "id", "请选择", "");
				this.Bind();
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000080CC File Offset: 0x000062CC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000810C File Offset: 0x0000630C
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllJspj_survey.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("jspj_survey", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CreateDate desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008188 File Offset: 0x00006388
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("TermId='" + base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID + "'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and(charindex('{0}',Title)>0 OR charindex('{0}',Memo)>0)", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlModel.SelectedValue))
			{
				stringBuilder.AppendLine(" and ModelId='" + this.ddlModel.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008252 File Offset: 0x00006452
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000825C File Offset: 0x0000645C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008268 File Offset: 0x00006468
		public string GetRoleUserName(Guid userId)
		{
			string result = string.Empty;
			if (userId != Guid.Empty)
			{
				result = new YunEdu.BLL.aspnet_Users().GetCName(userId);
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000082A4 File Offset: 0x000064A4
		public string GetStatus(DateTime start, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (start.Date > DateTime.Now.Date)
			{
				stringBuilder.Append("<span style=\"color:Gray;\">未生效</span>");
			}
			else if (end >= DateTime.Now.Date)
			{
				stringBuilder.Append("<span style=\"color:Green;\">生效</span>");
			}
			else if (end < DateTime.Now.Date)
			{
				stringBuilder.Append("<span style=\"color:Red;\">终止</span>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00008344 File Offset: 0x00006544
		public string GetTeamName(Guid termId)
		{
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(termId);
			string result;
			if (model != null)
			{
				result = model.TermName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000837C File Offset: 0x0000657C
		public string GetGrade(Guid id, int schoolColumnId, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(termId);
			string result;
			if (model != null)
			{
				result = new JSSurvey.BLL.jspj_survey_grade().GetGradeName(id, schoolColumnId, model.SchoolYear);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000083C4 File Offset: 0x000065C4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					JSSurvey.Model.jspj_survey model = this.bllJspj_survey.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (new JSSurvey.BLL.jspj_survey_detail().Exists("SurveyId", model.Id))
					{
						stringBuilder.Append("项目【" + model.Title + "】已经存在学生评价,不可删除<br/>");
					}
					else
					{
						this.bllJspj_survey.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						new JSSurvey.BLL.jspj_survey_grade().Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						new JSSurvey.BLL.jspj_survey_selectItems().Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						new JSSurvey.BLL.jspj_survey_detail().DeleteBySurveyId(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						stringBuilder.Append("项目【" + model.Title + "】删除成功<br/>");
					}
				}
			}
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x0400009D RID: 157
		private JSSurvey.BLL.jspj_survey bllJspj_survey = new JSSurvey.BLL.jspj_survey();

		// Token: 0x0400009E RID: 158
		protected HtmlForm form1;

		// Token: 0x0400009F RID: 159
		protected Panel pnlSearch;

		// Token: 0x040000A0 RID: 160
		protected DropDownList ddlModel;

		// Token: 0x040000A1 RID: 161
		protected TextBox txtKeywords;

		// Token: 0x040000A2 RID: 162
		protected Button btnSearch;

		// Token: 0x040000A3 RID: 163
		protected HtmlInputButton btnAdd;

		// Token: 0x040000A4 RID: 164
		protected Button btnDel;

		// Token: 0x040000A5 RID: 165
		protected GridView gvInfo;

		// Token: 0x040000A6 RID: 166
		protected AspNetPager AspNetPager1;

		// Token: 0x040000A7 RID: 167
		protected Label lblMsg;
	}
}
