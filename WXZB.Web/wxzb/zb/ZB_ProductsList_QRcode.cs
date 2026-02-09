using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006E RID: 110
	public class ZB_ProductsList_QRcode : AdminCommonJC
	{
		// Token: 0x06000289 RID: 649 RVA: 0x0002FFC4 File Offset: 0x0002E1C4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0002FFF0 File Offset: 0x0002E1F0
		public void Show()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(base.Request.QueryString["Id"]));
				this.lblDeviceCode.Text = this.modelDeviceInfo.DeviceCode;
				this.lblDeviceName.Text = this.modelDeviceInfo.DeviceName;
				this.txtQRcode.Text = this.modelDeviceInfo.QRCode;
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00030090 File Offset: 0x0002E290
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.txtQRcode.Text.Trim() != "")
			{
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(base.Request.QueryString["Id"]));
				this.modelDeviceInfo.QRCodeNo = this.txtQRcode.Text.Trim();
				if (!this.bllDeviceInfo.ExistsByQrCodeNo(this.modelDeviceInfo.QRCodeNo))
				{
					if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功！');ParentLoad();</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑失败！');ParentLoad();</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('该二维码已存在！');ParentLoad();</script>");
				}
			}
		}

		// Token: 0x040005D4 RID: 1492
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040005D5 RID: 1493
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040005D6 RID: 1494
		protected HtmlForm form1;

		// Token: 0x040005D7 RID: 1495
		protected Label lblDeviceName;

		// Token: 0x040005D8 RID: 1496
		protected Label lblDeviceCode;

		// Token: 0x040005D9 RID: 1497
		protected TextBox txtQRcode;

		// Token: 0x040005DA RID: 1498
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040005DB RID: 1499
		protected Button btnsubmit;

		// Token: 0x040005DC RID: 1500
		protected Button btncancel;
	}
}
