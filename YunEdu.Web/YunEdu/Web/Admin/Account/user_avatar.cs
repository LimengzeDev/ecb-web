using System;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200001B RID: 27
	public class user_avatar : AdminCommonJC
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00007D48 File Offset: 0x00005F48
		protected void Page_Load(object sender, EventArgs e)
		{
			this._columnPath = base.modelAreaUser.ColumnPath;
		}

		// Token: 0x04000183 RID: 387
		protected string _columnPath = "1";

		// Token: 0x04000184 RID: 388
		protected string _photo = "/admin/images/photo_default.png";
	}
}
