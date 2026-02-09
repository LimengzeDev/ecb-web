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
	// Token: 0x0200001D RID: 29
	public class ecb_place_edit : AdminCommonJC
	{
		// Token: 0x060000BD RID: 189 RVA: 0x0000BA08 File Offset: 0x00009C08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Code = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.Code))
				{
					this.showEdit();
				}
				this.bindDrop();
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000BA80 File Offset: 0x00009C80
		private void showEdit()
		{
			this.model_place = this.bll_place.GetModel(this.Code);
			if (this.model_place != null)
			{
				this.txtPlaceNo.Text = this.model_place.Code;
				this.txtName.Text = this.model_place.Name;
				this.txtShortName.Text = this.model_place.ShortName;
				this.txtLocation.Text = this.model_place.Location;
				this.txtMaxNum.Text = this.model_place.MaxNum.ToString();
				this.dropType.SelectedValue = this.model_place.CategoryCode;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000BB50 File Offset: 0x00009D50
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.Code))
			{
				this.model_place = this.bll_place.GetModel(this.Code);
				if (this.model_place != null)
				{
					this.model_place.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_place.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_place.Code = this.txtPlaceNo.Text.Trim();
					this.model_place.Name = this.txtName.Text.Trim();
					this.model_place.ShortName = this.txtShortName.Text.Trim();
					this.model_place.CategoryCode = this.dropType.SelectedValue;
					this.model_place.Location = this.txtLocation.Text.Trim();
					this.model_place.MaxNum = new int?(int.Parse(this.txtMaxNum.Text.Trim()));
					if (this.bll_place.Update(this.model_place))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
			else
			{
				this.model_place = new ClassBrand.Model.ecb_place();
				this.model_place.Id = Guid.NewGuid();
				this.model_place.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_place.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_place.Code = this.txtPlaceNo.Text.Trim();
				this.model_place.Name = this.txtName.Text.Trim();
				this.model_place.ShortName = this.txtShortName.Text.Trim();
				this.model_place.Location = this.txtLocation.Text.Trim();
				this.model_place.CategoryCode = this.dropType.SelectedValue;
				this.model_place.MaxNum = new int?(int.Parse(this.txtMaxNum.Text.Trim()));
				if (this.bll_place.Add(this.model_place))
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000BDEC File Offset: 0x00009FEC
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x04000146 RID: 326
		private ClassBrand.Model.ecb_place model_place = new ClassBrand.Model.ecb_place();

		// Token: 0x04000147 RID: 327
		private ClassBrand.BLL.ecb_place bll_place = new ClassBrand.BLL.ecb_place();

		// Token: 0x04000148 RID: 328
		private ClassBrand.Model.ecb_place_category model_place_category = new ClassBrand.Model.ecb_place_category();

		// Token: 0x04000149 RID: 329
		private ClassBrand.BLL.ecb_place_category bll_place_category = new ClassBrand.BLL.ecb_place_category();

		// Token: 0x0400014A RID: 330
		private string Code = "";

		// Token: 0x0400014B RID: 331
		protected HtmlForm form1;

		// Token: 0x0400014C RID: 332
		protected TextBox txtPlaceNo;

		// Token: 0x0400014D RID: 333
		protected TextBox txtName;

		// Token: 0x0400014E RID: 334
		protected TextBox txtShortName;

		// Token: 0x0400014F RID: 335
		protected TextBox txtLocation;

		// Token: 0x04000150 RID: 336
		protected DropDownList dropType;

		// Token: 0x04000151 RID: 337
		protected TextBox txtMaxNum;

		// Token: 0x04000152 RID: 338
		protected Button btnsubmit;

		// Token: 0x04000153 RID: 339
		protected Button btncancel;
	}
}
