using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x02000027 RID: 39
	public class eval_edit : AdminCommonJC
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00012628 File Offset: 0x00010828
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["classid"]))
			{
				MessageBox.Show(this, "请选择班级!");
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "ColseWindow();");
			}
			this.modelClass = this.bllClass.GetModel(new Guid(base.Request.QueryString["classid"]));
			if (this.modelClass != null)
			{
				this.lblSchool.Text = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.modelClass.SchoolId)).AreaName;
				this.dtTerm = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(this.modelClass.SchoolId).Tables[0];
				this.lblTitle.Text = string.Concat(new string[]
				{
					this.dtTerm.Rows[0]["SchoolYear"].ToString(),
					"学年",
					this.dtTerm.Rows[0]["TermName"].ToString(),
					this.modelClass.ClassName,
					"素质评价表"
				});
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0001277C File Offset: 0x0001097C
		protected void btnEnter_Click(object sender, EventArgs e)
		{
			if (this.modelClass != null && this.dtTerm != null && this.dtTerm.Rows.Count > 0)
			{
				XSDA.BLL.DA_XS_Eval da_XS_Eval = new XSDA.BLL.DA_XS_Eval();
				if (da_XS_Eval.GetRecordCount(string.Format("TermId='{0}' and ClassId='{1}'", this.dtTerm.Rows[0]["ID"].ToString(), this.modelClass.ID)) > 0)
				{
					MessageBox.Show(this, "当前学期已经在素质评价!");
					return;
				}
				if (da_XS_Eval.Add(new XSDA.Model.DA_XS_Eval
				{
					ID = Guid.NewGuid(),
					SchoolColumnId = new int?(int.Parse(this.modelClass.SchoolId)),
					SchoolColumnPath = this.modelClass.SchoolColumnPath,
					SchoolYear = this.dtTerm.Rows[0]["SchoolYear"].ToString(),
					TermId = new Guid(this.dtTerm.Rows[0]["ID"].ToString()),
					Title = this.lblTitle.Text,
					GradeId = this.modelClass.GradeId,
					ClassId = this.modelClass.ID,
					CreateTime = new DateTime?(DateTime.Now),
					CreatorUserId = new Guid(base.UserId)
				}))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
					return;
				}
				MessageBox.Show(this, "保存失败!");
			}
		}

		// Token: 0x0400020B RID: 523
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400020C RID: 524
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400020D RID: 525
		private DataTable dtTerm;

		// Token: 0x0400020E RID: 526
		protected HtmlForm form1;

		// Token: 0x0400020F RID: 527
		protected Label lblSchool;

		// Token: 0x04000210 RID: 528
		protected Label lblTitle;

		// Token: 0x04000211 RID: 529
		protected Button btnEnter;
	}
}
