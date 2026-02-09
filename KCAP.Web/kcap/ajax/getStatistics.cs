using System;
using System.Data;
using System.Text;
using System.Web;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace KCAP.Web.kcap.ajax
{
	// Token: 0x02000002 RID: 2
	public class getStatistics : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			string text = context.Request["str"];
			string text2 = context.Request["ColumnID"];
			string g = context.Request["TermId"];
			if (!string.IsNullOrEmpty(text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				DataTable dataTable = this.bllInvigilate.GetListCount(string.Concat(new object[]
				{
					"e.ColumnID = '",
					text2,
					"' and m.CName ='",
					text,
					"' and  E.TermId ='",
					new Guid(g),
					"'"
				})).Tables[0];
				stringBuilder.Append("<tr><th colspan='99'>教师监考统计表</th></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<th>姓名</th>");
				if (dataTable.Columns.Count > 0)
				{
					int count = dataTable.Columns.Count;
					for (int i = 2; i < dataTable.Columns.Count; i++)
					{
						stringBuilder.Append("<th>" + dataTable.Columns[i].ColumnName + "</th>");
					}
				}
				stringBuilder.Append("<th>总计</th>");
				stringBuilder.Append("</tr>");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr onclick=getdital('" + dataRow["Invigilator"] + "')>");
					stringBuilder.Append("<td class='center'>" + dataRow["CName"] + "</td>");
					if (dataTable.Columns.Count > 0)
					{
						int count = dataTable.Columns.Count;
						for (int i = 2; i < dataTable.Columns.Count; i++)
						{
							stringBuilder.Append("<td class='center'>" + dataRow[i] + "</td>");
						}
					}
					DataTable dataTable2 = this.bllInvigilate.GetCountSum(string.Concat(new object[]
					{
						"e.ColumnID = '",
						text2,
						"' and I.Invigilator ='",
						dataRow["Invigilator"],
						"'"
					})).Tables[0];
					stringBuilder.Append("<td class='center'>" + dataTable2.Rows[0][0].ToString() + "</td>");
					stringBuilder.Append("/<tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				DataTable dataTable = this.bllInvigilate.GetListCount(string.Concat(new object[]
				{
					"e.ColumnID = '",
					text2,
					"' and  E.TermId ='",
					new Guid(g),
					"'"
				})).Tables[0];
				stringBuilder.Append("<tr><th colspan='99'>教师监考统计表</th></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<th>姓名</th>");
				if (dataTable.Columns.Count > 0)
				{
					int count = dataTable.Columns.Count;
					for (int i = 2; i < dataTable.Columns.Count; i++)
					{
						stringBuilder.Append("<th>" + dataTable.Columns[i].ColumnName + "</th>");
					}
				}
				stringBuilder.Append("<th>总计</th>");
				stringBuilder.Append("</tr>");
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					stringBuilder.Append("<tr onclick=getdital('" + dataRow["Invigilator"] + "')>");
					stringBuilder.Append("<td class='center'>" + dataRow["CName"] + "</td>");
					if (dataTable.Columns.Count > 0)
					{
						int count = dataTable.Columns.Count;
						for (int i = 2; i < dataTable.Columns.Count; i++)
						{
							stringBuilder.Append("<td class='center'>" + dataRow[i] + "</td>");
						}
					}
					DataTable dataTable2 = this.bllInvigilate.GetCountSum(string.Concat(new object[]
					{
						"e.ColumnID = '",
						text2,
						"' and I.Invigilator ='",
						dataRow["Invigilator"],
						"'"
					})).Tables[0];
					stringBuilder.Append("<td class='center'>" + dataTable2.Rows[0][0].ToString() + "</td>");
					stringBuilder.Append("/<tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x0000266C File Offset: 0x0000086C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private KCAP.Model.kcap_Invigilate modelInvigilate = new KCAP.Model.kcap_Invigilate();

		// Token: 0x04000002 RID: 2
		private KCAP.BLL.kcap_Invigilate bllInvigilate = new KCAP.BLL.kcap_Invigilate();

		// Token: 0x04000003 RID: 3
		private YunEdu.Model.aspnet_Membership modelMebs = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000004 RID: 4
		private YunEdu.BLL.aspnet_Membership bllMebs = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000005 RID: 5
		private KCAP.Model.kcap_exam modelExam = new KCAP.Model.kcap_exam();

		// Token: 0x04000006 RID: 6
		private KCAP.BLL.kcap_exam bllExam = new KCAP.BLL.kcap_exam();

		// Token: 0x04000007 RID: 7
		private KCAP.Model.kcap_exam_subject modelExamSubject = new KCAP.Model.kcap_exam_subject();

		// Token: 0x04000008 RID: 8
		private KCAP.BLL.kcap_exam_subject bllExamSubject = new KCAP.BLL.kcap_exam_subject();
	}
}
