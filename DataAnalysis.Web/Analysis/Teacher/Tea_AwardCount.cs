using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000043 RID: 67
	public class Tea_AwardCount : AdminCommonJC
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00018CA4 File Offset: 0x00016EA4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x04000318 RID: 792
		protected HtmlForm form1;

		// Token: 0x04000319 RID: 793
		protected Panel pnlSearch;

		// Token: 0x0400031A RID: 794
		protected Area_Basic Area_Basic1;

		// Token: 0x0400031B RID: 795
		protected HtmlInputText txtTeacherName;

		// Token: 0x0400031C RID: 796
		protected Panel pnlStudent;
	}
}
