using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Basic;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000075 RID: 117
	public class ecb_version_edit : Page
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x00036408 File Offset: 0x00034608
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"].ToString(), out this.id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = this.id != Guid.Empty;
				if (flag3)
				{
					this.showEdit();
				}
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0003648C File Offset: 0x0003468C
		private void showEdit()
		{
			this.model_Update = this.bll_Update.GetModel(this.id);
			bool flag = this.model_Update != null;
			if (flag)
			{
				this.txtTitle.Text = this.model_Update.title;
				this.txtVersionCode.Text = this.model_Update.version.ToString();
				this.txtUpdateContent.Value = this.model_Update.note.Replace("##", "\r\n").Replace("&nbsp;", " ");
				this.ddlclient.SelectedValue = this.model_Update.client;
				this.ddlappid.SelectedValue = this.model_Update.appid;
				this.txtDownLoadUrl.Text = this.model_Update.url;
				this.Area_Basic.CurrentColumnPath = this.model_Update.ColumnPath;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00036588 File Offset: 0x00034788
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.id != Guid.Empty;
			if (flag)
			{
				this.model_Update = this.bll_Update.GetModel(this.id);
				bool flag2 = this.model_Update != null;
				if (flag2)
				{
					this.model_Update.note = this.txtUpdateContent.Value.Replace("\r\n", "##").Replace(" ", "&nbsp;");
					this.model_Update.url = this.txtDownLoadUrl.Text;
					this.model_Update.version = this.txtVersionCode.Text.Trim();
					this.model_Update.title = this.txtTitle.Text.Trim();
					this.model_Update.client = this.ddlclient.SelectedValue;
					this.model_Update.appid = this.ddlappid.SelectedValue;
					this.model_Update.ColumnPath = this.Area_Basic.CurrentColumnPath;
					bool flag3 = this.bll_Update.Update(this.model_Update);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','发布成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0)");
					}
				}
			}
			else
			{
				DataTable dataTable = this.bll_Update.GetList(string.Format("ColumnPath='{0}' and client='{1}' and appid='{2}'", this.Area_Basic.CurrentColumnPath, this.ddlclient.SelectedValue, this.ddlappid.SelectedValue)).Tables[0];
				bool flag4 = dataTable.Rows.Count > 0;
				if (flag4)
				{
					this.model_Update = this.bll_Update.DataRowToModel(dataTable.Rows[0]);
				}
				else
				{
					this.model_Update = new ECB.PC.Model.xy_app_version();
				}
				this.model_Update.note = this.txtUpdateContent.Value.Replace("\r\n", "##").Replace(" ", "&nbsp;");
				this.model_Update.url = this.txtDownLoadUrl.Text;
				this.model_Update.version = this.txtVersionCode.Text.Trim();
				this.model_Update.title = this.txtTitle.Text.Trim();
				this.model_Update.client = this.ddlclient.SelectedValue;
				this.model_Update.appid = this.ddlappid.SelectedValue;
				this.model_Update.releaseTime = new DateTime?(DateTime.Now);
				this.model_Update.ColumnPath = this.Area_Basic.CurrentColumnPath;
				bool flag5 = dataTable.Rows.Count > 0;
				if (flag5)
				{
					bool flag6 = this.bll_Update.Update(this.model_Update);
					if (flag6)
					{
						MessageBox.ResponseScript(this, "showMessage('true','发布成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0)");
					}
				}
				else
				{
					bool flag7 = this.bll_Update.Add(this.model_Update);
					if (flag7)
					{
						MessageBox.ResponseScript(this, "showMessage('true','发布成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0)");
					}
				}
			}
		}

		// Token: 0x04000610 RID: 1552
		private ECB.PC.BLL.xy_app_version bll_Update = new ECB.PC.BLL.xy_app_version();

		// Token: 0x04000611 RID: 1553
		private ECB.PC.Model.xy_app_version model_Update = new ECB.PC.Model.xy_app_version();

		// Token: 0x04000612 RID: 1554
		private Guid id = Guid.Empty;

		// Token: 0x04000613 RID: 1555
		protected HtmlForm form1;

		// Token: 0x04000614 RID: 1556
		protected Area_Basic Area_Basic;

		// Token: 0x04000615 RID: 1557
		protected TextBox txtTitle;

		// Token: 0x04000616 RID: 1558
		protected TextBox txtVersionCode;

		// Token: 0x04000617 RID: 1559
		protected DropDownList ddlclient;

		// Token: 0x04000618 RID: 1560
		protected DropDownList ddlappid;

		// Token: 0x04000619 RID: 1561
		protected HtmlTextArea txtUpdateContent;

		// Token: 0x0400061A RID: 1562
		protected TextBox txtDownLoadUrl;

		// Token: 0x0400061B RID: 1563
		protected Button btnsubmit;

		// Token: 0x0400061C RID: 1564
		protected Button btncancel;
	}
}
