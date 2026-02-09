using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001CA RID: 458
	public class admin_dicttype_cu : Page
	{
		// Token: 0x06000D4B RID: 3403 RVA: 0x0011FE98 File Offset: 0x0011E098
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
					return;
				}
				if (!this.Page.IsPostBack)
				{
					this.ShowDictTypeInfo();
				}
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0011FF48 File Offset: 0x0011E148
		private void ShowDictTypeInfo()
		{
			this.model = this.bll.GetModel(int.Parse(this._id));
			this.txtDictTypeTitle.Text = this.model.DictTypeTitle;
			this.txtDictTypeNo.Text = this.model.DictTypeNo;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0011FFA0 File Offset: 0x0011E1A0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = "";
			if (this.txtDictTypeTitle.Text == "")
			{
				text += "字典类型名称不能为空！\\n";
			}
			if (this._act.Equals("add") && this.bll.GetListCount("dictTypeTitle='" + this.txtDictTypeTitle.Text.Trim() + "'") > 0)
			{
				text += "字典类型名称已经存在！\\n";
			}
			if (text != "")
			{
				MessageBox.Show(this, text);
				return;
			}
			string text2 = this.txtDictTypeTitle.Text;
			this.model.DictTypeTitle = text2;
			this.model.DictTypeNo = this.txtDictTypeNo.Text;
			if (this._act.Equals("add"))
			{
				this.bll.Add(this.model);
			}
			else
			{
				this.model.DictTypeId = int.Parse(this._id);
				this.bll.Update(this.model);
			}
			base.Response.Redirect("admin_dicttype.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001C84 RID: 7300
		private string _act;

		// Token: 0x04001C85 RID: 7301
		private string _id;

		// Token: 0x04001C86 RID: 7302
		private YunEdu.Model.Site_DictType model = new YunEdu.Model.Site_DictType();

		// Token: 0x04001C87 RID: 7303
		private YunEdu.BLL.Site_DictType bll = new YunEdu.BLL.Site_DictType();

		// Token: 0x04001C88 RID: 7304
		protected TextBox txtDictTypeTitle;

		// Token: 0x04001C89 RID: 7305
		protected TextBox txtDictTypeNo;

		// Token: 0x04001C8A RID: 7306
		protected Button btnAdd;
	}
}
