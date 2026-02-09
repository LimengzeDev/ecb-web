using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace YunEdu.Web
{
	// Token: 0x02000226 RID: 550
	public class test11 : Page
	{
		// Token: 0x06000FFF RID: 4095 RVA: 0x0014D9D3 File Offset: 0x0014BBD3
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0014D9D8 File Offset: 0x0014BBD8
		protected void btnExport_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb(this.Literal1.Text, "测试1.xls");
		}

		// Token: 0x04001FD6 RID: 8150
		protected HtmlForm form1;

		// Token: 0x04001FD7 RID: 8151
		protected TextBox txtFilePath;

		// Token: 0x04001FD8 RID: 8152
		protected Button btnExport;

		// Token: 0x04001FD9 RID: 8153
		protected Literal Literal1;
	}
}
