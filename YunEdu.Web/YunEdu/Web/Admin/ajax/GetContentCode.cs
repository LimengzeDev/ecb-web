using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BB RID: 187
	public class GetContentCode : IHttpHandler
	{
		// Token: 0x06000501 RID: 1281 RVA: 0x00068550 File Offset: 0x00066750
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "ContentCode" && context.Request.Form["typeCode"] != null)
			{
				this.GetContents(context.Request.Form["typeCode"].ToString(), context);
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000685C4 File Offset: 0x000667C4
		private void GetContents(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Site_Dictionary site_Dictionary = new Site_Dictionary();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = site_Dictionary.GetList("DictTypeId=67 and DictParentValue=" + id).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"id\":\"",
							dataRow["DictValue"],
							"\",\"text\":\"",
							dataRow["DictText"],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00068704 File Offset: 0x00066904
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
