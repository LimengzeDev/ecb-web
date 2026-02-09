using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.Common;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200006B RID: 107
	public class Home_v2 : AdminCommonJC
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00030E1C File Offset: 0x0002F01C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00030E2C File Offset: 0x0002F02C
		private void DefaultDataBound()
		{
			this.sb.AppendFormat("<div class=\"days\">{0}</div>", DateTime.Now.ToShortDateString());
			this.sb.Append("<div id=\"clock\" class=\"times\"></div>");
			this.sb.AppendFormat("<div id=\"weeks\" class=\"weeks\">{0}</div>", DateConvert.Week());
			this.sb.AppendFormat("<span class=\"chinesetime\">{0}</span>", DateConvert.GetChineseDate(DateTime.Now));
			this.ltQiandao.Text = this.sb.ToString();
		}

		// Token: 0x04000536 RID: 1334
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000537 RID: 1335
		protected HtmlForm form1;

		// Token: 0x04000538 RID: 1336
		protected Literal ltQiandao;
	}
}
