using System;
using System.Data;
using System.Web;
using ECB.PC.BLL;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A8 RID: 168
	public class GetWebSorkct : IHttpHandler
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x00064BE0 File Offset: 0x00062DE0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a = text;
			if (a == "EcbInfo")
			{
				this.EcbInfo(context);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00064C24 File Offset: 0x00062E24
		private void EcbInfo(HttpContext context)
		{
			string s = "";
			DataTable dataTable = this.bllWebSorket.GetList("  '" + this._ac.modelAreaUser.ColumnPath + "' like ColumnPath+'%'  order by ColumnId desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				s = dataRow["WebSorket"].ToString() + ":" + dataRow["Port"].ToString();
			}
			context.Response.Write(s);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00064CF4 File Offset: 0x00062EF4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000965 RID: 2405
		private ecb_WebSorket bllWebSorket = new ecb_WebSorket();

		// Token: 0x04000966 RID: 2406
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
