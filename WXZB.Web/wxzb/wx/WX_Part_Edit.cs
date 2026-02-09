using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000046 RID: 70
	public class WX_Part_Edit : AdminCommonJC
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0001C790 File Offset: 0x0001A990
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["maintenanceid"]))
			{
				Guid.TryParse(base.Request.QueryString["maintenanceid"], out this.maintenanceId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["cid"]))
			{
				int.TryParse(base.Request.QueryString["cid"], out this.costId);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001C838 File Offset: 0x0001AA38
		private void Show()
		{
			this.dropUnit.DataSource = new Site_Dictionary().GetList("DictTypeId=88 ORDER BY DictTextOrder");
			this.dropUnit.DataTextField = "DictText";
			this.dropUnit.DataValueField = "DictValue";
			this.dropUnit.DataBind();
			WXZB.Model.ZB_MaintainCost model = new WXZB.BLL.ZB_MaintainCost().GetModel(this.costId);
			if (model != null)
			{
				this.txtServerName.Text = model.CostName;
				this.txtServerNum.Text = model.Quantity.ToString();
				this.dropUnit.SelectedValue = model.Unit.ToString();
				this.txtUnitCost.Text = model.UnitCost.ToString();
				this.txtRemark.Text = model.Remark;
				this.txtBrand.Text = model.DeviceBrand;
				this.txtModel.Text = model.DeviceModel;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0001C958 File Offset: 0x0001AB58
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			bool flag = true;
			if (string.IsNullOrEmpty(this.txtServerName.Text.Trim()))
			{
				flag = (this.RequiredFieldValidator1.IsValid = false);
			}
			if (string.IsNullOrEmpty(this.txtServerNum.Text.Trim()))
			{
				flag = (this.RequiredFieldValidator4.IsValid = false);
			}
			if (string.IsNullOrEmpty(this.dropUnit.SelectedValue))
			{
				flag = (this.RequiredFieldValidator5.IsValid = false);
			}
			if (string.IsNullOrEmpty(this.txtUnitCost.Text.Trim()))
			{
				flag = (this.CustomValidator1.IsValid = false);
			}
			if (flag)
			{
				WXZB.Model.ZB_MaintainCost zb_MaintainCost = new WXZB.BLL.ZB_MaintainCost().GetModel(this.costId);
				if (zb_MaintainCost != null)
				{
					this.maintenanceId = zb_MaintainCost.MaintainId;
				}
				if (new WXZB.BLL.ZB_MaintenanceInfo().Exists(this.maintenanceId))
				{
					if (zb_MaintainCost == null)
					{
						zb_MaintainCost = new WXZB.Model.ZB_MaintainCost();
					}
					zb_MaintainCost.DeviceBrand = this.txtBrand.Text.Trim();
					zb_MaintainCost.DeviceModel = this.txtModel.Text.Trim();
					zb_MaintainCost.CostName = this.txtServerName.Text.Trim();
					zb_MaintainCost.Quantity = new int?(int.Parse(this.txtServerNum.Text.Trim()));
					zb_MaintainCost.Unit = new int?(int.Parse(this.dropUnit.SelectedValue.Trim()));
					zb_MaintainCost.UnitCost = new decimal?(decimal.Parse(this.txtUnitCost.Text.Trim()));
					zb_MaintainCost.Remark = this.txtRemark.Text;
					zb_MaintainCost.CreateDate = new DateTime?(DateTime.Now);
					zb_MaintainCost.MaintainId = this.maintenanceId;
					WXZB.Model.ZB_MaintainCost zb_MaintainCost2 = zb_MaintainCost;
					int? quantity = zb_MaintainCost.Quantity;
					decimal? unitCost = zb_MaintainCost.UnitCost;
					zb_MaintainCost2.Money = ((quantity != null & unitCost != null) ? new decimal?(quantity.GetValueOrDefault() * unitCost.GetValueOrDefault()) : null);
					zb_MaintainCost.CostType = new int?(2);
					if (this.costId == 0)
					{
						new WXZB.BLL.ZB_MaintainCost().Add(zb_MaintainCost);
					}
					else
					{
						new WXZB.BLL.ZB_MaintainCost().Update(zb_MaintainCost);
					}
					MessageBox.ResponseScript(this, "Close('refresh');");
				}
				else
				{
					MessageBox.Show(this, "报修单不存在或者已被删除");
				}
			}
		}

		// Token: 0x040003BA RID: 954
		private int costId = 0;

		// Token: 0x040003BB RID: 955
		private Guid maintenanceId = Guid.Empty;

		// Token: 0x040003BC RID: 956
		protected HtmlForm form1;

		// Token: 0x040003BD RID: 957
		protected TextBox txtServerName;

		// Token: 0x040003BE RID: 958
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040003BF RID: 959
		protected TextBox txtBrand;

		// Token: 0x040003C0 RID: 960
		protected TextBox txtModel;

		// Token: 0x040003C1 RID: 961
		protected TextBox txtServerNum;

		// Token: 0x040003C2 RID: 962
		protected DropDownList dropUnit;

		// Token: 0x040003C3 RID: 963
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040003C4 RID: 964
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x040003C5 RID: 965
		protected TextBox txtUnitCost;

		// Token: 0x040003C6 RID: 966
		protected CustomValidator CustomValidator1;

		// Token: 0x040003C7 RID: 967
		protected TextBox txtRemark;

		// Token: 0x040003C8 RID: 968
		protected Button btnSubimt;
	}
}
