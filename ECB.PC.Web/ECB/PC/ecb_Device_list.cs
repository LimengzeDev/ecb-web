using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000018 RID: 24
	public class ecb_Device_list : AdminCommonJC
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000B764 File Offset: 0x00009964
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000B7A0 File Offset: 0x000099A0
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " dbo.ecb_Device a LEFT JOIN dbo.BM_Areas b ON a.ColumnId=b.ColumnID ";
			string showField = " a.*,AreaName ";
			string orderField = " ColumnOrder,CreateDate DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000B818 File Offset: 0x00009A18
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("A.ColumnPath+'|'like '" + this.Area_Basic.CurrentColumnPath + "|%'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',DeviceNo)>0 OR CHARINDEX('{0}',DeviceName)>0 OR CHARINDEX('{0}',Place)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000B88F File Offset: 0x00009A8F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000B89C File Offset: 0x00009A9C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.bllDevice.Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000B904 File Offset: 0x00009B04
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return _confirm()");
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000B88F File Offset: 0x00009A8F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400014D RID: 333
		private ECB.PC.BLL.ecb_Device bllDevice = new ECB.PC.BLL.ecb_Device();

		// Token: 0x0400014E RID: 334
		private ECB.PC.Model.ecb_Device modelDevice = new ECB.PC.Model.ecb_Device();

		// Token: 0x0400014F RID: 335
		protected HtmlForm form1;

		// Token: 0x04000150 RID: 336
		protected Panel pnlButtons;

		// Token: 0x04000151 RID: 337
		protected Area_Basic Area_Basic;

		// Token: 0x04000152 RID: 338
		protected TextBox txtSearch;

		// Token: 0x04000153 RID: 339
		protected Button btnSearch;

		// Token: 0x04000154 RID: 340
		protected HtmlInputButton btnAdd;

		// Token: 0x04000155 RID: 341
		protected GridView gvInfo;

		// Token: 0x04000156 RID: 342
		protected Panel pnlPage;

		// Token: 0x04000157 RID: 343
		protected AspNetPager AspNetPager1;
	}
}
