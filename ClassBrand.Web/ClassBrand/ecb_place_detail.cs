using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200001C RID: 28
	public class ecb_place_detail : Page
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000B7FC File Offset: 0x000099FC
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
					this.show();
				}
				this.bindDrop();
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000B874 File Offset: 0x00009A74
		private void show()
		{
			this.model_place = this.bll_place.GetModel(this.Code);
			if (this.model_place != null)
			{
				this.lblCode.Text = this.model_place.Code;
				this.lblName.Text = this.model_place.Name;
				this.lblShortName.Text = this.model_place.ShortName;
				this.lblLocation.Text = this.model_place.Location;
				this.lblMaxNum.Text = this.model_place.MaxNum.ToString();
				this.dropType.SelectedValue = this.model_place.CategoryCode;
				this.dropType.Enabled = false;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000B950 File Offset: 0x00009B50
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0400013B RID: 315
		private ClassBrand.Model.ecb_place model_place = new ClassBrand.Model.ecb_place();

		// Token: 0x0400013C RID: 316
		private ClassBrand.BLL.ecb_place bll_place = new ClassBrand.BLL.ecb_place();

		// Token: 0x0400013D RID: 317
		private ClassBrand.BLL.ecb_place_category bll_place_category = new ClassBrand.BLL.ecb_place_category();

		// Token: 0x0400013E RID: 318
		private string Code = "";

		// Token: 0x0400013F RID: 319
		protected HtmlForm form1;

		// Token: 0x04000140 RID: 320
		protected Label lblCode;

		// Token: 0x04000141 RID: 321
		protected Label lblName;

		// Token: 0x04000142 RID: 322
		protected Label lblShortName;

		// Token: 0x04000143 RID: 323
		protected Label lblLocation;

		// Token: 0x04000144 RID: 324
		protected DropDownList dropType;

		// Token: 0x04000145 RID: 325
		protected Label lblMaxNum;
	}
}
