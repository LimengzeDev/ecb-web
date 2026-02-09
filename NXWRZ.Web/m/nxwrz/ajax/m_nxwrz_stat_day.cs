using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using NXWRZ.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.m.nxwrz.ajax
{
	// Token: 0x02000002 RID: 2
	public class m_nxwrz_stat_day : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				this.ac.CheckIsHistory(false);
				string text = context.Request.QueryString["action"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetGrade")
					{
						this.GetGrade(context);
						return;
					}
					if (!(a == "GetData"))
					{
						return;
					}
					this.GetData(context);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020D0 File Offset: 0x000002D0
		private void GetGrade(HttpContext context)
		{
			DataTable dataTable = new YunEdu.BLL.JC_Subjects().GetTeachGrade(this.ac.modelAreaUser.ColumnID, this.ac.UserName).Tables[0];
			if (this.ac.RoleLevel.Contains(4.ToString()))
			{
				DataTable dataTable2 = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(this.ac.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataTable.Select("ID='" + dataRow["ID"].ToString() + "'").Length == 0)
					{
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2["ID"] = dataRow["ID"];
						dataRow2["GradeName"] = dataRow["GradeName"];
						dataTable.Rows.Add(dataRow2);
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dataTable));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002224 File Offset: 0x00000424
		private void GetData(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			StringBuilder stringBuilder = new StringBuilder();
			Guid guid;
			DateTime date;
			if (Guid.TryParse(context.Request.Form["gradeId"], out guid) && DateTime.TryParse(context.Request.Form["time"], out date))
			{
				dictionary.Add("title", date.ToString("M月d日校务日志日报"));
				string teachClassIds = new YunEdu.BLL.JC_Subjects().GetTeachClassIds(this.ac.modelAreaUser.ColumnID, this.ac.UserName, "");
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(guid);
				if (model != null)
				{
					DataTable dataTable = this.bllItems.GetList(0, string.Concat(new object[]
					{
						"(GradeCode='",
						model.GradeCode,
						"' or GradeCode='') and Category=0 and ColumnId=",
						model.SchoolColumnId
					}), "OrderId").Tables[0];
					DataTable classTable = this.bllRecord.GetClassTable(guid, date);
					DataTable dataTable2 = this.bllRecord.GetList(string.Format("ColumnId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) and ItemScore<>-1", this.ac.modelAreaUser.ColumnID, date.ToString("yyyy-MM-dd"))).Tables[0];
					stringBuilder.Append("<table><tr><th>班级</th><th>总人数</th><th>晨跑应到人数</th>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<th>" + dataRow["Description"] + "</th>");
					}
					foreach (object obj2 in classTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (this.ac.RoleLevel.Contains(4.ToString()))
						{
							stringBuilder.AppendFormat("<tr><td>{0}</td><td>{1}</td>", dataRow2["ClassName"], dataRow2["TotalCount"]);
						}
						else
						{
							if (!teachClassIds.Contains(dataRow2["ClassId"].ToString()))
							{
								continue;
							}
							stringBuilder.AppendFormat("<tr class='myClass'><td>{0}</td><td>{1}</td>", dataRow2["ClassName"], dataRow2["TotalCount"]);
						}
						stringBuilder.AppendFormat("<td>{0}</td>", dataRow2["AttendanceCount"]);
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string arg = "";
							DataRow[] array = dataTable2.Select(string.Concat(new object[]
							{
								"ClassId='",
								dataRow2["ClassId"].ToString(),
								"' and ItemId='",
								dataRow3["Id"],
								"'"
							}));
							decimal d = 0m;
							if (array.Length > 0 && decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
							{
								arg = array[0]["ItemScore"].ToString();
							}
							if (dataRow3["Description"].ToString().Contains("晨跑") && d > 5m)
							{
								stringBuilder.AppendFormat("<td class='import'>{0}</td>", arg);
							}
							else
							{
								stringBuilder.AppendFormat("<td>{0}</td>", arg);
							}
						}
					}
					stringBuilder.Append("</table>");
				}
			}
			dictionary.Add("html", stringBuilder.ToString());
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002674 File Offset: 0x00000874
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000002 RID: 2
		private nxwrz_items bllItems = new nxwrz_items();

		// Token: 0x04000003 RID: 3
		private nxwrz_records bllRecord = new nxwrz_records();

		// Token: 0x04000004 RID: 4
		private nxwrz_dutys bllDuty = new nxwrz_dutys();

		// Token: 0x04000005 RID: 5
		private nxwrz_months bllMonth = new nxwrz_months();
	}
}
