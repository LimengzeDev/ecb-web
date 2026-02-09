using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.Common;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200001C RID: 28
	public class admin_Messages : AdminCommonJC
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00017582 File Offset: 0x00015782
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00017594 File Offset: 0x00015794
		private void DefaultDataBound()
		{
			if (this.Session["msgPage"] != null)
			{
				int.TryParse(this.Session["msgPage"].ToString(), out this._msgPage);
			}
			MessageBox.ResponseScript(this, "var msgPage=" + this._msgPage + ";");
		}

		// Token: 0x04000096 RID: 150
		private int _msgPage = 1;

		// Token: 0x04000097 RID: 151
		protected HtmlForm form1;

		// Token: 0x04000098 RID: 152
		protected Panel Panel1;

		// Token: 0x04000099 RID: 153
		protected HtmlSelect dropState;

		// Token: 0x0400009A RID: 154
		protected HtmlSelect dropType;

		// Token: 0x0400009B RID: 155
		protected HtmlInputText inputName;

		// Token: 0x0400009C RID: 156
		protected Literal ltOnline;
	}
}
