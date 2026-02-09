using System;
using System.Data;
using System.Text;
using YunEdu.DBUtility;

namespace DataAnalysis.BLL
{
	// Token: 0x02000005 RID: 5
	public class TeacherHonor
	{
		// Token: 0x0600002A RID: 42 RVA: 0x0000366C File Offset: 0x0000186C
		public DataSet GetTeacherHonorDic(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictText,DictValue FROM Site_Dictionary");
			stringBuilder.Append(" where DictTypeId=22 and DictValue in(select leveCode from JC_TeacherHonors where " + where + "  ) order by  DictValue  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000036B4 File Offset: 0x000018B4
		public int GetTeacherCountByAgesWidthLeve(string dicwhere, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(DictText) as _count from JC_TeacherHonors a left join UserInfos b on a.TeacherNo = b.UserNo left join Site_Dictionary c on a.LeveCode = c.DictValue");
			stringBuilder.Append(" where " + dicwhere + " and DictTypeId=22 and " + where);
			stringBuilder.Append(" group by DictText,DictValue order by DictValue desc ");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003720 File Offset: 0x00001920
		public DataSet GetTeacherHonorRK(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  TName, COUNT(*) as _count from JC_TeacherHonors a left join  UserInfos b on a.TeacherNo = b.UserNo");
			stringBuilder.Append(" where " + where + " ");
			stringBuilder.Append("group by TName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003774 File Offset: 0x00001974
		public DataSet GetTeacherHonorGuide(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  TName, COUNT(*) as _count from JC_StudentHonors a left join  UserInfos b on a.Tutor = b.UserID");
			stringBuilder.Append(" where " + where + " and Tutor is not null and Tutor !='00000000-0000-0000-0000-000000000000' ");
			stringBuilder.Append("group by TName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000037C8 File Offset: 0x000019C8
		public DataSet GetTeacheruseCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  TName, COUNT(*) as _count from aspnet_AccessRecords a left join  UserInfos b on a.UserId = b.UserID");
			stringBuilder.Append(" where " + where + " and b.UserID is not null ");
			stringBuilder.Append("group by TName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000381C File Offset: 0x00001A1C
		public DataSet GetDegree(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  ModuleName, COUNT(*) as _count from aspnet_AccessRecords a left join  aspnet_Modules b on a.ModuleId = b.ModuleId");
			stringBuilder.Append(" where " + where + " and b.ModuleId is not null ");
			stringBuilder.Append("group by ModuleName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003870 File Offset: 0x00001A70
		public DataSet GetstudentHonor(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  StudentName, COUNT(*) as _count from JC_StudentHonors a left join  JC_StudentInfos b on UserID = b.ID");
			stringBuilder.Append(" where " + where);
			stringBuilder.Append("group by StudentName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000038C0 File Offset: 0x00001AC0
		public DataSet getschoolHonor(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  AreaName, COUNT(*) as _count from JC_SchoolHonors a left join  BM_Areas b on a.ColumnID = b.ColumnID");
			stringBuilder.Append(" where " + where + " and IsSchool != 0");
			stringBuilder.Append("group by AreaName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003914 File Offset: 0x00001B14
		public DataSet GetstudentHonorbydic(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  COUNT(LeveCode) as _count,DictText from JC_StudentHonors a left join Site_Dictionary b on a.LeveCode = b.DictValue left join JC_StudentInfos c on a.UserID = c.ID");
			stringBuilder.Append(" where  DictTypeId=22 and " + where);
			stringBuilder.Append("group by DictText,DictValue order by DictValue desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003964 File Offset: 0x00001B64
		public DataSet GetSchoolUseCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 5  AreaName,COUNT(*) as _count  from aspnet_AccessRecords a left join BM_Areas b on a.ColumnId = b.ColumnID");
			stringBuilder.Append(" where " + where + " and IsSchool != 0");
			stringBuilder.Append("group by AreaName order by  _count  desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
