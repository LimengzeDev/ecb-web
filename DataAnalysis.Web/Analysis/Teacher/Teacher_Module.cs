using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000040 RID: 64
	public class Teacher_Module : Page
	{
		// Token: 0x06000149 RID: 329 RVA: 0x00018594 File Offset: 0x00016794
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

		// Token: 0x0600014A RID: 330 RVA: 0x00018624 File Offset: 0x00016824
		public void Bind()
		{
			DataSet teacherModuleCondition = this.bll_Teacher.getTeacherModuleCondition(this.Start, this.End, this.ModuleId, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this.ColumnPath);
			this.AspNetPager1.RecordCount = teacherModuleCondition.Tables[1].Rows.Count;
			this.gvInfo.DataSource = teacherModuleCondition.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000186CE File Offset: 0x000168CE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040002EC RID: 748
		private TeacherCount bll_Teacher = new TeacherCount();

		// Token: 0x040002ED RID: 749
		private string ModuleId = string.Empty;

		// Token: 0x040002EE RID: 750
		private string Start = string.Empty;

		// Token: 0x040002EF RID: 751
		private string End = string.Empty;

		// Token: 0x040002F0 RID: 752
		private string ColumnPath = string.Empty;

		// Token: 0x040002F1 RID: 753
		protected HtmlForm form1;

		// Token: 0x040002F2 RID: 754
		protected GridView gvInfo;

		// Token: 0x040002F3 RID: 755
		protected AspNetPager AspNetPager1;
	}
}
