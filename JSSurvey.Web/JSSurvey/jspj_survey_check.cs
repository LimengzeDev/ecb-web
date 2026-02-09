using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x02000009 RID: 9
	public class jspj_survey_check : Page
	{
		// Token: 0x06000034 RID: 52 RVA: 0x000052BC File Offset: 0x000034BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				JSSurvey.Model.jspj_survey model = new JSSurvey.BLL.jspj_survey().GetModel(this.id);
				if (model != null)
				{
					DataTable dataTable = new JSSurvey.BLL.jspj_survey_grade().GetList("Id='" + this.id + "'").Tables[0];
					YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(model.TermId);
					if (model2 != null)
					{
						DataTable dt = GetRecordByPageOrder.GetModel("JC_GradeInfos INNER JOIN jspj_survey_grade ON jspj_survey_grade.GradeCode = JC_GradeInfos.GradeCode", "gradename,JC_GradeInfos.ID", string.Concat(new object[]
						{
							"JC_GradeInfos.SchoolColumnId=",
							model.SchoolColumnId,
							" AND JC_GradeInfos.SchoolYear='",
							model2.SchoolYear,
							"'AND jspj_survey_grade.Id='",
							model.Id,
							"'order by orderid"
						}), null).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "gradename", "id", "请选择年级", "");
						this.Bind();
					}
				}
				else
				{
					base.Response.Write("<div id=\"container\">参数错误...</div>");
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005448 File Offset: 0x00003648
		private void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.ddlGrade.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (!string.IsNullOrEmpty(listItem.Value.Trim()))
				{
					stringBuilder.Append("'" + listItem.Value + "',");
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue.Trim()))
			{
				stringBuilder2.Append(" and JC_StudentInfos.ClassID='" + this.ddlClass.SelectedValue + "'");
			}
			else if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()))
			{
				stringBuilder2.Append(" and JC_StudentInfos.GradeID='" + this.ddlGrade.SelectedValue + "'");
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos", string.Concat(new object[]
			{
				"id NOT in(SELECT jspj_survey_detail.UserId FROM jspj_survey_detail WHERE SurveyId = '",
				this.id,
				"') and GradeID in (",
				stringBuilder,
				") ",
				stringBuilder2.ToString()
			}), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("JC_StudentInfos INNER JOIN JC_GradeInfos ON JC_GradeInfos.ID = jc_studentinfos.GradeID INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID = JC_StudentInfos.ClassID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "StudentName student,JC_ClassInfos.ClassName class,JC_GradeInfos.GradeName grade", string.Concat(new object[]
			{
				" JC_StudentInfos.id NOT in(SELECT jspj_survey_detail.UserId FROM jspj_survey_detail WHERE SurveyId = '",
				this.id,
				"') and jc_studentinfos.GradeID in (",
				stringBuilder,
				") ",
				stringBuilder2.ToString()
			}), "JC_GradeInfos.OrderId,JC_ClassInfos.OrderId", null).Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005688 File Offset: 0x00003888
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005694 File Offset: 0x00003894
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()))
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, new YunEdu.BLL.JC_ClassInfos().GetList("gradeid='" + this.ddlGrade.SelectedValue + "'", "*", "OrderId").Tables[0], "", "classname", "id", "请选择班级", "");
			}
			else
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Items.Insert(0, new ListItem("班级", ""));
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005751 File Offset: 0x00003951
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000049 RID: 73
		private Guid id = Guid.Empty;

		// Token: 0x0400004A RID: 74
		protected HtmlForm form1;

		// Token: 0x0400004B RID: 75
		protected DropDownList ddlGrade;

		// Token: 0x0400004C RID: 76
		protected DropDownList ddlClass;

		// Token: 0x0400004D RID: 77
		protected Button btnSearch;

		// Token: 0x0400004E RID: 78
		protected GridView gvInfo;

		// Token: 0x0400004F RID: 79
		protected AspNetPager AspNetPager1;
	}
}
