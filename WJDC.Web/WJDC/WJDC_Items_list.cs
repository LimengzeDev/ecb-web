using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000009 RID: 9
	public class WJDC_Items_list : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00006454 File Offset: 0x00004654
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.SuerveryId);
			}
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlItemType, typeof(CommonEnum.ItemType));
				this.ddlItemType.Items.Insert(0, new ListItem("==请选择==", ""));
				this.Bind();
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000064EC File Offset: 0x000046EC
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllWJDC_Items.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = WJDC.Common.GetRecordByPageOrder.GetList("WJDC_Items", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "SortId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006568 File Offset: 0x00004768
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("SuerveryId='" + this.SuerveryId + "'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',ItemTitle)>0 ", WJDC.Common.DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlItemType.SelectedValue))
			{
				stringBuilder.AppendLine(" and ItemType=" + this.ddlItemType.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000660E File Offset: 0x0000480E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006618 File Offset: 0x00004818
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006624 File Offset: 0x00004824
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			WJDC.BLL.WJDC_Options wjdc_Options = new WJDC.BLL.WJDC_Options();
			WJDC.BLL.WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					if (this.bllWJDC_Items.Delete(guid))
					{
						wjdc_Options.DeleteByItemId(guid, base.Server.MapPath("~/"));
						wjdc_ResponseOptions.DeleteByItemId(guid);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006740 File Offset: 0x00004940
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelWJDC_Items = this.bllWJDC_Items.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelWJDC_Items != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelWJDC_Items.SortId = new int?(value);
						this.bllWJDC_Items.Update(this.modelWJDC_Items);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000054 RID: 84
		private WJDC.Model.WJDC_Items modelWJDC_Items = new WJDC.Model.WJDC_Items();

		// Token: 0x04000055 RID: 85
		private WJDC.BLL.WJDC_Items bllWJDC_Items = new WJDC.BLL.WJDC_Items();

		// Token: 0x04000056 RID: 86
		private Guid SuerveryId = Guid.Empty;

		// Token: 0x04000057 RID: 87
		protected HtmlForm form1;

		// Token: 0x04000058 RID: 88
		protected Panel pnlSearch;

		// Token: 0x04000059 RID: 89
		protected DropDownList ddlItemType;

		// Token: 0x0400005A RID: 90
		protected TextBox txtKeywords;

		// Token: 0x0400005B RID: 91
		protected Button btnSearch;

		// Token: 0x0400005C RID: 92
		protected HtmlInputButton btnItemsAdd;

		// Token: 0x0400005D RID: 93
		protected Button btnItemsSort;

		// Token: 0x0400005E RID: 94
		protected Button btnItemsDel;

		// Token: 0x0400005F RID: 95
		protected GridView gvInfo;

		// Token: 0x04000060 RID: 96
		protected Panel pnlButtons;

		// Token: 0x04000061 RID: 97
		protected AspNetPager AspNetPager1;
	}
}
