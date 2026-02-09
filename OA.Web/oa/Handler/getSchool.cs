using System;
using System.Data;
using System.Text;
using System.Web;
using OA.Common;

namespace OA.Web.oa.Handler
{
	// Token: 0x020000F6 RID: 246
	public class getSchool : IHttpHandler
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x00072B90 File Offset: 0x00070D90
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request["type"];
			if (context.Request["type"] == "province")
			{
				context.Response.Write(this.select1());
				return;
			}
			if (context.Request["type"] == "city")
			{
				context.Response.Write(this.select2(context.Request["provinceID"], context.Request["cityID"]));
				return;
			}
			if (context.Request["type"] == "county")
			{
				context.Response.Write(this.select2(context.Request["cityID"], context.Request["countyID"]));
				return;
			}
			if (context.Request["type"] == "school")
			{
				context.Response.Write(this.select2(context.Request["countyID"], context.Request["schoolID"]));
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00072CDC File Offset: 0x00070EDC
		public string select1()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=0 and IsDelete=0", "ColumnOrder asc").Tables[0].Rows)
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

		// Token: 0x060005C3 RID: 1475 RVA: 0x00072DE4 File Offset: 0x00070FE4
		public string select2(string parentId, string id)
		{
			if (string.IsNullOrEmpty(parentId))
			{
				return "";
			}
			if (!parentId.Equals("0"))
			{
				string text = "parentId=" + parentId + " and IsDelete=0";
				if (this._type == "school")
				{
					text += " and IsSchool=1";
				}
				if (DataSecurity.IsNumber(id) && int.Parse(id) > 0)
				{
					text = text + " and columnId=" + id;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", text, "ColumnOrder asc").Tables[0].Rows)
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
			return "";
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00072F60 File Offset: 0x00071160
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000B01 RID: 2817
		private string _type = string.Empty;
	}
}
