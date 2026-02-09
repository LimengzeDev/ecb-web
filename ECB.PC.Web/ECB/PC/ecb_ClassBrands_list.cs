using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200000A RID: 10
	public class ecb_ClassBrands_list : Page
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00005AF0 File Offset: 0x00003CF0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005B14 File Offset: 0x00003D14
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_classbrands a LEFT JOIN ecb_place b ON a.PlaceId=b.Id LEFT JOIN JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN BM_Areas d ON a.ColumnId=d.ColumnID";
			string showField = "a.Id,a.SeriaNo,ISNULL(b.Name,'') Name,ISNULL(b.Location,'') Location,ISNULL(c.ClassName,'') ClassName,d.AreaName,FaceModelVersion,Version,OnlineTime,LastOpenTime";
			string orderField = "a.ColumnId,LastOpenTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00005B88 File Offset: 0x00003D88
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnPath='" + this._ac.modelAreaUser.ColumnPath + "'");
			bool flag = this.txtSearch.Text.Trim() != "";
			if (flag)
			{
				stringBuilder.AppendFormat(" AND ( charindex('{0}',a.SeriaNo)>0 or charindex('{0}',b.Name)>0 or charindex('{0}',c.ClassName)>0 or Version='{0}' or FaceModelVersion='{0}')", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005C06 File Offset: 0x00003E06
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005C06 File Offset: 0x00003E06
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005C10 File Offset: 0x00003E10
		protected void btnDelete_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000074 RID: 116
		private ECB.PC.Model.ecb_ClassBrands model_ClassBrands = new ECB.PC.Model.ecb_ClassBrands();

		// Token: 0x04000075 RID: 117
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000076 RID: 118
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000077 RID: 119
		protected HtmlForm form1;

		// Token: 0x04000078 RID: 120
		protected Panel PnlList1;

		// Token: 0x04000079 RID: 121
		protected Panel pnlAdminMB;

		// Token: 0x0400007A RID: 122
		protected Panel pnlMb;

		// Token: 0x0400007B RID: 123
		protected TextBox txtSearch;

		// Token: 0x0400007C RID: 124
		protected Button btnSearch;

		// Token: 0x0400007D RID: 125
		protected HtmlInputButton btnAdd;

		// Token: 0x0400007E RID: 126
		protected Button btnDelete;

		// Token: 0x0400007F RID: 127
		protected GridView gvData;

		// Token: 0x04000080 RID: 128
		protected Panel pnlPage;

		// Token: 0x04000081 RID: 129
		protected AspNetPager AspNetPager1;
	}
}
