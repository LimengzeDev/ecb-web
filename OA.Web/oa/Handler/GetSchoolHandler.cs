using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web;
using OA.Common;

namespace OA.Web.oa.Handler
{
	// Token: 0x020000F7 RID: 247
	public class GetSchoolHandler : IHttpHandler
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x00072F78 File Offset: 0x00071178
		public void ProcessRequest(HttpContext context)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._YunEduConnection[0] = connectionString;
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "province")
			{
				context.Response.Write(this.select1());
				return;
			}
			if (context.Request["type"] == "city")
			{
				context.Response.Write(this.select2(context.Request["provinceID"]));
				return;
			}
			if (context.Request["type"] == "district")
			{
				context.Response.Write(this.select3(context.Request["cityID"]));
				return;
			}
			if (context.Request.Form["type"] == "childSchool")
			{
				context.Response.Write(this.GetChildSchool(context.Request.Form["schoolId"]));
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000730A4 File Offset: 0x000712A4
		public string select1()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=0 and IsDelete=0", "ColumnOrder asc", this._YunEduConnection).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"ProvinceID\":\"",
					dataRow[0],
					"\",\"ProvinceName\":\"",
					dataRow[1],
					"\""
				}));
				stringBuilder.Append("},");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000731B0 File Offset: 0x000713B0
		public string select2(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return "[]";
			}
			if (!id.Equals("0"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0", "ColumnOrder asc", this._YunEduConnection).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"CityID\":\"",
						dataRow[0],
						"\",\"CityName\":\"",
						dataRow[1],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
			return "[]";
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000732F0 File Offset: 0x000714F0
		public string select3(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return "[]";
			}
			if (!id.Equals("0"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0 and IsSub=0 ", "customOrderId asc,ColumnOrder asc", this._YunEduConnection).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"DistrictID\":\"",
						dataRow[0],
						"\",\"DistrictName\":\"",
						dataRow[1],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
			return "[]";
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00073430 File Offset: 0x00071630
		public string GetChildSchool(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id) && !id.Equals("0"))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0", "ColumnOrder asc", this._YunEduConnection).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"SchoolId\":\"",
							dataRow[0],
							"\",\"SchoolName\":\"",
							dataRow[1],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0007357C File Offset: 0x0007177C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000B02 RID: 2818
		private string[] _YunEduConnection = new string[1];
	}
}
