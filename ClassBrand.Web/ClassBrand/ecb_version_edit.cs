using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000027 RID: 39
	public class ecb_version_edit : Page
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x0000DD88 File Offset: 0x0000BF88
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Code = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				DataTable dataTable = this.bll_Update.GetList("1=1 order by VersionCode desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.txtVersionCode.Text = ((int)dataTable.Rows[0]["VersionCode"] + 1).ToString();
				}
				else
				{
					this.txtVersionCode.Text = "1";
				}
				this.txtVersionCode.Enabled = false;
				if (!string.IsNullOrEmpty(this.Code))
				{
					this.showEdit();
				}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000DE84 File Offset: 0x0000C084
		private void showEdit()
		{
			this.model_Update = this.bll_Update.GetModel(int.Parse(this.Code));
			if (this.model_Update != null)
			{
				this.txtVersionCode.Text = this.model_Update.VersionCode.ToString();
				this.txtUpdateContent.Value = this.model_Update.UpdateContent.Replace("##", "\r\n").Replace("&nbsp;", " ");
				this.txtDownLoadUrl.Text = this.model_Update.DownLoadUrl;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000DF28 File Offset: 0x0000C128
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.Code))
			{
				this.model_Update = this.bll_Update.GetModel(int.Parse(this.Code));
				if (this.model_Update != null)
				{
					this.model_Update.UpdateContent = this.txtUpdateContent.Value.Replace("\r\n", "##").Replace(" ", "&nbsp;");
					this.model_Update.DownLoadUrl = this.txtDownLoadUrl.Text;
					if (this.bll_Update.Update(this.model_Update))
					{
						MessageBox.ResponseScript(this, "showMessage('true','修改成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','修改失败！',0)");
					}
				}
			}
			else
			{
				this.model_Update = new ClassBrand.Model.ecb_Update();
				this.model_Update.UpdateContent = this.txtUpdateContent.Value.Replace("\r\n", "##").Replace(" ", "&nbsp;");
				this.model_Update.DownLoadUrl = this.txtDownLoadUrl.Text;
				DataTable dataTable = this.bll_Update.GetList("1=1 order by VersionCode desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.model_Update.VersionCode = int.Parse(dataTable.Rows[0]["VersionCode"].ToString()) + 1;
				}
				else
				{
					this.model_Update.VersionCode = 1;
				}
				if (this.bll_Update.Add(this.model_Update))
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x040001B5 RID: 437
		private ClassBrand.BLL.ecb_Update bll_Update = new ClassBrand.BLL.ecb_Update();

		// Token: 0x040001B6 RID: 438
		private ClassBrand.Model.ecb_Update model_Update = new ClassBrand.Model.ecb_Update();

		// Token: 0x040001B7 RID: 439
		private string Code = "";

		// Token: 0x040001B8 RID: 440
		protected HtmlForm form1;

		// Token: 0x040001B9 RID: 441
		protected TextBox txtVersionCode;

		// Token: 0x040001BA RID: 442
		protected HtmlTextArea txtUpdateContent;

		// Token: 0x040001BB RID: 443
		protected TextBox txtDownLoadUrl;

		// Token: 0x040001BC RID: 444
		protected Button btnsubmit;

		// Token: 0x040001BD RID: 445
		protected Button btncancel;
	}
}
