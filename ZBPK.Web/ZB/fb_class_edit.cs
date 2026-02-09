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
	// Token: 0x02000011 RID: 17
	public class fb_class_edit : AdminCommonJC
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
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

		// Token: 0x06000075 RID: 117 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		public void BindGrade()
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
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
			if (this.select_config_id != Guid.Empty)
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
				if (model != null)
				{
					this.ddlGrade.SelectedValue = model.GradeId.ToString();
					this.ddlGrade.Enabled = false;
					YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
					if (model2 != null)
					{
						this.txtClassName.Text = this.bll_Class.GetClassName(model2.GradeCode, model2.GradeName, this.bll_Class.GetRecordCount("GradeId='" + model.GradeId + "'") + 1);
					}
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000EDD4 File Offset: 0x0000CFD4
		public void Show()
		{
			this.model_Class = this.bll_Class.GetModel(this.ID);
			if (this.model_Class != null)
			{
				this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(this.model_Class.ColumnId);
				if (this.Model_BM_Areas != null)
				{
					this.txtSchool.Text = this.Model_BM_Areas.AreaName;
				}
				this.ddlGrade.SelectedValue = this.model_Class.GradeId.ToString();
				this.txtClassName.Text = this.model_Class.ClassName;
			}
			this.ddlGrade.Enabled = false;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000EE98 File Offset: 0x0000D098
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_Class.Exists(this.ID, new Guid(this.ddlGrade.SelectedValue), this.txtClassName.Text.Trim()))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('当前年级已存在该班级！');</script>");
			}
			else if (this.ID != Guid.Empty)
			{
				this.model_Class = this.bll_Class.GetModel(this.ID);
				this.model_Class.ClassName = this.txtClassName.Text.Trim();
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					this.model_Class.TermId = jc_TermInfos.ID;
				}
				this.model_Class.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.model_Class.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Class.ColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bll_Class.Update(this.model_Class))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑失败！');</script>");
				}
			}
			else
			{
				this.model_Class = new ZBPK.Model.fb_class();
				this.model_Class.Id = Guid.NewGuid();
				this.model_Class.ClassName = this.txtClassName.Text.Trim();
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					this.model_Class.TermId = jc_TermInfos.ID;
				}
				this.model_Class.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.model_Class.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Class.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Class.OrderId = this.bll_Class.GetRecordCount("GradeId='" + new Guid(this.ddlGrade.SelectedValue) + "'") + 1;
				if (this.bll_Class.Add(this.model_Class))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加失败！');</script>");
				}
			}
		}

		// Token: 0x040000DD RID: 221
		private new Guid ID = Guid.Empty;

		// Token: 0x040000DE RID: 222
		public Guid select_config_id = Guid.Empty;

		// Token: 0x040000DF RID: 223
		private ZBPK.Model.fb_class model_Class = new ZBPK.Model.fb_class();

		// Token: 0x040000E0 RID: 224
		private ZBPK.BLL.fb_class bll_Class = new ZBPK.BLL.fb_class();

		// Token: 0x040000E1 RID: 225
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x040000E2 RID: 226
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000E3 RID: 227
		protected HtmlForm form1;

		// Token: 0x040000E4 RID: 228
		protected TextBox txtSchool;

		// Token: 0x040000E5 RID: 229
		protected DropDownList ddlGrade;

		// Token: 0x040000E6 RID: 230
		protected TextBox txtClassName;

		// Token: 0x040000E7 RID: 231
		protected Button btnSubmit;

		// Token: 0x040000E8 RID: 232
		protected Button btnExit;
	}
}
