using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000040 RID: 64
	public class WX_Maintenance_print : AdminCommonJC
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00019378 File Offset: 0x00017578
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000193B8 File Offset: 0x000175B8
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.dorpShowSize.Value);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" *");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder.ToString(), where, " MaintenanceFinishTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00019458 File Offset: 0x00017658
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			stringBuilder.Append(" and ApplyClearingState in (" + Convert.ToInt32(CommonEnum.JSState.settled) + ")");
			if (this.Area_Basic1.CurrentLevel >= 4)
			{
				stringBuilder.AppendFormat(" and charindex('{0}',ColumnId)>0 ", DataSecurity.FilteSQLStrAll(this.Area_Basic1.CurrentColumnId.ToString()));
			}
			if (this.txtStartIndate.Text != "" && !string.IsNullOrEmpty(this.txtStartIndate.Text))
			{
				stringBuilder.AppendFormat(" and MaintenanceFinishTime>='{0}' ", DataSecurity.FilteSQLStrAll(this.txtStartIndate.Text.ToString()));
			}
			if (this.txtEndIndate.Text != "" && !string.IsNullOrEmpty(this.txtEndIndate.Text))
			{
				stringBuilder.AppendFormat(" and MaintenanceFinishTime<='{0}' ", DataSecurity.FilteSQLStrAll(this.txtEndIndate.Text.ToString()));
			}
			if (this.ddlType.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and MaintenanceType='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlType.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000195DA File Offset: 0x000177DA
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000195E4 File Offset: 0x000177E4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000195F0 File Offset: 0x000177F0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblDeviceName") as Label;
				Label label2 = e.Row.FindControl("lblDeviceCode") as Label;
				Label label3 = e.Row.FindControl("lblUnit") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modeldevice = this.bll_ZB_DeviceInfo.GetModel(new Guid(dataRowView["DeviceId"].ToString()));
				if (this.modeldevice != null)
				{
					label.Text = this.modeldevice.DeviceName;
					label2.Text = this.modeldevice.DeviceCode;
				}
				this.model_MaintenaceInfo = this.bllmainten.GetModel(new Guid(dataRowView["MaintenanceId"].ToString()));
				if (this.model_MaintenaceInfo != null)
				{
					if (this.model_MaintenaceInfo.MaintenanceType == 1)
					{
						this.modelCompany_MaitainInfo = this.bllCompany_MaitainInfo.GetModelByMaintainId(this.model_MaintenaceInfo.MaintenanceId);
						bool flag;
						if (this.modelCompany_MaitainInfo != null)
						{
							Guid companiessId = this.modelCompany_MaitainInfo.CompaniessId;
							flag = !(this.modelCompany_MaitainInfo.CompaniessId != Guid.Empty);
						}
						else
						{
							flag = true;
						}
						if (!flag)
						{
							label3.Text = new WXZB.BLL.ZB_Companiess().GetModel(this.modelCompany_MaitainInfo.CompaniessId).Name;
						}
						else
						{
							label3.Text = "未知企业";
						}
					}
					else if (this.model_MaintenaceInfo.MaintenanceType == 0)
					{
						label3.Text = new BM_Areas().GetModel(Convert.ToInt32(this.model_MaintenaceInfo.ColumnId)).AreaName;
					}
				}
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00019810 File Offset: 0x00017A10
		public string GetVisit(Guid MaintenanceId)
		{
			decimal d = 0m;
			DataTable dataTable = this.bll_ZB_MaintainCost.GetList(string.Concat(new object[]
			{
				" MaintainId='",
				MaintenanceId,
				"' AND CostType=",
				Convert.ToInt32(CommonEnum.CostType.visit)
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						d += Convert.ToDecimal(dataRow["Money"].ToString());
					}
				}
			}
			return d.ToString();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00019938 File Offset: 0x00017B38
		public string GetParts(Guid MaintenanceId)
		{
			decimal d = 0m;
			DataTable dataTable = this.bll_ZB_MaintainCost.GetList(string.Concat(new object[]
			{
				" MaintainId='",
				MaintenanceId,
				"' AND CostType=",
				Convert.ToInt32(CommonEnum.CostType.parts)
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						d += Convert.ToDecimal(dataRow["Money"].ToString());
					}
				}
			}
			return d.ToString();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00019A60 File Offset: 0x00017C60
		public string GetServer(Guid MaintenanceId)
		{
			decimal d = 0m;
			DataTable dataTable = this.bll_ZB_MaintainCost.GetList(string.Concat(new object[]
			{
				" MaintainId='",
				MaintenanceId,
				"' AND CostType=",
				Convert.ToInt32(CommonEnum.CostType.server)
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["Money"].ToString()))
					{
						d += Convert.ToDecimal(dataRow["Money"].ToString());
					}
				}
			}
			return d.ToString();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00019B88 File Offset: 0x00017D88
		public string GetTaoalMoney(Guid MaintenanceId)
		{
			return (Convert.ToDecimal(this.GetVisit(MaintenanceId)) + Convert.ToDecimal(this.GetParts(MaintenanceId)) + Convert.ToDecimal(this.GetServer(MaintenanceId))).ToString();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00019BD0 File Offset: 0x00017DD0
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet dataSet = this.bll_ZB_MaintainCost.ExeclOut(0, this.GetWhereOut(), " MaintenanceFinishTime desc");
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "费用单.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("费用单.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00019CC4 File Offset: 0x00017EC4
		protected string GetWhereOut()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			stringBuilder.Append(" and ApplyClearingState in (" + Convert.ToInt32(CommonEnum.JSState.settled) + ")");
			if (this.Area_Basic1.CurrentLevel >= 4)
			{
				stringBuilder.AppendFormat(" and charindex('{0}',ColumnId)>0 ", DataSecurity.FilteSQLStrAll(this.Area_Basic1.CurrentColumnId.ToString()));
			}
			if (this.txtStartIndate.Text != "" && !string.IsNullOrEmpty(this.txtStartIndate.Text))
			{
				stringBuilder.AppendFormat(" and MaintenanceFinishTime>='{0}' ", DataSecurity.FilteSQLStrAll(this.txtStartIndate.Text.ToString()));
			}
			if (this.txtEndIndate.Text != "" && !string.IsNullOrEmpty(this.txtEndIndate.Text))
			{
				stringBuilder.AppendFormat(" and MaintenanceFinishTime<='{0}' ", DataSecurity.FilteSQLStrAll(this.txtEndIndate.Text.ToString()));
			}
			if (this.ddlType.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and MaintenanceType='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlType.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000347 RID: 839
		private WXZB.BLL.ZB_DeviceInfo bll_ZB_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000348 RID: 840
		private WXZB.BLL.ZB_SiteInfo bll_ZB_SiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000349 RID: 841
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x0400034A RID: 842
		private WXZB.BLL.ZB_MaintainCost bll_ZB_MaintainCost = new WXZB.BLL.ZB_MaintainCost();

		// Token: 0x0400034B RID: 843
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x0400034C RID: 844
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400034D RID: 845
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenaceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400034E RID: 846
		private WXZB.Model.ZB_SettleMent model_Settle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x0400034F RID: 847
		private WXZB.BLL.ZB_Company_MaintainInfo bllCompany_MaitainInfo = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x04000350 RID: 848
		private WXZB.Model.ZB_Company_MaintainInfo modelCompany_MaitainInfo = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x04000351 RID: 849
		protected HtmlForm form1;

		// Token: 0x04000352 RID: 850
		protected Panel pnlButtons;

		// Token: 0x04000353 RID: 851
		protected Button btnOpen;

		// Token: 0x04000354 RID: 852
		protected Button btnExport;

		// Token: 0x04000355 RID: 853
		protected Panel pnlSelect;

		// Token: 0x04000356 RID: 854
		protected Area_Basic Area_Basic1;

		// Token: 0x04000357 RID: 855
		protected TextBox txtStartIndate;

		// Token: 0x04000358 RID: 856
		protected Label Label2;

		// Token: 0x04000359 RID: 857
		protected TextBox txtEndIndate;

		// Token: 0x0400035A RID: 858
		protected HtmlSelect dorpShowSize;

		// Token: 0x0400035B RID: 859
		protected DropDownList ddlType;

		// Token: 0x0400035C RID: 860
		protected Button btnSelect;

		// Token: 0x0400035D RID: 861
		protected GridView gvInfo;

		// Token: 0x0400035E RID: 862
		protected AspNetPager AspNetPager1;
	}
}
