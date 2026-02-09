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
	// Token: 0x0200004D RID: 77
	public class WX_Server_Edit : AdminCommonJC
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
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

		// Token: 0x060001C7 RID: 455 RVA: 0x0001EC80 File Offset: 0x0001CE80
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
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0001ED7C File Offset: 0x0001CF7C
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
					zb_MaintainCost.CostType = new int?(1);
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

		// Token: 0x04000410 RID: 1040
		private int costId = 0;

		// Token: 0x04000411 RID: 1041
		private Guid maintenanceId = Guid.Empty;

		// Token: 0x04000412 RID: 1042
		protected HtmlForm form1;

		// Token: 0x04000413 RID: 1043
		protected TextBox txtServerName;

		// Token: 0x04000414 RID: 1044
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000415 RID: 1045
		protected TextBox txtServerNum;

		// Token: 0x04000416 RID: 1046
		protected DropDownList dropUnit;

		// Token: 0x04000417 RID: 1047
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000418 RID: 1048
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04000419 RID: 1049
		protected TextBox txtUnitCost;

		// Token: 0x0400041A RID: 1050
		protected CustomValidator CustomValidator1;

		// Token: 0x0400041B RID: 1051
		protected TextBox txtRemark;

		// Token: 0x0400041C RID: 1052
		protected Button btnSubimt;
	}
}
