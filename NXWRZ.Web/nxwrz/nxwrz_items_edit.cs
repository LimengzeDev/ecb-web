using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000014 RID: 20
	public class nxwrz_items_edit : AdminCommonJC
	{
		// Token: 0x06000073 RID: 115 RVA: 0x0000D744 File Offset: 0x0000B944
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				this.Show();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000D7A4 File Offset: 0x0000B9A4
		public void Bind()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "GradeCode";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("全年级", ""));
				}
			}
			CommonEnum.DropDownList(this.ddlItemType, typeof(CommonEnum.ItemType), false);
			CommonEnum.DropDownList(this.ddlCategory, typeof(CommonEnum.Category), false);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
		public void Show()
		{
			this.model_items = this.bll_items.GetModel(this.ID);
			if (this.model_items != null)
			{
				this.ddlGrade.SelectedValue = this.model_items.GradeCode;
				this.ddlItemType.SelectedValue = this.model_items.ItemType;
				this.ddlCategory.SelectedValue = this.model_items.Category;
				this.txtOrder.Text = this.model_items.OrderId.ToString();
				this.txtDescription.Text = this.model_items.Description;
				if (this.model_items.IsSta)
				{
					this.rbtnListisSta.Items[0].Selected = true;
				}
				else
				{
					this.rbtnListisSta.Items[1].Selected = true;
				}
				this.txtDefault.Text = this.model_items.DefaultValue.ToString();
				this.txtMinValue.Text = this.model_items.MinValue.ToString();
				this.txtMaxValue.Text = this.model_items.MaxValue.ToString();
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000DA24 File Offset: 0x0000BC24
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!this.bll_items.Exists(this.txtDescription.Text.Trim(), this.ddlCategory.SelectedValue, this.ID, this.ddlGrade.SelectedValue, base.modelAreaUser.ColumnID))
			{
				if (this.ID != Guid.Empty)
				{
					this.model_items = this.bll_items.GetModel(this.ID);
					this.model_items.GradeCode = this.ddlGrade.SelectedValue;
					this.model_items.ItemType = this.ddlItemType.SelectedValue;
					this.model_items.Category = this.ddlCategory.SelectedValue;
					this.model_items.OrderId = new int?(Convert.ToInt32(this.txtOrder.Text.Trim()));
					this.model_items.DefaultValue = Convert.ToInt32(this.txtDefault.Text.Trim());
					this.model_items.Description = this.txtDescription.Text.Trim();
					this.model_items.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_items.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_items.MinValue = Convert.ToInt32(this.txtMinValue.Text);
					this.model_items.MaxValue = Convert.ToInt32(this.txtMaxValue.Text);
					if (this.rbtnListisSta.Items[0].Selected)
					{
						this.model_items.IsSta = true;
					}
					else
					{
						this.model_items.IsSta = false;
					}
					if (this.bll_items.Update(this.model_items))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');ColseWindow();</script>");
						return;
					}
				}
				else
				{
					this.model_items = new NXWRZ.Model.nxwrz_items();
					this.model_items.GradeCode = this.ddlGrade.SelectedValue;
					this.model_items.ItemType = this.ddlItemType.SelectedValue;
					this.model_items.Category = this.ddlCategory.SelectedValue;
					this.model_items.OrderId = new int?(Convert.ToInt32(this.txtOrder.Text.Trim()));
					this.model_items.DefaultValue = Convert.ToInt32(this.txtDefault.Text.Trim());
					this.model_items.Description = this.txtDescription.Text.Trim();
					this.model_items.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_items.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_items.MinValue = Convert.ToInt32(this.txtMinValue.Text);
					this.model_items.MaxValue = Convert.ToInt32(this.txtMaxValue.Text);
					if (this.rbtnListisSta.Items[0].Selected)
					{
						this.model_items.IsSta = true;
					}
					else
					{
						this.model_items.IsSta = false;
					}
					if (this.bll_items.Add(this.model_items))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
						return;
					}
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('项目存在重名！请更改');</script>");
			}
		}

		// Token: 0x040000C4 RID: 196
		private NXWRZ.Model.nxwrz_items model_items = new NXWRZ.Model.nxwrz_items();

		// Token: 0x040000C5 RID: 197
		private NXWRZ.BLL.nxwrz_items bll_items = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x040000C6 RID: 198
		public new Guid ID = Guid.Empty;

		// Token: 0x040000C7 RID: 199
		protected HtmlForm form1;

		// Token: 0x040000C8 RID: 200
		protected DropDownList ddlGrade;

		// Token: 0x040000C9 RID: 201
		protected DropDownList ddlItemType;

		// Token: 0x040000CA RID: 202
		protected DropDownList ddlCategory;

		// Token: 0x040000CB RID: 203
		protected RadioButtonList rbtnListisSta;

		// Token: 0x040000CC RID: 204
		protected TextBox txtMinValue;

		// Token: 0x040000CD RID: 205
		protected TextBox txtMaxValue;

		// Token: 0x040000CE RID: 206
		protected TextBox txtOrder;

		// Token: 0x040000CF RID: 207
		protected TextBox txtDescription;

		// Token: 0x040000D0 RID: 208
		protected TextBox txtDefault;

		// Token: 0x040000D1 RID: 209
		protected Button btnSubmit;

		// Token: 0x040000D2 RID: 210
		protected Button btnExit;
	}
}
