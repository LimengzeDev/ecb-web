using System;
using System.Web.UI.HtmlControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003E RID: 62
	public class xsda_activities : AdminCommonJC
	{
		// Token: 0x06000181 RID: 385 RVA: 0x00018354 File Offset: 0x00016554
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["studentId"]) && !string.IsNullOrEmpty(base.Request.QueryString["termId"]))
			{
				this._termId = base.Request.QueryString["termId"];
				this._studentId = base.Request.QueryString["studentId"];
				this._classId = this._bllDaCatalog.GetModel(new Guid(this._studentId), new Guid(this._termId)).ClassId.ToString();
			}
		}

		// Token: 0x04000357 RID: 855
		private XSDA.BLL.DA_XS_FeaturedActivities _bllFeat = new XSDA.BLL.DA_XS_FeaturedActivities();

		// Token: 0x04000358 RID: 856
		private XSDA.Model.DA_XS_FeaturedActivities _modelFeat = new XSDA.Model.DA_XS_FeaturedActivities();

		// Token: 0x04000359 RID: 857
		private XSDA.BLL.DA_XS_GrowAttachment _bllGrow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x0400035A RID: 858
		private XSDA.Model.DA_XS_GrowAttachment _modelGrow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x0400035B RID: 859
		private XSDA.BLL.DA_Catalog _bllDaCatalog = new XSDA.BLL.DA_Catalog();

		// Token: 0x0400035C RID: 860
		public string _termId = string.Empty;

		// Token: 0x0400035D RID: 861
		public string _studentId = string.Empty;

		// Token: 0x0400035E RID: 862
		public string _classId = string.Empty;

		// Token: 0x0400035F RID: 863
		protected HtmlForm form1;
	}
}
