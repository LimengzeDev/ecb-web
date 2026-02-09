using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000029 RID: 41
	public class wpsl_goods_type_edit : AdminCommonJC
	{
		// Token: 0x0600012D RID: 301 RVA: 0x0001A5E8 File Offset: 0x000187E8
		protected void Page_Load(object sender, EventArgs e)
		{
			int.TryParse(base.Request.QueryString["parentId"], out this._parentId);
			int.TryParse(base.Request.QueryString["id"], out this._id);
			if (!base.IsPostBack)
			{
				if (this._id > 0)
				{
					this.ShowEditInfo();
				}
				else if (this._parentId > 0)
				{
					WPSL.Model.wpsl_goods_type model = this.bll_goods_type.GetModel(this._parentId);
					if (model != null)
					{
						this.trParent.Visible = true;
						this.lblParentName.Text = model.TypeName;
					}
					else
					{
						this._parentId = 0;
					}
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001A6BC File Offset: 0x000188BC
		private void ShowEditInfo()
		{
			WPSL.Model.wpsl_goods_type model = this.bll_goods_type.GetModel(this._id);
			if (model != null)
			{
				this.txtTypeName.Text = StringHelper.ToHtml(model.TypeName);
				if (model.ParentId > 0)
				{
					WPSL.Model.wpsl_goods_type model2 = this.bll_goods_type.GetModel(model.ParentId.Value);
					if (model2 != null)
					{
						this.trParent.Visible = true;
						this.lblParentName.Text = StringHelper.ToHtml(model2.TypeName);
					}
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001A770 File Offset: 0x00018970
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			WPSL.Model.wpsl_goods_type wpsl_goods_type = new WPSL.Model.wpsl_goods_type();
			string text = StringHelper.ToText(this.txtTypeName.Text.Trim().Replace("\n", "").Replace("\r", ""));
			if (text.Length > 150)
			{
				MessageBox.ResponseScript(this, "showMessage('false','物品类型名称不能超过150字！',0)");
			}
			else
			{
				bool flag;
				if (this._id > 0)
				{
					wpsl_goods_type = this.bll_goods_type.GetModel(this._id);
					if (!wpsl_goods_type.TypeName.Equals(text) && this.bll_goods_type.Exists(base.modelAreaUser.ColumnID, text))
					{
						MessageBox.ResponseScript(this, "showMessage('false','物品类型名称已存在！',0)");
						return;
					}
					wpsl_goods_type.TypeName = text;
					flag = this.bll_goods_type.Update(wpsl_goods_type);
				}
				else
				{
					if (this.bll_goods_type.Exists(base.modelAreaUser.ColumnID, text))
					{
						MessageBox.ResponseScript(this, "showMessage('false','物品类型名称已存在！',0)");
						return;
					}
					wpsl_goods_type.TypeName = text;
					wpsl_goods_type.ParentId = new int?(this._parentId);
					wpsl_goods_type.ColumnId = new int?(base.modelAreaUser.ColumnID);
					wpsl_goods_type.ColumnPath = base.modelAreaUser.ColumnPath;
					flag = (this.bll_goods_type.Add(wpsl_goods_type) > 0);
				}
				if (flag)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',2)");
				}
			}
		}

		// Token: 0x040001AB RID: 427
		private WPSL.BLL.wpsl_goods_type bll_goods_type = new WPSL.BLL.wpsl_goods_type();

		// Token: 0x040001AC RID: 428
		private int _parentId = 0;

		// Token: 0x040001AD RID: 429
		private int _id = 0;

		// Token: 0x040001AE RID: 430
		protected HtmlForm form1;

		// Token: 0x040001AF RID: 431
		protected HtmlTableRow trParent;

		// Token: 0x040001B0 RID: 432
		protected Label lblParentName;

		// Token: 0x040001B1 RID: 433
		protected TextBox txtTypeName;

		// Token: 0x040001B2 RID: 434
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001B3 RID: 435
		protected Button btnSubmit;
	}
}
