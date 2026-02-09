using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200005E RID: 94
	public class Goods_Repair_List : AdminCommonJC
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0002E944 File Offset: 0x0002CB44
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x040004A3 RID: 1187
		protected HtmlForm form1;

		// Token: 0x040004A4 RID: 1188
		protected Label lblTitle;

		// Token: 0x040004A5 RID: 1189
		protected Panel Panel1;

		// Token: 0x040004A6 RID: 1190
		protected HtmlSelect ddlStatus;

		// Token: 0x040004A7 RID: 1191
		protected HtmlInputText txtBegin;

		// Token: 0x040004A8 RID: 1192
		protected HtmlInputText txtEnd;

		// Token: 0x040004A9 RID: 1193
		protected HtmlSelect dropType;

		// Token: 0x040004AA RID: 1194
		protected HtmlInputText inputName;

		// Token: 0x040004AB RID: 1195
		protected Literal ltOnline;

		// Token: 0x040004AC RID: 1196
		protected Panel pMy;
	}
}
