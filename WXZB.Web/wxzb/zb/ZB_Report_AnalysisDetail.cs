using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000070 RID: 112
	public class ZB_Report_AnalysisDetail : Page
	{
		// Token: 0x06000290 RID: 656 RVA: 0x00030204 File Offset: 0x0002E404
		protected void Page_Load(object sender, EventArgs e)
		{
			this._strId = base.Request.QueryString["id"].ToString();
			this.columnId = base.Request.QueryString["columnId"].ToString();
			int columnID = 0;
			if (!string.IsNullOrEmpty(this._strId) && int.TryParse(this.columnId, out columnID))
			{
				this.ColumnPath = this.bllArea.GetModel(columnID).ColumnPath;
				if (!base.IsPostBack)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000302A8 File Offset: 0x0002E4A8
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo    ";
			string showField = "*";
			string orderField = "CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0003031C File Offset: 0x0002E51C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				" ColumnId = '",
				this.columnId,
				"' AND TypeId = '",
				this._strId,
				"'"
			}));
			if (this.hidBrandId.Value != "")
			{
				int id = 0;
				if (int.TryParse(this.hidBrandId.Value, out id))
				{
					WXZB.Model.ZB_BrandInfo model = this.bllBrandInfo.GetModel(id);
					if (model != null)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							" and ModelId in (select id from [ZB_BrandInfo] where BrandPath='",
							model.BrandPath,
							"' OR  BrandPath LIKE '",
							model.BrandPath,
							"|%') "
						}));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0003041C File Offset: 0x0002E61C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					Guid id = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
					Label label = (Label)e.Row.FindControl("lblType");
					Label label2 = (Label)e.Row.FindControl("lblBrand");
					label2.Text = this.bllBrandInfo.getBrandNameByPath(this.modelDeviceInfo.ModelId.Value);
					label.Text = this.bllTypeInfo.GetTypeNameByPath(this.modelDeviceInfo.TypeId.Value);
					Label label3 = (Label)e.Row.FindControl("lblStartTime");
					Label label4 = (Label)e.Row.FindControl("lblEndTime");
					label3.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).EquipTime.ToString()).ToLongDateString();
					label4.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).GuaranteePeriod.ToString()).ToLongDateString();
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					YunEdu.BLL.Site_DictType site_DictType = new YunEdu.BLL.Site_DictType();
					DataTable dataTable = site_Dictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					Label label5 = (Label)e.Row.FindControl("lblState");
					if (dataTable.Rows.Count > 0)
					{
						label5.Text = dataTable.Rows[0]["DictText"].ToString();
					}
					else
					{
						label5.Text = "状态异常";
					}
					Label label6 = (Label)e.Row.FindControl("lblPath");
					int value = this.modelDeviceInfo.ColumnId.Value;
					label6.Text = this.bllArea.GetModel(value).AreaName;
					Label label7 = (Label)e.Row.FindControl("lblSite");
					int value2 = this.modelDeviceInfo.SiteId.Value;
					this.modelSiteInfo = this.bllSiteInfo.GetModel(value2);
					if (this.modelSiteInfo == null)
					{
						label7.Text = "";
					}
					else
					{
						string siteName = this.modelSiteInfo.SiteName;
						if (this.modelSiteInfo.ParentID.Value != 0)
						{
							string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
							label7.Text = siteName2 + " " + siteName;
						}
						else
						{
							label7.Text = siteName;
						}
					}
				}
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0003079F File Offset: 0x0002E99F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000307AC File Offset: 0x0002E9AC
		protected void btn_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "装备分析统计.xls");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x000307E6 File Offset: 0x0002E9E6
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040005E3 RID: 1507
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040005E4 RID: 1508
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040005E5 RID: 1509
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040005E6 RID: 1510
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040005E7 RID: 1511
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040005E8 RID: 1512
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040005E9 RID: 1513
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040005EA RID: 1514
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x040005EB RID: 1515
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x040005EC RID: 1516
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040005ED RID: 1517
		public string _strId = string.Empty;

		// Token: 0x040005EE RID: 1518
		public string columnId = string.Empty;

		// Token: 0x040005EF RID: 1519
		public string ColumnPath;

		// Token: 0x040005F0 RID: 1520
		protected HtmlForm form1;

		// Token: 0x040005F1 RID: 1521
		protected Label Label5;

		// Token: 0x040005F2 RID: 1522
		protected HiddenField hidPinpaiTxt;

		// Token: 0x040005F3 RID: 1523
		protected HtmlInputText citySel;

		// Token: 0x040005F4 RID: 1524
		protected Button btnSearch;

		// Token: 0x040005F5 RID: 1525
		protected GridView gvInfo;

		// Token: 0x040005F6 RID: 1526
		protected AspNetPager AspNetPager1;

		// Token: 0x040005F7 RID: 1527
		protected Panel pnlSelect;

		// Token: 0x040005F8 RID: 1528
		protected Button btn;

		// Token: 0x040005F9 RID: 1529
		protected HiddenField hidExcel;

		// Token: 0x040005FA RID: 1530
		protected HiddenField hidBrandId;
	}
}
