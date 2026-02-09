using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000073 RID: 115
	public class ZB_SchoolVacancy_Stat : AdminCommonJC
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x000311DC File Offset: 0x0002F3DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0003120D File Offset: 0x0002F40D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00031210 File Offset: 0x0002F410
		protected void btnExport_Click(object sender, EventArgs e)
		{
			if (this.hidHTML.Value == "")
			{
				MessageBox.Show(this, "请查询报表后在导出");
			}
			else
			{
				base.Response.ContentType = "application/vnd.ms-excel";
				base.Response.Charset = "utf-8";
				base.Response.ContentEncoding = Encoding.UTF8;
				this.EnableViewState = false;
				base.Response.AppendHeader("Content-Disposition", "attachment;filename=差缺统计报表.xls");
				base.Response.Write(this.hidHTML.Value);
				base.Response.End();
			}
		}

		// Token: 0x0400061A RID: 1562
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400061B RID: 1563
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400061C RID: 1564
		protected HtmlForm form1;

		// Token: 0x0400061D RID: 1565
		protected Area_Basic Area_Basic1;

		// Token: 0x0400061E RID: 1566
		protected Label Label2;

		// Token: 0x0400061F RID: 1567
		protected DropDownList ddlStage;

		// Token: 0x04000620 RID: 1568
		protected DropDownList dropType1;

		// Token: 0x04000621 RID: 1569
		protected Button btnExport;

		// Token: 0x04000622 RID: 1570
		protected HiddenField hidHTML;
	}
}
