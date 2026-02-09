using System;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x02000008 RID: 8
	public class jspj_surver_statistics : AdminCommonJC
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00005054 File Offset: 0x00003254
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlModel, new JSSurvey.BLL.jspj_model().GetList("").Tables[0], "", "name", "id", "请选择", "");
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000050B0 File Offset: 0x000032B0
		private void BindSurver()
		{
			this.ddlSurvey.Items.Clear();
			this.ddlSurvey.DataSource = this.bll_Surver.GetList(string.Concat(new object[]
			{
				"SchoolColumnId=",
				base.modelAreaUser.ColumnID,
				" and StartDate<='",
				DateTime.Now,
				"'and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'order by CreateDate desc"
			})).Tables[0];
			this.ddlSurvey.DataTextField = "Title";
			this.ddlSurvey.DataValueField = "ID";
			this.ddlSurvey.DataBind();
			this.ddlSurvey.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000051B4 File Offset: 0x000033B4
		protected void btnExcel_Click(object sender, EventArgs e)
		{
			JSSurvey.Model.jspj_survey model = this.bll_Surver.GetModel(new Guid(this.hidSurvey.Value));
			if (model != null)
			{
				string path = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + model.Title + ".xls";
				new ExcelHelper().ExportByWeb(this.hidData.Value, model.Title + ".xls");
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(model.Title + ".xls", Encoding.UTF8));
				string filename = base.Server.MapPath(path);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x04000038 RID: 56
		private JSSurvey.BLL.jspj_survey bll_Surver = new JSSurvey.BLL.jspj_survey();

		// Token: 0x04000039 RID: 57
		protected HtmlForm form1;

		// Token: 0x0400003A RID: 58
		protected Panel pnlSearch;

		// Token: 0x0400003B RID: 59
		protected DropDownList ddlModel;

		// Token: 0x0400003C RID: 60
		protected DropDownList ddlSurvey;

		// Token: 0x0400003D RID: 61
		protected HiddenField hidSurvey;

		// Token: 0x0400003E RID: 62
		protected DropDownList ddlGrade;

		// Token: 0x0400003F RID: 63
		protected HiddenField hidGrade;

		// Token: 0x04000040 RID: 64
		protected DropDownList ddlClass;

		// Token: 0x04000041 RID: 65
		protected HiddenField hidClass;

		// Token: 0x04000042 RID: 66
		protected DropDownList ddlSubject;

		// Token: 0x04000043 RID: 67
		protected HiddenField hidSubject;

		// Token: 0x04000044 RID: 68
		protected Button btnExcel;

		// Token: 0x04000045 RID: 69
		protected Label lblmsg;

		// Token: 0x04000046 RID: 70
		protected HtmlGenericControl data;

		// Token: 0x04000047 RID: 71
		protected HiddenField hidData;

		// Token: 0x04000048 RID: 72
		protected Label lblTitle;
	}
}
