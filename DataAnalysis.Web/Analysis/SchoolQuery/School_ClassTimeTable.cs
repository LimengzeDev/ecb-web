using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x0200000E RID: 14
	public class School_ClassTimeTable : Page
	{
		// Token: 0x06000050 RID: 80 RVA: 0x0000990C File Offset: 0x00007B0C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strColumnId = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000996C File Offset: 0x00007B6C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.strColumnId));
			if (model != null)
			{
				stringBuilder.Append("SchoolColumnId=" + model.ColumnID);
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				if (curTerm != null)
				{
					stringBuilder.Append(" AND SchoolYear='" + curTerm.SchoolYear + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00009A01 File Offset: 0x00007C01
		private void Bind()
		{
			this.rptData.DataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, this.GetWhere(), "OrderId");
			this.rptData.DataBind();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00009A34 File Offset: 0x00007C34
		public string GetGradeHtml(string strGradeName, string strGradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.strColumnId));
			if (model != null)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				if (curTerm != null)
				{
					DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos", "*", "GradeID='" + strGradeID + "' ORDER BY OrderId", null);
					for (int i = 0; i < model2.Tables[0].Rows.Count; i++)
					{
						if ((i + 6) % 6 == 0)
						{
							num++;
							stringBuilder.AppendLine("<tr>");
						}
						DataSet list = new YunEdu.BLL.JC_Timetable().GetList(string.Concat(new object[]
						{
							"ClassID='",
							model2.Tables[0].Rows[i]["ID"],
							"' and TermID='",
							curTerm.ID,
							"'"
						}));
						if (list.Tables[0].Rows.Count > 0)
						{
							stringBuilder.AppendLine(string.Concat(new object[]
							{
								"<td><a style=\"cursor:pointer;\"  href=\"/Analysis/TeacherQuery/JC_Timetable_Show.aspx?ID=",
								list.Tables[0].Rows[0]["ID"],
								"&purl=",
								DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
								"&MenuId=",
								base.Request.QueryString["MenuId"],
								"&aspx=",
								base.Request.RawUrl,
								"\" >",
								model2.Tables[0].Rows[i]["ClassName"],
								"</a></td>"
							}));
						}
						else
						{
							stringBuilder.AppendLine(string.Concat(new object[]
							{
								"<td><a style=\"cursor:pointer;\" title=\"暂无上课安排\" href=\"/Analysis/TeacherQuery/JC_Timetable_Show.aspx?ID=",
								default(Guid),
								"&purl=",
								DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
								"&MenuId=",
								base.Request.QueryString["MenuId"],
								"&aspx=",
								base.Request.RawUrl,
								"\" >",
								model2.Tables[0].Rows[i]["ClassName"],
								"</a></td>"
							}));
						}
						if ((i + 1) % 6 == 0)
						{
							stringBuilder.AppendLine("</tr>");
						}
						else if (i == model2.Tables[0].Rows.Count - 1)
						{
							int num2 = 6 - model2.Tables[0].Rows.Count % 6;
							for (int j = 0; j < num2; j++)
							{
								stringBuilder.AppendLine("<td style=\"background:none;\"></td>");
							}
							stringBuilder.AppendLine("</tr>");
						}
					}
				}
			}
			return string.Concat(new object[]
			{
				"<tr><th scope=\"row\" rowspan=",
				num,
				" style=\"width:100px;\">",
				strGradeName,
				"</th></tr>",
				stringBuilder.ToString()
			});
		}

		// Token: 0x0400004A RID: 74
		private string strColumnId = "";

		// Token: 0x0400004B RID: 75
		protected HtmlForm form1;

		// Token: 0x0400004C RID: 76
		protected Repeater rptData;
	}
}
