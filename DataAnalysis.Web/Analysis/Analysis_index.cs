using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis
{
	// Token: 0x02000009 RID: 9
	public class Analysis_index : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00008B72 File Offset: 0x00006D72
		protected void Page_Load(object sender, EventArgs e)
		{
			this.AreaName = base.modelAreaUser.AreaName;
		}

		// Token: 0x04000019 RID: 25
		public string AreaName = "";

		// Token: 0x0400001A RID: 26
		protected HtmlForm form1;
	}
}
