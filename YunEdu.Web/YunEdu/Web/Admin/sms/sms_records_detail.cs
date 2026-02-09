using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000092 RID: 146
	public class sms_records_detail : AdminCommonJC
	{
		// Token: 0x0600037E RID: 894 RVA: 0x0003DEF4 File Offset: 0x0003C0F4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"].ToString(), out this._recordId);
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0003DF4C File Offset: 0x0003C14C
		private void BindData()
		{
			if (this._recordId != Guid.Empty)
			{
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("SMS_Records_Detail left join Site_Dictionary on DictTypeId=84 and SendStatus=DictValue", where, null);
				DataSet list = GetRecordByPageOrder.GetList("SMS_Records_Detail left join Site_Dictionary on DictTypeId=84 and SendStatus=DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "Name,Phone,SendContent,DictText SendStatus", where, "Name", null);
				this.gvRecordsDetail.DataSource = list;
				this.gvRecordsDetail.DataBind();
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0003DFD0 File Offset: 0x0003C1D0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("RecordId='" + this._recordId + "'");
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				stringBuilder.Append(" and Name like '" + this.txtName.Text.Trim() + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtPhone.Text.Trim()))
			{
				stringBuilder.Append(" and Phone='" + this.txtPhone.Text.Trim() + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0003E084 File Offset: 0x0003C284
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0003E08C File Offset: 0x0003C28C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0003E094 File Offset: 0x0003C294
		protected void gvRecordsDetail_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblContent") as Label;
				HiddenField hiddenField = e.Row.FindControl("hidContent") as HiddenField;
				if (dataRowView != null && dataRowView["SendContent"] != null && !string.IsNullOrEmpty(dataRowView["SendContent"].ToString()))
				{
					string text = dataRowView["SendContent"].ToString();
					if (text.Length > 55)
					{
						label.Text = text.Substring(0, 55);
					}
					else
					{
						label.Text = text;
					}
					hiddenField.Value = text;
				}
			}
		}

		// Token: 0x04000732 RID: 1842
		private Guid _recordId;

		// Token: 0x04000733 RID: 1843
		protected HtmlForm form1;

		// Token: 0x04000734 RID: 1844
		protected TextBox txtName;

		// Token: 0x04000735 RID: 1845
		protected TextBox txtPhone;

		// Token: 0x04000736 RID: 1846
		protected Button btnSearch;

		// Token: 0x04000737 RID: 1847
		protected GridView gvRecordsDetail;

		// Token: 0x04000738 RID: 1848
		protected Panel pnlPage;

		// Token: 0x04000739 RID: 1849
		protected AspNetPager AspNetPager1;
	}
}
