using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.Student
{
	// Token: 0x0200002A RID: 42
	public class Stu_Count : AdminCommonJC
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00011388 File Offset: 0x0000F588
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x040001D0 RID: 464
		protected HtmlForm form1;

		// Token: 0x040001D1 RID: 465
		protected Panel pnlSearch;

		// Token: 0x040001D2 RID: 466
		protected Area_Basic Area_Basic1;

		// Token: 0x040001D3 RID: 467
		protected Panel pnlStudent;

		// Token: 0x040001D4 RID: 468
		protected HiddenField hidStageCode;

		// Token: 0x040001D5 RID: 469
		protected HiddenField hidSex;

		// Token: 0x040001D6 RID: 470
		protected HiddenField hidNational;

		// Token: 0x040001D7 RID: 471
		protected HiddenField hidminAge;

		// Token: 0x040001D8 RID: 472
		protected HiddenField hidmaxAge;

		// Token: 0x040001D9 RID: 473
		protected HiddenField hidSchoolCode;

		// Token: 0x040001DA RID: 474
		protected HiddenField hidChildrenCode;

		// Token: 0x040001DB RID: 475
		protected HiddenField hidparent;

		// Token: 0x040001DC RID: 476
		protected HiddenField hidchuoxue;

		// Token: 0x040001DD RID: 477
		protected HiddenField hidDeath;
	}
}
