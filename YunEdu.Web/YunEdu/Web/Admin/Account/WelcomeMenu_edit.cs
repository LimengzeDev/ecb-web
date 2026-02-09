using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000024 RID: 36
	public class WelcomeMenu_edit : AdminCommonJC
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x0000B608 File Offset: 0x00009808
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._act = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack)
			{
				int num = 2;
				this.ddlModuleType.Items.Add(new ListItem(EnumDescription.GetFieldText((CodeTable.ModuleType)num), num.ToString()));
				num = 3;
				this.ddlModuleType.Items.Add(new ListItem(EnumDescription.GetFieldText((CodeTable.ModuleType)num), num.ToString()));
				CodeTable.BindDropDownListFieldName(this.ddlMessageType, typeof(CodeTable.MessageType));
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
					if (this._act == CodeTable.ActionType.Add.ToString())
					{
						this.isParent = true;
					}
					else
					{
						this.isParent = false;
					}
					this.InitData(base.Request.QueryString["moduleId"], this.isParent);
				}
				else if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this._className = "hide";
				}
			}
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000B800 File Offset: 0x00009A00
		private void InitData(string id, bool isParent)
		{
			int moduleType = 2;
			if (!string.IsNullOrWhiteSpace(base.Request.QueryString["ModuleType"]))
			{
				moduleType = int.Parse(base.Request.QueryString["ModuleType"]);
			}
			int columnId = 0;
			if (!string.IsNullOrWhiteSpace(base.Request.QueryString["CloumnId"]))
			{
				columnId = int.Parse(base.Request.QueryString["CloumnId"]);
			}
			this.modelWelcome = this.bllWelcome.GetModel(id, columnId, moduleType);
			if (isParent)
			{
				this.lblParentId.Text = this.modelWelcome.ModuleName;
				this.hidParentModuleId.Value = this.modelWelcome.ModuleId;
				if (this.modelWelcome != null)
				{
					this.hid_search_columnId.Value = this.modelWelcome.ColumnId.ToString();
					this.hid_search_columnPath.Value = this.modelWelcome.ColumnPath;
					return;
				}
			}
			else if (this.modelWelcome != null)
			{
				this.txtModuleName.Text = this.modelWelcome.ModuleName;
				this.txtModuleUrl.Text = this.modelWelcome.ModuleUrl;
				if (this.modelWelcome.ParentModuleId != "0")
				{
					YunEdu.Model.aspnet_Welcome model = this.bllWelcome.GetModel(this.modelWelcome.ParentModuleId, columnId, moduleType);
					this.lblParentId.Text = model.ModuleName;
					this.hidParentModuleId.Value = this.modelWelcome.ParentModuleId;
				}
				else
				{
					this._className = "hide";
				}
				this.chkIsMessage.Checked = this.modelWelcome.IsMessage;
				this.chkIsShow.Checked = this.modelWelcome.IsShow;
				this.txtModuleDescripion.Text = this.modelWelcome.ModuleDescripion;
				this.txtModuleColor.Text = this.modelWelcome.ModuleColor;
				this.txtSelectColor.Attributes.Add("style", "background-color:" + this.modelWelcome.ModuleColor);
				this.ddlMessageType.SelectedValue = this.modelWelcome.MessageType;
				if (!string.IsNullOrWhiteSpace(this.modelWelcome.ModuleImg))
				{
					this.img_ModuleImg.ImageUrl = this.modelWelcome.ModuleImg;
					this.hid_ModuleImg.Value = this.modelWelcome.ModuleImg;
				}
				this.hid_search_columnId.Value = this.modelWelcome.ColumnId.ToString();
				this.hid_search_columnPath.Value = this.modelWelcome.ColumnPath;
				this.hidModuleId.Value = this.modelWelcome.ModuleId;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = this.txtModuleName.Text;
			string text2 = this.txtModuleUrl.Text;
			string value = this.hidParentModuleId.Value;
			bool @checked = this.chkIsShow.Checked;
			int moduleType = int.Parse(this.ddlModuleType.SelectedValue);
			bool checked2 = this.chkIsMessage.Checked;
			string messageType = this.ddlMessageType.SelectedValue;
			checked2 = this.chkIsMessage.Checked;
			if (checked2)
			{
				messageType = this.ddlMessageType.SelectedValue;
			}
			else
			{
				messageType = "";
			}
			string text3 = this.txtModuleDescripion.Text;
			string value2 = this.hid_ModuleImg.Value;
			DateTime now = DateTime.Now;
			Guid lastEditBy = new Guid(base.UserId);
			string moduleColor = this.txtModuleColor.Text.Trim();
			int columnId = 0;
			string columnPath = "";
			if (!string.IsNullOrEmpty(this.hid_search_columnId.Value) && !string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				columnId = int.Parse(this.hid_search_columnId.Value);
				columnPath = this.hid_search_columnPath.Value;
			}
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.modelWelcome = this.bllWelcome.GetModel(this.hidModuleId.Value, columnId, moduleType);
			}
			else
			{
				string maxModuleId;
				if (value.Equals("0"))
				{
					maxModuleId = this.bllWelcome.GetMaxModuleId(value, moduleType);
				}
				else
				{
					maxModuleId = this.bllWelcome.GetMaxModuleId(value, columnId, moduleType);
				}
				int num = 0;
				if (!string.IsNullOrEmpty(maxModuleId))
				{
					num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
				}
				string text4 = (num + 1).ToString();
				if (text4.Length == 1)
				{
					text4 = "0" + text4;
				}
				else if (text4.Length > 1)
				{
					return;
				}
				string modulePath = text4;
				if (!value.Equals("0"))
				{
					text4 = value + text4;
					YunEdu.Model.aspnet_Welcome model = this.bllWelcome.GetModel(value, columnId, moduleType);
					modulePath = model.ModulePath + "|" + text4;
				}
				this.modelWelcome.ModuleId = text4;
				this.modelWelcome.ModulePath = modulePath;
				this.modelWelcome.ModuleDepth = new int?(text4.Length / 2);
			}
			this.modelWelcome.ModuleName = text;
			this.modelWelcome.ModuleUrl = text2;
			this.modelWelcome.ParentModuleId = value;
			this.modelWelcome.IsMessage = checked2;
			this.modelWelcome.MessageType = messageType;
			this.modelWelcome.ModuleType = moduleType;
			this.modelWelcome.ModuleDescripion = text3;
			this.modelWelcome.ModuleImg = value2;
			this.modelWelcome.LastEditDate = new DateTime?(now);
			this.modelWelcome.LastEditBy = lastEditBy;
			this.modelWelcome.ModuleColor = moduleColor;
			this.modelWelcome.AppId = Guid.Empty;
			this.modelWelcome.IsShow = @checked;
			this.modelWelcome.ColumnId = columnId;
			this.modelWelcome.ColumnPath = columnPath;
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.bllWelcome.Update(this.modelWelcome);
			}
			else
			{
				this.bllWelcome.Add(this.modelWelcome);
			}
			MessageBox.Show(this, "保存成功");
			MessageBox.ResponseScript(this, "CloseBox(true);");
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000BE2E File Offset: 0x0000A02E
		protected void ddlModuleType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Session["path"] = string.Format("/admin/images/icons/{0}/", Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
		}

		// Token: 0x0400021F RID: 543
		private YunEdu.Model.aspnet_Welcome modelWelcome = new YunEdu.Model.aspnet_Welcome();

		// Token: 0x04000220 RID: 544
		private YunEdu.BLL.aspnet_Welcome bllWelcome = new YunEdu.BLL.aspnet_Welcome();

		// Token: 0x04000221 RID: 545
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000222 RID: 546
		public string _className = "show";

		// Token: 0x04000223 RID: 547
		public bool isParent;

		// Token: 0x04000224 RID: 548
		protected HtmlForm form1;

		// Token: 0x04000225 RID: 549
		protected DropDownList ddlModuleType;

		// Token: 0x04000226 RID: 550
		protected Label lblParentId;

		// Token: 0x04000227 RID: 551
		protected HiddenField hidParentModuleId;

		// Token: 0x04000228 RID: 552
		protected DropDownList ddlA2;

		// Token: 0x04000229 RID: 553
		protected DropDownList ddlA3;

		// Token: 0x0400022A RID: 554
		protected DropDownList ddlA4;

		// Token: 0x0400022B RID: 555
		protected DropDownList ddlA5;

		// Token: 0x0400022C RID: 556
		protected TextBox txtModuleName;

		// Token: 0x0400022D RID: 557
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400022E RID: 558
		protected TextBox txtModuleUrl;

		// Token: 0x0400022F RID: 559
		protected TextBox txtModuleDescripion;

		// Token: 0x04000230 RID: 560
		protected CheckBox chkIsShow;

		// Token: 0x04000231 RID: 561
		protected Panel pnl_message;

		// Token: 0x04000232 RID: 562
		protected CheckBox chkIsMessage;

		// Token: 0x04000233 RID: 563
		protected DropDownList ddlMessageType;

		// Token: 0x04000234 RID: 564
		protected CustomValidator CustomValidator3;

		// Token: 0x04000235 RID: 565
		protected TextBox txtModuleColor;

		// Token: 0x04000236 RID: 566
		protected TextBox txtSelectColor;

		// Token: 0x04000237 RID: 567
		protected Image img_ModuleImg;

		// Token: 0x04000238 RID: 568
		protected HiddenField hid_ModuleImg;

		// Token: 0x04000239 RID: 569
		protected Button btnSubmit;

		// Token: 0x0400023A RID: 570
		protected HiddenField hidModuleId;

		// Token: 0x0400023B RID: 571
		protected HiddenField hid_search_columnId;

		// Token: 0x0400023C RID: 572
		protected HiddenField hid_search_columnPath;
	}
}
