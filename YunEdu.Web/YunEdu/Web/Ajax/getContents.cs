using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E4 RID: 484
	public class getContents : Page
	{
		// Token: 0x06000E2F RID: 3631 RVA: 0x0012A888 File Offset: 0x00128A88
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["columnId"] != null)
			{
				this._columnId = base.Request.QueryString["columnId"].ToString();
			}
			new StringBuilder();
			this._strWhere = this._strWhere + " and columnId=" + this._columnId;
			new Cms_Contents();
			string s = JsonConvert.SerializeObject(GetRecordByPageOrder.GetListByVW("cms_contents", 5, "contentId,contentTitle,contentPostDate", this._strWhere, "contentPostDate desc", null).Tables[0], new JsonConverter[]
			{
				new DataTableConverter()
			});
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E25 RID: 7717
		private string _strWhere = " isDeleted=0 and IsPublished=1 ";

		// Token: 0x04001E26 RID: 7718
		private string _columnId = "0";

		// Token: 0x04001E27 RID: 7719
		protected HtmlForm form1;
	}
}
