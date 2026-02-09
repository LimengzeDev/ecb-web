using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000016 RID: 22
	public class ecb_news_category_edit : AdminCommonJC
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00009518 File Offset: 0x00007718
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Id = int.Parse(base.Request.QueryString["Id"].ToString());
			}
			if (!base.IsPostBack)
			{
				this.ShowPandent();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000957C File Offset: 0x0000777C
		private void ShowPandent()
		{
			DataSet list = this.bll_news_category.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "'");
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "Name";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.model_news_category = this.bll_news_category.GetModel(this.Id);
				string selectedValue = base.Request.QueryString["Id"].ToString();
				if (this.model_news_category != null)
				{
					if (string.IsNullOrEmpty(base.Request.QueryString["type"]))
					{
						this.txtName.Text = StringHelper.ToHtml(this.model_news_category.Name);
						this.ddlParent.SelectedValue = this.model_news_category.ParentId.ToString();
					}
					else
					{
						this.ddlParent.SelectedValue = selectedValue;
					}
				}
			}
			this.ddlParent.Enabled = false;
			this.ddlParent.Items.Insert(0, new ListItem("==顶级==", "0"));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000096F8 File Offset: 0x000078F8
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string text = StringHelper.ToText(this.txtName.Text.Trim());
			if (!string.IsNullOrEmpty(base.Request.QueryString["type"]))
			{
				if (this.Id != 0)
				{
					this.model_news_category = new ClassBrand.Model.ecb_news_category();
					this.model_news_category.Name = text;
					this.model_news_category.ParentId = new int?(Convert.ToInt32(base.Request.QueryString["Id"]));
					this.model_news_category.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_news_category.ColumnPath = base.modelAreaUser.ColumnPath;
					if (!this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
					{
						if (this.bll_news_category.Add(this.model_news_category))
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',2)");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败," + text + "已存在！',0)");
					}
				}
			}
			else if (this.Id == 0)
			{
				this.model_news_category.Name = text;
				this.model_news_category.ParentId = new int?(0);
				this.model_news_category.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_news_category.ColumnPath = base.modelAreaUser.ColumnPath;
				if (!this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
				{
					if (this.bll_news_category.Add(this.model_news_category))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',2)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败," + text + "已存在！',0)");
				}
			}
			else
			{
				this.model_news_category = this.bll_news_category.GetModel(this.Id);
				this.model_news_category.Name = text;
				if (!this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
				{
					if (this.bll_news_category.Update(this.model_news_category))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',2)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败," + text + "已存在！',0)");
				}
			}
		}

		// Token: 0x040000F4 RID: 244
		private ClassBrand.Model.ecb_news_category model_news_category = new ClassBrand.Model.ecb_news_category();

		// Token: 0x040000F5 RID: 245
		private ClassBrand.BLL.ecb_news_category bll_news_category = new ClassBrand.BLL.ecb_news_category();

		// Token: 0x040000F6 RID: 246
		private int Id = 0;

		// Token: 0x040000F7 RID: 247
		protected HtmlForm form1;

		// Token: 0x040000F8 RID: 248
		protected DropDownList ddlParent;

		// Token: 0x040000F9 RID: 249
		protected TextBox txtName;

		// Token: 0x040000FA RID: 250
		protected Button btnsubmit;

		// Token: 0x040000FB RID: 251
		protected Button btncancel;
	}
}
