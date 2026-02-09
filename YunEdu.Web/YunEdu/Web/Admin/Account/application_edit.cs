using System;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000003 RID: 3
	public class application_edit : AdminCommonJC
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000245C File Offset: 0x0000065C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["AppId"]))
			{
				this._appId = new Guid(base.Request.QueryString["AppId"]);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ParenteId"]))
			{
				this._ParenteId = new Guid(base.Request.QueryString["ParenteId"]);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["parentName"]))
			{
				this._parentName = base.Request.QueryString["parentName"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._act = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack)
			{
				this.hidParentId.Value = this._ParenteId.ToString();
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this.txtCode.Text = this.bll_application.GetNewAppCode();
					this.lblParentName.Text = this._parentName;
				}
				else if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.InitData(this._appId, this._parentName);
				}
			}
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", "APP");
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002600 File Offset: 0x00000800
		private void InitData(Guid AppId, string ParentName)
		{
			this.model_application = this.bll_application.GetModel(AppId);
			this.lblParentName.Text = ParentName;
			this.txtCode.Text = this.model_application.AppCode;
			this.hidOldAppCode.Value = this.model_application.AppCode;
			this.txtApplicationName.Text = this.model_application.ApplicationName;
			this.txtApplicationDescription.Text = this.model_application.Description;
			if (!string.IsNullOrWhiteSpace(this.model_application.AppIcon) && File.Exists(base.Server.MapPath(this.model_application.AppIcon)))
			{
				this.img_ModuleImg.ImageUrl = this.model_application.AppIcon;
				this.hid_ModuleImg.Value = this.model_application.AppIcon;
			}
			this.chkIsSystem.Checked = this.model_application.IsSystem;
			this.chkIsEnable.Checked = this.model_application.IsEnable;
			this.txtSortId.Text = this.model_application.SortId.ToString();
			this.txtAppUrl.Text = this.model_application.AppUrl;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002740 File Offset: 0x00000940
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = this.txtApplicationName.Text.Trim();
			string description = this.txtApplicationDescription.Text.Trim();
			string value = this.hidParentId.Value;
			int sortId = 0;
			if (this.txtSortId.Text.Trim() != "")
			{
				sortId = int.Parse(this.txtSortId.Text.Trim());
			}
			this.model_application.ApplicationId = Guid.NewGuid();
			this.model_application.ApplicationName = text;
			this.model_application.LoweredApplicationName = text.ToLower();
			this.model_application.Description = description;
			this.model_application.SortId = sortId;
			this.model_application.Depth = 1;
			this.model_application.IsSystem = this.chkIsSystem.Checked;
			this.model_application.IsEnable = this.chkIsEnable.Checked;
			this.model_application.AppIcon = this.hid_ModuleImg.Value;
			this.model_application.AppUrl = this.txtAppUrl.Text.Trim();
			if (!string.IsNullOrEmpty(value))
			{
				YunEdu.Model.aspnet_Applications model = this.bll_application.GetModel(new Guid(value));
				if (model != null)
				{
					this.model_application.ParentId = model.ApplicationId;
					this.model_application.Depth = model.Depth + 1;
				}
			}
			string text2 = this.txtCode.Text.Trim();
			if (string.IsNullOrEmpty(text2))
			{
				this.model_application.AppCode = this.bll_application.GetNewAppCode();
			}
			else
			{
				this.model_application.AppCode = text2;
			}
			if (this.bll_application.Exists(this.hidOldAppCode.Value, this.model_application.AppCode))
			{
				MessageBox.Show(this, string.Format("编号‘{0}’已经存在！", this.model_application.AppCode));
				return;
			}
			if (!(this._act == CodeTable.ActionType.Add.ToString()))
			{
				this.model_application.ApplicationId = this._appId;
				this.bll_application.Update(this.model_application);
				MessageBox.Show(this, "编辑系统成功！");
				MessageBox.ResponseScript(this, "CloseBox();");
				return;
			}
			if (this.bll_application.Exists(text))
			{
				MessageBox.Show(this, string.Format("系统‘{0}’已经存在！", text));
				return;
			}
			this.bll_application.Add(this.model_application);
			MessageBox.Show(this, "增加系统成功！");
			MessageBox.ResponseScript(this, "CloseBox();");
		}

		// Token: 0x04000009 RID: 9
		private YunEdu.Model.aspnet_Applications model_application = new YunEdu.Model.aspnet_Applications();

		// Token: 0x0400000A RID: 10
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x0400000B RID: 11
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400000C RID: 12
		public string _className = "show";

		// Token: 0x0400000D RID: 13
		private Guid _appId;

		// Token: 0x0400000E RID: 14
		private Guid _ParenteId;

		// Token: 0x0400000F RID: 15
		private string _parentName;

		// Token: 0x04000010 RID: 16
		protected HtmlForm form1;

		// Token: 0x04000011 RID: 17
		protected Label lblParentName;

		// Token: 0x04000012 RID: 18
		protected TextBox txtCode;

		// Token: 0x04000013 RID: 19
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000014 RID: 20
		protected TextBox txtApplicationDescription;

		// Token: 0x04000015 RID: 21
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000016 RID: 22
		protected TextBox txtApplicationName;

		// Token: 0x04000017 RID: 23
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000018 RID: 24
		protected Image img_ModuleImg;

		// Token: 0x04000019 RID: 25
		protected HiddenField hid_ModuleImg;

		// Token: 0x0400001A RID: 26
		protected CheckBox chkIsSystem;

		// Token: 0x0400001B RID: 27
		protected CheckBox chkIsEnable;

		// Token: 0x0400001C RID: 28
		protected TextBox txtAppUrl;

		// Token: 0x0400001D RID: 29
		protected TextBox txtSortId;

		// Token: 0x0400001E RID: 30
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x0400001F RID: 31
		protected HiddenField hidParentId;

		// Token: 0x04000020 RID: 32
		protected HiddenField hidOldAppCode;

		// Token: 0x04000021 RID: 33
		protected Button btnAdd;

		// Token: 0x04000022 RID: 34
		protected Button btnCancel;
	}
}
