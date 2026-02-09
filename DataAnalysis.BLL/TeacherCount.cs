using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;

namespace DataAnalysis.BLL
{
	// Token: 0x02000004 RID: 4
	public class TeacherCount
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002F2C File Offset: 0x0000112C
		public DataSet GetTeacherCountByYearList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  COUNT(*) _Count,YEAR(M.CreateDate) AS _Time FROM dbo.UserInfos U LEFT JOIN dbo.aspnet_Membership M ON U.UserID=M.UserId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY YEAR(M.CreateDate) ORDER BY _Time ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F94 File Offset: 0x00001194
		public DataSet GetTeacherAgeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT ( CAST(CONVERT(CHAR(8), GETDATE(), 112) AS INT) - CAST(CONVERT(CHAR(8), SUBSTRING(NewCardId, 7, 8), 112) AS INT) ) / 10000 Age,Sex INTO #Age   FROM dbo.UserInfos  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" SELECT  sum( case WHEN Age <=20 AND Age >0 AND Sex='男' then 1 else 0 end) '男20以下',");
			stringBuilder.Append(" sum( case WHEN Age <=20 AND Age >0 AND Sex='女' then 1 else 0 end) '女20以下',");
			stringBuilder.Append(" sum( case WHEN Age>=21 and Age<=30 AND Sex='男' then 1 else 0 end) '男21-30',");
			stringBuilder.Append(" sum( case WHEN Age>=21 and Age<=30 AND Sex='女' then 1 else 0 end) '女21-30',");
			stringBuilder.Append(" sum( case WHEN Age>=31 and Age<=40 AND Sex='男' then 1 else 0 end) '男31-40',");
			stringBuilder.Append(" sum( case WHEN Age>=31 and Age<=40 AND Sex='女' then 1 else 0 end) '女31-40',");
			stringBuilder.Append(" sum( case WHEN Age>=41 and Age<=50 AND Sex='男' then 1 else 0 end) '男41-50',");
			stringBuilder.Append(" sum( case WHEN Age>=41 and Age<=50 AND Sex='女' then 1 else 0 end) '女41-50',");
			stringBuilder.Append(" sum( case WHEN Age>=51 and Age<=60 AND Sex='男' then 1 else 0 end) '男51-60',");
			stringBuilder.Append(" sum( case WHEN Age>=51 and Age<=60 AND Sex='女' then 1 else 0 end) '女51-60',");
			stringBuilder.Append(" sum( case WHEN Age>=61  AND Sex='男' then 1 else 0 end) '男61以上',");
			stringBuilder.Append(" sum( case WHEN Age>=61  AND Sex='女' then 1 else 0 end) '女61以上'");
			stringBuilder.Append(" FROM  #Age  DROP TABLE  #Age ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000308C File Offset: 0x0000128C
		public int GetRecordRecordsCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(DISTINCT(UserId)) FROM dbo.aspnet_AccessRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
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

		// Token: 0x06000022 RID: 34 RVA: 0x00003100 File Offset: 0x00001300
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(*) FROM dbo.UserInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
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

		// Token: 0x06000023 RID: 35 RVA: 0x00003174 File Offset: 0x00001374
		public DataSet GetListOnBM_Areas(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  a.*,AreaName,StageTypeCode,JobTitleID  FROM dbo.UserInfos a LEFT JOIN dbo.BM_Areas b ON a.ColumnId=b.ColumnID LEFT JOIN dbo.UserInfos_Teacher c ON a.UserID=c.UserID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000031D0 File Offset: 0x000013D0
		public DataSet GetAwardList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT   COUNT(*) _count , a.UserID,TName,a.ColumnPath FROM dbo.UserInfos a LEFT JOIN JC_TeacherHonors b ON a.UserNo=b.TeacherNo LEFT JOIN JC_TeacherResearchs c ON a.UserNo=c.TeacherNo");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.UserID,TName,a.ColumnPath");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003238 File Offset: 0x00001438
		public DataSet getTeacherUseCondition(string txtBeginTime, string txtEndTime, string ColumnPath, string ColumnPaths, string CName, int startIndex, int endIndex, string AreaNames, string StageTypeCodes)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@UserIDs", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnPathss", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@AreaNames", SqlDbType.NVarChar, 128),
				new SqlParameter("@StageTypeCodes", SqlDbType.NVarChar, 100)
			};
			array[0].Value = ((txtBeginTime == "") ? null : txtBeginTime);
			array[1].Value = ((txtEndTime == "") ? null : txtEndTime);
			array[2].Value = CName;
			array[3].Value = ColumnPath;
			array[4].Value = ColumnPaths;
			array[5].Value = startIndex;
			array[6].Value = endIndex;
			array[7].Value = ((AreaNames == "") ? null : AreaNames);
			array[8].Value = ((StageTypeCodes == "") ? null : StageTypeCodes);
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_TeacherUseCondition", array, null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000033B4 File Offset: 0x000015B4
		public DataSet getTeacherModuleCondition(string txtBeginTime, string txtEndTime, string Module, int startIndex, int endIndex, string ColumnPath)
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
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_TeacherModuleCondition", array, null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000034B0 File Offset: 0x000016B0
		public DataSet getTeacherModuleCount(string ColumnPath, string UserId, string Start, string End, int startIndex, int endIndex, string Module, string AppId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StartDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@EndDate", SqlDbType.NVarChar, 10),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserIDs", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnPaths", SqlDbType.NVarChar, 500),
				new SqlParameter("@startIndex", SqlDbType.Int, 32),
				new SqlParameter("@endIndex", SqlDbType.Int, 32),
				new SqlParameter("@AppId", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ((Start == "") ? null : Start);
			array[1].Value = ((End == "") ? null : End);
			array[2].Value = Module;
			array[3].Value = UserId;
			array[4].Value = ColumnPath;
			array[5].Value = startIndex;
			array[6].Value = endIndex;
			array[7].Value = ((AppId == "") ? null : AppId);
			return DbHelperSQL.RunProcedureReturnMoreDateTable("aspnet_Teacher_ModuleCount", array, null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000035FC File Offset: 0x000017FC
		public int GetTeacherCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(1) from UserInfos c left join BM_Areas a on a.ColumnID=c.ColumnId left join JC_SchoolInfos b on a.ColumnID=b.ColumnID");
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
