using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.Common;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000B9 RID: 185
	public class AutoCompleteHandler : IHttpHandler
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x000662F7 File Offset: 0x000644F7
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.Write(this.GetStudent(context.Request.QueryString["keyword"]));
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00066330 File Offset: 0x00064530
		private string GetStudent(string keyword)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(keyword))
			{
				keyword = DataSecurity.FilteSQLStrAll(keyword);
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_StudentInfos", "ID,StudentName", "StudentName like '" + keyword + "%'", null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"label\":\"",
						dataRow[1],
						"\",\"id\":\"",
						dataRow[0],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00066458 File Offset: 0x00064658
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
