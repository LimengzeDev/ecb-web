using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.PK
{
	// Token: 0x0200000C RID: 12
	public class xk_select_edit : AdminCommonJC
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00008BA4 File Offset: 0x00006DA4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTermInfos == null)
			{
				throw new Exception("学校未设置当前学期");
			}
			if (!base.IsPostBack)
			{
				this.ddlGrade.DataSource = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataValueField = "Id";
				this.ddlGrade.DataBind();
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00008C50 File Offset: 0x00006E50
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				MessageBox.ResponseScript(this, "parent.layer.msg('请选择年级！');");
			}
			else if (this.bll_select_config.GetRecordCount(string.Concat(new object[]
			{
				"GradeId='",
				this.ddlGrade.SelectedValue,
				"'AND TermId='",
				this.modelTermInfos.ID,
				"'"
			})) > 0)
			{
				MessageBox.ResponseScript(this, "parent.layer.msg('该年级已有对应选课项目！');");
			}
			else
			{
				ZBPK.Model.xk_select_config xk_select_config = new ZBPK.Model.xk_select_config();
				xk_select_config.ColumnId = new int?(base.modelAreaUser.ColumnID);
				xk_select_config.ColumnPath = base.modelAreaUser.ColumnPath;
				xk_select_config.TermId = this.modelTermInfos.ID;
				xk_select_config.GradeId = Guid.Parse(this.ddlGrade.SelectedValue);
				xk_select_config.CreateTime = new DateTime?(DateTime.Now);
				this.bll_select_config.Add(xk_select_config);
				MessageBox.ResponseScript(this, "parent.MsgAndRefresh('添加成功！');CloseBox();");
			}
		}

		// Token: 0x040000B7 RID: 183
		private YunEdu.Model.JC_TermInfos modelTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040000B8 RID: 184
		private ZBPK.BLL.xk_select_config bll_select_config = new ZBPK.BLL.xk_select_config();

		// Token: 0x040000B9 RID: 185
		protected HtmlForm form1;

		// Token: 0x040000BA RID: 186
		protected DropDownList ddlGrade;

		// Token: 0x040000BB RID: 187
		protected Button btnSave;
	}
}
