using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x02000028 RID: 40
	public class eval_list : AdminCommonJC
	{
		// Token: 0x0600011A RID: 282 RVA: 0x0001293C File Offset: 0x00010B3C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x04000212 RID: 530
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000213 RID: 531
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000214 RID: 532
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000215 RID: 533
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000216 RID: 534
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000217 RID: 535
		private DA_XS_Eval bllEval = new DA_XS_Eval();

		// Token: 0x04000218 RID: 536
		protected HtmlForm form1;

		// Token: 0x04000219 RID: 537
		protected Panel PnlAdminTop;

		// Token: 0x0400021A RID: 538
		protected Panel pnlClass;

		// Token: 0x0400021B RID: 539
		protected Area_Class Area_Class1;

		// Token: 0x0400021C RID: 540
		protected CustomValidator CustomValidator2;

		// Token: 0x0400021D RID: 541
		protected Button btnAdd;
	}
}
