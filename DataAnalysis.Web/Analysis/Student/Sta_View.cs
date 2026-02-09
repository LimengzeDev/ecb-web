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

namespace DataAnalysis.Web.Analysis.Student
{
	// Token: 0x02000029 RID: 41
	public class Sta_View : Page
	{
		// Token: 0x060000DD RID: 221 RVA: 0x000108C8 File Offset: 0x0000EAC8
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
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlNational"]))
			{
				this.ddlNational = base.Request.QueryString["ddlNational"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtminAge"]))
			{
				this.txtminAge = base.Request.QueryString["txtminAge"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["txtmaxAge"]))
			{
				this.txtmaxAge = base.Request.QueryString["txtmaxAge"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlAttendSchoolCode"]))
			{
				this.ddlAttendSchoolCode = base.Request.QueryString["ddlAttendSchoolCode"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlLeftChildrenCode"]))
			{
				this.ddlLeftChildrenCode = base.Request.QueryString["ddlLeftChildrenCode"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlone"]))
			{
				this.ddlone = base.Request.QueryString["ddlone"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlchuoxue"]))
			{
				this.ddlchuoxue = base.Request.QueryString["ddlchuoxue"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ddlDeath"]))
			{
				this.ddlDeath = base.Request.QueryString["ddlDeath"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["classId"]))
			{
				this.classId = base.Request.QueryString["classId"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["Healthy"]))
			{
				this.Healthy = base.Request.QueryString["Healthy"];
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00010BD0 File Offset: 0x0000EDD0
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " JC_StudentInfos ";
			string showField = " * ";
			string orderField = " ColumnId,StudentName";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00010C48 File Offset: 0x0000EE48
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
					stringBuilder.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5)");
				}
				if (this.dropEduStageCode == "2")
				{
					stringBuilder.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1)");
				}
				if (this.dropEduStageCode == "3")
				{
					stringBuilder.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2)");
				}
				if (this.dropEduStageCode == "4")
				{
					stringBuilder.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3)");
				}
			}
			if (this.ddlSex != "" && this.ddlSex != "-1")
			{
				stringBuilder.Append(" AND Sex='" + this.ddlSex + "'");
			}
			if (this.ddlNational != "" && this.ddlNational != "-1")
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=1 AND DictValue='" + this.ddlNational + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append(" AND NationCode='" + this.ddlNational + "'");
				}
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
			if (this.ddlAttendSchoolCode != "" && this.ddlAttendSchoolCode != "-1")
			{
				stringBuilder.Append("  AND AttendSchoolCode ='" + this.ddlAttendSchoolCode + "'");
			}
			if (this.ddlLeftChildrenCode != "" && this.ddlLeftChildrenCode != "-1")
			{
				if (this.ddlLeftChildrenCode == "1")
				{
					stringBuilder.Append("  AND IsLeftChildrenCode <> 0");
				}
				else
				{
					stringBuilder.Append("  AND IsLeftChildrenCode =0");
				}
			}
			if (this.ddlone != "" && this.ddlone != "-1")
			{
				if (this.ddlone == "1")
				{
					stringBuilder.Append("  AND (SELECT  COUNT(*) FROM JC_FamilyInfos WHERE  StudentCode =JC_StudentInfos.StudentCode) =1");
				}
				else
				{
					stringBuilder.Append("  AND (SELECT  COUNT(*) FROM JC_FamilyInfos WHERE  StudentCode =JC_StudentInfos.StudentCode) >1");
				}
			}
			if (this.ddlchuoxue != "" && this.ddlchuoxue != "-1")
			{
				if (this.ddlchuoxue == "1")
				{
					stringBuilder.Append("  AND StatusCode= '5'");
				}
				else
				{
					stringBuilder.Append("  AND StatusCode<> '5'");
				}
			}
			if (this.ddlDeath != "" && this.ddlDeath != "-1")
			{
				if (this.ddlDeath == "1")
				{
					stringBuilder.Append("  AND StatusCode= '6'");
				}
				else
				{
					stringBuilder.Append("  AND StatusCode<> '6'");
				}
			}
			if (!string.IsNullOrEmpty(this.classId))
			{
				YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.classId));
				if (model2 != null)
				{
					stringBuilder.Append(" AND  ClassId='" + model2.ID + "'");
				}
			}
			if (this.Healthy == "1")
			{
				stringBuilder.Append(" AND HealthStatusCode='1'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0001116C File Offset: 0x0000F36C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Student = this.bll_Student.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.model_Student != null)
				{
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.model_Student.ColumnId.Value);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchoolName");
						label.Text = model.AreaName;
					}
					YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Student.GradeID);
					if (model2 != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblGradeName");
						label2.Text = model2.GradeName;
					}
					YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.model_Student.ClassID);
					if (model3 != null)
					{
						Label label3 = (Label)e.Row.FindControl("lblClassName");
						label3.Text = model3.ClassName;
					}
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000112C0 File Offset: 0x0000F4C0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001BE RID: 446
		private YunEdu.Model.JC_StudentInfos model_Student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040001BF RID: 447
		private YunEdu.BLL.JC_StudentInfos bll_Student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040001C0 RID: 448
		public string columnId = "";

		// Token: 0x040001C1 RID: 449
		public string dropEduStageCode = "";

		// Token: 0x040001C2 RID: 450
		public string ddlSex = "";

		// Token: 0x040001C3 RID: 451
		public string ddlNational = "";

		// Token: 0x040001C4 RID: 452
		public string txtminAge = "";

		// Token: 0x040001C5 RID: 453
		public string txtmaxAge = "";

		// Token: 0x040001C6 RID: 454
		public string ddlAttendSchoolCode = "";

		// Token: 0x040001C7 RID: 455
		public string ddlLeftChildrenCode = "";

		// Token: 0x040001C8 RID: 456
		public string ddlone = "";

		// Token: 0x040001C9 RID: 457
		public string ddlchuoxue = "";

		// Token: 0x040001CA RID: 458
		public string ddlDeath = "";

		// Token: 0x040001CB RID: 459
		public string classId = "";

		// Token: 0x040001CC RID: 460
		public string Healthy = "";

		// Token: 0x040001CD RID: 461
		protected HtmlForm form1;

		// Token: 0x040001CE RID: 462
		protected GridView gvInfo;

		// Token: 0x040001CF RID: 463
		protected AspNetPager AspNetPager1;
	}
}
