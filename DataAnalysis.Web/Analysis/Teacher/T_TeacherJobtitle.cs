using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x0200004F RID: 79
	public class T_TeacherJobtitle : Page
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0001A094 File Offset: 0x00018294
		protected void Page_Load(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("UserInfos a INNER JOIN UserInfos_Teacher ON a.UserID=UserInfos_Teacher.UserID INNER JOIN Site_Dictionary ON DictTypeId=9 AND DictValue=JobTitleID", "DictText,Count(JobTitleID)total,JobTitleID", string.Concat(new object[]
				{
					"a.IsDelete=0 AND isOrg=0 AND (ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%'OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")GROUP BY JobTitleID,DictText,DictTextOrder ORDER BY DictTextOrder"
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

		// Token: 0x04000359 RID: 857
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400035A RID: 858
		protected HtmlForm form1;
	}
}
