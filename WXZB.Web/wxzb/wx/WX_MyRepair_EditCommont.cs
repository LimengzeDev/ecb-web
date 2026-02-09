using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000044 RID: 68
	public class WX_MyRepair_EditCommont : AdminCommonJC
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0001BF94 File Offset: 0x0001A194
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.Bind();
					this.hidId.Value = base.Request.QueryString["id"];
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0001C000 File Offset: 0x0001A200
		private void Bind()
		{
			this.model_maininfo = this.bll_maininfo.GetModel(new Guid(base.Request.QueryString["id"]));
			if (this.model_maininfo != null && !string.IsNullOrEmpty(this.model_maininfo.FaultyDescription))
			{
				this.txtCommon.Text = this.model_maininfo.FaultyDescription;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0001C074 File Offset: 0x0001A274
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtCommon.Text))
			{
				this.model_maininfo = this.bll_maininfo.GetModel(new Guid(this.hidId.Value));
				this.model_maininfo.FaultyDescription = this.txtCommon.Text;
				this.bll_maininfo.Update(this.model_maininfo);
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('编辑成功!'); CloseBox(1); </script>");
			}
		}

		// Token: 0x040003A6 RID: 934
		private WXZB.BLL.ZB_MaintenanceInfo bll_maininfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040003A7 RID: 935
		private WXZB.Model.ZB_MaintenanceInfo model_maininfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040003A8 RID: 936
		protected HtmlForm form1;

		// Token: 0x040003A9 RID: 937
		protected TextBox txtCommon;

		// Token: 0x040003AA RID: 938
		protected Button btnsubmit;

		// Token: 0x040003AB RID: 939
		protected Button btncancel;

		// Token: 0x040003AC RID: 940
		protected HiddenField hidId;
	}
}
