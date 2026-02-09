using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x0200001E RID: 30
	public class School_Distribution : Page
	{
		// Token: 0x060000AF RID: 175 RVA: 0x0000EAC4 File Offset: 0x0000CCC4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.ddlYear.Items.Clear();
				for (int i = 0; i < 10; i++)
				{
					int num = DateTime.Now.Year - i;
					this.ddlYear.Items.Add(new ListItem(num + "年", num.ToString()));
				}
				this.Bind(this.ddlYear.SelectedValue);
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000EB54 File Offset: 0x0000CD54
		private void Bind(string year)
		{
			string text = "0";
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_GradeInfos g INNER JOIN Site_Dictionary ON DictTypeId=39 AND DictValue=g.EduStageCode INNER JOIN JC_StudentInfos s ON s.GradeID=g.ID", "DictText,COUNT(0)total", string.Concat(new object[]
				{
					"DATEPART(YEAR,s.ToSchoolYear)=",
					year,
					" AND(ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%'OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")GROUP BY DictTextOrder,DictValue,DictText ORDER BY DictTextOrder,DictValue"
				}), null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						"['",
						dataRow["DictText"],
						"',",
						dataRow["total"],
						"],"
					}));
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				text = GetRecordByPageOrder.GetModelField("JC_GradeInfos g INNER JOIN Site_Dictionary ON DictTypeId=39 AND DictValue=g.EduStageCode INNER JOIN JC_StudentInfos s ON s.GradeID=g.ID", "COUNT(DISTINCT SchoolColumnId)total", string.Concat(new object[]
				{
					"DATEPART(YEAR,s.ToSchoolYear)=",
					year,
					" AND(ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%'OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")"
				}));
			}
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"total=",
				text,
				";brandsData=[",
				stringBuilder.ToString(),
				"];"
			}));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000ED98 File Offset: 0x0000CF98
		protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlYear.SelectedValue))
			{
				this.Bind(this.ddlYear.SelectedValue);
			}
		}

		// Token: 0x04000169 RID: 361
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400016A RID: 362
		protected HtmlForm form1;

		// Token: 0x0400016B RID: 363
		protected DropDownList ddlYear;
	}
}
