using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006C RID: 108
	public class ZB_MyDevices : AdminCommonJC
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0002F680 File Offset: 0x0002D880
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0002F6AC File Offset: 0x0002D8AC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.Owner='" + base.UserId + "'");
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.DeviceName like '{0}%' or a.DeviceCode like '{0}%')", DataSecurity.FilteSQLStr(this.txtKeyword.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidBrandId.Value))
			{
				stringBuilder.Append(" and e.BrandPath like '%" + DataSecurity.FilteSQLStr(this.hidBrandId.Value) + "%'");
			}
			if (!string.IsNullOrEmpty(this.hidTypeId.Value))
			{
				stringBuilder.Append(" and d.TypePath LIKE '%" + DataSecurity.FilteSQLStr(this.hidTypeId.Value) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0002F79C File Offset: 0x0002D99C
		private void BindData()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join Site_Dictionary b on a.DeviceState=b.DictValue and b.DictTypeId=87 left join ZB_Project c on a.ProjectId=c.Id left join ZB_TypeInfo d on a.TypeId=d.Id left join ZB_BrandInfo e on a.ModelId=e.Id";
			string showField = "a.*,b.DictText as DevicesStateDesc,c.ProjectName,c.ProjectNo";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.ColumnId asc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0002F80D File Offset: 0x0002DA0D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0002F818 File Offset: 0x0002DA18
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblType") as Label;
				Label label2 = e.Row.FindControl("lblBrand") as Label;
				Label label3 = e.Row.FindControl("lblModel") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				WXZB.Model.ZB_TypeInfo model = this.bllType.GetModel(int.Parse(dataRowView["TypeId"].ToString()));
				if (model != null)
				{
					label.Text = model.TypeName;
				}
				WXZB.Model.ZB_BrandInfo model2 = this.bllBrand.GetModel(int.Parse(dataRowView["ModelId"].ToString()));
				if (model2 != null)
				{
					label3.Text = model2.BrandName;
					WXZB.Model.ZB_BrandInfo model3 = this.bllBrand.GetModel(model2.ParentID.Value);
					label2.Text = model3.BrandName;
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0002F93A File Offset: 0x0002DB3A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040005B9 RID: 1465
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x040005BA RID: 1466
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040005BB RID: 1467
		private WXZB.BLL.ZB_BrandInfo bllBrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040005BC RID: 1468
		protected HtmlForm form1;

		// Token: 0x040005BD RID: 1469
		protected Panel pnlSelect;

		// Token: 0x040005BE RID: 1470
		protected HtmlInputText typeSel;

		// Token: 0x040005BF RID: 1471
		protected HtmlInputText brandSel;

		// Token: 0x040005C0 RID: 1472
		protected TextBox txtKeyword;

		// Token: 0x040005C1 RID: 1473
		protected Button btnSearch;

		// Token: 0x040005C2 RID: 1474
		protected GridView gvInfo;

		// Token: 0x040005C3 RID: 1475
		protected AspNetPager AspNetPager1;

		// Token: 0x040005C4 RID: 1476
		protected HiddenField hidTypeId;

		// Token: 0x040005C5 RID: 1477
		protected HiddenField hidBrandId;
	}
}
