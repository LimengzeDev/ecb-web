using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000040 RID: 64
	public class ecb_PlaceTimeTable : AdminCommonJC
	{
		// Token: 0x06000187 RID: 391 RVA: 0x0001DAC0 File Offset: 0x0001BCC0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001DAFC File Offset: 0x0001BCFC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_place a left join JC_TermInfos b on a.ColumnId=b.SchoolColumnId and IsCurrentTerm=1 left join BM_Areas c on a.ColumnId=c.ColumnID ";
			string showField = " a.*, '['+b.SchoolYear+']'+ b.TermName TermName,AreaName ";
			string orderField = " CategoryCode,Name";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001DB70 File Offset: 0x0001BD70
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			bool flag = this.Area_Basic.CurrentColumnPath != "";
			if (flag)
			{
				stringBuilder.Append(" AND a.ColumnPath='" + this.Area_Basic.CurrentColumnPath + "'");
			}
			bool flag2 = this.ddlType.SelectedValue != "-1";
			if (flag2)
			{
				stringBuilder.Append(" AND CategoryCode='" + this.ddlType.SelectedValue + "'");
			}
			bool flag3 = this.txtSearch.Text.Trim() != "";
			if (flag3)
			{
				stringBuilder.AppendFormat(" AND a.Name like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001DC4E File Offset: 0x0001BE4E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00005C10 File Offset: 0x00003E10
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001DC4E File Offset: 0x0001BE4E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400036C RID: 876
		private ecb_place bllPlace = new ecb_place();

		// Token: 0x0400036D RID: 877
		protected HtmlForm form1;

		// Token: 0x0400036E RID: 878
		protected Panel pnlButtons;

		// Token: 0x0400036F RID: 879
		protected Area_Basic Area_Basic;

		// Token: 0x04000370 RID: 880
		protected DropDownList ddlType;

		// Token: 0x04000371 RID: 881
		protected TextBox txtSearch;

		// Token: 0x04000372 RID: 882
		protected Button btnSearch;

		// Token: 0x04000373 RID: 883
		protected Button btnDel;

		// Token: 0x04000374 RID: 884
		protected GridView gvData;

		// Token: 0x04000375 RID: 885
		protected AspNetPager AspNetPager1;

		// Token: 0x04000376 RID: 886
		protected Label lblMessage;
	}
}
