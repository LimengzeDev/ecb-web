using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000045 RID: 69
	public class Tea_Infos : AdminCommonJC
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00018D1C File Offset: 0x00016F1C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00018D54 File Offset: 0x00016F54
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " UserInfos ";
			string showField = " * ";
			string orderField = " ColumnId,TName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00018DCC File Offset: 0x00016FCC
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("   ColumnId  IN (SELECT ColumnID FROM dbo.BM_Areas WHERE  IsSchool<>0) ");
			if (this.Area_Basic1.CurrentColumnPath != "")
			{
				stringBuilder.Append(" and ColumnPath+'|' LIKE '" + this.Area_Basic1.CurrentColumnPath + "|%'");
			}
			if (!string.IsNullOrEmpty(this.txtKeyWord.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND  (CHARINDEX('{0}',TName)>0  OR CHARINDEX('{0}',NewCardId)>0 )", DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00018E6A File Offset: 0x0001706A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00018E74 File Offset: 0x00017074
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_UserInfo = this.bll_UserInfo.GetModel(new Guid(dataRowView["UserInfoID"].ToString()));
				if (this.model_UserInfo != null)
				{
					DataTable dataTable = new DataTable();
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.model_UserInfo.ColumnId);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchoolName");
						label.Text = model.AreaName;
						DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=32    AND DictValue='" + model.PropeCode + "' ").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							Label label2 = (Label)e.Row.FindControl("lblSchoolType");
							label2.Text = dataTable2.Rows[0]["DictText"].ToString();
						}
						YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
						if (curTerm != null)
						{
							dataTable = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new string[]
							{
								" DictTypeId=39 AND DictValue IN (SELECT EduStageCode FROM dbo.JC_GradeInfos WHERE ID IN( SELECT GradeID FROM dbo.JC_Subjects WHERE TeacherNo='",
								this.model_UserInfo.UserNo,
								"' AND StatusCode=1 AND SchoolYear='",
								curTerm.SchoolYear,
								"')) "
							})).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								Label label3 = (Label)e.Row.FindControl("lblEdge");
								string text = "";
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									text = text + dataRow["DictText"].ToString() + "、";
								}
								if (!string.IsNullOrEmpty(text))
								{
									label3.Text = text.Substring(0, text.Length - 1);
								}
							}
						}
					}
					DataTable dataTable3 = new YunEdu.BLL.UserInfos_Teacher().GetList("UserID ='" + this.model_UserInfo.UserID + "'").Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						Label label4 = (Label)e.Row.FindControl("lblJobTitle");
						string text2 = "";
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=9 AND DictValue='" + dataRow["JobTitleID"].ToString() + "'").Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								text2 = text2 + dataTable.Rows[0]["DictText"].ToString() + "、";
							}
						}
						if (!string.IsNullOrEmpty(text2))
						{
							label4.Text = text2.Substring(0, text2.Length - 1);
						}
					}
					dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=4 AND DictValue='" + this.model_UserInfo.QualificationID + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						Label label5 = (Label)e.Row.FindControl("lblQualification");
						label5.Text = dataTable.Rows[0]["DictText"].ToString();
					}
				}
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00019310 File Offset: 0x00017510
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400032B RID: 811
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400032C RID: 812
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400032D RID: 813
		protected HtmlForm form1;

		// Token: 0x0400032E RID: 814
		protected Panel pnlSearch;

		// Token: 0x0400032F RID: 815
		protected Area_Basic Area_Basic1;

		// Token: 0x04000330 RID: 816
		protected TextBox txtKeyWord;

		// Token: 0x04000331 RID: 817
		protected Button btnSearch;

		// Token: 0x04000332 RID: 818
		protected Panel Panel1;

		// Token: 0x04000333 RID: 819
		protected GridView gvInfo;

		// Token: 0x04000334 RID: 820
		protected AspNetPager AspNetPager1;

		// Token: 0x04000335 RID: 821
		protected HiddenField hidStageCode;

		// Token: 0x04000336 RID: 822
		protected HiddenField hidSubject;

		// Token: 0x04000337 RID: 823
		protected HiddenField hidSex;

		// Token: 0x04000338 RID: 824
		protected HiddenField hidJobTitle;

		// Token: 0x04000339 RID: 825
		protected HiddenField hidQualification;

		// Token: 0x0400033A RID: 826
		protected HiddenField hidZGZType;

		// Token: 0x0400033B RID: 827
		protected HiddenField hidminAge;

		// Token: 0x0400033C RID: 828
		protected HiddenField hidmaxAge;

		// Token: 0x0400033D RID: 829
		protected HiddenField hidminSeniority;

		// Token: 0x0400033E RID: 830
		protected HiddenField hidmaxSeniority;
	}
}
