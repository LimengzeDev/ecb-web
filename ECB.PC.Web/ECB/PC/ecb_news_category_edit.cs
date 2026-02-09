using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000038 RID: 56
	public class ecb_news_category_edit : AdminCommonJC
	{
		// Token: 0x06000144 RID: 324 RVA: 0x00018760 File Offset: 0x00016960
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				this.Id = int.Parse(base.Request.QueryString["Id"].ToString());
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.ShowPandent();
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000187CC File Offset: 0x000169CC
		private void ShowPandent()
		{
			DataSet list = this.bll_news_category.GetList(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "Name";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				this.model_news_category = this.bll_news_category.GetModel(this.Id);
				string selectedValue = base.Request.QueryString["Id"].ToString();
				bool flag2 = this.model_news_category != null;
				if (flag2)
				{
					bool flag3 = string.IsNullOrEmpty(base.Request.QueryString["type"]);
					if (flag3)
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

		// Token: 0x06000146 RID: 326 RVA: 0x00018950 File Offset: 0x00016B50
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string text = StringHelper.ToText(this.txtName.Text.Trim());
			text = StringHelper.FilterIllegalWords(text);
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["type"]);
			if (flag)
			{
				bool flag2 = this.Id != 0;
				if (flag2)
				{
					this.model_news_category = new ECB.PC.Model.ecb_news_category();
					this.model_news_category.Name = text;
					this.model_news_category.ParentId = new int?(Convert.ToInt32(base.Request.QueryString["Id"]));
					this.model_news_category.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_news_category.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag3 = !this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag3)
					{
						bool flag4 = this.bll_news_category.Add(this.model_news_category);
						if (flag4)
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
			else
			{
				bool flag5 = this.Id == 0;
				if (flag5)
				{
					this.model_news_category.Name = text;
					this.model_news_category.ParentId = new int?(0);
					this.model_news_category.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_news_category.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag6 = !this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag6)
					{
						bool flag7 = this.bll_news_category.Add(this.model_news_category);
						if (flag7)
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
					bool flag8 = !this.bll_news_category.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag8)
					{
						bool flag9 = this.bll_news_category.Update(this.model_news_category);
						if (flag9)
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
		}

		// Token: 0x040002FD RID: 765
		private ECB.PC.Model.ecb_news_category model_news_category = new ECB.PC.Model.ecb_news_category();

		// Token: 0x040002FE RID: 766
		private ECB.PC.BLL.ecb_news_category bll_news_category = new ECB.PC.BLL.ecb_news_category();

		// Token: 0x040002FF RID: 767
		private int Id = 0;

		// Token: 0x04000300 RID: 768
		protected HtmlForm form1;

		// Token: 0x04000301 RID: 769
		protected DropDownList ddlParent;

		// Token: 0x04000302 RID: 770
		protected TextBox txtName;

		// Token: 0x04000303 RID: 771
		protected Button btnsubmit;

		// Token: 0x04000304 RID: 772
		protected Button btncancel;
	}
}
