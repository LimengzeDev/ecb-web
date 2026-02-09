using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using DataAnalysis.BLL;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis
{
	// Token: 0x0200002E RID: 46
	public class S_GradeCount : Page
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00011750 File Offset: 0x0000F950
		protected void Page_Load(object sender, EventArgs e)
		{
			JC_TermInfos jc_TermInfos = this._ac.ModelTermInfos(this._ac.modelAreaUser.ColumnID.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			if (jc_TermInfos != null)
			{
				int recordCount = this.bll_StudentCount.GetRecordCount(string.Concat(new string[]
				{
					"(G.SchoolColumnPath LIKE '",
					this._ac.modelAreaUser.ColumnPath,
					"|%' OR  G.SchoolColumnPath = '",
					this._ac.modelAreaUser.ColumnPath,
					"') AND G.SchoolYear IN (SELECT SchoolYear FROM dbo.JC_TermInfos WHERE SchoolColumnId=S.ColumnId AND IsCurrentTerm=1) AND StatusCode=1 AND IsGraduation=0"
				}));
				if (recordCount > 0)
				{
					DataTable dataTable = this.bll_StudentCount.GetStudentCountByGrade(string.Concat(new string[]
					{
						"(G.SchoolColumnPath LIKE '",
						this._ac.modelAreaUser.ColumnPath,
						"|%' OR  G.SchoolColumnPath = '",
						this._ac.modelAreaUser.ColumnPath,
						"') AND G.SchoolYear IN (SELECT SchoolYear FROM dbo.JC_TermInfos WHERE SchoolColumnId=G.SchoolColumnId AND IsCurrentTerm=1) AND StatusCode=1 AND IsGraduation=0"
					})).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Convert.ToInt32(dataRow["_Count"]);
						if (num != 0)
						{
							decimal d = Math.Round(Convert.ToDecimal(num / recordCount), 2);
							stringBuilder.Append(string.Concat(new object[]
							{
								"['",
								dataRow["GradeName"],
								"',",
								d * 100m,
								"],"
							}));
						}
						else
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"['",
								dataRow["GradeName"],
								"',",
								0,
								"],"
							}));
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
				}
			}
			MessageBox.ResponseScript(this, "brandsData=[" + stringBuilder.ToString() + "];");
		}

		// Token: 0x040001F4 RID: 500
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040001F5 RID: 501
		private StudentCount bll_StudentCount = new StudentCount();

		// Token: 0x040001F6 RID: 502
		protected HtmlForm form1;
	}
}
