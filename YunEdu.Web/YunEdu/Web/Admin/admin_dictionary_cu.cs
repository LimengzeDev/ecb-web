using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001C8 RID: 456
	public class admin_dictionary_cu : Page
	{
		// Token: 0x06000D43 RID: 3395 RVA: 0x0011F9FC File Offset: 0x0011DBFC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this._id = base.Request.QueryString["id"].ToString();
			}
			else
			{
				this._id = "0";
			}
			if (base.Request.QueryString["act"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				if (this._act.Equals("add"))
				{
					if (!this.Page.IsPostBack)
					{
						this.bllDictType.BindDropdownList(this.ddlDictTypeId, "", false);
						return;
					}
				}
				else if (!this.Page.IsPostBack)
				{
					base.Request.UrlReferrer != null;
					this.model = this.bll.GetModel(int.Parse(this._id));
					this.txtDictText.Text = this.model.DictText;
					this.txtDictValue.Text = this.model.DictValue.ToString();
					this.bllDictType.BindDropdownList(this.ddlDictTypeId, this.model.DictTypeId.ToString(), false);
				}
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0011FB58 File Offset: 0x0011DD58
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = "";
			if (this._act.Equals("add") && this.bll.GetListCount(string.Concat(new string[]
			{
				"DictTypeId=",
				this.ddlDictTypeId.SelectedValue,
				" and DictionaryId<>",
				this._id,
				" and  DictValue='",
				this.txtDictValue.Text,
				"'"
			})) > 0)
			{
				text += "字典类型和名称已经存在！\\n";
			}
			if (text != "")
			{
				MessageBox.Show(this, text);
				return;
			}
			this.model.DictionaryId = int.Parse(this._id);
			this.model.DictTypeId = int.Parse(this.ddlDictTypeId.SelectedValue);
			this.model.DictText = this.txtDictText.Text;
			this.model.DictValue = this.txtDictValue.Text;
			if (this._act.Equals("edit"))
			{
				this.bll.Update(this.model);
			}
			else
			{
				this.bll.Add(this.model);
			}
			base.Response.Redirect("admin_dictionary.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001C77 RID: 7287
		private YunEdu.BLL.Site_Dictionary bll = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001C78 RID: 7288
		private YunEdu.Model.Site_Dictionary model = new YunEdu.Model.Site_Dictionary();

		// Token: 0x04001C79 RID: 7289
		private YunEdu.BLL.Site_DictType bllDictType = new YunEdu.BLL.Site_DictType();

		// Token: 0x04001C7A RID: 7290
		private string _act;

		// Token: 0x04001C7B RID: 7291
		private string _id;

		// Token: 0x04001C7C RID: 7292
		protected DropDownList ddlDictTypeId;

		// Token: 0x04001C7D RID: 7293
		protected TextBox txtDictText;

		// Token: 0x04001C7E RID: 7294
		protected TextBox txtDictValue;

		// Token: 0x04001C7F RID: 7295
		protected Button btnAdd;
	}
}
