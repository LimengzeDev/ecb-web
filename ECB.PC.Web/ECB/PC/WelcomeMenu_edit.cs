using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009C RID: 156
	public class WelcomeMenu_edit : Page
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x00052F74 File Offset: 0x00051174
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["act"]);
			if (flag)
			{
				this._act = base.Request.QueryString["act"];
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				string text = "#00a9ec";
				this.txtModuleColor.Text = text;
				this.txtSelectColor.Attributes.Add("style", "background-color:" + text);
				bool flag3 = !string.IsNullOrEmpty(base.Request.QueryString["ModuleType"]);
				if (flag3)
				{
					this.ddlModuleType.SelectedValue = base.Request.QueryString["ModuleType"];
					this.ddlModuleType.Enabled = false;
				}
				bool flag4 = !string.IsNullOrEmpty(base.Request.QueryString["moduleId"]);
				if (flag4)
				{
					bool flag5 = this._act == CodeTable.ActionType.Add.ToString();
					if (flag5)
					{
						this.isParent = true;
					}
					else
					{
						this.isParent = false;
					}
					this.InitData(base.Request.QueryString["moduleId"], this.isParent);
				}
				else
				{
					bool flag6 = this._act == CodeTable.ActionType.Add.ToString();
					if (flag6)
					{
						this._className = "hide";
					}
				}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00053108 File Offset: 0x00051308
		private void InitData(string id, bool isParent)
		{
			int moduleType = 2;
			bool flag = !string.IsNullOrWhiteSpace(base.Request.QueryString["ModuleType"]);
			if (flag)
			{
				moduleType = int.Parse(base.Request.QueryString["ModuleType"]);
			}
			int columnId = 0;
			bool flag2 = !string.IsNullOrWhiteSpace(base.Request.QueryString["CloumnId"]);
			if (flag2)
			{
				columnId = int.Parse(base.Request.QueryString["CloumnId"]);
			}
			this.modelWelcome = this.bllWelcome.GetModel(id, columnId, moduleType);
			bool flag3 = isParent && this.modelWelcome != null;
			if (flag3)
			{
				this.lblParentId.Text = this.modelWelcome.ModuleName;
				this.hidParentModuleId.Value = this.modelWelcome.ModuleId;
				bool flag4 = this.modelWelcome != null;
				if (flag4)
				{
					this.hid_search_columnId.Value = this.modelWelcome.ColumnId.ToString();
					this.hid_search_columnPath.Value = this.modelWelcome.ColumnPath;
				}
			}
			else
			{
				bool flag5 = this.modelWelcome != null;
				if (flag5)
				{
					this.txtModuleName.Text = this.modelWelcome.ModuleName;
					this.txtModuleUrl.Text = this.modelWelcome.ModuleUrl;
					bool flag6 = this.modelWelcome.ParentModuleId != "0";
					if (flag6)
					{
						YunEdu.Model.aspnet_Welcome model = this.bllWelcome.GetModel(this.modelWelcome.ParentModuleId, columnId, moduleType);
						this.lblParentId.Text = model.ModuleName;
						this.hidParentModuleId.Value = this.modelWelcome.ParentModuleId;
					}
					else
					{
						this._className = "hide";
					}
					this.chkIsShow.Checked = this.modelWelcome.IsShow;
					this.txtModuleDescripion.Text = this.modelWelcome.ModuleDescripion;
					this.txtModuleColor.Text = this.modelWelcome.ModuleColor;
					this.txtSelectColor.Attributes.Add("style", "background-color:" + this.modelWelcome.ModuleColor);
					this.hid_search_columnId.Value = this.modelWelcome.ColumnId.ToString();
					this.hid_search_columnPath.Value = this.modelWelcome.ColumnPath;
					this.hidModuleId.Value = this.modelWelcome.ModuleId;
				}
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000533AC File Offset: 0x000515AC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = this.txtModuleName.Text;
			string text2 = this.txtModuleUrl.Text;
			string value = this.hidParentModuleId.Value;
			bool @checked = this.chkIsShow.Checked;
			int moduleType = int.Parse(this.ddlModuleType.SelectedValue);
			string text3 = this.txtModuleDescripion.Text;
			string moduleImg = "";
			DateTime now = DateTime.Now;
			Guid lastEditBy = new Guid(new AdminCommonJC().UserId);
			string moduleColor = this.txtModuleColor.Text.Trim();
			bool flag = !string.IsNullOrEmpty(this.hidModuleId.Value);
			if (flag)
			{
				this.modelWelcome = this.bllWelcome.GetModel(this.hidModuleId.Value, 0, moduleType);
			}
			else
			{
				bool flag2 = value.Equals("0");
				string maxModuleId;
				if (flag2)
				{
					maxModuleId = this.bllWelcome.GetMaxModuleId(value, moduleType);
				}
				else
				{
					maxModuleId = this.bllWelcome.GetMaxModuleId(value, 0, moduleType);
				}
				int num = 0;
				bool flag3 = !string.IsNullOrEmpty(maxModuleId);
				if (flag3)
				{
					num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
				}
				string text4 = (num + 1).ToString();
				bool flag4 = text4.Length == 1;
				if (flag4)
				{
					text4 = "0" + text4;
				}
				string modulePath = text4;
				bool flag5 = !value.Equals("0");
				if (flag5)
				{
					text4 = value + text4;
					YunEdu.Model.aspnet_Welcome model = this.bllWelcome.GetModel(value, 0, moduleType);
					modulePath = model.ModulePath + "|" + text4;
				}
				this.modelWelcome.ModuleId = text4;
				this.modelWelcome.ModulePath = modulePath;
				this.modelWelcome.ModuleDepth = new int?(text4.Length / 2);
			}
			this.modelWelcome.ModuleName = text;
			this.modelWelcome.ModuleUrl = text2;
			this.modelWelcome.ParentModuleId = value;
			this.modelWelcome.IsMessage = false;
			this.modelWelcome.MessageType = "";
			this.modelWelcome.ModuleType = moduleType;
			this.modelWelcome.ModuleDescripion = text3;
			this.modelWelcome.ModuleImg = moduleImg;
			this.modelWelcome.LastEditDate = new DateTime?(now);
			this.modelWelcome.LastEditBy = lastEditBy;
			this.modelWelcome.ModuleColor = moduleColor;
			this.modelWelcome.AppId = Guid.Empty;
			this.modelWelcome.IsShow = @checked;
			this.modelWelcome.ColumnId = 0;
			this.modelWelcome.ColumnPath = "";
			bool flag6 = !string.IsNullOrEmpty(this.hidModuleId.Value);
			if (flag6)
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

		// Token: 0x040008FA RID: 2298
		private YunEdu.Model.aspnet_Welcome modelWelcome = new YunEdu.Model.aspnet_Welcome();

		// Token: 0x040008FB RID: 2299
		private YunEdu.BLL.aspnet_Welcome bllWelcome = new YunEdu.BLL.aspnet_Welcome();

		// Token: 0x040008FC RID: 2300
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040008FD RID: 2301
		public string _className = "show";

		// Token: 0x040008FE RID: 2302
		public string ImgName = "";

		// Token: 0x040008FF RID: 2303
		public bool isParent = false;

		// Token: 0x04000900 RID: 2304
		protected HtmlForm form1;

		// Token: 0x04000901 RID: 2305
		protected DropDownList ddlModuleType;

		// Token: 0x04000902 RID: 2306
		protected Label lblParentId;

		// Token: 0x04000903 RID: 2307
		protected HiddenField hidParentModuleId;

		// Token: 0x04000904 RID: 2308
		protected TextBox txtModuleName;

		// Token: 0x04000905 RID: 2309
		protected TextBox txtModuleUrl;

		// Token: 0x04000906 RID: 2310
		protected TextBox txtModuleDescripion;

		// Token: 0x04000907 RID: 2311
		protected CheckBox chkIsShow;

		// Token: 0x04000908 RID: 2312
		protected TextBox txtModuleColor;

		// Token: 0x04000909 RID: 2313
		protected TextBox txtSelectColor;

		// Token: 0x0400090A RID: 2314
		protected Button btnSubmit;

		// Token: 0x0400090B RID: 2315
		protected HiddenField hidModuleId;

		// Token: 0x0400090C RID: 2316
		protected HiddenField hid_search_columnId;

		// Token: 0x0400090D RID: 2317
		protected HiddenField hid_search_columnPath;
	}
}
