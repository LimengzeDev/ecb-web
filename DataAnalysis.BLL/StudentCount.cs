using System;
using System.Data;
using System.Text;
using YunEdu.DBUtility;

namespace DataAnalysis.BLL
{
	// Token: 0x02000003 RID: 3
	public class StudentCount
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000029EC File Offset: 0x00000BEC
		public DataSet GetStudentCountByGrade(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT (SELECT DictText FROM dbo.Site_Dictionary WHERE DictTypeId=40 AND DictValue=G.GradeCode) AS GradeName,COUNT(S.Id) AS _Count FROM dbo.JC_GradeInfos G LEFT JOIN dbo.JC_StudentInfos S ON g.ID=S.GradeId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("  GROUP BY G.GradeCode");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002A54 File Offset: 0x00000C54
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(*) FROM dbo.JC_StudentInfos S  LEFT JOIN dbo.JC_GradeInfos G  ON g.ID=S.GradeId ");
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

		// Token: 0x06000015 RID: 21 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public DataSet GetStudentAgeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT ( CAST(CONVERT(CHAR(8), GETDATE(), 112) AS INT) - CAST(CONVERT(CHAR(8), SUBSTRING(IdCardNo, 7, 8), 112) AS INT) ) / 10000 Age,Sex INTO #Age FROM dbo.JC_StudentInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" SELECT  ISNULL(sum( case WHEN Age <=10 AND Age >0 AND Sex='1' then 1 else 0 end),0) '男10以下',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age <=10 AND Age >0 AND Sex='2' then 1 else 0 end),0) '女10以下',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=11 and Age<=13 AND Sex='1' then 1 else 0 end),0) '男11-13',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=11 and Age<=13 AND Sex='2' then 1 else 0 end),0) '女11-13',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=14 and Age<=15 AND Sex='1' then 1 else 0 end),0) '男14-15',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=14 and Age<=15 AND Sex='2' then 1 else 0 end),0) '女14-15',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=16 and Age<=18 AND Sex='1' then 1 else 0 end),0) '男16-18',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=16 and Age<=18 AND Sex='2' then 1 else 0 end),0) '女16-18',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=19 and Age<=20 AND Sex='1' then 1 else 0 end),0) '男19-20',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=19 and Age<=20 AND Sex='2' then 1 else 0 end),0) '女19-20',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=21  AND Sex='1' then 1 else 0 end),0) '男21以上',");
			stringBuilder.Append(" ISNULL(sum( case WHEN Age>=21  AND Sex='2' then 1 else 0 end),0) '女21以上'");
			stringBuilder.Append(" FROM  #Age  DROP TABLE  #Age ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002BC0 File Offset: 0x00000DC0
		public DataSet GetStudentYearList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT YEAR (right(SchoolYear,4)) _Year,COUNT(*) _Count FROM JC_StudentInfos");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY YEAR (right(SchoolYear,4)) ");
			stringBuilder.Append(" ORDER BY YEAR (right(SchoolYear,4))");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002C34 File Offset: 0x00000E34
		public DataSet GetStudentAddList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT YEAR (CreateDate) _Year,COUNT(*) _Count FROM JC_StudentInfos");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY YEAR (CreateDate) ");
			stringBuilder.Append(" ORDER BY YEAR (CreateDate)");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM dbo.JC_StudentInfos S LEFT JOIN dbo.JC_GradeInfos G ON S.GradeID = G.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002D04 File Offset: 0x00000F04
		public DataSet GetStudentYearGradeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT YEAR (right(S.SchoolYear,4)) _Year,COUNT(*) _Count,EduStageCode  FROM  dbo.JC_StudentClass S LEFT JOIN dbo.JC_GradeInfos G ON S.GradeID = G.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY YEAR (right(S.SchoolYear,4)),EduStageCode  ");
			stringBuilder.Append(" ORDER BY _Year");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002D78 File Offset: 0x00000F78
		public DataSet GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  COUNT(*) _count,AreaName,a.ColumnId,a.ColumnPath");
			stringBuilder.Append(" FROM dbo.JC_StudentInfos a LEFT JOIN dbo.BM_Areas b ON a.ColumnId=b.ColumnID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" GROUP BY  AreaName,a.ColumnId,a.ColumnPath");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002DEC File Offset: 0x00000FEC
		public DataSet GetListOnBM_Areas(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  a.*,AreaName,StageTypeCode ");
			stringBuilder.Append(" FROM dbo.JC_StudentInfos a LEFT JOIN dbo.BM_Areas b ON a.ColumnId=b.ColumnID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002E54 File Offset: 0x00001054
		public DataSet GetClassListOnBM_Areas(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  a.*,AreaName,StageTypeCode ");
			stringBuilder.Append(" FROM dbo.JC_ClassInfos a LEFT JOIN dbo.BM_Areas b ON a.SchoolId=b.ColumnID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002EBC File Offset: 0x000010BC
		public int GetStudentCount(string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(1) from JC_StudentInfos c left join BM_Areas a on a.ColumnID=c.ColumnId left join JC_SchoolInfos b on a.ColumnID=b.ColumnID");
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
