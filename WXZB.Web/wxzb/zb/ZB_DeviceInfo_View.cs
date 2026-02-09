using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000069 RID: 105
	public class ZB_DeviceInfo_View : AdminCommonJC
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0002E748 File Offset: 0x0002C948
		protected void Page_Load(object sender, EventArgs e)
		{
			this.DeviceId = base.Request.QueryString["id"];
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0002E78C File Offset: 0x0002C98C
		public void Show()
		{
			if (!string.IsNullOrEmpty(this.DeviceId))
			{
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(this.DeviceId));
				if (this.modelDeviceInfo != null)
				{
					this.txtDeviceCode.Text = this.modelDeviceInfo.DeviceCode;
					this.txtDeviceName.Text = this.modelDeviceInfo.DeviceName;
					this.txtQRCodeNo.Text = this.modelDeviceInfo.QRCodeNo;
					this.txtEquipNo.Text = this.modelDeviceInfo.EquipNo;
					this.modelBrandInfo = this.bllBrandInfo.GetModel(Convert.ToInt32(this.modelDeviceInfo.ModelId));
					if (this.modelBrandInfo != null)
					{
						this.txtBrandName.Text = this.modelBrandInfo.BrandName;
					}
					this.modelTypeInfo = this.bllTypeInfo.GetModel(Convert.ToInt32(this.modelDeviceInfo.TypeId));
					if (this.modelTypeInfo != null)
					{
						this.txtTypeName.Text = this.modelTypeInfo.TypeName;
					}
					this.txtDevicePrice.Text = this.modelDeviceInfo.DevicePrice.Value.ToString();
					DataTable dataTable = this.bllDictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						this.txtStatus.Text = dataTable.Rows[0]["DictText"].ToString();
					}
					this.modelArea = this.bllArea.GetModel(Convert.ToInt32(this.modelDeviceInfo.ColumnId));
					if (this.modelArea != null)
					{
						this.txtPath.Text = this.modelArea.AreaName;
					}
					if (this.modelDeviceInfo.SiteId > 0)
					{
						this.modelSiteInfo = this.bllSiteInfo.GetModel(Convert.ToInt32(this.modelDeviceInfo.SiteId));
						if (this.modelSiteInfo != null)
						{
							string siteName = this.modelSiteInfo.SiteName;
							if (this.modelSiteInfo.ParentID.Value != 0)
							{
								string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
								this.txtSite.Text = siteName2 + " " + siteName;
							}
							else
							{
								this.txtSite.Text = siteName;
							}
						}
					}
					if (this.modelDeviceInfo.EquipTime != null)
					{
						this.txtStartTime.Text = this.modelDeviceInfo.EquipTime.Value.ToString("yyyy-MM-dd");
					}
					if (this.modelDeviceInfo.GuaranteePeriod != null)
					{
						this.txtEndTime.Text = this.modelDeviceInfo.GuaranteePeriod.Value.ToString("yyyy-MM-dd");
					}
					this.model_Membership = this.bll_Membership.GetModel(this.modelDeviceInfo.Owner);
					if (this.model_Membership != null)
					{
						this.txtOwner.Text = this.model_Membership.CName;
					}
					if (this.modelDeviceInfo.AssignDate != null)
					{
						this.txtAssignDate.Text = this.modelDeviceInfo.AssignDate.Value.ToString("yyyy-MM-dd");
					}
					this.txtMoneyPlace.Text = this.modelDeviceInfo.MoneyPlace;
					this.txtSupplier.Text = this.modelDeviceInfo.Supplier;
					if (this.modelDeviceInfo.WaitStorageDate != null)
					{
						this.txtWaitStorageDate.Text = this.modelDeviceInfo.WaitStorageDate.Value.ToString("yyyy-MM-dd");
					}
					this.model_Membership = this.bll_Membership.GetModel(this.modelDeviceInfo.WaitStorageCreator);
					if (this.model_Membership != null)
					{
						this.txtWaitStorageCreator.Text = this.model_Membership.CName;
					}
				}
			}
		}

		// Token: 0x04000565 RID: 1381
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000566 RID: 1382
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000567 RID: 1383
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000568 RID: 1384
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000569 RID: 1385
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400056A RID: 1386
		private WXZB.Model.ZB_BrandInfo modelBrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x0400056B RID: 1387
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x0400056C RID: 1388
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400056D RID: 1389
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400056E RID: 1390
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x0400056F RID: 1391
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000570 RID: 1392
		private YunEdu.BLL.Site_DictType bllDictionType = new YunEdu.BLL.Site_DictType();

		// Token: 0x04000571 RID: 1393
		private YunEdu.Model.aspnet_Membership model_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000572 RID: 1394
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000573 RID: 1395
		private string DeviceId = string.Empty;

		// Token: 0x04000574 RID: 1396
		protected HtmlForm form1;

		// Token: 0x04000575 RID: 1397
		protected TextBox txtDeviceCode;

		// Token: 0x04000576 RID: 1398
		protected TextBox txtDeviceName;

		// Token: 0x04000577 RID: 1399
		protected TextBox txtQRCodeNo;

		// Token: 0x04000578 RID: 1400
		protected TextBox txtEquipNo;

		// Token: 0x04000579 RID: 1401
		protected TextBox txtTypeName;

		// Token: 0x0400057A RID: 1402
		protected TextBox txtBrandName;

		// Token: 0x0400057B RID: 1403
		protected TextBox txtDevicePrice;

		// Token: 0x0400057C RID: 1404
		protected TextBox txtStatus;

		// Token: 0x0400057D RID: 1405
		protected TextBox txtPath;

		// Token: 0x0400057E RID: 1406
		protected TextBox txtSite;

		// Token: 0x0400057F RID: 1407
		protected TextBox txtStartTime;

		// Token: 0x04000580 RID: 1408
		protected TextBox txtEndTime;

		// Token: 0x04000581 RID: 1409
		protected TextBox txtOwner;

		// Token: 0x04000582 RID: 1410
		protected TextBox txtAssignDate;

		// Token: 0x04000583 RID: 1411
		protected TextBox txtMoneyPlace;

		// Token: 0x04000584 RID: 1412
		protected TextBox txtSupplier;

		// Token: 0x04000585 RID: 1413
		protected TextBox txtWaitStorageDate;

		// Token: 0x04000586 RID: 1414
		protected TextBox txtWaitStorageCreator;
	}
}
