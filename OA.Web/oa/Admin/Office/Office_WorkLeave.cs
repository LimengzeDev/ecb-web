using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000099 RID: 153
	public class Office_WorkLeave : AdminCommonJC
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0003FD67 File Offset: 0x0003DF67
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			this._dMenuId = DESEncrypt.Decrypt(this._menuId);
		}

		// Token: 0x040007A6 RID: 1958
		public string _menuId = string.Empty;

		// Token: 0x040007A7 RID: 1959
		public string _dMenuId = string.Empty;

		// Token: 0x040007A8 RID: 1960
		protected HtmlForm form1;

		// Token: 0x040007A9 RID: 1961
		protected Literal Literal1;

		// Token: 0x040007AA RID: 1962
		protected Panel Panel1;

		// Token: 0x040007AB RID: 1963
		protected HtmlSelect dropState;

		// Token: 0x040007AC RID: 1964
		protected HtmlSelect dropType;

		// Token: 0x040007AD RID: 1965
		protected HtmlInputText inputName;
	}
}
