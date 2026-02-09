using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200001D RID: 29
	public class wpsl_goods_brand_edit : AdminCommonJC
	{
		// Token: 0x060000DD RID: 221 RVA: 0x0001523C File Offset: 0x0001343C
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

		// Token: 0x060000DE RID: 222 RVA: 0x000152A0 File Offset: 0x000134A0
		private void ShowPandent()
		{
			DataSet list = this.bll_BrandInfo.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "'");
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "BrandName";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.model_BraneInfo = this.bll_BrandInfo.GetModel(this.Id);
				string selectedValue = base.Request.QueryString["Id"].ToString();
				if (this.model_BraneInfo != null)
				{
					if (string.IsNullOrEmpty(base.Request.QueryString["type"]))
					{
						this.txtName.Text = StringHelper.ToHtml(this.model_BraneInfo.BrandName);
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

		// Token: 0x060000DF RID: 223 RVA: 0x000153F8 File Offset: 0x000135F8
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string text = StringHelper.ToText(this.txtName.Text.Trim());
			if (!string.IsNullOrEmpty(base.Request.QueryString["type"]))
			{
				if (this.Id != 0)
				{
					this.model_BraneInfo = new WPSL.Model.wpsl_goods_brand();
					this.model_BraneInfo.BrandName = text;
					this.model_BraneInfo.ParentId = new int?(Convert.ToInt32(base.Request.QueryString["Id"]));
					this.model_BraneInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_BraneInfo.ColumnPath = base.modelAreaUser.ColumnPath;
					if (!this.bll_BrandInfo.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
					{
						if (this.bll_BrandInfo.Add(this.model_BraneInfo))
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
				this.model_BraneInfo.BrandName = text;
				this.model_BraneInfo.ParentId = new int?(0);
				this.model_BraneInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_BraneInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				if (!this.bll_BrandInfo.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
				{
					if (this.bll_BrandInfo.Add(this.model_BraneInfo))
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
				this.model_BraneInfo = this.bll_BrandInfo.GetModel(this.Id);
				this.model_BraneInfo.BrandName = text;
				if (!this.bll_BrandInfo.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id))
				{
					if (this.bll_BrandInfo.Update(this.model_BraneInfo))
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

		// Token: 0x0400011E RID: 286
		private WPSL.Model.wpsl_goods_brand model_BraneInfo = new WPSL.Model.wpsl_goods_brand();

		// Token: 0x0400011F RID: 287
		private WPSL.BLL.wpsl_goods_brand bll_BrandInfo = new WPSL.BLL.wpsl_goods_brand();

		// Token: 0x04000120 RID: 288
		private int Id = 0;

		// Token: 0x04000121 RID: 289
		protected HtmlForm form1;

		// Token: 0x04000122 RID: 290
		protected DropDownList ddlParent;

		// Token: 0x04000123 RID: 291
		protected TextBox txtName;

		// Token: 0x04000124 RID: 292
		protected Button btnsubmit;

		// Token: 0x04000125 RID: 293
		protected Button btncancel;
	}
}
