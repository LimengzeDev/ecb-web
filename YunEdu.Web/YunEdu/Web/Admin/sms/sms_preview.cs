using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000091 RID: 145
	public class sms_preview : Page
	{
		// Token: 0x06000376 RID: 886 RVA: 0x0003DBB0 File Offset: 0x0003BDB0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["errorinfo"]))
			{
				this.ltlMessage.Text = HttpUtility.UrlDecode(base.Request.QueryString["errorinfo"]);
				this.SendModule.Visible = false;
				this.ErrorInfo.Visible = true;
				return;
			}
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0003DC28 File Offset: 0x0003BE28
		private void BindData()
		{
			DataTable data = this.GetData();
			this.AspNetPager1.RecordCount = this._recordCount;
			this.gvConfigs.DataSource = data;
			this.gvConfigs.DataBind();
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0003DC64 File Offset: 0x0003BE64
		private DataTable GetData()
		{
			string key = this._ac.UserId + "sms_prepare_send";
			DataTable dataTable = DataCache.Get<DataTable>(key);
			DataTable dataTable2 = null;
			if (dataTable != null)
			{
				string where = this.GetWhere();
				if (!string.IsNullOrEmpty(where))
				{
					dataTable.DefaultView.RowFilter = where;
					dataTable2 = dataTable.DefaultView.ToTable();
					if (dataTable2 == null || dataTable2.Rows.Count <= 0)
					{
						goto IL_BB;
					}
					int num = 1;
					using (IEnumerator enumerator = dataTable2.Rows.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							DataRow dataRow = (DataRow)obj;
							dataRow["Num"] = num;
							num++;
						}
						goto IL_BB;
					}
				}
				dataTable2 = dataTable;
				IL_BB:
				this._recordCount = dataTable2.Rows.Count;
				int num2 = (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize;
				int num3 = this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize;
				dataTable2.DefaultView.RowFilter = "Num>" + num2.ToString() + " and Num<=" + num3.ToString();
			}
			return dataTable2;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0003DDAC File Offset: 0x0003BFAC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				stringBuilder.Append("ReceiverName like '" + this.txtName.Text.Trim() + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtPhone.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("Phone='" + this.txtName.Text.Trim() + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0003DE54 File Offset: 0x0003C054
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0003DE5C File Offset: 0x0003C05C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.BindData();
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0003DE70 File Offset: 0x0003C070
		protected void btnSend_Click(object sender, EventArgs e)
		{
			string key = this._ac.UserId + "sms_prepare_send";
			DataTable sendList = DataCache.Get<DataTable>(key);
			bool flag = sms_send.SendMessage(sendList);
			string str = string.Empty;
			if (flag)
			{
				str = "发送成功！";
			}
			else
			{
				str = "发送失败！";
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>ColseWindow('" + str + "');</script>");
		}

		// Token: 0x04000723 RID: 1827
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000724 RID: 1828
		private int _recordCount;

		// Token: 0x04000725 RID: 1829
		protected HtmlForm form1;

		// Token: 0x04000726 RID: 1830
		protected HtmlGenericControl SendModule;

		// Token: 0x04000727 RID: 1831
		protected TextBox txtName;

		// Token: 0x04000728 RID: 1832
		protected TextBox txtPhone;

		// Token: 0x04000729 RID: 1833
		protected Button btnSearch;

		// Token: 0x0400072A RID: 1834
		protected GridView gvConfigs;

		// Token: 0x0400072B RID: 1835
		protected Panel pnlPage;

		// Token: 0x0400072C RID: 1836
		protected AspNetPager AspNetPager1;

		// Token: 0x0400072D RID: 1837
		protected Panel pnlBottom;

		// Token: 0x0400072E RID: 1838
		protected Button btnSend;

		// Token: 0x0400072F RID: 1839
		protected HtmlGenericControl ErrorInfo;

		// Token: 0x04000730 RID: 1840
		protected Literal ltlMessage;

		// Token: 0x04000731 RID: 1841
		protected Panel pl_loginout;
	}
}
