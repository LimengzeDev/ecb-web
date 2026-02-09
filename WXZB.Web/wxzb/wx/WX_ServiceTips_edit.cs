using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200004E RID: 78
	public class WX_ServiceTips_edit : AdminCommonJC
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0001F000 File Offset: 0x0001D200
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0001F02C File Offset: 0x0001D22C
		public void Show()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["DeviceId"]))
			{
				this.model_DeviceInfo = this.bll_DeviceInfo.GetModel(new Guid(base.Request.QueryString["DeviceId"]));
				if (this.model_DeviceInfo != null)
				{
					this.model_BrandInfo = this.bll_BrandInfo.GetModel(Convert.ToInt32(this.model_DeviceInfo.ModelId));
					this.model_TypeInfo = this.bll_TypeInfo.GetModel(Convert.ToInt32(this.model_DeviceInfo.TypeId));
					this.txtName.Text = this.model_DeviceInfo.DeviceName;
				}
				if (this.model_BrandInfo != null)
				{
					this.txtBrand.Text = this.model_BrandInfo.BrandName;
				}
				if (this.model_TypeInfo != null)
				{
					this.txtType.Text = this.model_TypeInfo.TypeName;
				}
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["MaintenanceId"]))
			{
				this.model_MaintenanceInfo = this.bll_MaintenanceInfo.GetModel(new Guid(base.Request.QueryString["MaintenanceId"]));
				if (this.model_MaintenanceInfo != null)
				{
					this.txtXianXiang.Text = this.model_MaintenanceInfo.FaultyDescription;
				}
			}
			if (this.IsExists())
			{
				this.model_MaintainReview = this.bll_MaintainReview.GetModel(new Guid(base.Request.QueryString["MaintenanceId"]), -1);
				this.txtXianXiang.Text = this.model_MaintainReview.XianXiang;
				this.txtPanDuan.Text = this.model_MaintainReview.PanDuan;
				this.txtJiQiao.Text = this.model_MaintainReview.JiQiao;
				this.txtChangShi.Text = this.model_MaintainReview.ChangShi;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001F254 File Offset: 0x0001D454
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.IsExists())
			{
				this.Update();
				if (this.bll_MaintainReview.Update(this.model_MaintainReview))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('填写成功!'); CloseBox(1);</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('填写失败!'); CloseBox();</script>");
				}
			}
			else
			{
				this.Add();
				if (this.bll_MaintainReview.Add(this.model_MaintainReview))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('填写成功!'); CloseBox(1);</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('填写失败!'); CloseBox();</script>");
				}
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001F330 File Offset: 0x0001D530
		public void Update()
		{
			this.model_MaintainReview = this.bll_MaintainReview.GetModel(new Guid(base.Request.QueryString["MaintenanceId"]), -1);
			this.model_MaintainReview.MaintainId = new Guid(base.Request.QueryString["MaintenanceId"]);
			this.model_MaintainReview.XianXiang = this.txtXianXiang.Text;
			this.model_MaintainReview.PanDuan = this.txtPanDuan.Text;
			this.model_MaintainReview.JiQiao = this.txtJiQiao.Text;
			this.model_MaintainReview.ChangShi = this.txtChangShi.Text;
			this.model_MaintainReview.CreateUserId = base.modelAreaUser.UserId;
			this.model_MaintainReview.CreateTime = new DateTime?(DateTime.Now);
			this.model_MaintainReview.IsWrite = true;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001F428 File Offset: 0x0001D628
		public void Add()
		{
			this.model_MaintainReview = new WXZB.Model.ZB_MaintainReview();
			this.model_MaintainReview.Id = Guid.NewGuid();
			this.model_MaintainReview.MaintainId = new Guid(base.Request.QueryString["MaintenanceId"]);
			this.model_MaintainReview.XianXiang = this.txtXianXiang.Text;
			this.model_MaintainReview.PanDuan = this.txtPanDuan.Text;
			this.model_MaintainReview.JiQiao = this.txtJiQiao.Text;
			this.model_MaintainReview.ChangShi = this.txtChangShi.Text;
			this.model_MaintainReview.CreateUserId = base.modelAreaUser.UserId;
			this.model_MaintainReview.CreateTime = new DateTime?(DateTime.Now);
			this.model_MaintainReview.IsWrite = true;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001F510 File Offset: 0x0001D710
		public bool IsExists()
		{
			return this.bll_MaintainReview.Exists(" MaintainId='" + new Guid(base.Request.QueryString["MaintenanceId"]) + "' AND IsWrite=1");
		}

		// Token: 0x0400041D RID: 1053
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400041E RID: 1054
		private WXZB.Model.ZB_DeviceInfo model_DeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400041F RID: 1055
		private WXZB.Model.ZB_BrandInfo model_BrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000420 RID: 1056
		private WXZB.Model.ZB_TypeInfo model_TypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000421 RID: 1057
		private WXZB.Model.ZB_MaintainReview model_MaintainReview = new WXZB.Model.ZB_MaintainReview();

		// Token: 0x04000422 RID: 1058
		private WXZB.BLL.ZB_MaintenanceInfo bll_MaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000423 RID: 1059
		private WXZB.BLL.ZB_DeviceInfo bll_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000424 RID: 1060
		private WXZB.BLL.ZB_BrandInfo bll_BrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000425 RID: 1061
		private WXZB.BLL.ZB_TypeInfo bll_TypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000426 RID: 1062
		private WXZB.BLL.ZB_MaintainReview bll_MaintainReview = new WXZB.BLL.ZB_MaintainReview();

		// Token: 0x04000427 RID: 1063
		protected HtmlForm form1;

		// Token: 0x04000428 RID: 1064
		protected TextBox txtName;

		// Token: 0x04000429 RID: 1065
		protected TextBox txtBrand;

		// Token: 0x0400042A RID: 1066
		protected TextBox txtType;

		// Token: 0x0400042B RID: 1067
		protected TextBox txtXianXiang;

		// Token: 0x0400042C RID: 1068
		protected TextBox txtPanDuan;

		// Token: 0x0400042D RID: 1069
		protected TextBox txtJiQiao;

		// Token: 0x0400042E RID: 1070
		protected TextBox txtChangShi;

		// Token: 0x0400042F RID: 1071
		protected Button btnsubmit;

		// Token: 0x04000430 RID: 1072
		protected Button btncancel;
	}
}
