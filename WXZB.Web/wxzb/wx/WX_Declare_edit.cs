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

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000039 RID: 57
	public class WX_Declare_edit : AdminCommonJC
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00015EC8 File Offset: 0x000140C8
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

		// Token: 0x06000141 RID: 321 RVA: 0x00015F40 File Offset: 0x00014140
		private void ShowInfo(Guid MaintenanceId)
		{
			this.modelmainten = this.bllmainten.GetModel(MaintenanceId);
			if (this.modelmainten != null)
			{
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

		// Token: 0x06000142 RID: 322 RVA: 0x0001630C File Offset: 0x0001450C
		public string GetUnit(string Unit)
		{
			if (!string.IsNullOrEmpty(Unit))
			{
				DataTable dataTable = new Site_Dictionary().GetList("DictTypeId=88 and DictValue='" + DataSecurity.FilteSQLStrAll(Unit) + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					return dataTable.Rows[0]["DictText"].ToString();
				}
			}
			return "";
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00016390 File Offset: 0x00014590
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.rblTrueFlase.SelectedValue.ToString() == "1" || this.rblTrueFlase.SelectedValue.ToString() == "0")
			{
				bool flag = true;
				this.modelmainten = this.bllmainten.GetModel(new Guid(base.Request.QueryString["id"]));
				WXZB.Model.ZB_SettleMent zb_SettleMent = this.bllsettle.GetModelByMaintainId(this.modelmainten.MaintenanceId);
				if (zb_SettleMent == null)
				{
					flag = false;
					zb_SettleMent = new WXZB.Model.ZB_SettleMent();
				}
				if (this.rblTrueFlase.SelectedValue.ToString() == "1")
				{
					this.modelmainten.ApplyClearingState = new int?(Convert.ToInt32(CommonEnum.JSState.wait_settle));
					zb_SettleMent.IsExamine = true;
					this.modelMaintainRecord.Summary = "通过结算审核";
				}
				else if (this.rblTrueFlase.SelectedValue.ToString() == "0")
				{
					this.modelmainten.ApplyClearingState = new int?(Convert.ToInt32(CommonEnum.JSState.no_examine));
					zb_SettleMent.IsExamine = false;
					this.modelMaintainRecord.Summary = "未通过结算审核";
				}
				if (this.bllmainten.Update(this.modelmainten))
				{
					decimal num = 0m;
					zb_SettleMent.MaintainId = this.modelmainten.MaintenanceId;
					DataTable dataTable = new WXZB.BLL.ZB_MaintainCost().GetList(" MaintainId='" + new Guid(base.Request.QueryString["id"]) + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataRow["Money"].ToString() != "" && !string.IsNullOrEmpty(dataRow["Money"].ToString()))
							{
								num += Convert.ToDecimal(dataRow["Money"].ToString());
							}
						}
					}
					zb_SettleMent.TotalMoney = new decimal?(num);
					zb_SettleMent.ExamineUser = base.modelAreaUser.UserId;
					zb_SettleMent.ExamineIdea = this.txtyj.Text.Trim();
					zb_SettleMent.ExamineTime = new DateTime?(DateTime.Now);
					if (flag)
					{
						this.bllsettle.Update(zb_SettleMent);
					}
					else
					{
						this.bllsettle.Add(zb_SettleMent);
					}
					this.modelMaintainRecord.Id = Guid.NewGuid();
					this.modelMaintainRecord.MaintainId = this.modelmainten.MaintenanceId;
					this.modelMaintainRecord.DeviceState = this.modelmainten.DeviceState;
					this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelMaintainRecord.UserId = new Guid(base.UserId);
					this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
					this.bllMaintainRecord.Add(this.modelMaintainRecord);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); CloseBox(1);</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存失败!'); CloseBox();</script>");
				}
			}
		}

		// Token: 0x040002CF RID: 719
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002D0 RID: 720
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040002D1 RID: 721
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x040002D2 RID: 722
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x040002D3 RID: 723
		private aspnet_Membership bll_membership = new aspnet_Membership();

		// Token: 0x040002D4 RID: 724
		private aspnet_Users bll_users = new aspnet_Users();

		// Token: 0x040002D5 RID: 725
		private WXZB.BLL.ZB_MaintainCost bllcost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x040002D6 RID: 726
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040002D7 RID: 727
		private BM_Areas bllarea = new BM_Areas();

		// Token: 0x040002D8 RID: 728
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x040002D9 RID: 729
		private WXZB.Model.ZB_SettleMent modelsettle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x040002DA RID: 730
		public int nPageCount = 0;

		// Token: 0x040002DB RID: 731
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x040002DC RID: 732
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x040002DD RID: 733
		protected HtmlForm form1;

		// Token: 0x040002DE RID: 734
		protected Panel pnlWXCost;

		// Token: 0x040002DF RID: 735
		protected HtmlGenericControl MoneyInfo;

		// Token: 0x040002E0 RID: 736
		protected Label lblTotalService;

		// Token: 0x040002E1 RID: 737
		protected GridView gvInfo_Service;

		// Token: 0x040002E2 RID: 738
		protected Label lblTotalPart;

		// Token: 0x040002E3 RID: 739
		protected GridView gvInfo_Part;

		// Token: 0x040002E4 RID: 740
		protected Label lblVisitCost;

		// Token: 0x040002E5 RID: 741
		protected Label lblTotal;

		// Token: 0x040002E6 RID: 742
		protected Panel pnl;

		// Token: 0x040002E7 RID: 743
		protected HtmlGenericControl fd;

		// Token: 0x040002E8 RID: 744
		protected HtmlTable infoTable;

		// Token: 0x040002E9 RID: 745
		protected RadioButtonList rblTrueFlase;

		// Token: 0x040002EA RID: 746
		protected TextBox txtyj;

		// Token: 0x040002EB RID: 747
		protected Button btnSubmit;
	}
}
