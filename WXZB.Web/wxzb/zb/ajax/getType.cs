using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000055 RID: 85
	public class getType : IHttpHandler
	{
		// Token: 0x060001FA RID: 506 RVA: 0x00024B28 File Offset: 0x00022D28
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "type1")
			{
				context.Response.Write(this.select1(context));
			}
			else if (context.Request["type"] == "type2")
			{
				context.Response.Write(this.select2(context.Request["pid"]));
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00024BC4 File Offset: 0x00022DC4
		public string select1(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new DataTable();
			string text;
			if (!string.IsNullOrEmpty(context.Request["EduStageCode"]))
			{
				if (context.Request["EduStageCode"].ToString() == "all")
				{
					text = "and 1=1";
				}
				else
				{
					text = " and EduStageCode='" + DataSecurity.FilteSQLStrAll(context.Request["EduStageCode"]) + "'";
				}
			}
			else
			{
				text = "and 1=2 ";
			}
			if (string.IsNullOrEmpty(context.Request["columnPath"]) || context.Request["columnPath"].ToString() == "0")
			{
				if (this._adminHomePage.modelAreaUser.ColumnDepth > 3)
				{
					dataTable = GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", string.Concat(new object[]
					{
						"ParentID=0 and  ((ColumnId =",
						this._adminHomePage.modelAreaUser.ColumnID,
						" AND IsPublish=0)OR (IsPublish=1 AND ColumnId=",
						this._adminHomePage.modelAreaUser.ColumnPath.Split(new char[]
						{
							'|'
						})[2],
						")) ",
						text
					}), "TypeOrder asc", null).Tables[0];
				}
			}
			else if (this._adminHomePage.modelAreaUser.ColumnDepth > 2)
			{
				string text2 = context.Request["columnPath"].ToString();
				string[] array = text2.Split(new char[]
				{
					','
				});
				if (array.Length > 1)
				{
					dataTable = GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", "ParentID=0 and  ((IsPublish=1 AND ColumnId=" + this._adminHomePage.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					})[2] + ")) " + text, "TypeOrder asc", null).Tables[0];
				}
				else
				{
					dataTable = GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", string.Concat(new string[]
					{
						"ParentID=0 and  ((ColumnId='",
						context.Request["columnPath"].ToString(),
						"' AND IsPublish=0) OR (IsPublish=1 AND ColumnId=",
						this._adminHomePage.modelAreaUser.ColumnPath.Split(new char[]
						{
							'|'
						})[2],
						")) ",
						text
					}), "TypeOrder asc", null).Tables[0];
				}
			}
			stringBuilder.Append("[");
			foreach (object obj in dataTable.Rows)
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

		// Token: 0x060001FC RID: 508 RVA: 0x00024FB4 File Offset: 0x000231B4
		public string select2(string parentId)
		{
			string result;
			if (!string.IsNullOrEmpty(parentId.Trim()))
			{
				if (!parentId.Equals("0"))
				{
					string strWhere = "ParentID=" + parentId;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("[");
					foreach (object obj in GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", strWhere, "TypeOrder asc", null).Tables[0].Rows)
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00025120 File Offset: 0x00023320
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004A3 RID: 1187
		private AdminCommonJC _adminHomePage = new AdminCommonJC();
	}
}
