using System;
using System.Data;
using System.Web.UI;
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
	// Token: 0x02000042 RID: 66
	public class WX_Maintenance_view : Page
	{
		// Token: 0x06000182 RID: 386 RVA: 0x0001A77C File Offset: 0x0001897C
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					Guid maintenanceId = new Guid(base.Request.QueryString["id"]);
					this.ShowInfo(maintenanceId);
				}
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001A7EC File Offset: 0x000189EC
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
								YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(this.modelmainten.MaintenanceUser);
								if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
								{
									this.lblMaintenUserPhone.Text = DESEncrypt.Decrypt(model2.MobilePhone);
								}
							}
							this.lblResponseTime.Text = this.modelmainten.ResponseTime.ToString();
							this.lblMaintenanceDescription.Text = this.modelmainten.MaintenanceDescription;
						}
					}
					else if (this.modelmainten.MaintenanceType == 0)
					{
						if (this.ac.modelAreaUser.ColumnDepth < 4 && this.ac.modelAreaUser.IsSub == 1)
						{
							this.lblMaintenUnit.Text = this.bllarea.GetModel(this.ac.modelAreaUser.ParentID.Value).AreaName;
						}
						else
						{
							this.lblMaintenUnit.Text = this.ac.modelAreaUser.AreaName;
						}
						this.lblResponseTime.Text = this.modelmainten.ResponseTime.ToString();
						this.lblMaintenUser.Text = this.bll_users.GetCName(this.modelmainten.MaintenanceUser);
						YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(this.modelmainten.MaintenanceUser);
						if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
						{
							this.lblMaintenUserPhone.Text = DESEncrypt.Decrypt(model2.MobilePhone);
						}
						this.lblMaintenanceDescription.Text = this.modelmainten.MaintenanceDescription;
					}
				}
				else
				{
					this.pnlWXRecord.Visible = false;
				}
				if (this.modelmainten.AcceptUser != Guid.Empty)
				{
					this.nPageCount++;
					this.pnlWXAccept.Visible = true;
					this.rbtnAccept.SelectedValue = this.modelmainten.IsAccept.ToString().ToLower();
					this.rbtnAccept.Enabled = false;
					this.txtAcceptOpinion1.Text = this.modelmainten.AcceptOpinion;
					this.lblAccept.Text = this.modelmainten.AcceptTIme.ToString();
				}
				else
				{
					this.pnlWXAccept.Visible = false;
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
					this.lblTotalMoney.Text = (d + num2 + num).ToString() + "元";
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
				if (this.modelmainten.ApplyClearingUser != Guid.Empty)
				{
					this.pnlClear.Visible = true;
					this.nPageCount++;
					if (this.modelmainten.MaintenanceType == 1)
					{
						this.modelcomMaintain = this.bllcomMaintain.GetModelByMaintainId(this.modelmainten.MaintenanceId);
						if (this.modelcomMaintain != null && this.modelcomMaintain.CompanyId != null)
						{
							this.lblApplicationUnit.Text = new WXZB.BLL.ZB_Companiess().GetModel(this.modelcomMaintain.CompaniessId).Name;
						}
						else
						{
							this.lblApplicationUnit.Text = "未知企业";
						}
					}
					else if (this.modelmainten.MaintenanceType == 0)
					{
						this.lblApplicationUnit.Text = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.modelmainten.ColumnId)).AreaName;
					}
					this.lblApplicationTime.Text = this.modelmainten.ApplyClearingTime.ToString();
				}
				else
				{
					this.pnlClear.Visible = false;
				}
				this.modelsettle = this.bllsettle.GetModelByMaintainId(this.modelmainten.MaintenanceId);
				if (this.modelsettle != null)
				{
					this.pnlSettle.Visible = true;
					this.nPageCount++;
					if (!string.IsNullOrEmpty(this.modelmainten.ApplyClearingState.ToString()))
					{
						CommonEnum.JSState jsstate = (CommonEnum.JSState)Enum.Parse(typeof(CommonEnum.JSState), this.modelmainten.ApplyClearingState.ToString());
						this.lblAudit.Text = EnumDescription.GetDescription(jsstate);
					}
					YunEdu.Model.aspnet_Membership model3 = this.bll_membership.GetModel(this.modelsettle.ExamineUser);
					if (model3 != null)
					{
						YunEdu.Model.BM_Areas model4 = this.bllarea.GetModel(model3.ColumnID);
						if (model4 != null)
						{
							this.lblAuditUnit.Text = model4.AreaName;
						}
					}
					this.lblAuditTime.Text = this.modelsettle.ExamineTime.ToString();
					this.lblAuditIdea.Text = this.modelsettle.ExamineIdea;
					this.lblSettleTime.Text = this.modelsettle.SettlementTime.ToString();
				}
				else
				{
					this.pnlSettle.Visible = false;
				}
				if (this.modelmainten.DeviceState == 9)
				{
					this.pnlCompany.Visible = true;
					this.modelcomMaintain = this.bllcomMaintain.GetModelByMaintainId(this.modelmainten.MaintenanceId);
					if (this.modelcomMaintain != null)
					{
						this.lblApproveUser.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.modelcomMaintain.ApproveUser);
						this.lblApproveTime.Text = this.modelcomMaintain.ApproveTime.ToString();
						this.lblApproveIdea.Text = this.modelcomMaintain.ApproveIdea;
					}
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001B39C File Offset: 0x0001959C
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

		// Token: 0x0400036A RID: 874
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400036B RID: 875
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400036C RID: 876
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x0400036D RID: 877
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x0400036E RID: 878
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400036F RID: 879
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000370 RID: 880
		private WXZB.BLL.ZB_MaintainCost bllcost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x04000371 RID: 881
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000372 RID: 882
		private YunEdu.BLL.BM_Areas bllarea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000373 RID: 883
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x04000374 RID: 884
		private WXZB.Model.ZB_SettleMent modelsettle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x04000375 RID: 885
		public int nPageCount = 0;

		// Token: 0x04000376 RID: 886
		protected HtmlForm form1;

		// Token: 0x04000377 RID: 887
		protected Panel pnlWXCost;

		// Token: 0x04000378 RID: 888
		protected HtmlGenericControl MoneyInfo;

		// Token: 0x04000379 RID: 889
		protected Label lblTotalService;

		// Token: 0x0400037A RID: 890
		protected GridView gvInfo_Service;

		// Token: 0x0400037B RID: 891
		protected Label lblTotalPart;

		// Token: 0x0400037C RID: 892
		protected GridView gvInfo_Part;

		// Token: 0x0400037D RID: 893
		protected Label lblVisitCost;

		// Token: 0x0400037E RID: 894
		protected Label lblTotal;

		// Token: 0x0400037F RID: 895
		protected Panel pnlWXRecord;

		// Token: 0x04000380 RID: 896
		protected Label lblMaintenUnit;

		// Token: 0x04000381 RID: 897
		protected Label lblResponseTime;

		// Token: 0x04000382 RID: 898
		protected Label lblMaintenUser;

		// Token: 0x04000383 RID: 899
		protected Label lblMaintenUserPhone;

		// Token: 0x04000384 RID: 900
		protected Label lblMaintenanceDescription;

		// Token: 0x04000385 RID: 901
		protected Panel pnlCompany;

		// Token: 0x04000386 RID: 902
		protected Label lblApproveUser;

		// Token: 0x04000387 RID: 903
		protected Label lblApproveTime;

		// Token: 0x04000388 RID: 904
		protected Label lblApproveIdea;

		// Token: 0x04000389 RID: 905
		protected Panel pnlWXAccept;

		// Token: 0x0400038A RID: 906
		protected RadioButtonList rbtnAccept;

		// Token: 0x0400038B RID: 907
		protected Label lblAccept;

		// Token: 0x0400038C RID: 908
		protected Label txtAcceptOpinion1;

		// Token: 0x0400038D RID: 909
		protected Panel pnlClear;

		// Token: 0x0400038E RID: 910
		protected HtmlGenericControl ApplicationClear;

		// Token: 0x0400038F RID: 911
		protected Label lblApplicationUnit;

		// Token: 0x04000390 RID: 912
		protected Label lblApplicationTime;

		// Token: 0x04000391 RID: 913
		protected Label lblTotalMoney;

		// Token: 0x04000392 RID: 914
		protected Panel pnlSettle;

		// Token: 0x04000393 RID: 915
		protected HtmlGenericControl AuditSettle;

		// Token: 0x04000394 RID: 916
		protected Label lblAudit;

		// Token: 0x04000395 RID: 917
		protected Label lblAuditUnit;

		// Token: 0x04000396 RID: 918
		protected Label lblAuditTime;

		// Token: 0x04000397 RID: 919
		protected Label lblAuditIdea;

		// Token: 0x04000398 RID: 920
		protected Label lblSettleTime;

		// Token: 0x04000399 RID: 921
		protected Panel Panel1;
	}
}
