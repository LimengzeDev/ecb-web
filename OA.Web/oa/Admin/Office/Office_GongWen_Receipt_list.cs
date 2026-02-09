using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200008A RID: 138
	public class Office_GongWen_Receipt_list : AdminCommonJC
	{
		// Token: 0x06000304 RID: 772 RVA: 0x0003D3D9 File Offset: 0x0003B5D9
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0003D3EC File Offset: 0x0003B5EC
		private void DefaultDataBound()
		{
			string text = base.Request.QueryString["id"];
			this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text));
			if (this.modelgongwen != null)
			{
				if (this.modelgongwen.IsReceipt)
				{
					int recordCount = this.bllcheck.GetRecordCount("GongWenID='" + text + "' and IsPassed=1");
					this.Label2.Text = recordCount + " 人";
					return;
				}
				this.Label2.Text = "无需回执";
			}
		}

		// Token: 0x040006E5 RID: 1765
		private OA.BLL.OA_GongWen bllgongwen = new OA.BLL.OA_GongWen();

		// Token: 0x040006E6 RID: 1766
		private OA.Model.OA_GongWen modelgongwen = new OA.Model.OA_GongWen();

		// Token: 0x040006E7 RID: 1767
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x040006E8 RID: 1768
		protected HtmlForm form1;

		// Token: 0x040006E9 RID: 1769
		protected Label Label2;
	}
}
