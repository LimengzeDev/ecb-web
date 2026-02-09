using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.Common;
using OA.SSO;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x020000AF RID: 175
	public class Yunedu_SchoolNote : AdminCommonJC
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x00044C1C File Offset: 0x00042E1C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._homeBase = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOServicePath;
				this._columnId = base.modelAreaUser.ColumnID.ToString();
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"var _homeBase='",
					this._homeBase,
					"';var _columnId='",
					this._columnId,
					"';"
				}));
			}
		}

		// Token: 0x040008A1 RID: 2209
		public string _homeBase = "";

		// Token: 0x040008A2 RID: 2210
		public string _columnId = "";

		// Token: 0x040008A3 RID: 2211
		protected HtmlForm form1;

		// Token: 0x040008A4 RID: 2212
		protected Label lblTitle;

		// Token: 0x040008A5 RID: 2213
		protected Label lblContent;
	}
}
