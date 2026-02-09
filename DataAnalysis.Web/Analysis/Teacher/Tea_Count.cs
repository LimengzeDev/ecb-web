using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000044 RID: 68
	public class Tea_Count : AdminCommonJC
	{
		// Token: 0x0600015B RID: 347 RVA: 0x00018CE0 File Offset: 0x00016EE0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x0400031D RID: 797
		protected HtmlForm form1;

		// Token: 0x0400031E RID: 798
		protected Panel pnlSearch;

		// Token: 0x0400031F RID: 799
		protected Area_Basic Area_Basic1;

		// Token: 0x04000320 RID: 800
		protected Panel pnlStudent;

		// Token: 0x04000321 RID: 801
		protected HiddenField hidStageCode;

		// Token: 0x04000322 RID: 802
		protected HiddenField hidSubject;

		// Token: 0x04000323 RID: 803
		protected HiddenField hidSex;

		// Token: 0x04000324 RID: 804
		protected HiddenField hidJobTitle;

		// Token: 0x04000325 RID: 805
		protected HiddenField hidQualification;

		// Token: 0x04000326 RID: 806
		protected HiddenField hidZGZType;

		// Token: 0x04000327 RID: 807
		protected HiddenField hidminAge;

		// Token: 0x04000328 RID: 808
		protected HiddenField hidmaxAge;

		// Token: 0x04000329 RID: 809
		protected HiddenField hidminSeniority;

		// Token: 0x0400032A RID: 810
		protected HiddenField hidmaxSeniority;
	}
}
