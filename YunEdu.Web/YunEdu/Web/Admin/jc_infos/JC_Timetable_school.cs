using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Term;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AF RID: 431
	public class JC_Timetable_school : AdminCommonJC
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x00114124 File Offset: 0x00112324
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Term1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Term1.RoleLevel = base.RoleLevel;
			this.Area_Term1.UserName = base.UserName;
			this.Area_Term1.IsTermEnable = true;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00114190 File Offset: 0x00112390
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Term1.CurrentLevel > 3)
			{
				this.Bind();
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x001141C8 File Offset: 0x001123C8
		private string GetWhere()
		{
			base.CheckIsHistory(this.Area_Term1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder("SchoolColumnId=" + this.Area_Term1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Term1.SchoolYear))
			{
				stringBuilder.Append(" AND SchoolYear='" + this.Area_Term1.SchoolYear + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0011423F File Offset: 0x0011243F
		private void Bind()
		{
			this.rptData.DataSource = new JC_GradeInfos().GetList(0, this.GetWhere(), "OrderId");
			this.rptData.DataBind();
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00114270 File Offset: 0x00112470
		public string GetGradeHtml(string strGradeName, string strGradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			if (!string.IsNullOrEmpty(this.Area_Term1.TermId))
			{
				DataSet model = GetRecordByPageOrder.GetModel("JC_ClassInfos", "*", "GradeID='" + strGradeID + "'  ORDER BY OrderId", null);
				for (int i = 0; i < model.Tables[0].Rows.Count; i++)
				{
					if ((i + 6) % 6 == 0)
					{
						num++;
						stringBuilder.AppendLine("<tr>");
					}
					DataSet list = new JC_Timetable().GetList(string.Concat(new object[]
					{
						"ClassID='",
						model.Tables[0].Rows[i]["ID"],
						"' and TermID='",
						this.Area_Term1.TermId,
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
							model.Tables[0].Rows[i]["ClassName"],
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
							model.Tables[0].Rows[i]["ClassName"],
							"</a></td>"
						}));
					}
					if ((i + 1) % 6 == 0)
					{
						stringBuilder.AppendLine("</tr>");
					}
					else if (i == model.Tables[0].Rows.Count - 1)
					{
						int num2 = 6 - model.Tables[0].Rows.Count % 6;
						for (int j = 0; j < num2; j++)
						{
							stringBuilder.AppendLine("<td style=\"background:none;\"></td>");
						}
						stringBuilder.AppendLine("</tr>");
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

		// Token: 0x06000C8C RID: 3212 RVA: 0x001145E0 File Offset: 0x001127E0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04001AE6 RID: 6886
		protected HtmlForm form1;

		// Token: 0x04001AE7 RID: 6887
		protected Panel pnlAdminTop;

		// Token: 0x04001AE8 RID: 6888
		protected Area_Term Area_Term1;

		// Token: 0x04001AE9 RID: 6889
		protected TextBox txtAreaName;

		// Token: 0x04001AEA RID: 6890
		protected Button btnSearch;

		// Token: 0x04001AEB RID: 6891
		protected Repeater rptData;
	}
}
