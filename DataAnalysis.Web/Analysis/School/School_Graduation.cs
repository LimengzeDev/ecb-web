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
	// Token: 0x0200001F RID: 31
	public class School_Graduation : Page
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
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

		// Token: 0x060000B4 RID: 180 RVA: 0x0000EE74 File Offset: 0x0000D074
		private void Bind(string year)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.User.Identity.IsAuthenticated)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_GradeInfos g INNER JOIN Site_Dictionary ON DictTypeId=39 AND DictValue=g.EduStageCode INNER JOIN JC_StudentInfos s ON s.GradeID=g.ID", "DictText,COUNT(0)total", string.Concat(new object[]
				{
					"s.IsGraduation=1 AND DATEPART(YEAR,s.ToSchoolYear)=",
					year,
					" AND(ColumnPath like'",
					this.ac.modelAreaUser.ColumnPath,
					"|%'OR ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					") GROUP BY DictTextOrder,DictValue,DictText ORDER BY DictTextOrder,DictValue"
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

		// Token: 0x060000B5 RID: 181 RVA: 0x0000F010 File Offset: 0x0000D210
		protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlYear.SelectedValue))
			{
				this.Bind(this.ddlYear.SelectedValue);
			}
		}

		// Token: 0x0400016C RID: 364
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400016D RID: 365
		protected HtmlForm form1;

		// Token: 0x0400016E RID: 366
		protected DropDownList ddlYear;
	}
}
