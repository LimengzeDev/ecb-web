using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x0200001D RID: 29
	public class Platform_UseCondition : AdminCommonJC
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000E9E0 File Offset: 0x0000CBE0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000EA04 File Offset: 0x0000CC04
		public void Bind()
		{
			DataSet platformUseCondition = this.bll_School.getPlatformUseCondition(this.txtBeginTime.Text, this.txtEndTime.Text, base.modelAreaUser.ColumnPath);
			this.columnPath.Value = base.modelAreaUser.ColumnPath;
			this.AspNetPager1.RecordCount = platformUseCondition.Tables[0].Rows.Count;
			this.gvInfo.DataSource = platformUseCondition.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000EA9C File Offset: 0x0000CC9C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000EAA6 File Offset: 0x0000CCA6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000160 RID: 352
		private School bll_School = new School();

		// Token: 0x04000161 RID: 353
		protected HtmlForm form1;

		// Token: 0x04000162 RID: 354
		protected Panel pnlSearch;

		// Token: 0x04000163 RID: 355
		protected TextBox txtBeginTime;

		// Token: 0x04000164 RID: 356
		protected TextBox txtEndTime;

		// Token: 0x04000165 RID: 357
		protected Button Button1;

		// Token: 0x04000166 RID: 358
		protected HtmlInputHidden columnPath;

		// Token: 0x04000167 RID: 359
		protected GridView gvInfo;

		// Token: 0x04000168 RID: 360
		protected AspNetPager AspNetPager1;
	}
}
