using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000040 RID: 64
	public class xsda_personal_info : AdminCommonJC
	{
		// Token: 0x06000185 RID: 389 RVA: 0x0001853C File Offset: 0x0001673C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this.model_student = this.bll_student.GetModel(new Guid(base.Request.QueryString["studentId"]));
				if (this.model_student != null)
				{
					this.litSelfIntroduction.Text = this.model_student.SelfIntroduction;
					this.litMyPhoto.Text = this.model_student.MyPhoto;
					this.litHonors.Text = this.model_student.Honors;
				}
			}
		}

		// Token: 0x04000365 RID: 869
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000366 RID: 870
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000367 RID: 871
		protected HtmlForm form1;

		// Token: 0x04000368 RID: 872
		protected Literal litSelfIntroduction;

		// Token: 0x04000369 RID: 873
		protected Literal litMyPhoto;

		// Token: 0x0400036A RID: 874
		protected Literal litHonors;
	}
}
