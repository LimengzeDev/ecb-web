using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.Common;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002F RID: 47
	public class getColumn : IHttpHandler
	{
		// Token: 0x06000106 RID: 262 RVA: 0x0000E734 File Offset: 0x0000C934
		public void ProcessRequest(HttpContext context)
		{
			string text = "1";
			string str = "0";
			Json json = new Json();
			if (!string.IsNullOrEmpty(HttpContext.Current.Request["l"]))
			{
				text = HttpContext.Current.Request["l"].ToString();
			}
			if (!string.IsNullOrEmpty(HttpContext.Current.Request["GBCode"]))
			{
				str = HttpContext.Current.Request["GBCode"].ToString();
			}
			string a;
			string s;
			if ((a = text) != null)
			{
				if (a == "3")
				{
					json.AddItem("key", "=请选择学校=");
					json.AddItem("value", "0");
					json.ItemOk();
					foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "ColumnId,AreaName", "parentId=" + str + " and IsSub=0", "customOrderId asc,ColumnOrder asc", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						json.AddItem("key", dataRow["AreaName"].ToString());
						json.AddItem("value", dataRow["columnId"].ToString());
						json.ItemOk();
					}
					s = json.ToString();
					goto IL_31B;
				}
				if (a == "2")
				{
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("Site_City", 0, "Code,Name", "father='" + str + "'", "code asc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						json.AddItem("key", dataRow2["Name"].ToString());
						json.AddItem("value", dataRow2["Code"].ToString());
						json.ItemOk();
					}
					s = json.ToString();
					goto IL_31B;
				}
				if (!(a == "1"))
				{
				}
			}
			json.AddItem("key", "--选择省市--");
			json.AddItem("value", "0");
			foreach (object obj3 in GetRecordByPageOrder.GetListByVW("Site_Province", 0, "Code,Name", "", "code asc", null).Tables[0].Rows)
			{
				DataRow dataRow3 = (DataRow)obj3;
				json.AddItem("key", dataRow3["Name"].ToString());
				json.AddItem("value", dataRow3["Code"].ToString());
				json.ItemOk();
			}
			s = json.ToString();
			IL_31B:
			context.Response.Write(s);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000EA90 File Offset: 0x0000CC90
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
