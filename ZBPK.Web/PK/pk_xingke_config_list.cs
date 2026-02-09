using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Common;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x02000007 RID: 7
	public class pk_xingke_config_list : AdminCommonJC
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000062E4 File Offset: 0x000044E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GradeBind();
				this.initData();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000630C File Offset: 0x0000450C
		private void initData()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos == null)
			{
				throw new Exception("学校未设置当前学期");
			}
			this.gvDate.DataSource = this.bllSubjec_config.GetXingkeSubject_config(jc_TermInfos.ID, this.ddlGrade.SelectedValue);
			this.gvDate.DataBind();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00006380 File Offset: 0x00004580
		private void GradeBind()
		{
			this.ddlGrade.DataSource = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "GradeCode";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", ""));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00006408 File Offset: 0x00004608
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				this.initData();
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00006434 File Offset: 0x00004634
		protected void btnDel_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				ZBPK.Model.pk_subject_config model = this.bllSubjec_config.GetModel(new Guid(e.CommandArgument.ToString()));
				if (model != null)
				{
					this.bllXingke_config.Delete(model.ConfigId);
					this.bllSubjec_config.Delete(model.Id);
				}
			}
			this.initData();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000064AC File Offset: 0x000046AC
		private string GetCategoryName(string _categoryVal)
		{
			string result;
			try
			{
				CommonEnum.Category category = (CommonEnum.Category)Enum.Parse(typeof(CommonEnum.Category), _categoryVal);
				result = EnumDescription.GetDescription(category);
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000064FC File Offset: 0x000046FC
		protected void gvDate_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				e.Row.Cells[1].Text = this.GetCategoryName(dataRowView["Category"].ToString());
				if (e.Row.RowIndex == dataRowView.DataView.Count - 1)
				{
					e.Row.FindControl("btnDel").Visible = true;
				}
			}
		}

		// Token: 0x04000051 RID: 81
		private ZBPK.BLL.pk_xingke_config bllXingke_config = new ZBPK.BLL.pk_xingke_config();

		// Token: 0x04000052 RID: 82
		private ZBPK.BLL.pk_subject_config bllSubjec_config = new ZBPK.BLL.pk_subject_config();

		// Token: 0x04000053 RID: 83
		protected HtmlForm form1;

		// Token: 0x04000054 RID: 84
		protected Panel pnlButtons;

		// Token: 0x04000055 RID: 85
		protected DropDownList ddlGrade;

		// Token: 0x04000056 RID: 86
		protected Button btnSearch;

		// Token: 0x04000057 RID: 87
		protected Button btnAdd;

		// Token: 0x04000058 RID: 88
		protected GridView gvDate;
	}
}
