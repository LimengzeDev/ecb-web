using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x0200009D RID: 157
	public class AppUpdateRecord_edit : AdminCommonJC
	{
		// Token: 0x060003C8 RID: 968 RVA: 0x00043248 File Offset: 0x00041448
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (base.Request.QueryString["AppId"] != null)
			{
				this._AppId = new Guid(base.Request.QueryString["AppId"]);
			}
			if (base.Request.QueryString["AppName"] != null)
			{
				this._AppName = base.Request.QueryString["AppName"];
			}
			if (!base.IsPostBack)
			{
				this.lblAppName.Text = this._AppName;
				this.txtUpdateTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				if (this._id != Guid.Empty)
				{
					this.InitData();
				}
				this.Session["path"] = "/UserFiles/SysUpdate/";
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00043358 File Offset: 0x00041558
		private void InitData()
		{
			this.model_AppUpdateRecords = this.bll_AppUpdateRecords.GetModel(this._id);
			if (this.model_AppUpdateRecords != null)
			{
				this.txtVersionNo.Text = this.model_AppUpdateRecords.VersionNo;
				this.txtUpdateTime.Text = this.model_AppUpdateRecords.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
				this.txtUpdateTitle.Text = this.model_AppUpdateRecords.UpdateTitle;
				this.hid_UpdateContent.Value = this.model_AppUpdateRecords.UpdateContent;
				return;
			}
			throw new Exception("数据错误！");
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000433F4 File Offset: 0x000415F4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				string text = this.txtVersionNo.Text;
				string text2 = this.txtUpdateTitle.Text;
				DateTime updateTime = DateTime.Parse(this.txtUpdateTime.Text);
				string value = this.hid_UpdateContent.Value;
				this.model_AppUpdateRecords.id = Guid.NewGuid();
				this.model_AppUpdateRecords.AppId = this._AppId;
				this.model_AppUpdateRecords.VersionNo = text;
				this.model_AppUpdateRecords.UpdateTime = updateTime;
				this.model_AppUpdateRecords.UpdateTitle = text2;
				this.model_AppUpdateRecords.UpdateContent = value;
				if (this._id != Guid.Empty)
				{
					this.model_AppUpdateRecords.id = this._id;
					if (this.bll_AppUpdateRecords.Update(this.model_AppUpdateRecords))
					{
						MessageBox.Show(this, "保存成功！");
						MessageBox.ResponseScript(this, "CloseBox(true);");
					}
					else
					{
						MessageBox.Show(this, "保存失败！");
					}
				}
				else if (this.bll_AppUpdateRecords.Add(this.model_AppUpdateRecords))
				{
					MessageBox.Show(this, "保存成功！");
					MessageBox.ResponseScript(this, "CloseBox(true);");
				}
				else
				{
					MessageBox.Show(this, "保存失败！");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x040007A1 RID: 1953
		private YunEdu.BLL.aspnet_AppUpdateRecords bll_AppUpdateRecords = new YunEdu.BLL.aspnet_AppUpdateRecords();

		// Token: 0x040007A2 RID: 1954
		private YunEdu.Model.aspnet_AppUpdateRecords model_AppUpdateRecords = new YunEdu.Model.aspnet_AppUpdateRecords();

		// Token: 0x040007A3 RID: 1955
		private Guid _id;

		// Token: 0x040007A4 RID: 1956
		private Guid _AppId;

		// Token: 0x040007A5 RID: 1957
		private string _AppName;

		// Token: 0x040007A6 RID: 1958
		protected HtmlForm form1;

		// Token: 0x040007A7 RID: 1959
		protected Label lblAppName;

		// Token: 0x040007A8 RID: 1960
		protected TextBox txtVersionNo;

		// Token: 0x040007A9 RID: 1961
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040007AA RID: 1962
		protected TextBox txtUpdateTime;

		// Token: 0x040007AB RID: 1963
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040007AC RID: 1964
		protected TextBox txtUpdateTitle;

		// Token: 0x040007AD RID: 1965
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040007AE RID: 1966
		protected HiddenField hid_UpdateContent;

		// Token: 0x040007AF RID: 1967
		protected Button btnSubmit;
	}
}
