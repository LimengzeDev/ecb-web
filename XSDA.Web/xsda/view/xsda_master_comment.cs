using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003F RID: 63
	public class xsda_master_comment : AdminCommonJC
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00018478 File Offset: 0x00016678
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this.model_student = this.bll_student.GetModel(new Guid(base.Request.QueryString["studentId"]));
				if (this.model_student != null)
				{
					XSDA.Model.DA_XS_MasterCommen modelByColumnId = this.bll_masterCommon.GetModelByColumnId(this.model_student.ColumnId.Value);
					if (modelByColumnId != null)
					{
						this.lblMasterComment.Text = modelByColumnId.Contents;
					}
				}
			}
		}

		// Token: 0x04000360 RID: 864
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000361 RID: 865
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000362 RID: 866
		private XSDA.BLL.DA_XS_MasterCommen bll_masterCommon = new XSDA.BLL.DA_XS_MasterCommen();

		// Token: 0x04000363 RID: 867
		protected HtmlForm form1;

		// Token: 0x04000364 RID: 868
		protected Label lblMasterComment;
	}
}
