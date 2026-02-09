using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x02000021 RID: 33
	public class School_Module : Page
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000F068 File Offset: 0x0000D268
		protected void Page_Load(object sender, EventArgs e)
		{
			this.ModuleId = base.Request.QueryString["ModuleId"];
			this.Start = base.Request.QueryString["start"];
			this.End = base.Request.QueryString["end"];
			this.ColumnPath = base.Request.QueryString["ColumnPath"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		public void Bind()
		{
			DataSet schoolModuleCondition = this.bll_School.getSchoolModuleCondition(this.Start, this.End, this.ModuleId, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this.ColumnPath);
			this.AspNetPager1.RecordCount = schoolModuleCondition.Tables[1].Rows.Count;
			this.gvInfo.DataSource = schoolModuleCondition.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000F1A2 File Offset: 0x0000D3A2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000170 RID: 368
		private School bll_School = new School();

		// Token: 0x04000171 RID: 369
		private string ModuleId = string.Empty;

		// Token: 0x04000172 RID: 370
		private string Start = string.Empty;

		// Token: 0x04000173 RID: 371
		private string End = string.Empty;

		// Token: 0x04000174 RID: 372
		private string ColumnPath = string.Empty;

		// Token: 0x04000175 RID: 373
		protected HtmlForm form1;

		// Token: 0x04000176 RID: 374
		protected GridView gvInfo;

		// Token: 0x04000177 RID: 375
		protected AspNetPager AspNetPager1;
	}
}
