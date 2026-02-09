using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000E RID: 14
	public class module_edit_m : AdminCommonJC
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00004388 File Offset: 0x00002588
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
				CodeTable.BindDropDownList(this.ddlModuleType, typeof(CodeTable.ModuleType));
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
					bool isParent = this._act == CodeTable.ActionType.Add.ToString();
					this.InitData(base.Request.QueryString["moduleId"], isParent);
				}
				else if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this._className = "hide";
				}
			}
			this.Session["path"] = "/admin/images/icons/Helps/";
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004534 File Offset: 0x00002734
		private void InitData(string id, bool isParent)
		{
			this.modelModules = this.bllModules.GetModel(this._appId, id);
			if (isParent)
			{
				this.lblParentId.Text = this.modelModules.ModuleName;
				this.hidParentModuleId.Value = this.modelModules.ModuleId;
				return;
			}
			if (this.modelModules != null)
			{
				this.txtModuleName.Text = this.modelModules.ModuleName;
				this.txtModuleUrl.Text = this.modelModules.ModuleUrl;
				if (this.modelModules.ParentModuleId != "0")
				{
					YunEdu.Model.aspnet_Modules_m model = this.bllModules.GetModel(this._appId, this.modelModules.ParentModuleId);
					this.lblParentId.Text = model.ModuleName;
					this.hidParentModuleId.Value = this.modelModules.ParentModuleId;
				}
				else
				{
					this._className = "hide";
				}
				this.chkIsButton.Checked = this.modelModules.IsButton;
				this.chkIsShow.Checked = this.modelModules.IsShow;
				this.txtModuleDescripion.Text = this.modelModules.HelpContent;
				this.txtModuleColor.Text = this.modelModules.ModuleColor;
				this.txtSelectColor.Attributes.Add("style", "background-color:" + this.modelModules.ModuleColor);
				this.txtButtonID.Text = this.modelModules.ButtonID;
				this.img_ModuleImg.ImageUrl = this.modelModules.HelpImg;
				this.hid_ModuleImg.Value = this.modelModules.ModuleImg;
				this.hidModuleId.Value = this.modelModules.ModuleId;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004704 File Offset: 0x00002904
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = this.txtModuleName.Text;
			string text2 = this.txtModuleUrl.Text;
			string value = this.hidParentModuleId.Value;
			bool @checked = this.chkIsButton.Checked;
			bool checked2 = this.chkIsShow.Checked;
			string text3 = this.txtButtonID.Text;
			string text4 = this.txtModuleDescripion.Text;
			string value2 = this.hid_ModuleImg.Value;
			DateTime now = DateTime.Now;
			Guid lastEditBy = new Guid(base.UserId);
			int moduleType = int.Parse(this.ddlModuleType.SelectedValue);
			string moduleColor = this.txtModuleColor.Text.Trim();
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.modelModules = this.bllModules.GetModel(this._appId, this.hidModuleId.Value);
			}
			else
			{
				string maxModuleId = this.bllModules.GetMaxModuleId(this._appId, value);
				int num = 0;
				if (!string.IsNullOrEmpty(maxModuleId))
				{
					num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
				}
				string text5 = (num + 1).ToString();
				if (text5.Length == 1)
				{
					text5 = "0" + text5;
				}
				else if (text5.Length > 2)
				{
					return;
				}
				string modulePath = text5;
				if (!value.Equals("0"))
				{
					text5 = value + text5;
					YunEdu.Model.aspnet_Modules_m model = this.bllModules.GetModel(this._appId, value);
					modulePath = model.ModulePath + "|" + text5;
				}
				this.modelModules.ModuleId = text5;
				this.modelModules.ModulePath = modulePath;
				this.modelModules.ModuleDepth = new int?(text5.Length / 2);
			}
			this.modelModules.ModuleName = text;
			this.modelModules.ModuleUrl = text2;
			this.modelModules.ParentModuleId = value;
			this.modelModules.IsButton = @checked;
			this.modelModules.ButtonID = text3;
			this.modelModules.ModuleType = moduleType;
			this.modelModules.HelpContent = text4;
			this.modelModules.HelpImg = value2;
			this.modelModules.LastEditDate = new DateTime?(now);
			this.modelModules.LastEditBy = lastEditBy;
			this.modelModules.ModuleColor = moduleColor;
			this.modelModules.AppId = new Guid(base.Request.QueryString["AppId"]);
			this.modelModules.IsShow = checked2;
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.bllModules.Update(this.modelModules);
			}
			else
			{
				this.bllModules.Add(this.modelModules);
			}
			MessageBox.Show(this, "保存成功");
			MessageBox.ResponseScript(this, "CloseColorbox();");
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000049D9 File Offset: 0x00002BD9
		protected void ddlModuleType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x040000A7 RID: 167
		private YunEdu.Model.aspnet_Modules_m modelModules = new YunEdu.Model.aspnet_Modules_m();

		// Token: 0x040000A8 RID: 168
		private YunEdu.BLL.aspnet_Modules_m bllModules = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x040000A9 RID: 169
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040000AA RID: 170
		public string _className = "show";

		// Token: 0x040000AB RID: 171
		private Guid _appId;

		// Token: 0x040000AC RID: 172
		protected HtmlForm form1;

		// Token: 0x040000AD RID: 173
		protected Label lblParentId;

		// Token: 0x040000AE RID: 174
		protected HiddenField hidParentModuleId;

		// Token: 0x040000AF RID: 175
		protected TextBox txtModuleName;

		// Token: 0x040000B0 RID: 176
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000B1 RID: 177
		protected TextBox txtModuleUrl;

		// Token: 0x040000B2 RID: 178
		protected TextBox txtModuleDescripion;

		// Token: 0x040000B3 RID: 179
		protected DropDownList ddlModuleType;

		// Token: 0x040000B4 RID: 180
		protected CheckBox chkIsButton;

		// Token: 0x040000B5 RID: 181
		protected CheckBox chkIsShow;

		// Token: 0x040000B6 RID: 182
		protected TextBox txtButtonID;

		// Token: 0x040000B7 RID: 183
		protected CustomValidator CustomValidator1;

		// Token: 0x040000B8 RID: 184
		protected TextBox txtModuleColor;

		// Token: 0x040000B9 RID: 185
		protected TextBox txtSelectColor;

		// Token: 0x040000BA RID: 186
		protected Image img_ModuleImg;

		// Token: 0x040000BB RID: 187
		protected HiddenField hid_ModuleImg;

		// Token: 0x040000BC RID: 188
		protected Button btnSubmit;

		// Token: 0x040000BD RID: 189
		protected HiddenField hidModuleId;
	}
}
