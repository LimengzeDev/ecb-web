using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x02000037 RID: 55
	public class Teacher_Class : AdminCommonJC
	{
		// Token: 0x06000106 RID: 262 RVA: 0x00012990 File Offset: 0x00010B90
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strTeacherId = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000129F0 File Offset: 0x00010BF0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this.strTeacherId));
			if (model != null)
			{
				stringBuilder.Append("SchoolColumnId=" + model.ColumnID);
				stringBuilder.Append("  AND ID  IN( SELECT GradeID FROM  dbo.JC_Subjects WHERE TeacherNo='" + model.TeacherNo + "')");
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				if (curTerm != null)
				{
					stringBuilder.Append(" AND SchoolYear='" + curTerm.SchoolYear + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00012AA1 File Offset: 0x00010CA1
		private void Bind()
		{
			this.rptData.DataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, this.GetWhere(), "OrderId");
			this.rptData.DataBind();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00012AD4 File Offset: 0x00010CD4
		public string GetGradeHtml(string strGradeName, string strGradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this.strTeacherId));
			if (model != null)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				if (curTerm != null)
				{
					DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos", "*", string.Concat(new string[]
					{
						"GradeID='",
						strGradeID,
						"' AND ID IN ( SELECT ClassID FROM  dbo.JC_Subjects WHERE TeacherNo='",
						model.TeacherNo,
						"')  ORDER BY OrderId"
					}), null);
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
								"<td><a style=\"cursor:pointer;\"  href=\"JC_Timetable_Show.aspx?ID=",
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
								"<td><a style=\"cursor:pointer;\" title=\"暂无上课安排\" href=\"JC_Timetable_Show.aspx?ID=",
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

		// Token: 0x0400022E RID: 558
		private string strTeacherId = Guid.Empty.ToString();

		// Token: 0x0400022F RID: 559
		protected HtmlForm form1;

		// Token: 0x04000230 RID: 560
		protected Repeater rptData;
	}
}
