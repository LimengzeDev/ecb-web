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

namespace DataAnalysis.Web.Analysis.Student
{
	// Token: 0x0200002B RID: 43
	public class Stu_Infos : AdminCommonJC
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x000113C4 File Offset: 0x0000F5C4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000113FC File Offset: 0x0000F5FC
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

		// Token: 0x060000E7 RID: 231 RVA: 0x00011474 File Offset: 0x0000F674
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1");
			if (this.Area_Basic1.CurrentColumnPath != "")
			{
				stringBuilder.Append(" and ColumnPath+'|' LIKE '" + this.Area_Basic1.CurrentColumnPath + "|%'");
			}
			if (!string.IsNullOrEmpty(this.txtKeyWord.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND  (CHARINDEX('{0}',StudentName)>0  OR CHARINDEX('{0}',StudentCode)>0 OR  CHARINDEX('{0}',IdCardNo)>0)", DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00011512 File Offset: 0x0000F712
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0001151C File Offset: 0x0000F71C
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
						DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=32    AND DictValue='" + model.PropeCode + "' ").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							Label label2 = (Label)e.Row.FindControl("lblSchoolType");
							label2.Text = dataTable.Rows[0]["DictText"].ToString();
						}
						YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Student.GradeID);
						if (model2 != null)
						{
							DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=39    AND DictValue='" + model2.EduStageCode + "' ").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								Label label3 = (Label)e.Row.FindControl("lblEdge");
								label3.Text = dataTable2.Rows[0]["DictText"].ToString();
							}
						}
					}
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0001170E File Offset: 0x0000F90E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001DE RID: 478
		private YunEdu.Model.JC_StudentInfos model_Student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040001DF RID: 479
		private YunEdu.BLL.JC_StudentInfos bll_Student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040001E0 RID: 480
		protected HtmlForm form1;

		// Token: 0x040001E1 RID: 481
		protected Panel pnlSearch;

		// Token: 0x040001E2 RID: 482
		protected Area_Basic Area_Basic1;

		// Token: 0x040001E3 RID: 483
		protected TextBox txtKeyWord;

		// Token: 0x040001E4 RID: 484
		protected Button btnSearch;

		// Token: 0x040001E5 RID: 485
		protected Panel Panel1;

		// Token: 0x040001E6 RID: 486
		protected GridView gvInfo;

		// Token: 0x040001E7 RID: 487
		protected AspNetPager AspNetPager1;

		// Token: 0x040001E8 RID: 488
		protected HiddenField hidStageCode;

		// Token: 0x040001E9 RID: 489
		protected HiddenField hidSex;

		// Token: 0x040001EA RID: 490
		protected HiddenField hidNational;

		// Token: 0x040001EB RID: 491
		protected HiddenField hidminAge;

		// Token: 0x040001EC RID: 492
		protected HiddenField hidmaxAge;

		// Token: 0x040001ED RID: 493
		protected HiddenField hidSchoolCode;

		// Token: 0x040001EE RID: 494
		protected HiddenField hidChildrenCode;

		// Token: 0x040001EF RID: 495
		protected HiddenField hidparent;

		// Token: 0x040001F0 RID: 496
		protected HiddenField hidchuoxue;

		// Token: 0x040001F1 RID: 497
		protected HiddenField hidDeath;
	}
}
