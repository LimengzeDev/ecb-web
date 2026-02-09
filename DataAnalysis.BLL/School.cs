using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;

namespace DataAnalysis.BLL
{
	// Token: 0x02000002 RID: 2
	public class School
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public DataSet GetTeacherHonorM(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  TName, COUNT(*) as _count from JC_TeacherHonors a left join  UserInfos b on a.TeacherNo = b.UserNo");
			stringBuilder.Append(" where " + where + " ");
			stringBuilder.Append("group by TName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A4 File Offset: 0x000002A4
		public DataSet GetTeacherHonorGuideM(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  TName, COUNT(*) as _count from JC_StudentHonors a left join  UserInfos b on a.Tutor = b.UserID");
			stringBuilder.Append(" where " + where + " and Tutor is not null and Tutor !='00000000-0000-0000-0000-000000000000' ");
			stringBuilder.Append("group by TName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		public DataSet GetDegreebyTM(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  ModuleName, COUNT(*) as _count from aspnet_AccessRecords a left join  aspnet_Modules b on a.ModuleId = b.ModuleId");
			stringBuilder.Append(" where " + where + " and CHARINDEX(RoleLevel,6)>0 and b.ModuleId is not null ");
			stringBuilder.Append("group by ModuleName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000214C File Offset: 0x0000034C
		public DataSet GetDegreebySM(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  ModuleName, COUNT(*) as _count from aspnet_AccessRecords a left join  aspnet_Modules b on a.ModuleId = b.ModuleId");
			stringBuilder.Append(" where " + where + " and CHARINDEX(RoleLevel,7)>0 and b.ModuleId is not null ");
			stringBuilder.Append("group by ModuleName order by  _count  desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021A0 File Offset: 0x000003A0
		public DataSet GetSchoolUseCountMax(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  AreaName,COUNT(*) as _count  from aspnet_AccessRecords a left join BM_Areas b on a.ColumnId = b.ColumnID");
			stringBuilder.Append(" where " + where + " and IsSchool != 0");
			stringBuilder.Append("group by AreaName order by  _count  desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021F4 File Offset: 0x000003F4
		public int GetuserCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1  COUNT(*) as _count from aspnet_Membership ");
			stringBuilder.Append(" where " + where);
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

		// Token: 0x06000007 RID: 7 RVA: 0x00002250 File Offset: 0x00000450
		public DataSet getSchoolUseCondition(string txtBeginTime, string txtEndTime, string ColumnPath, string ColumnPaths, int startIndex, int endIndex, string AreaNames, string StageTypeCodes)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnPathss", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@AreaNames", SqlDbType.NVarChar, 128),
				new SqlParameter("@StageTypeCodes", SqlDbType.NVarChar, 100)
			};
			array[0].Value = ((txtBeginTime == "") ? null : txtBeginTime);
			array[1].Value = ((txtEndTime == "") ? null : txtEndTime);
			array[2].Value = ColumnPath;
			array[3].Value = ColumnPaths;
			array[4].Value = startIndex;
			array[5].Value = endIndex;
			array[6].Value = ((AreaNames == "") ? null : AreaNames);
			array[7].Value = ((StageTypeCodes == "") ? null : StageTypeCodes);
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_SchoolUseConditions", array, null);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000023AC File Offset: 0x000005AC
		public DataSet getPlatformUseCondition(string txtBeginTime, string txtEndTime, string ColumnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ((txtBeginTime == "") ? null : txtBeginTime);
			array[1].Value = ((txtEndTime == "") ? null : txtEndTime);
			array[2].Value = ColumnPath;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_PlatformUseConditions", array, null);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000244C File Offset: 0x0000064C
		public DataSet getModuleUseConditions(string txtBeginTime, string txtEndTime, string Module, string AppId, int startIndex, int endIndex, string ColumnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ((txtBeginTime == "") ? null : txtBeginTime);
			array[1].Value = ((txtEndTime == "") ? null : txtEndTime);
			array[2].Value = Module;
			array[3].Value = ((AppId == "") ? null : AppId);
			array[4].Value = startIndex;
			array[5].Value = endIndex;
			array[6].Value = ColumnPath;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_ModuleUseConditions", array, null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002578 File Offset: 0x00000778
		public DataSet getSchoolModuleCondition(string txtBeginTime, string txtEndTime, string Module, int startIndex, int endIndex, string ColumnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ((txtBeginTime == "") ? null : txtBeginTime);
			array[1].Value = ((txtEndTime == "") ? null : txtEndTime);
			array[2].Value = Module;
			array[3].Value = startIndex;
			array[4].Value = endIndex;
			array[5].Value = ColumnPath;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_SchoolModuleCondition", array, null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002674 File Offset: 0x00000874
		public DataSet getPlatformPCU(string ColumnPath, int startIndex, int endIndex)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32)
			};
			array[0].Value = ColumnPath;
			array[1].Value = startIndex;
			array[2].Value = endIndex;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_UserPCU", array, null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000026F8 File Offset: 0x000008F8
		public DataSet getSchoolModuleCount(string ColumnPath, string Start, string End, int startIndex, int endIndex, string Module, string AppId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@AppId", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ((Start == "") ? null : Start);
			array[1].Value = ((End == "") ? null : End);
			array[2].Value = Module;
			array[3].Value = ColumnPath;
			array[4].Value = startIndex;
			array[5].Value = endIndex;
			array[6].Value = ((AppId == "") ? null : AppId);
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_School_ModuleCount", array, null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002824 File Offset: 0x00000A24
		public DataSet getApplications()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from aspnet_Applications where Depth=2 and IsSystem=1 and IsEnable=1 ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002854 File Offset: 0x00000A54
		public DataSet getModuleName1(Guid AppId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ModuleName,ModulePath from aspnet_Modules where ModuleDepth=1 and ModuleType=1 and IsShow=1 ");
			stringBuilder.Append(" and AppId='" + AppId + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000028A0 File Offset: 0x00000AA0
		public DataSet getModuleName2(Guid AppId, string ModulePath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ModuleName,ModuleId from aspnet_Modules where IsShow=1 and ModuleDepth=2  ");
			stringBuilder.Append(" and AppId='" + AppId + "'");
			stringBuilder.Append("and ModulePath like '" + ModulePath + "|%'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002904 File Offset: 0x00000B04
		public DataSet GetUnderSchools(int parentId, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* from BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID,");
			stringBuilder.Append("(SELECT * FROM BM_Areas a WHERE a.ParentID=" + parentId + " and IsSchool=1 and IsDelete=0) c");
			stringBuilder.Append(" WHERE (a.ColumnPath+'|' LIKE c.ColumnPath+'|%' OR a.ColumnPath=c.ColumnPath) ");
			if (!string.IsNullOrEmpty(where))
			{
				stringBuilder.Append(" and " + where);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000297C File Offset: 0x00000B7C
		public int GetSchoolsCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(1) from BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID");
			if (!string.IsNullOrEmpty(where))
			{
				stringBuilder.Append(" where " + where);
			}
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
	}
}
