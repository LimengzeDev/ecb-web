using System;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Weixin;

namespace WeiXin.Web.weixin.menu
{
	// Token: 0x0200001D RID: 29
	public class WeiXin_MenuEdit : AdminCommonJC
	{
		// Token: 0x06000092 RID: 146 RVA: 0x0000834C File Offset: 0x0000654C
		protected void Page_Load(object sender, EventArgs e)
		{
			int.TryParse(base.Request.QueryString["MenuConfigId"], out this._menuConfigId);
			this._act = base.Request.QueryString["act"];
			int.TryParse(base.Request.QueryString["ParentId"], out this._parentId);
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlMenuType, typeof(MenuButtonType));
				DataSet list = this.bll_menuConfig.GetList("ParentId=0");
				GetRecordByPageOrder.BindDropDownList(this.ddlParent, list.Tables[0], "", "MenuName", "Id", "作为顶级菜单", "0");
				this.BindModules("");
				if (this._parentId != 0)
				{
					this.ddlParent.SelectedValue = this._parentId.ToString();
				}
				if (this._menuConfigId != 0)
				{
					this.ShowEditInfo(this._menuConfigId);
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00008454 File Offset: 0x00006654
		private void ShowEditInfo(int menuId)
		{
			this.model_menuConfig = this.bll_menuConfig.GetModel(menuId);
			if (this.model_menuConfig != null)
			{
				this.ddlParent.SelectedValue = this.model_menuConfig.ParentId.ToString();
				this.ddlParent.Enabled = false;
				this.txtMenuName.Text = this.model_menuConfig.MenuName;
				this.ddlMenuType.SelectedValue = this.model_menuConfig.MenuType;
				this.chkIsRelateModule.Checked = this.model_menuConfig.IsRelateModule;
				if (this.chkIsRelateModule.Checked)
				{
					this.BindModules(this.model_menuConfig.RelateModuleId);
				}
				this.txtCustomUrl.Text = this.model_menuConfig.CustomUrl;
				this.txtEventKey.Text = this.model_menuConfig.EventKey;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00008534 File Offset: 0x00006734
		protected void btnSave_Click(object sender, EventArgs e)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			if (int.TryParse(base.Request.QueryString["AgentId"], out num) && Guid.TryParse(base.Request.QueryString["ConfigId"], out empty))
			{
				if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.model_menuConfig = this.bll_menuConfig.GetModel(this._menuConfigId);
				}
				this.model_menuConfig.AgentId = new int?(num);
				this.model_menuConfig.ConfigId = empty;
				this.model_menuConfig.ParentId = int.Parse(this.ddlParent.SelectedValue);
				this.model_menuConfig.MenuType = this.ddlMenuType.SelectedValue;
				this.model_menuConfig.MenuName = this.txtMenuName.Text.Trim();
				this.model_menuConfig.IsRelateModule = this.chkIsRelateModule.Checked;
				this.model_menuConfig.CustomUrl = this.txtCustomUrl.Text.Trim();
				this.model_menuConfig.EventKey = this.txtEventKey.Text.Trim();
				if (this.chkIsRelateModule.Checked)
				{
					if (string.IsNullOrEmpty(this.ddlModules.SelectedValue))
					{
						MessageBox.Show(this, "请选择要关联的模块！");
						return;
					}
					WeiXin.Model.aspnet_Modules_m model = this.bll_modules_m.GetModel(this.ddlModules.SelectedValue);
					if (model == null || !(model.ModuleDepth == 2))
					{
						MessageBox.Show(this, "请选择子模块进行关联！");
						return;
					}
					this.model_menuConfig.AppId = model.AppId;
					this.model_menuConfig.RelateModuleId = model.ModuleId;
				}
				else
				{
					this.model_menuConfig.AppId = Guid.Empty;
					this.model_menuConfig.RelateModuleId = "";
				}
				if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.bll_menuConfig.Update(this.model_menuConfig);
				}
				else
				{
					int recordCount = this.bll_menuConfig.GetRecordCount(empty, num, this.model_menuConfig.ParentId);
					if (this.ddlParent.SelectedValue.Equals("0"))
					{
						if (recordCount >= 3)
						{
							MessageBox.Show(this, "当前应用下已经创建3个主菜单，不能创建更多！");
							return;
						}
					}
					else if (recordCount >= 5)
					{
						MessageBox.Show(this, "当前菜单下已经创建5个子菜单，不能创建更多！");
						return;
					}
					this.bll_menuConfig.Add(this.model_menuConfig);
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
				return;
			}
			MessageBox.Show(this, "非法参数，请选择应用后再添加菜单！");
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000087DC File Offset: 0x000069DC
		private void BindModules(string selectValue = "")
		{
			if (this.ddlModules.Items.Count <= 0)
			{
				string strWhere = "ModuleDepth<=2";
				DataSet list = this.bll_modules_m.GetList(0, strWhere, "SortId asc");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["ModuleName"] = this.GetPlaceChar(int.Parse(dataRow["ModuleDepth"].ToString())) + dataRow["ModuleName"];
					}
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlModules, list.Tables[0], "", "ModuleName", "ModuleId", "请选择", "");
			}
			if (!string.IsNullOrEmpty(selectValue))
			{
				this.ddlModules.SelectedValue = selectValue;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00008918 File Offset: 0x00006B18
		private string GetPlaceChar(int num)
		{
			string text = "";
			for (int i = 1; i < num; i++)
			{
				text += HttpUtility.HtmlDecode("&nbsp;&nbsp;&nbsp;");
			}
			return text;
		}

		// Token: 0x040000FE RID: 254
		private WeiXin.BLL.WeiXin_MenuConfig bll_menuConfig = new WeiXin.BLL.WeiXin_MenuConfig();

		// Token: 0x040000FF RID: 255
		private WeiXin.Model.WeiXin_MenuConfig model_menuConfig = new WeiXin.Model.WeiXin_MenuConfig();

		// Token: 0x04000100 RID: 256
		private aspnet_Applications bll_application = new aspnet_Applications();

		// Token: 0x04000101 RID: 257
		private WeiXin.BLL.aspnet_Modules_m bll_modules_m = new WeiXin.BLL.aspnet_Modules_m();

		// Token: 0x04000102 RID: 258
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000103 RID: 259
		private int _menuConfigId;

		// Token: 0x04000104 RID: 260
		private int _parentId;

		// Token: 0x04000105 RID: 261
		protected HtmlForm form1;

		// Token: 0x04000106 RID: 262
		protected HtmlTableRow pnlClass;

		// Token: 0x04000107 RID: 263
		protected DropDownList ddlParent;

		// Token: 0x04000108 RID: 264
		protected TextBox txtMenuName;

		// Token: 0x04000109 RID: 265
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400010A RID: 266
		protected DropDownList ddlMenuType;

		// Token: 0x0400010B RID: 267
		protected CheckBox chkIsRelateModule;

		// Token: 0x0400010C RID: 268
		protected HtmlTableRow RelateModuleId;

		// Token: 0x0400010D RID: 269
		protected DropDownList ddlModules;

		// Token: 0x0400010E RID: 270
		protected HtmlTableRow CustomUrl;

		// Token: 0x0400010F RID: 271
		protected TextBox txtCustomUrl;

		// Token: 0x04000110 RID: 272
		protected HtmlTableRow EventKey;

		// Token: 0x04000111 RID: 273
		protected TextBox txtEventKey;

		// Token: 0x04000112 RID: 274
		protected Button btnSave;
	}
}
