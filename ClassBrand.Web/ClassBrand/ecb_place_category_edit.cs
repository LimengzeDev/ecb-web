using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200001A RID: 26
	public class ecb_place_category_edit : AdminCommonJC
	{
		// Token: 0x060000AC RID: 172 RVA: 0x0000B0F8 File Offset: 0x000092F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Id = Guid.Parse(base.Request.QueryString["Id"]);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000B158 File Offset: 0x00009358
		public void Show()
		{
			this.model = this.bll.GetModel(this.Id);
			if (this.model != null)
			{
				this.txtCategoryName.Text = this.model.CategoryName;
				this.txtCategoryCode.Text = this.model.CategoryCode;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000B1BC File Offset: 0x000093BC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model = this.bll.GetModel(this.Id);
				this.model.CategoryName = this.txtCategoryName.Text.Trim();
				this.model.CategoryCode = this.txtCategoryCode.Text.Trim();
				if (this.bll.GetRecordCount(string.Concat(new object[]
				{
					"Id!='",
					this.Id,
					"' and CategoryName='",
					this.txtCategoryName.Text.Trim(),
					"'"
				})) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryName.Text.Trim() + "已存在！');</script>");
				}
				else if (this.bll.GetRecordCount(string.Concat(new object[]
				{
					"Id!='",
					this.Id,
					"' and CategoryCode='",
					this.txtCategoryCode.Text.Trim(),
					"'"
				})) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryCode.Text.Trim() + "已存在！');</script>");
				}
				else if (this.bll.Update(this.model))
				{
					MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
				}
			}
			else
			{
				this.model = new ClassBrand.Model.ecb_place_category();
				this.model.Id = Guid.NewGuid();
				this.model.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model.CategoryName = this.txtCategoryName.Text.Trim();
				this.model.CategoryCode = this.txtCategoryCode.Text.Trim();
				if (this.bll.GetRecordCount("CategoryName='" + this.txtCategoryName.Text.Trim() + "'") == 0)
				{
					if (this.bll.GetRecordCount("CategoryCode='" + this.txtCategoryCode.Text.Trim() + "'") == 0)
					{
						if (this.bll.Add(this.model))
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryCode.Text.Trim() + "已存在！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryName.Text.Trim() + "已存在！');</script>");
				}
			}
		}

		// Token: 0x04000128 RID: 296
		private ClassBrand.Model.ecb_place_category model = new ClassBrand.Model.ecb_place_category();

		// Token: 0x04000129 RID: 297
		private ClassBrand.BLL.ecb_place_category bll = new ClassBrand.BLL.ecb_place_category();

		// Token: 0x0400012A RID: 298
		private Guid Id = Guid.Empty;

		// Token: 0x0400012B RID: 299
		protected HtmlForm form1;

		// Token: 0x0400012C RID: 300
		protected TextBox txtCategoryName;

		// Token: 0x0400012D RID: 301
		protected TextBox txtCategoryCode;

		// Token: 0x0400012E RID: 302
		protected Button btnSubmit;

		// Token: 0x0400012F RID: 303
		protected Button btncancel;
	}
}
