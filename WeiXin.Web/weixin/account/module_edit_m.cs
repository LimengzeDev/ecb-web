using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000004 RID: 4
	public class module_edit_m : AdminCommonJC
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002790 File Offset: 0x00000990
		protected void Page_Load(object sender, EventArgs e)
		{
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002900 File Offset: 0x00000B00
		private void InitData(string id, bool isParent)
		{
			this.modelModules = this.bllModules.GetModel(id);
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
					WeiXin.Model.aspnet_Modules_m model = this.bllModules.GetModel(this.modelModules.ParentModuleId);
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

		// Token: 0x06000009 RID: 9 RVA: 0x00002AC4 File Offset: 0x00000CC4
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
				this.modelModules = this.bllModules.GetModel(this.hidModuleId.Value);
			}
			else
			{
				string maxModuleId = this.bllModules.GetMaxModuleId(value);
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
					WeiXin.Model.aspnet_Modules_m model = this.bllModules.GetModel(value);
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
			this.modelModules.AppId = Guid.Empty;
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002D72 File Offset: 0x00000F72
		protected void ddlModuleType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x0400002D RID: 45
		private WeiXin.Model.aspnet_Modules_m modelModules = new WeiXin.Model.aspnet_Modules_m();

		// Token: 0x0400002E RID: 46
		private WeiXin.BLL.aspnet_Modules_m bllModules = new WeiXin.BLL.aspnet_Modules_m();

		// Token: 0x0400002F RID: 47
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000030 RID: 48
		public string _className = "show";

		// Token: 0x04000031 RID: 49
		protected HtmlForm form1;

		// Token: 0x04000032 RID: 50
		protected Label lblParentId;

		// Token: 0x04000033 RID: 51
		protected HiddenField hidParentModuleId;

		// Token: 0x04000034 RID: 52
		protected TextBox txtModuleName;

		// Token: 0x04000035 RID: 53
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000036 RID: 54
		protected TextBox txtModuleUrl;

		// Token: 0x04000037 RID: 55
		protected TextBox txtModuleDescripion;

		// Token: 0x04000038 RID: 56
		protected DropDownList ddlModuleType;

		// Token: 0x04000039 RID: 57
		protected CheckBox chkIsButton;

		// Token: 0x0400003A RID: 58
		protected CheckBox chkIsShow;

		// Token: 0x0400003B RID: 59
		protected TextBox txtButtonID;

		// Token: 0x0400003C RID: 60
		protected CustomValidator CustomValidator1;

		// Token: 0x0400003D RID: 61
		protected TextBox txtModuleColor;

		// Token: 0x0400003E RID: 62
		protected TextBox txtSelectColor;

		// Token: 0x0400003F RID: 63
		protected Image img_ModuleImg;

		// Token: 0x04000040 RID: 64
		protected HiddenField hid_ModuleImg;

		// Token: 0x04000041 RID: 65
		protected Button btnSubmit;

		// Token: 0x04000042 RID: 66
		protected HiddenField hidModuleId;
	}
}
