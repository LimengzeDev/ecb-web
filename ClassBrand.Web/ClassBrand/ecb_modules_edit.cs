using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000014 RID: 20
	public class ecb_modules_edit : AdminCommonJC
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00008E88 File Offset: 0x00007088
		protected void Page_Load(object sender, EventArgs e)
		{
			int.TryParse(base.Request.QueryString["columnId"], out this._columnId);
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._act = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["moduleId"]))
				{
					bool isParent;
					if (this._act == CodeTable.ActionType.Add.ToString())
					{
						isParent = true;
						this.lblName.Text = "数据模块名称：";
						this.lblUrl.Text = "数据接口地址：";
						this.trNamespance.Visible = true;
					}
					else
					{
						isParent = false;
					}
					this.InitData(base.Request.QueryString["moduleId"], isParent);
				}
				else if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this._className = "hide";
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00008FC4 File Offset: 0x000071C4
		private void InitData(string id, bool isParent)
		{
			this.modelModules = this.bllModules.GetModel(this._columnId, id);
			if (isParent)
			{
				this.lblParentId.Text = this.modelModules.ModuleName;
				this.hidParentModuleId.Value = this.modelModules.ModuleId;
			}
			else if (this.modelModules != null)
			{
				this.txtModuleName.Text = this.modelModules.ModuleName;
				if (this.modelModules.ModuleType == 0)
				{
					this.txtModuleUrl.Text = this.modelModules.ModuleUrl;
				}
				else
				{
					this.txtNamespace.Text = this.modelModules.InterfaceName;
					this.txtModuleUrl.Text = this.modelModules.InterfaceUrl;
					this.lblName.Text = "数据接口名称：";
					this.lblUrl.Text = "数据接口地址：";
					this.trNamespance.Visible = true;
				}
				if (this.modelModules.ParentModuleId != "0")
				{
					ClassBrand.Model.ecb_Modules model = this.bllModules.GetModel(this._columnId, this.modelModules.ParentModuleId);
					this.lblParentId.Text = model.ModuleName;
					this.hidParentModuleId.Value = this.modelModules.ParentModuleId;
				}
				else
				{
					this._className = "hide";
				}
				this.txtModuleDescripion.Text = this.modelModules.ModuleDescripion;
				this.hidModuleId.Value = this.modelModules.ModuleId;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00009194 File Offset: 0x00007394
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = this.txtModuleName.Text;
			string text2 = this.txtModuleUrl.Text;
			string value = this.hidParentModuleId.Value;
			string text3 = this.txtModuleDescripion.Text;
			DateTime now = DateTime.Now;
			Guid lastEditBy = new Guid(base.UserId);
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.modelModules = this.bllModules.GetModel(this._columnId, this.hidModuleId.Value);
			}
			else
			{
				string maxModuleId = this.bllModules.GetMaxModuleId(this._columnId, value);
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
				else if (text4.Length > 2)
				{
					return;
				}
				string modulePath = text4;
				if (!value.Equals("0"))
				{
					text4 = value + text4;
					ClassBrand.Model.ecb_Modules model = this.bllModules.GetModel(this._columnId, value);
					modulePath = model.ModulePath + "|" + text4;
				}
				this.modelModules.ModuleId = text4;
				this.modelModules.ModulePath = modulePath;
				this.modelModules.ModuleDepth = new int?(text4.Length / 2);
			}
			this.modelModules.ModuleName = text;
			this.modelModules.ParentModuleId = value;
			this.modelModules.LastEditDate = new DateTime?(now);
			this.modelModules.LastEditBy = lastEditBy;
			this.modelModules.ColumnId = this._columnId;
			this.modelModules.ModuleUrl = null;
			this.modelModules.InterfaceUrl = null;
			if (value == "0")
			{
				this.modelModules.ModuleType = new int?(0);
				this.modelModules.ModuleUrl = text2;
			}
			else
			{
				this.modelModules.ModuleType = new int?(1);
				this.modelModules.InterfaceName = this.txtNamespace.Text;
				this.modelModules.InterfaceUrl = text2;
			}
			this.modelModules.ModuleDescripion = text3;
			if (!string.IsNullOrEmpty(this.hidModuleId.Value))
			{
				this.bllModules.Update(this.modelModules);
			}
			else
			{
				this.bllModules.Add(this.modelModules);
			}
			MessageBox.ResponseScript(this, "CloseColorbox();");
		}

		// Token: 0x040000D9 RID: 217
		private ClassBrand.Model.ecb_Modules modelModules = new ClassBrand.Model.ecb_Modules();

		// Token: 0x040000DA RID: 218
		private ClassBrand.BLL.ecb_Modules bllModules = new ClassBrand.BLL.ecb_Modules();

		// Token: 0x040000DB RID: 219
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040000DC RID: 220
		public string _className = "show";

		// Token: 0x040000DD RID: 221
		private int _columnId;

		// Token: 0x040000DE RID: 222
		protected HtmlForm form1;

		// Token: 0x040000DF RID: 223
		protected Label lblParentId;

		// Token: 0x040000E0 RID: 224
		protected HiddenField hidParentModuleId;

		// Token: 0x040000E1 RID: 225
		protected Label lblName;

		// Token: 0x040000E2 RID: 226
		protected TextBox txtModuleName;

		// Token: 0x040000E3 RID: 227
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000E4 RID: 228
		protected HtmlTableRow trNamespance;

		// Token: 0x040000E5 RID: 229
		protected Label Label1;

		// Token: 0x040000E6 RID: 230
		protected TextBox txtNamespace;

		// Token: 0x040000E7 RID: 231
		protected CustomValidator CustomValidator1;

		// Token: 0x040000E8 RID: 232
		protected Label lblUrl;

		// Token: 0x040000E9 RID: 233
		protected TextBox txtModuleUrl;

		// Token: 0x040000EA RID: 234
		protected CustomValidator CustomValidator2;

		// Token: 0x040000EB RID: 235
		protected TextBox txtModuleDescripion;

		// Token: 0x040000EC RID: 236
		protected Button btnSubmit;

		// Token: 0x040000ED RID: 237
		protected HiddenField hidModuleId;
	}
}
