using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.BLL;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E2 RID: 482
	public class GetColumns : IHttpHandler
	{
		// Token: 0x06000E29 RID: 3625 RVA: 0x0012A5B4 File Offset: 0x001287B4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "columns" && context.Request.Form["schoolId"] != null)
			{
				this.GetColumn(context.Request.Form["schoolId"].ToString(), context);
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0012A628 File Offset: 0x00128828
		private void GetColumn(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			new JC_TermInfos();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				Guid siteId = this.bllColumns.GetSiteId(int.Parse(id));
				if (siteId != Guid.Empty)
				{
					DataTable dataTable = this.bllColumns.GetList("ApplicationId='" + siteId + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("{");
							stringBuilder.Append(string.Concat(new object[]
							{
								"\"ColumnID\":\"",
								dataRow["ColumnID"],
								"\",\"ColumnName\":\"",
								dataRow["ColumnName"],
								"\""
							}));
							stringBuilder.Append("},");
						}
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
				}
			}
			stringBuilder.Append("]");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0012A798 File Offset: 0x00128998
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001E20 RID: 7712
		private Cms_Columns bllColumns = new Cms_Columns();
	}
}
