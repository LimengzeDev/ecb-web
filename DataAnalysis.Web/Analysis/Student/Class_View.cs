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
	// Token: 0x02000028 RID: 40
	public class Class_View : Page
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00010514 File Offset: 0x0000E714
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
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " JC_ClassInfos ";
			string showField = " * ";
			string orderField = " SchoolId,GradeId,OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00010620 File Offset: 0x0000E820
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1");
			if (!string.IsNullOrEmpty(this.columnId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.columnId));
				if (model != null)
				{
					stringBuilder.Append(" and SchoolColumnPath+'|' LIKE '" + model.ColumnPath + "|%'");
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
			return stringBuilder.ToString();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00010758 File Offset: 0x0000E958
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Class = this.bll_Class.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.model_Class != null)
				{
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.model_Class.SchoolId));
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchoolName");
						label.Text = model.AreaName;
					}
					YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Class.GradeId);
					if (model2 != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblGradeName");
						label2.Text = model2.GradeName;
					}
					Label label3 = (Label)e.Row.FindControl("lblClassName");
					label3.Text = this.model_Class.ClassName;
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00010888 File Offset: 0x0000EA88
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001B7 RID: 439
		private YunEdu.Model.JC_ClassInfos model_Class = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040001B8 RID: 440
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040001B9 RID: 441
		public string columnId = "";

		// Token: 0x040001BA RID: 442
		public string dropEduStageCode = "";

		// Token: 0x040001BB RID: 443
		protected HtmlForm form1;

		// Token: 0x040001BC RID: 444
		protected GridView gvInfo;

		// Token: 0x040001BD RID: 445
		protected AspNetPager AspNetPager1;
	}
}
