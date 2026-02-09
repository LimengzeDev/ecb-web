using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using DataAnalysis.BLL;
using YunEdu.Authority;
using YunEdu.BLL;

namespace DataAnalysis.Web.Analysis
{
	// Token: 0x02000007 RID: 7
	public class Analysis_ActiveCount : Page
	{
		// Token: 0x0600003A RID: 58 RVA: 0x0000861C File Offset: 0x0000681C
		protected void Page_Load(object sender, EventArgs e)
		{
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			TeacherCount teacherCount = new TeacherCount();
			StudentCount studentCount = new StudentCount();
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			this.SCount = teacherCount.GetRecordRecordsCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') AND DATEDIFF(DAY,AccessTime,GETDATE()) <=3 AND UserId IN (SELECT UserID FROM dbo.JC_StudentInfos WHERE ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"%' AND StatusCode=1 )"
			})).ToString();
			this.TCount = teacherCount.GetRecordRecordsCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') AND DATEDIFF(DAY,AccessTime,GETDATE()) <=3 AND UserId IN (SELECT UserID FROM dbo.UserInfos WHERE ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"%' AND  isOrg=0 AND UserStatus=0)"
			})).ToString();
			this.ACount = teacherCount.GetRecordRecordsCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') AND DATEDIFF(DAY,AccessTime,GETDATE()) <=3 AND UserId IN (SELECT UserID FROM dbo.JC_FamilyInfos WHERE ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"%')"
			})).ToString();
			int recordCount = studentCount.GetRecordCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') AND StatusCode=1 "
			}));
			int recordCount2 = teacherCount.GetRecordCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') AND  isOrg=0 AND UserStatus=0"
			}));
			int recordCount3 = jc_FamilyInfos.GetRecordCount(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				adminCommonJC.modelAreaUser.ColumnPath,
				"') "
			}));
			decimal num = Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.SCount) / recordCount), 2) * 100m;
			this.SText = "活跃用户占比" + num + "%";
			decimal num2 = Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.TCount) / recordCount2), 2) * 100m;
			this.TText = "活跃用户占比" + num2 + "%";
			decimal num3 = Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.ACount) / recordCount3), 2) * 100m;
			this.AText = "活跃用户占比" + num3 + "%";
			this.SWidth = (int)Convert.ToInt16(Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.SCount) / recordCount), 2) * 150m);
			this.TWidth = (int)Convert.ToInt16(Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.TCount) / recordCount2), 2) * 150m);
			this.AWidth = (int)Convert.ToInt16(Math.Round(Convert.ToDecimal(Convert.ToDecimal(this.ACount) / recordCount3), 2) * 150m);
			if (this.SWidth < 10 && this.SWidth > 0)
			{
				this.SWidth = 10;
			}
			if (this.TWidth < 10 && this.TWidth > 0)
			{
				this.TWidth = 10;
			}
			if (this.AWidth < 10 && this.AWidth > 0)
			{
				this.AWidth = 10;
			}
			this.SCount = string.Format("{0:N0}", Convert.ToInt32(recordCount));
			this.TCount = string.Format("{0:N0}", Convert.ToInt32(recordCount2));
			this.ACount = string.Format("{0:N0}", Convert.ToInt32(recordCount3));
		}

		// Token: 0x0400000E RID: 14
		public int SWidth = 0;

		// Token: 0x0400000F RID: 15
		public string SText = "";

		// Token: 0x04000010 RID: 16
		public string SCount = "";

		// Token: 0x04000011 RID: 17
		public int TWidth = 0;

		// Token: 0x04000012 RID: 18
		public string TText = "";

		// Token: 0x04000013 RID: 19
		public string TCount = "";

		// Token: 0x04000014 RID: 20
		public int AWidth = 0;

		// Token: 0x04000015 RID: 21
		public string AText = "";

		// Token: 0x04000016 RID: 22
		public string ACount = "";

		// Token: 0x04000017 RID: 23
		protected HtmlForm form1;
	}
}
