using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000046 RID: 70
	public class Tea_View : Page
	{
		// Token: 0x06000164 RID: 356 RVA: 0x0001933C File Offset: 0x0001753C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["columnId"]))
			{
				this.columnId = base.Request.QueryString["columnId"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["dropEduStageCode"]))
			{
				this.dropEduStageCode = base.Request.QueryString["dropEduStageCode"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlSex"]))
			{
				this.ddlSex = base.Request.QueryString["ddlSex"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlSubject"]))
			{
				this.ddlSubject = base.Request.QueryString["ddlSubject"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlJobTitle"]))
			{
				this.ddlJobTitle = base.Request.QueryString["ddlJobTitle"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlQualification"]))
			{
				this.ddlQualification = base.Request.QueryString["ddlQualification"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlZGZType"]))
			{
				this.ddlZGZType = base.Request.QueryString["ddlZGZType"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtminAge"]))
			{
				this.txtminAge = base.Request.QueryString["txtminAge"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtmaxAge"]))
			{
				this.txtmaxAge = base.Request.QueryString["txtmaxAge"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtminSeniority"]))
			{
				this.txtminSeniority = base.Request.QueryString["txtminSeniority"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtmaxSeniority"]))
			{
				this.txtmaxSeniority = base.Request.QueryString["txtmaxSeniority"];
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000195D0 File Offset: 0x000177D0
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

		// Token: 0x06000166 RID: 358 RVA: 0x00019648 File Offset: 0x00017848
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1");
			if (!string.IsNullOrEmpty(this.columnId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.columnId));
				if (model != null)
				{
					stringBuilder.Append(" and ColumnPath+'|' LIKE '" + model.ColumnPath + "|%'");
				}
			}
			if (this.dropEduStageCode != "" && this.dropEduStageCode != "-1")
			{
				if (this.dropEduStageCode == "1")
				{
					stringBuilder.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5))");
				}
				if (this.dropEduStageCode == "2")
				{
					stringBuilder.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1))");
				}
				if (this.dropEduStageCode == "3")
				{
					stringBuilder.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2))");
				}
				if (this.dropEduStageCode == "4")
				{
					stringBuilder.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3))");
				}
			}
			if (this.ddlSex != "" && this.ddlSex != "-1")
			{
				stringBuilder.Append(" AND Sex='" + this.ddlSex + "'");
			}
			if (this.txtminAge != "" || this.txtmaxAge != "")
			{
				if (this.txtminAge != "")
				{
					stringBuilder.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)>=" + this.txtminAge);
				}
				if (this.txtmaxAge != "")
				{
					stringBuilder.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)<=" + this.txtmaxAge);
				}
			}
			if (this.ddlSubject != "" && this.ddlSubject != "-1")
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28 AND DictValue='" + this.ddlSubject + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append(" AND  UserNo IN (SELECT   TeacherNo FROM dbo.JC_Subjects WHERE SubjectCode='" + this.ddlSubject + "' AND  StatusCode=1)");
				}
			}
			if (this.ddlJobTitle != "" && this.ddlJobTitle != "-1")
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=9 AND DictValue='" + this.ddlJobTitle + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("  AND UserID IN (SELECT UserID FROM UserInfos_Teacher WHERE  JobTitleID='" + this.ddlJobTitle + "')");
				}
			}
			if (this.ddlQualification != "" && this.ddlQualification != "-1")
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=4 AND DictValue='" + this.ddlQualification + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("  AND  QualificationID='" + this.ddlQualification + "'");
				}
			}
			if (this.ddlZGZType != "" && this.ddlZGZType != "-1")
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=14 AND DictValue='" + this.ddlZGZType + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("  AND ZGZType='" + this.ddlZGZType + "'");
				}
			}
			if ((this.txtminSeniority != "" && this.txtminSeniority != "-1") || (this.txtmaxSeniority != "" && this.txtmaxSeniority != "-1"))
			{
				if (this.txtminSeniority != "" && this.txtminSeniority != "-1")
				{
					stringBuilder.Append("  AND floor(datediff(dd,WorkingTime,getdate())/365.25)>='" + this.txtminSeniority + "'");
				}
				if (this.txtmaxSeniority != "" && this.txtmaxSeniority != "-1")
				{
					stringBuilder.Append(" AND floor(datediff(dd,WorkingTime,getdate())/365.25)<='" + this.txtmaxSeniority + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00019BA8 File Offset: 0x00017DA8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(new Guid(dataRowView["UserID"].ToString()));
				if (this.model_UserInfo != null)
				{
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.model_UserInfo.ColumnId);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchoolName");
						label.Text = model.AreaName;
					}
				}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00019C59 File Offset: 0x00017E59
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400033F RID: 831
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000340 RID: 832
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000341 RID: 833
		public string columnId = "";

		// Token: 0x04000342 RID: 834
		public string dropEduStageCode = "";

		// Token: 0x04000343 RID: 835
		public string ddlSubject = "";

		// Token: 0x04000344 RID: 836
		public string ddlSex = "";

		// Token: 0x04000345 RID: 837
		public string ddlJobTitle = "";

		// Token: 0x04000346 RID: 838
		public string ddlQualification = "";

		// Token: 0x04000347 RID: 839
		public string ddlZGZType = "";

		// Token: 0x04000348 RID: 840
		public string txtminAge = "";

		// Token: 0x04000349 RID: 841
		public string txtmaxAge = "";

		// Token: 0x0400034A RID: 842
		public string txtminSeniority = "";

		// Token: 0x0400034B RID: 843
		public string txtmaxSeniority = "";

		// Token: 0x0400034C RID: 844
		protected HtmlForm form1;

		// Token: 0x0400034D RID: 845
		protected GridView gvInfo;

		// Token: 0x0400034E RID: 846
		protected AspNetPager AspNetPager1;
	}
}
