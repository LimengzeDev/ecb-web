using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x0200001C RID: 28
	public class Platform_getPCU : Page
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._ColumnPath = base.Request.QueryString["ColumnPath"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000E91C File Offset: 0x0000CB1C
		public void Bind()
		{
			DataSet platformPCU = this.bll_School.getPlatformPCU(this._ColumnPath, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.AspNetPager1.RecordCount = platformPCU.Tables[1].Rows.Count;
			this.gvInfo.DataSource = platformPCU.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400015B RID: 347
		private School bll_School = new School();

		// Token: 0x0400015C RID: 348
		private string _ColumnPath = string.Empty;

		// Token: 0x0400015D RID: 349
		protected HtmlForm form1;

		// Token: 0x0400015E RID: 350
		protected GridView gvInfo;

		// Token: 0x0400015F RID: 351
		protected AspNetPager AspNetPager1;
	}
}
