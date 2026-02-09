using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000D RID: 13
	public class module_edit : AdminCommonJC
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00003BBC File Offset: 0x00001DBC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["AppId"]))
			{
				this._appId = new Guid(base.Request.QueryString["AppId"]);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._act = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack)
			{
				int num = 1;
				this.ddlModuleType.Items.Add(new ListItem(EnumDescription.GetFieldText((CodeTable.ModuleType)num), num.ToString()));
				string text = "#00a9ec";
				this.txtModuleColor.Text = text;
				this.txtSelectColor.Attributes.Add("style", "background-color:" + text);
				if (!string.IsNullOrEmpty(base.Request.QueryString["ModuleType"]))
				{
					this.ddlModuleType.SelectedValue = base.Request.QueryString["ModuleType"];
					this.ddlModuleType.Enabled = false;
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["moduleId"]))
				{
					this.InitData(base.Request.QueryString["moduleId"]);
				}
				else if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this._className = "hide";
					YunEdu.Model.aspnet_Applications model = this.bll_application.GetModel(this._appId);
					this.hidParentModuleId.Value = model.AppCode;
				}
			}
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003DA8 File Offset: 0x00001FA8
		private void InitData(string id)
		{
			int moduleType = 1;
			this.modelModules = this.bllModules.GetModel(this._appId, id, this._cloumnId, moduleType);
			if (this._act == "AddSub")
			{
				this.lblParentId.Text = this.modelModules.ModuleName;
				this.hidParentModuleId.Value = this.modelModules.ModuleId;
				return;
			}
			if (this.modelModules != null)
			{
				this.txtModuleName.Text = this.modelModules.ModuleName;
				this.txtModuleUrl.Text = this.modelModules.ModuleUrl;
				if (this.modelModules.ModuleDepth > 1)
				{
					YunEdu.Model.aspnet_Modules model = this.bllModules.GetModel(this._appId, this.modelModules.ParentModuleId, this._cloumnId, moduleType);
					this.lblParentId.Text = model.ModuleName;
					this.hidParentModuleId.Value = this.modelModules.ParentModuleId;
				}
				else
				{
					this._className = "hide";
				}
				this.chkIsShow.Checked = this.modelModules.IsShow;
				this.txtModuleDescripion.Text = this.modelModules.ModuleDescripion;
				this.txtModuleColor.Text = this.modelModules.ModuleColor;
				this.txtSelectColor.Attributes.Add("style", "background-color:" + this.modelModules.ModuleColor);
				this.chkIsButton.Checked = this.modelModules.IsButton;
				this.txtButtonID.Text = this.modelModules.ButtonID;
				if (!string.IsNullOrWhiteSpace(this.modelModules.ModuleImg))
				{
					this.img_ModuleImg.ImageUrl = this.modelModules.ModuleImg;
					this.hid_ModuleImg.Value = this.modelModules.ModuleImg;
				}
				this.hidModuleId.Value = this.modelModules.ModuleId;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003FB4 File Offset: 0x000021B4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string moduleName = this.txtModuleName.Text.Trim();
			string moduleUrl = this.txtModuleUrl.Text.Trim();
			string value = this.hidParentModuleId.Value;
			bool @checked = this.chkIsShow.Checked;
			int moduleType = int.Parse(this.ddlModuleType.SelectedValue);
			bool checked2 = this.chkIsButton.Checked;
			string text = this.txtButtonID.Text;
			string text2 = this.txtModuleDescripion.Text;
			string value2 = this.hid_ModuleImg.Value;
			DateTime now = DateTime.Now;
			Guid lastEditBy = new Guid(base.UserId);
			string moduleColor = this.txtModuleColor.Text.Trim();
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.modelModules = this.bllModules.GetModel(this._appId, this.hidModuleId.Value, this._cloumnId, moduleType);
			}
			else
			{
				string maxModuleId = this.bllModules.GetMaxModuleId(this._appId, value, this._cloumnId, moduleType);
				int num = 0;
				if (!string.IsNullOrEmpty(maxModuleId))
				{
					num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
				}
				string text3 = (num + 1).ToString();
				if (text3.Length == 1)
				{
					text3 = "0" + text3;
				}
				else if (text3.Length > 2)
				{
					return;
				}
				string modulePath = text3;
				if (this._act == "AddSub")
				{
					text3 = value + text3;
					YunEdu.Model.aspnet_Modules model = this.bllModules.GetModel(this._appId, value, this._cloumnId, moduleType);
					modulePath = model.ModulePath + "|" + text3;
					this.modelModules.ModuleDepth = model.ModuleDepth + 1;
				}
				else if (this._act == "Add")
				{
					text3 = value + text3;
					modulePath = value + "|" + text3;
					this.modelModules.ModuleDepth = new int?(1);
				}
				this.modelModules.ModuleId = text3;
				this.modelModules.ModulePath = modulePath;
			}
			this.modelModules.ModuleName = moduleName;
			this.modelModules.ModuleUrl = moduleUrl;
			this.modelModules.ParentModuleId = value;
			this.modelModules.IsButton = checked2;
			this.modelModules.ButtonID = text;
			this.modelModules.ModuleType = moduleType;
			this.modelModules.ModuleDescripion = text2;
			this.modelModules.ModuleImg = value2;
			this.modelModules.LastEditDate = new DateTime?(now);
			this.modelModules.LastEditBy = lastEditBy;
			this.modelModules.ModuleColor = moduleColor;
			this.modelModules.AppId = this._appId;
			this.modelModules.IsShow = @checked;
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.bllModules.Update(this.modelModules);
			}
			else
			{
				this.bllModules.Add(this.modelModules);
			}
			MessageBox.Show(this, "保存成功");
			MessageBox.ResponseScript(this, "CloseBox(true);");
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000042F8 File Offset: 0x000024F8
		protected void ddlModuleType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x0400008D RID: 141
		private YunEdu.Model.aspnet_Modules modelModules = new YunEdu.Model.aspnet_Modules();

		// Token: 0x0400008E RID: 142
		private YunEdu.BLL.aspnet_Modules bllModules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x0400008F RID: 143
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000090 RID: 144
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000091 RID: 145
		public string _className = "show";

		// Token: 0x04000092 RID: 146
		private Guid _appId;

		// Token: 0x04000093 RID: 147
		private int _cloumnId;

		// Token: 0x04000094 RID: 148
		protected HtmlForm form1;

		// Token: 0x04000095 RID: 149
		protected Label lblParentId;

		// Token: 0x04000096 RID: 150
		protected HiddenField hidParentModuleId;

		// Token: 0x04000097 RID: 151
		protected TextBox txtModuleName;

		// Token: 0x04000098 RID: 152
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000099 RID: 153
		protected TextBox txtModuleUrl;

		// Token: 0x0400009A RID: 154
		protected TextBox txtModuleDescripion;

		// Token: 0x0400009B RID: 155
		protected DropDownList ddlModuleType;

		// Token: 0x0400009C RID: 156
		protected CheckBox chkIsShow;

		// Token: 0x0400009D RID: 157
		protected Panel pnl_button;

		// Token: 0x0400009E RID: 158
		protected CheckBox chkIsButton;

		// Token: 0x0400009F RID: 159
		protected TextBox txtButtonID;

		// Token: 0x040000A0 RID: 160
		protected CustomValidator CustomValidator1;

		// Token: 0x040000A1 RID: 161
		protected Button btnSubmit;

		// Token: 0x040000A2 RID: 162
		protected TextBox txtModuleColor;

		// Token: 0x040000A3 RID: 163
		protected TextBox txtSelectColor;

		// Token: 0x040000A4 RID: 164
		protected Image img_ModuleImg;

		// Token: 0x040000A5 RID: 165
		protected HiddenField hid_ModuleImg;

		// Token: 0x040000A6 RID: 166
		protected HiddenField hidModuleId;
	}
}
