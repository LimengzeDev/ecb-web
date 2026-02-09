using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000068 RID: 104
	public class ZB_DeviceConfig_Edit : Page
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0002E62C File Offset: 0x0002C82C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.ColumnId = base.Request.QueryString["Id"];
			this.TypeId = base.Request.QueryString["TypeId"];
			this.EduStageCode = base.Request.QueryString["EduStageCode"];
			this.Status = base.Request.QueryString["Status"];
			this.model_type = this.bll_type.GetModel(Convert.ToInt32(this.TypeId));
			if (this.model_type != null)
			{
				this.TypeName = this.model_type.TypeName;
			}
		}

		// Token: 0x0400055C RID: 1372
		public string ColumnId = string.Empty;

		// Token: 0x0400055D RID: 1373
		public string TypeId = string.Empty;

		// Token: 0x0400055E RID: 1374
		public string EduStageCode = string.Empty;

		// Token: 0x0400055F RID: 1375
		public string Status = string.Empty;

		// Token: 0x04000560 RID: 1376
		public string TypeName = string.Empty;

		// Token: 0x04000561 RID: 1377
		private WXZB.BLL.ZB_TypeInfo bll_type = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000562 RID: 1378
		private WXZB.Model.ZB_TypeInfo model_type = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000563 RID: 1379
		protected HtmlForm form1;

		// Token: 0x04000564 RID: 1380
		protected Panel pnlStandard;
	}
}
