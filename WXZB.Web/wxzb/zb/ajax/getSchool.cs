using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000053 RID: 83
	public class getSchool : IHttpHandler
	{
		// Token: 0x060001EE RID: 494 RVA: 0x000231DC File Offset: 0x000213DC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "province")
			{
				context.Response.Write(this.select1());
			}
			else if (context.Request["type"] == "city")
			{
				context.Response.Write(this.select2(context.Request["provinceID"], context.Request["cityID"]));
			}
			else if (context.Request["type"] == "county")
			{
				context.Response.Write(this.select2(context.Request["cityID"], context.Request["countyID"]));
			}
			else if (context.Request["type"] == "school")
			{
				if (this.ac.modelAreaUser.ColumnDepth >= 4)
				{
					this.level = "1";
				}
				context.Response.Write(this.select2(context.Request["countyID"], context.Request["schoolID"]));
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00023360 File Offset: 0x00021560
		public string select1()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=0 and IsSub=0", "ColumnOrder asc", null).Tables[0].Rows)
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

		// Token: 0x060001F0 RID: 496 RVA: 0x00023484 File Offset: 0x00021684
		public string select2(string parentId, string id)
		{
			string result;
			if (!string.IsNullOrEmpty(parentId))
			{
				if (!parentId.Equals("0"))
				{
					string text = "parentId = '" + parentId + "'";
					if (parentId == "1")
					{
						if (!(id == "0"))
						{
							text = text + " and columnId=" + id;
						}
					}
					if (!string.IsNullOrEmpty(this.level) && this.level == "1")
					{
						text = "parentId=" + parentId + " and columnId=" + this.ac.modelAreaUser.ColumnID.ToString();
					}
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("[");
					BM_Areas bm_Areas = new BM_Areas();
					try
					{
						foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", string.Concat(new string[]
						{
							"(",
							text,
							"and IsSub=0 ) or (ColumnDepth=5 and ColumnPath LIKE '",
							this.ac.modelAreaUser.ColumnPath,
							"%')"
						}), "ColumnOrder asc", null).Tables[0].Rows)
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
					}
					catch (Exception)
					{
						throw new Exception("SQL异常");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.Append("]");
					result = stringBuilder.ToString();
				}
				else
				{
					result = "";
				}
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00023704 File Offset: 0x00021904
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000496 RID: 1174
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000497 RID: 1175
		public string level = "";
	}
}
