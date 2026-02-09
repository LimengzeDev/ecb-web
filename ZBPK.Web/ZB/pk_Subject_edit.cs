using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000019 RID: 25
	public class pk_Subject_edit : AdminCommonJC
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00015F5C File Offset: 0x0001415C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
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

		// Token: 0x060000AF RID: 175 RVA: 0x0001601C File Offset: 0x0001421C
		public void Show()
		{
			this.model_Subject = this.bll_Subject.GetModel(this.ID);
			if (this.model_Subject != null)
			{
				this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(this.model_Subject.ColumnId);
				if (this.Model_BM_Areas != null)
				{
					this.txtSchool.Text = this.Model_BM_Areas.AreaName;
				}
				this.txtNo.Text = this.model_Subject.SubjectCode;
				this.txtName.Text = this.model_Subject.SubjectName;
				this.txtOrder.Text = this.model_Subject.OrderId.ToString();
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000160E4 File Offset: 0x000142E4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_Subject.Exists(this.ID, this.txtNo.Text, this.txtName.Text, base.modelAreaUser.ColumnID))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", string.Concat(new string[]
				{
					"<script>layer.msg('该学校已经存在“",
					this.txtNo.Text,
					"”这编号 或者 存在“",
					this.txtName.Text,
					"”这名称！');</script>"
				}));
			}
			else if (this.ID != Guid.Empty)
			{
				this.model_Subject = this.bll_Subject.GetModel(this.ID);
				if (this.model_Subject != null)
				{
					this.model_Subject.SubjectCode = this.txtNo.Text;
					this.model_Subject.SubjectName = this.txtName.Text;
					this.model_Subject.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Subject.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject.OrderId = Convert.ToInt32(this.txtOrder.Text.Trim());
					if (this.bll_Subject.Update(this.model_Subject))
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
				this.model_Subject = new ZBPK.Model.pk_subjects();
				this.model_Subject.SubjectCode = this.txtNo.Text;
				this.model_Subject.SubjectName = this.txtName.Text;
				this.model_Subject.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Subject.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Subject.OrderId = Convert.ToInt32(this.txtOrder.Text.Trim());
				if (this.bll_Subject.Add(this.model_Subject))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加失败！');</script>");
				}
			}
		}

		// Token: 0x04000170 RID: 368
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x04000171 RID: 369
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x04000172 RID: 370
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000173 RID: 371
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000174 RID: 372
		public new Guid ID = Guid.Empty;

		// Token: 0x04000175 RID: 373
		protected HtmlForm form1;

		// Token: 0x04000176 RID: 374
		protected TextBox txtSchool;

		// Token: 0x04000177 RID: 375
		protected TextBox txtNo;

		// Token: 0x04000178 RID: 376
		protected TextBox txtName;

		// Token: 0x04000179 RID: 377
		protected TextBox txtOrder;

		// Token: 0x0400017A RID: 378
		protected Button btnSubmit;

		// Token: 0x0400017B RID: 379
		protected Button btnExit;
	}
}
