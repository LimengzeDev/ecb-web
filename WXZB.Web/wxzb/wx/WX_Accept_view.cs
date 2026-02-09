using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200002E RID: 46
	public class WX_Accept_view : AdminCommonJC
	{
		// Token: 0x0600010F RID: 271 RVA: 0x0001327C File Offset: 0x0001147C
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					Guid maintenanceId = new Guid(base.Request.QueryString["id"]);
					this.ShowInfo(maintenanceId);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000132F4 File Offset: 0x000114F4
		private void ShowInfo(Guid MaintenanceId)
		{
			this.modelmainten = this.bllmainten.GetModel(MaintenanceId);
			if (this.modelmainten != null)
			{
				if (this.modelmainten.MaintenanceType == 1)
				{
					this.modelcomMaintain = this.bllcomMaintain.GetModelByMaintainId(this.modelmainten.MaintenanceId);
					if (this.modelcomMaintain != null)
					{
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelmainten.MaintenanceUser);
						if (model != null)
						{
							WXZB.Model.ZB_Companiess modelByUserId = new WXZB.BLL.ZB_Companiess().GetModelByUserId(this.modelmainten.MaintenanceUser);
							if (modelByUserId != null)
							{
								this.lblMaintenUnit.Text = modelByUserId.Name;
							}
							this.lblMaintenUser.Text = model.CName;
							this.lblMaintenUserPhone.Text = model.MobilePhone;
						}
						this.lblResponseTime.Text = this.modelmainten.ResponseTime.ToString();
						this.lblMaintenanceDescription.Text = this.modelmainten.MaintenanceDescription;
					}
				}
				else if (this.modelmainten.MaintenanceType == 0)
				{
					this.lblMaintenUnit.Text = base.modelAreaUser.AreaName;
					this.lblResponseTime.Text = this.modelmainten.ResponseTime.ToString();
					this.lblMaintenUser.Text = this.bll_users.GetCName(this.modelmainten.MaintenanceUser);
					YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(this.modelmainten.MaintenanceUser);
					if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
					{
						this.lblMaintenUserPhone.Text = DESEncrypt.Decrypt(model2.MobilePhone);
					}
					this.lblMaintenanceDescription.Text = this.modelmainten.MaintenanceDescription;
				}
				this.rbtnAccept.SelectedValue = this.modelmainten.IsAccept.ToString();
				this.txtAcceptOpinion.Text = this.modelmainten.AcceptOpinion;
			}
			if (this.bllcost.GetRecordCount("MaintainId='" + this.modelmainten.MaintenanceId + "'") > 0)
			{
				this.pnlWXCost.Visible = true;
				decimal num = 0m;
				decimal num2 = 0m;
				decimal d = 0m;
				DataTable dataTable = this.bllcost.GetList("CostType=1 and MaintainId='" + this.modelmainten.MaintenanceId + "'").Tables[0];
				DataTable dataTable2 = this.bllcost.GetList("CostType=2 and MaintainId='" + this.modelmainten.MaintenanceId + "'").Tables[0];
				DataTable dataTable3 = this.bllcost.GetList("CostType=3 and MaintainId='" + this.modelmainten.MaintenanceId + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						num += decimal.Parse(dataRow["Money"].ToString());
					}
				}
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["Money"].ToString()))
					{
						num2 += decimal.Parse(dataRow2["Money"].ToString());
					}
				}
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (!string.IsNullOrEmpty(dataRow3["Money"].ToString()))
					{
						d += decimal.Parse(dataRow3["Money"].ToString());
					}
				}
				this.lblVisitCost.Text = d.ToString() + "元";
				this.lblTotalPart.Text = num2.ToString() + "元";
				this.lblTotalService.Text = num.ToString() + "元";
				this.lblTotal.Text = (d + num2 + num).ToString() + "元";
				this.gvInfo_Part.DataSource = dataTable2;
				this.gvInfo_Part.DataBind();
				this.gvInfo_Service.DataSource = dataTable;
				this.gvInfo_Service.DataBind();
			}
			else
			{
				this.pnlWXCost.Visible = false;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00013900 File Offset: 0x00011B00
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string selectedValue = this.rbtnAccept.SelectedValue;
			string text = this.txtAcceptOpinion.Text;
			if (base.Request.QueryString["id"] != null && base.Request.QueryString["id"] != "")
			{
				Guid maintenanceId = new Guid(base.Request.QueryString["id"]);
				this.modelmainten = this.bllmainten.GetModel(maintenanceId);
				if (selectedValue == "false")
				{
					this.modelMaintainRecord.Summary = "装备验收不通过";
					this.modelmainten.IsAccept = false;
					this.modelmainten.IsMaintenanceFinish = false;
					this.modelmainten.DeviceState = new int?(Convert.ToInt32(CommonEnum.WXState.nopass_Accept));
				}
				else
				{
					this.modelMaintainRecord.Summary = "装备验收通过";
					this.modelmainten.IsAccept = true;
					this.modelmainten.IsMaintenanceFinish = true;
					this.modelmainten.DeviceState = new int?(Convert.ToInt32(CommonEnum.WXState.maintenance_finish));
					if (this.modelmainten.MaintenanceType != 0)
					{
						this.modelmainten.ApplyClearingState = new int?(Convert.ToInt32(CommonEnum.JSState.wait_application));
					}
					else
					{
						this.modelmainten.ApplyClearingState = new int?(99);
					}
					this.modelmainten.MaintenanceFinishTime = new DateTime?(DateTime.Now);
				}
				this.modelmainten.AcceptOpinion = text;
				this.modelmainten.AcceptTIme = new DateTime?(DateTime.Now);
				this.modelmainten.AcceptUser = new Guid(base.UserId);
				if (this.bllmainten.Update(this.modelmainten) && selectedValue == "true")
				{
					this.modelDevice = this.bllDevice.GetModel(this.modelmainten.DeviceId);
					if (this.modelDevice != null)
					{
						this.modelDevice.DeviceState = new int?(0);
						if (this.modelDevice.MaintenanceNum == null)
						{
							this.modelDevice.MaintenanceNum = new int?(1);
						}
						else
						{
							this.modelDevice.MaintenanceNum = new int?(this.modelDevice.MaintenanceNum.Value + 1);
						}
						this.bllDevice.Update(this.modelDevice);
					}
				}
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = this.modelmainten.DeviceId;
				this.modelMaintainRecord.DeviceState = this.modelmainten.DeviceState;
				this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelMaintainRecord.UserId = new Guid(base.UserId);
				this.modelMaintainRecord.Time = this.modelmainten.ResponseTime;
				this.bllMaintainRecord.Add(this.modelMaintainRecord);
				MessageBox.ResponseScript(this, "ClosePage()");
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00013C88 File Offset: 0x00011E88
		public string GetUnit(string Unit)
		{
			if (!string.IsNullOrEmpty(Unit))
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=88 and DictValue='" + DataSecurity.FilteSQLStrAll(Unit) + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					return dataTable.Rows[0]["DictText"].ToString();
				}
			}
			return "";
		}

		// Token: 0x04000245 RID: 581
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000246 RID: 582
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000247 RID: 583
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x04000248 RID: 584
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x04000249 RID: 585
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400024A RID: 586
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400024B RID: 587
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x0400024C RID: 588
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x0400024D RID: 589
		private WXZB.BLL.ZB_DeviceInfo bllDevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400024E RID: 590
		private WXZB.Model.ZB_DeviceInfo modelDevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400024F RID: 591
		private WXZB.BLL.ZB_MaintainCost bllcost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x04000250 RID: 592
		protected HtmlForm form1;

		// Token: 0x04000251 RID: 593
		protected Label lblMaintenUnit;

		// Token: 0x04000252 RID: 594
		protected Label lblResponseTime;

		// Token: 0x04000253 RID: 595
		protected Label lblMaintenUser;

		// Token: 0x04000254 RID: 596
		protected Label lblMaintenUserPhone;

		// Token: 0x04000255 RID: 597
		protected Label lblMaintenanceDescription;

		// Token: 0x04000256 RID: 598
		protected Panel pnlWXCost;

		// Token: 0x04000257 RID: 599
		protected HtmlGenericControl MoneyInfo;

		// Token: 0x04000258 RID: 600
		protected Label lblTotalService;

		// Token: 0x04000259 RID: 601
		protected GridView gvInfo_Service;

		// Token: 0x0400025A RID: 602
		protected Label lblTotalPart;

		// Token: 0x0400025B RID: 603
		protected GridView gvInfo_Part;

		// Token: 0x0400025C RID: 604
		protected Label lblVisitCost;

		// Token: 0x0400025D RID: 605
		protected Label lblTotal;

		// Token: 0x0400025E RID: 606
		protected RadioButtonList rbtnAccept;

		// Token: 0x0400025F RID: 607
		protected TextBox txtAcceptOpinion;

		// Token: 0x04000260 RID: 608
		protected Button btnSubmit;
	}
}
