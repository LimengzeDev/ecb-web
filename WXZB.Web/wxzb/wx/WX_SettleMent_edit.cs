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
	// Token: 0x02000050 RID: 80
	public class WX_SettleMent_edit : AdminCommonJC
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.MaintenanceId);
			}
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					this.ShowInfo(this.MaintenanceId);
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001FD98 File Offset: 0x0001DF98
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
						bool flag;
						if (this.modelcomMaintain != null)
						{
							Guid companiessId = this.modelcomMaintain.CompaniessId;
							flag = (1 == 0);
						}
						else
						{
							flag = true;
						}
						if (!flag)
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

		// Token: 0x060001DB RID: 475 RVA: 0x00020908 File Offset: 0x0001EB08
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

		// Token: 0x060001DC RID: 476 RVA: 0x0002098C File Offset: 0x0001EB8C
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			this.model_MaintenaceInfo = this.bllmainten.GetModel(this.MaintenanceId);
			if (this.model_MaintenaceInfo != null)
			{
				this.model_MaintenaceInfo.ApplyClearingState = new int?(Convert.ToInt32(CommonEnum.JSState.settled));
				this.model_Settle = this.bllsettle.GetModelByMaintainId(this.model_MaintenaceInfo.MaintenanceId);
				if (this.model_Settle != null)
				{
					this.model_Settle.IsSettlement = true;
					this.model_Settle.SettlementTime = new DateTime?(DateTime.Now);
				}
				if (this.bllsettle.Update(this.model_Settle) && this.bllmainten.Update(this.model_MaintenaceInfo))
				{
					this.modelMaintainRecord.Id = Guid.NewGuid();
					this.modelMaintainRecord.MaintainId = this.model_MaintenaceInfo.DeviceId;
					this.modelMaintainRecord.DeviceState = this.model_MaintenaceInfo.DeviceState;
					this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelMaintainRecord.UserId = new Guid(base.UserId);
					this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
					this.modelMaintainRecord.Summary = "结算成功";
					this.bllMaintainRecord.Add(this.modelMaintainRecord);
					MessageBox.ResponseScript(this, "alert('结算成功!');top.topManager.reloadPage('" + base.Request.QueryString["t"] + "');top.topManager.closePage();");
				}
				else
				{
					MessageBox.Show(this, "结算失败！");
				}
			}
		}

		// Token: 0x0400043E RID: 1086
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400043F RID: 1087
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000440 RID: 1088
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x04000441 RID: 1089
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x04000442 RID: 1090
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000443 RID: 1091
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000444 RID: 1092
		private WXZB.BLL.ZB_MaintainCost bllcost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x04000445 RID: 1093
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000446 RID: 1094
		private YunEdu.BLL.BM_Areas bllarea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000447 RID: 1095
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x04000448 RID: 1096
		private WXZB.Model.ZB_SettleMent modelsettle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x04000449 RID: 1097
		public int nPageCount = 0;

		// Token: 0x0400044A RID: 1098
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenaceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400044B RID: 1099
		private WXZB.Model.ZB_SettleMent model_Settle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x0400044C RID: 1100
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x0400044D RID: 1101
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x0400044E RID: 1102
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x0400044F RID: 1103
		protected HtmlForm form1;

		// Token: 0x04000450 RID: 1104
		protected Panel pnlWXCost;

		// Token: 0x04000451 RID: 1105
		protected HtmlGenericControl MoneyInfo;

		// Token: 0x04000452 RID: 1106
		protected Label lblTotalService;

		// Token: 0x04000453 RID: 1107
		protected GridView gvInfo_Service;

		// Token: 0x04000454 RID: 1108
		protected Label lblTotalPart;

		// Token: 0x04000455 RID: 1109
		protected GridView gvInfo_Part;

		// Token: 0x04000456 RID: 1110
		protected Label lblVisitCost;

		// Token: 0x04000457 RID: 1111
		protected Label lblTotal;

		// Token: 0x04000458 RID: 1112
		protected Panel pnlWXRecord;

		// Token: 0x04000459 RID: 1113
		protected Label lblMaintenUnit;

		// Token: 0x0400045A RID: 1114
		protected Label lblResponseTime;

		// Token: 0x0400045B RID: 1115
		protected Label lblMaintenUser;

		// Token: 0x0400045C RID: 1116
		protected Label lblMaintenUserPhone;

		// Token: 0x0400045D RID: 1117
		protected Label lblMaintenanceDescription;

		// Token: 0x0400045E RID: 1118
		protected Panel pnlCompany;

		// Token: 0x0400045F RID: 1119
		protected Label lblApproveUser;

		// Token: 0x04000460 RID: 1120
		protected Label lblApproveTime;

		// Token: 0x04000461 RID: 1121
		protected Label lblApproveIdea;

		// Token: 0x04000462 RID: 1122
		protected Panel pnlWXAccept;

		// Token: 0x04000463 RID: 1123
		protected RadioButtonList rbtnAccept;

		// Token: 0x04000464 RID: 1124
		protected Label lblAccept;

		// Token: 0x04000465 RID: 1125
		protected Label txtAcceptOpinion1;

		// Token: 0x04000466 RID: 1126
		protected Panel pnlClear;

		// Token: 0x04000467 RID: 1127
		protected HtmlGenericControl ApplicationClear;

		// Token: 0x04000468 RID: 1128
		protected Label lblApplicationUnit;

		// Token: 0x04000469 RID: 1129
		protected Label lblApplicationTime;

		// Token: 0x0400046A RID: 1130
		protected Label lblTotalMoney;

		// Token: 0x0400046B RID: 1131
		protected Panel pnlSettle;

		// Token: 0x0400046C RID: 1132
		protected HtmlGenericControl AuditSettle;

		// Token: 0x0400046D RID: 1133
		protected Label lblAudit;

		// Token: 0x0400046E RID: 1134
		protected Label lblAuditUnit;

		// Token: 0x0400046F RID: 1135
		protected Label lblAuditTime;

		// Token: 0x04000470 RID: 1136
		protected Label lblAuditIdea;

		// Token: 0x04000471 RID: 1137
		protected Label lblSettleTime;

		// Token: 0x04000472 RID: 1138
		protected Panel Panel1;

		// Token: 0x04000473 RID: 1139
		protected Button btnSubimt;
	}
}
