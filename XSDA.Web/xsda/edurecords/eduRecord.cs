using System;
using System.Web.UI.HtmlControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x0200001E RID: 30
	public class eduRecord : AdminCommonJC
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack && this.id != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000E409 File Offset: 0x0000C609
		private void Show()
		{
		}

		// Token: 0x04000157 RID: 343
		private XSDA.Model.DA_ZD_EduRecords modelZD_EduRecords = new XSDA.Model.DA_ZD_EduRecords();

		// Token: 0x04000158 RID: 344
		private XSDA.BLL.DA_ZD_EduRecords bllZD_EduRecords = new XSDA.BLL.DA_ZD_EduRecords();

		// Token: 0x04000159 RID: 345
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x0400015A RID: 346
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x0400015B RID: 347
		private XSDA.BLL.DA_ZD_Common bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x0400015C RID: 348
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x0400015D RID: 349
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400015E RID: 350
		private Guid id = Guid.Empty;

		// Token: 0x0400015F RID: 351
		protected HtmlForm form1;
	}
}
