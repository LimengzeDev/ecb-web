using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000015 RID: 21
	public class pk_place_edit : AdminCommonJC
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00011564 File Offset: 0x0000F764
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.BindCode();
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
				else
				{
					this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(base.modelAreaUser.ColumnID);
					if (this.Model_BM_Areas != null)
					{
						this.txtSchool.Text = this.Model_BM_Areas.AreaName;
					}
				}
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0001162C File Offset: 0x0000F82C
		public void BindCode()
		{
			DataTable dataSource = new ZBPK.BLL.pk_place_category().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			this.ddlType.DataSource = dataSource;
			this.ddlType.DataValueField = "CategoryCode";
			this.ddlType.DataTextField = "CategoryName";
			this.ddlType.DataBind();
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000116CC File Offset: 0x0000F8CC
		public void Show()
		{
			this.model_Place = this.bll_Place.GetModel(this.ID);
			if (this.model_Place != null)
			{
				this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(this.model_Place.ColumnId);
				if (this.Model_BM_Areas != null)
				{
					this.txtSchool.Text = this.Model_BM_Areas.AreaName;
				}
				this.ddlType.SelectedValue = this.model_Place.CategoryCode;
				this.txtNo.Text = this.model_Place.No;
				this.txtName.Text = this.model_Place.Name;
				this.txtShortName.Text = this.model_Place.ShortName;
				this.txtLocation.Text = this.model_Place.Location;
				this.txtMaxNum.Text = this.model_Place.MaxNum.ToString();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000117D8 File Offset: 0x0000F9D8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_Place.Exists(this.ID, this.txtNo.Text, base.modelAreaUser.ColumnID))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该学校已经存在“" + this.txtNo.Text + "”这编号！');</script>");
			}
			else if (this.ID != Guid.Empty)
			{
				this.model_Place = this.bll_Place.GetModel(this.ID);
				if (this.model_Place != null)
				{
					this.model_Place.CategoryCode = this.ddlType.SelectedValue;
					this.model_Place.No = this.txtNo.Text;
					this.model_Place.Name = this.txtName.Text;
					this.model_Place.ShortName = this.txtShortName.Text;
					this.model_Place.Location = this.txtLocation.Text;
					this.model_Place.MaxNum = Convert.ToInt32(this.txtMaxNum.Text);
					this.model_Place.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Place.ColumnPath = base.modelAreaUser.ColumnPath;
					if (this.bll_Place.Update(this.model_Place))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑成功！',{time: 1500}, function(){ColseWindow();}); </script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑失败！');</script>");
					}
				}
			}
			else
			{
				this.model_Place = new ZBPK.Model.pk_place();
				this.model_Place.CategoryCode = this.ddlType.SelectedValue;
				this.model_Place.No = this.txtNo.Text;
				this.model_Place.Name = this.txtName.Text;
				this.model_Place.ShortName = this.txtShortName.Text;
				this.model_Place.Location = this.txtLocation.Text;
				this.model_Place.MaxNum = Convert.ToInt32(this.txtMaxNum.Text);
				this.model_Place.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Place.ColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bll_Place.Add(this.model_Place))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加失败！');</script>");
				}
			}
		}

		// Token: 0x04000119 RID: 281
		private ZBPK.Model.pk_place model_Place = new ZBPK.Model.pk_place();

		// Token: 0x0400011A RID: 282
		private ZBPK.BLL.pk_place bll_Place = new ZBPK.BLL.pk_place();

		// Token: 0x0400011B RID: 283
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x0400011C RID: 284
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400011D RID: 285
		public new Guid ID = Guid.Empty;

		// Token: 0x0400011E RID: 286
		protected HtmlForm form1;

		// Token: 0x0400011F RID: 287
		protected TextBox txtSchool;

		// Token: 0x04000120 RID: 288
		protected DropDownList ddlType;

		// Token: 0x04000121 RID: 289
		protected TextBox txtNo;

		// Token: 0x04000122 RID: 290
		protected TextBox txtName;

		// Token: 0x04000123 RID: 291
		protected TextBox txtShortName;

		// Token: 0x04000124 RID: 292
		protected TextBox txtLocation;

		// Token: 0x04000125 RID: 293
		protected TextBox txtMaxNum;

		// Token: 0x04000126 RID: 294
		protected Button btnSubmit;

		// Token: 0x04000127 RID: 295
		protected Button btnExit;
	}
}
