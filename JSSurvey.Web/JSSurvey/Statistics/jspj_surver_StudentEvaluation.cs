using System;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey.Statistics
{
	// Token: 0x02000012 RID: 18
	public class jspj_surver_StudentEvaluation : AdminCommonJC
	{
		// Token: 0x06000091 RID: 145 RVA: 0x0000AA50 File Offset: 0x00008C50
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["SurveyId"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["SurveyId"], out this.SurveyId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["UserId"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["UserId"], out this.UserId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ClassId"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["GradeId"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["GradeId"], out this.GradeId);
			}
			this.SubjectCode = base.Request.QueryString["subjectCode"].Trim();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000AB90 File Offset: 0x00008D90
		protected void btnExcel1_Click(object sender, EventArgs e)
		{
			JSSurvey.Model.jspj_survey model = this.bll_Surver.GetModel(this.SurveyId);
			if (model != null)
			{
				string path = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + model.Title + ".xls";
				new ExcelHelper().ExportByWeb(this.hidData1.Value, model.Title + ".xls");
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(model.Title + ".xls", Encoding.UTF8));
				string filename = base.Server.MapPath(path);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000AC78 File Offset: 0x00008E78
		protected void btnExcel2_Click(object sender, EventArgs e)
		{
			JSSurvey.Model.jspj_survey model = this.bll_Surver.GetModel(this.SurveyId);
			if (model != null)
			{
				string path = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + model.Title + ".xls";
				new ExcelHelper().ExportByWeb(this.hidData2.Value, model.Title + ".xls");
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(model.Title + ".xls", Encoding.UTF8));
				string filename = base.Server.MapPath(path);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x040000C4 RID: 196
		private JSSurvey.BLL.jspj_survey bll_Surver = new JSSurvey.BLL.jspj_survey();

		// Token: 0x040000C5 RID: 197
		public Guid SurveyId = Guid.Empty;

		// Token: 0x040000C6 RID: 198
		public new Guid UserId = Guid.Empty;

		// Token: 0x040000C7 RID: 199
		public Guid ClassId = Guid.Empty;

		// Token: 0x040000C8 RID: 200
		public Guid GradeId = Guid.Empty;

		// Token: 0x040000C9 RID: 201
		public string SubjectCode = "";

		// Token: 0x040000CA RID: 202
		protected HtmlForm form1;

		// Token: 0x040000CB RID: 203
		protected HiddenField hidData1;

		// Token: 0x040000CC RID: 204
		protected HiddenField hidData2;

		// Token: 0x040000CD RID: 205
		protected Button btnExcel1;

		// Token: 0x040000CE RID: 206
		protected Button btnExcel2;

		// Token: 0x040000CF RID: 207
		protected Label lblTitle;
	}
}
