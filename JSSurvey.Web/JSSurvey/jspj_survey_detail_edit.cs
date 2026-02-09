using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000A RID: 10
	public class jspj_survey_detail_edit : AdminCommonJC
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00005770 File Offset: 0x00003970
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["surveyId"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["surveyId"], out this.SurveyId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["subjectcode"]))
			{
				this.subjectcode = base.Request.QueryString["subjectcode"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["teacherNo"]))
			{
				this.teacherNo = base.Request.QueryString["teacherNo"];
			}
			if (!base.IsPostBack)
			{
				if (this.SurveyId != Guid.Empty)
				{
					this.ModelSurver = this.bllSurver.GetModel(this.SurveyId);
					if (this.ModelSurver != null)
					{
						this.lblTitle.Text = this.ModelSurver.Title;
						this.lblOver.Text = this.ModelSurver.Memo;
					}
				}
			}
		}

		// Token: 0x04000050 RID: 80
		private JSSurvey.BLL.jspj_survey bllSurver = new JSSurvey.BLL.jspj_survey();

		// Token: 0x04000051 RID: 81
		private JSSurvey.Model.jspj_survey ModelSurver = new JSSurvey.Model.jspj_survey();

		// Token: 0x04000052 RID: 82
		public Guid SurveyId = Guid.Empty;

		// Token: 0x04000053 RID: 83
		public string subjectcode = string.Empty;

		// Token: 0x04000054 RID: 84
		public string teacherNo = string.Empty;

		// Token: 0x04000055 RID: 85
		protected HtmlForm form1;

		// Token: 0x04000056 RID: 86
		protected Label lblTitle;

		// Token: 0x04000057 RID: 87
		protected Literal lblOver;

		// Token: 0x04000058 RID: 88
		protected HiddenField hidItems;
	}
}
