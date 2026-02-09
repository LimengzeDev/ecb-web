using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000012 RID: 18
	public class ZB_Assign_list : AdminCommonJC
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00007348 File Offset: 0x00005548
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["id"], out this._projectId);
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (this._projectId != Guid.Empty)
				{
					DataTable dt = this.bll_dict.GetList("DictTypeId=92").Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlEduStage, dt, 92, "请选择", "");
					this.BindStockList(this._projectId);
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000073E6 File Offset: 0x000055E6
		private void BindStockList(Guid projectId)
		{
			this.gvStocks.DataSource = this.bll_deviceinfo.GetList(projectId);
			this.gvStocks.DataBind();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00007410 File Offset: 0x00005610
		protected void gvStocks_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblBrand") as Label;
				Label label2 = e.Row.FindControl("lblTotalCount") as Label;
				Label label3 = e.Row.FindControl("lblLeftCount") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				string s = dataRowView["ModelId"].ToString();
				WXZB.Model.ZB_BrandInfo model = this.bll_brand.GetModel(int.Parse(s));
				if (model != null)
				{
					WXZB.Model.ZB_BrandInfo model2 = this.bll_brand.GetModel(model.ParentID.Value);
					if (model2 != null)
					{
						label.Text = model2.BrandName;
					}
				}
				label2.Text = this.bll_deviceinfo.GetRecordCount(string.Concat(new object[]
				{
					"ProjectId='",
					this._projectId,
					"' and TypeId=",
					dataRowView["TypeId"],
					" and ModelId=",
					dataRowView["ModelId"]
				})).ToString();
				label3.Text = this.bll_deviceinfo.GetRecordCount(string.Concat(new object[]
				{
					"ProjectId='",
					this._projectId,
					"' and WLStatus=",
					1.ToString(),
					" and TypeId=",
					dataRowView["TypeId"],
					" and ModelId=",
					dataRowView["ModelId"]
				})).ToString();
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000075F3 File Offset: 0x000057F3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindStockList(this._projectId);
		}

		// Token: 0x0400008B RID: 139
		public Guid _projectId;

		// Token: 0x0400008C RID: 140
		private Site_Dictionary bll_dict = new Site_Dictionary();

		// Token: 0x0400008D RID: 141
		private WXZB.BLL.ZB_DeviceInfo bll_deviceinfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400008E RID: 142
		private WXZB.BLL.ZB_BrandInfo bll_brand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400008F RID: 143
		protected HtmlForm form1;

		// Token: 0x04000090 RID: 144
		protected Button btnSearch;

		// Token: 0x04000091 RID: 145
		protected GridView gvStocks;

		// Token: 0x04000092 RID: 146
		protected DropDownList ddlEduStage;
	}
}
