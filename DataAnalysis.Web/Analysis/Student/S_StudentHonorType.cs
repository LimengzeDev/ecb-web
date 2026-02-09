using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.Student
{
	// Token: 0x02000031 RID: 49
	public class S_StudentHonorType : Page
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00011A40 File Offset: 0x0000FC40
		protected void Page_Load(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_StudentHonors INNER JOIN Site_Dictionary ON DictTypeId=65 AND DictValue=TypeCode", "DictText,COUNT(TypeCode)total", string.Concat(new object[]
				{
					"(ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"%' OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					")GROUP BY DictText,TypeCode,DictTextOrder ORDER BY DictTextOrder,TypeCode"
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

		// Token: 0x040001F9 RID: 505
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040001FA RID: 506
		protected HtmlForm form1;
	}
}
