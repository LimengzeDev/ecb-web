using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000047 RID: 71
	public class T_SubjectGrade : Page
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00019D08 File Offset: 0x00017F08
		protected void Page_Load(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel(string.Concat(new object[]
				{
					"(SELECT EduStageCode,TeacherNo FROM JC_Subjects INNER JOIN JC_GradeInfos ON (ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%'OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")AND SchoolColumnId=ColumnId and GradeID=JC_GradeInfos.ID GROUP BY EduStageCode,TeacherNo)a INNER JOIN Site_Dictionary ON DictTypeId=39"
				}), "DictText,COUNT(EduStageCode)total", "a.EduStageCode=DictValue GROUP BY DictText,a.EduStageCode,DictTextOrder ORDER BY DictTextOrder,EduStageCode", null).Tables[0];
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
			}
			MessageBox.ResponseScript(this, "brandsData=[" + stringBuilder.ToString() + "];");
		}

		// Token: 0x0400034F RID: 847
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000350 RID: 848
		protected HtmlForm form1;
	}
}
