using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003E RID: 62
	public class WX_Maintenance_clearing : AdminCommonJC
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00017DC0 File Offset: 0x00015FC0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.MaintenanceId);
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.ShowInfo(this.MaintenanceId);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00017E30 File Offset: 0x00016030
		private void ShowInfo(Guid MaintenanceId)
		{
			this.modelmainten = this.bllmainten.GetModel(MaintenanceId);
			if (this.modelmainten != null)
			{
				if (this.modelmainten.MaintenanceUser != Guid.Empty)
				{
					this.nPageCount++;
					this.pnlWXRecord.Visible = true;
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
						this.lblMaintenUnit.Text = this.ac.modelAreaUser.AreaName;
						this.lblResponseTime.Text = this.modelmainten.ResponseTime.ToString();
						this.lblMaintenUser.Text = this.bll_users.GetCName(this.modelmainten.MaintenanceUser);
						YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(this.modelmainten.MaintenanceUser);
						if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
						{
							this.lblMaintenUserPhone.Text = DESEncrypt.Decrypt(model2.MobilePhone);
						}
						this.lblMaintenanceDescription.Text = this.modelmainten.MaintenanceDescription;
					}
					this.lblAcceptUser.Text = this.bll_users.GetCName(this.modelmainten.AcceptUser);
					this.lblAcceptTime.Text = this.modelmainten.AcceptTIme.ToString();
					this.lblAcceptOpinion.Text = this.modelmainten.AcceptOpinion;
				}
				else
				{
					this.pnlWXRecord.Visible = false;
				}
				if (this.bllcost.GetRecordCount("MaintainId='" + this.modelmainten.MaintenanceId + "'") > 0)
				{
					this.nPageCount++;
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
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000184C4 File Offset: 0x000166C4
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

		// Token: 0x06000162 RID: 354 RVA: 0x00018548 File Offset: 0x00016748
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelmainten = this.bllmainten.GetModel(this.MaintenanceId);
			if (this.modelmainten != null)
			{
				this.modelmainten.ApplyClearingUser = new Guid(base.UserId);
				this.modelmainten.ApplyClearingTime = new DateTime?(DateTime.Now);
				this.modelmainten.ApplyClearingState = new int?(2);
				this.bllmainten.Update(this.modelmainten);
				WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
				zb_MaintainRecord.Id = Guid.NewGuid();
				zb_MaintainRecord.MaintainId = this.modelmainten.MaintenanceId;
				zb_MaintainRecord.DeviceState = this.modelmainten.DeviceState;
				zb_MaintainRecord.Summary = "申请结算：" + base.UserName;
				zb_MaintainRecord.ColumnId = this.modelmainten.ColumnId;
				zb_MaintainRecord.ColumnPath = this.modelmainten.ColumnPath;
				zb_MaintainRecord.UserId = new Guid(base.UserId);
				zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
				new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
				MessageBox.ResponseScript(this, "alert('提交成功!');top.topManager.reloadPage('" + base.Request.QueryString["t"] + "');top.topManager.closePage();");
			}
			else
			{
				MessageBox.Show(this, "提交出现错误!");
			}
		}

		// Token: 0x04000317 RID: 791
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000318 RID: 792
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000319 RID: 793
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x0400031A RID: 794
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x0400031B RID: 795
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400031C RID: 796
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400031D RID: 797
		private WXZB.BLL.ZB_MaintainCost bllcost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x0400031E RID: 798
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400031F RID: 799
		private YunEdu.BLL.BM_Areas bllarea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000320 RID: 800
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x04000321 RID: 801
		private WXZB.Model.ZB_SettleMent modelsettle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x04000322 RID: 802
		public int nPageCount = 0;

		// Token: 0x04000323 RID: 803
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x04000324 RID: 804
		protected HtmlForm form1;

		// Token: 0x04000325 RID: 805
		protected Panel pnlWXCost;

		// Token: 0x04000326 RID: 806
		protected HtmlGenericControl MoneyInfo;

		// Token: 0x04000327 RID: 807
		protected Label lblTotalService;

		// Token: 0x04000328 RID: 808
		protected GridView gvInfo_Service;

		// Token: 0x04000329 RID: 809
		protected Label lblTotalPart;

		// Token: 0x0400032A RID: 810
		protected GridView gvInfo_Part;

		// Token: 0x0400032B RID: 811
		protected Label lblVisitCost;

		// Token: 0x0400032C RID: 812
		protected Label lblTotal;

		// Token: 0x0400032D RID: 813
		protected Panel pnlWXRecord;

		// Token: 0x0400032E RID: 814
		protected Label lblMaintenUnit;

		// Token: 0x0400032F RID: 815
		protected Label lblResponseTime;

		// Token: 0x04000330 RID: 816
		protected Label lblMaintenUser;

		// Token: 0x04000331 RID: 817
		protected Label lblMaintenUserPhone;

		// Token: 0x04000332 RID: 818
		protected Label lblMaintenanceDescription;

		// Token: 0x04000333 RID: 819
		protected Label lblAcceptUser;

		// Token: 0x04000334 RID: 820
		protected Label lblAcceptTime;

		// Token: 0x04000335 RID: 821
		protected Label lblAcceptOpinion;

		// Token: 0x04000336 RID: 822
		protected Button btnSubmit;
	}
}
