using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.Common;
using OA.Modules;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A2 RID: 162
	public class admin_operation : AdminCommonJC
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00040E4F File Offset: 0x0003F04F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00040E60 File Offset: 0x0003F060
		private void DefaultDataBound()
		{
			if (this.Session["_operationPage"] != null)
			{
				int.TryParse(this.Session["_operationPage"].ToString(), out this._operationPage);
			}
			MessageBox.ResponseScript(this, "var _operationPage=" + this._operationPage + ";");
			List<LogApp.EnumItem> enumItems = LogApp.GetEnumItems(typeof(LogApp.LogType), true);
			this.dropType.DataSource = enumItems;
			this.dropType.DataTextField = "Value";
			this.dropType.DataValueField = "Key";
			this.dropType.DataBind();
		}

		// Token: 0x040007F5 RID: 2037
		private int _operationPage = 1;

		// Token: 0x040007F6 RID: 2038
		protected HtmlForm form1;

		// Token: 0x040007F7 RID: 2039
		protected Literal Literal1;

		// Token: 0x040007F8 RID: 2040
		protected Panel Panel1;

		// Token: 0x040007F9 RID: 2041
		protected HtmlSelect dropType;
	}
}
