using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000033 RID: 51
	public class WX_BaoFeiReviewed_Edit : AdminCommonJC
	{
		// Token: 0x06000124 RID: 292 RVA: 0x000149C0 File Offset: 0x00012BC0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
				{
					this.hidId.Value = base.Request.QueryString["Id"];
					this.Bind();
				}
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00014A2C File Offset: 0x00012C2C
		private void Bind()
		{
			Guid empty = Guid.Empty;
			if (Guid.TryParse(this.hidId.Value, out empty))
			{
				Guid id = new Guid(this.hidId.Value);
				this.modelDeviceInfo = this.bllDevice.GetModel(id);
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.DeviceName))
				{
					this.lblName.Text = this.modelDeviceInfo.DeviceName;
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.DeviceCode.ToString()))
				{
					this.lblNum.Text = this.modelDeviceInfo.DeviceCode.ToString();
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.DevicePrice.ToString()))
				{
					this.lblPrice.Text = this.modelDeviceInfo.DevicePrice.ToString();
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.BaoFeiReason))
				{
					this.lblBfReason.Text = this.modelDeviceInfo.BaoFeiReason;
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.IsBfPassReason))
				{
					this.txtCommant.Text = this.modelDeviceInfo.IsBfPassReason;
				}
				this.lblTypeName.Text = this.bllDevice.GetTypeName(id);
				this.lblBrandName.Text = this.bllDevice.GetBrandName(id);
				this.lblSiteName.Text = this.bllDevice.GetSiteName(id);
				if (this.modelDeviceInfo.IsBfPass != false)
				{
					this.RadioButtonAct.Checked = true;
				}
				else
				{
					this.RadioButtonBack.Checked = true;
				}
				return;
			}
			throw new Exception("请保证所接收的设备Id是Guid类型！");
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00014C2C File Offset: 0x00012E2C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			Guid id = new Guid(this.hidId.Value);
			this.modelDeviceInfo = this.bllDevice.GetModel(id);
			if (this.RadioButtonBack.Checked && string.IsNullOrEmpty(this.txtCommant.Text))
			{
				MessageBox.Show(this, "请填写不通过审核理由在审核意见中！");
			}
			else
			{
				if (this.RadioButtonBack.Checked)
				{
					this.modelDeviceInfo.IsBfPass = new bool?(false);
					this.modelDeviceInfo.IsBfPassReason = this.txtCommant.Text;
				}
				if (this.RadioButtonAct.Checked)
				{
					this.modelDeviceInfo.IsBfPass = new bool?(true);
					this.modelDeviceInfo.IsBfPassReason = null;
					this.modelDeviceInfo.DeviceState = new int?(4);
					this.modelDeviceInfo.MarkBaoFeiUser = new Guid(base.UserId);
					this.modelDeviceInfo.BaoFeiTime = new DateTime?(DateTime.Now);
					this.model_MaintainRecord.Id = Guid.NewGuid();
					this.model_MaintainRecord.MaintainId = this.modelDeviceInfo.Id;
					this.model_MaintainRecord.DeviceState = this.modelDeviceInfo.DeviceState;
					this.model_MaintainRecord.ColumnId = this.modelDeviceInfo.ColumnId;
					this.model_MaintainRecord.ColumnPath = this.modelDeviceInfo.ColumnPath;
					this.model_MaintainRecord.UserId = new Guid(base.UserId);
					this.model_MaintainRecord.Time = new DateTime?(DateTime.Now);
					this.model_MaintainRecord.Summary = "将装备 :" + this.modelDeviceInfo.DeviceName + "审核为报废";
				}
				if (this.bllDevice.Update(this.modelDeviceInfo))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script> alert('操作成功!'); CloseBox(); </script>");
				}
			}
		}

		// Token: 0x04000289 RID: 649
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400028A RID: 650
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400028B RID: 651
		private WXZB.BLL.ZB_DeviceInfo bllDevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400028C RID: 652
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400028D RID: 653
		private WXZB.BLL.ZB_MaintainRecord bll_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x0400028E RID: 654
		private WXZB.Model.ZB_MaintainRecord model_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x0400028F RID: 655
		protected HtmlForm form1;

		// Token: 0x04000290 RID: 656
		protected Label lblName;

		// Token: 0x04000291 RID: 657
		protected Label lblNum;

		// Token: 0x04000292 RID: 658
		protected Label lblTypeName;

		// Token: 0x04000293 RID: 659
		protected Label lblBrandName;

		// Token: 0x04000294 RID: 660
		protected Label lblPrice;

		// Token: 0x04000295 RID: 661
		protected Label lblSiteName;

		// Token: 0x04000296 RID: 662
		protected TextBox lblBfReason;

		// Token: 0x04000297 RID: 663
		protected RadioButton RadioButtonAct;

		// Token: 0x04000298 RID: 664
		protected RadioButton RadioButtonBack;

		// Token: 0x04000299 RID: 665
		protected TextBox txtCommant;

		// Token: 0x0400029A RID: 666
		protected Button btnSubmit;

		// Token: 0x0400029B RID: 667
		protected Button btnExit;

		// Token: 0x0400029C RID: 668
		protected HiddenField hidId;
	}
}
