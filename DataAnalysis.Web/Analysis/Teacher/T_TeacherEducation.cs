using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000049 RID: 73
	public class T_TeacherEducation : Page
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00019EB8 File Offset: 0x000180B8
		protected void Page_Load(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos INNER JOIN Site_Dictionary ON DictTypeId=4 AND DictValue=QualificationID", "DictText,Count(QualificationID)total,QualificationID", string.Concat(new object[]
				{
					"IsDelete=0 AND isOrg=0 AND (ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"%' OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")GROUP BY QualificationID,DictText,DictTextOrder ORDER BY DictTextOrder"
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
			}
			MessageBox.ResponseScript(this, "brandsData=[" + stringBuilder.ToString() + "];");
		}

		// Token: 0x04000352 RID: 850
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000353 RID: 851
		protected HtmlForm form1;
	}
}
