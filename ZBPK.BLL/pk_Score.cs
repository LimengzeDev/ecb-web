using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000006 RID: 6
	public class pk_Score
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00004E80 File Offset: 0x00003080
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_Score");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004EE8 File Offset: 0x000030E8
		public bool Add(pk_Score model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_Score(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,TermId,StudentId,SubjectCode,Score)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@TermId,@StudentId,@SubjectCode,@Score)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Score", SqlDbType.Decimal, 5)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.StudentId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Score;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005058 File Offset: 0x00003258
		public bool Update(pk_Score model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_Score set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Score=@Score");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.StudentId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.Score;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000051FC File Offset: 0x000033FC
		public bool Delete(Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_Score ");
			stringBuilder.Append(" where StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000527C File Offset: 0x0000347C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_Score ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000052D8 File Offset: 0x000034D8
		public pk_Score GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TermId,StudentId,SubjectCode,Score from pk_Score ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			pk_Score pk_Score = new pk_Score();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_Score result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005390 File Offset: 0x00003590
		public pk_Score DataRowToModel(DataRow row)
		{
			pk_Score pk_Score = new pk_Score();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					pk_Score.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_Score.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					pk_Score.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					pk_Score.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					pk_Score.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					pk_Score.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					pk_Score.Score = decimal.Parse(row["Score"].ToString());
				}
			}
			return pk_Score;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000559C File Offset: 0x0000379C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,TermId,StudentId,SubjectCode,Score ");
			stringBuilder.Append(" FROM pk_Score ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005604 File Offset: 0x00003804
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,TermId,StudentId,SubjectCode,Score ");
			stringBuilder.Append(" FROM pk_Score ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000056B0 File Offset: 0x000038B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_Score ");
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

		// Token: 0x0600004C RID: 76 RVA: 0x00005724 File Offset: 0x00003924
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from pk_Score T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000057E8 File Offset: 0x000039E8
		public bool Exists(Guid StudentId, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_Score");
			stringBuilder.Append(" where StudentId=@StudentId and SubjectCode=@SubjectCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20)
			};
			array[0].Value = StudentId;
			array[1].Value = SubjectCode;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000586C File Offset: 0x00003A6C
		public DataSet GetList(string FileName, string TabName, string strWhere, string OrderId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + FileName + " ");
			stringBuilder.Append(" FROM " + TabName + " ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" Order By  " + OrderId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000058FC File Offset: 0x00003AFC
		public bool Delete(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_Score ");
			stringBuilder.Append(" where " + strWhere);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005954 File Offset: 0x00003B54
		public int GetSubjectCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(DISTINCT(SubjectCode)) FROM dbo.pk_Score ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = -1;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000059C8 File Offset: 0x00003BC8
		public decimal GetStudentScore(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(Score) FROM dbo.pk_Score");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			decimal result;
			if (single == null)
			{
				result = 0m;
			}
			else
			{
				result = Convert.ToDecimal(single);
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005A40 File Offset: 0x00003C40
		public DataSet GetList(int ColumnId, Guid GradeId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StudentId,StudentName,C.SubjectCode,SubjectName,Score,OrderId INTO #Score FROM dbo.pk_Score C ");
			stringBuilder.Append(" LEFT JOIN dbo.fb_students S ON S.ID=C.StudentId ");
			stringBuilder.Append("  LEFT JOIN dbo.pk_subjects B ON B.SubjectCode=C.SubjectCode ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE C.ColumnId='",
				ColumnId,
				"' AND GradeId='",
				GradeId,
				"'"
			}));
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and " + strWhere);
			}
			stringBuilder.Append(" declare @sql NVARCHAR(max) ");
			stringBuilder.Append(" set @sql = 'select StudentId, StudentName '");
			stringBuilder.Append(" select @sql = @sql + ' , max(case SubjectName when ''' + SubjectName + ''' then Score else null end) [' + SubjectName + ']'from  (select distinct SubjectName from #Score) as a set @sql = @sql + ' from #Score group by StudentId, StudentName ORDER BY StudentName'");
			stringBuilder.Append(" exec(@sql) DROP TABLE #Score ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005B24 File Offset: 0x00003D24
		public DataSet GetListByPage(int ColumnId, Guid GradeId, string strWhere, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StudentId,StudentName,C.SubjectCode,SubjectName,Score,OrderId INTO #Score FROM dbo.pk_Score C ");
			stringBuilder.Append(" LEFT JOIN dbo.fb_students S ON S.ID=C.StudentId ");
			stringBuilder.Append("  LEFT JOIN dbo.pk_subjects B ON B.SubjectCode=C.SubjectCode ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE C.ColumnId='",
				ColumnId,
				"' AND GradeId='",
				GradeId,
				"'"
			}));
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and " + strWhere);
			}
			stringBuilder.Append(" declare @sql NVARCHAR(max) ");
			stringBuilder.Append(" set @sql = ' SELECT * FROM ( select ROW_NUMBER() OVER (order by StudentName) row, StudentId, StudentName '");
			stringBuilder.Append(string.Concat(new object[]
			{
				" select @sql = @sql + ' , max(case SubjectName when ''' + SubjectName + ''' then Score else null end) [' + SubjectName + ']'from  (select distinct SubjectName from #Score) as a set @sql = @sql + ' from #Score group by StudentId, StudentName ) TT WHERE TT.Row BETWEEN\t",
				startIndex,
				" AND ",
				endIndex,
				"' "
			}));
			stringBuilder.Append(" exec(@sql)  DROP TABLE #Score ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005C3C File Offset: 0x00003E3C
		public pk_Score GetModel(Guid StudentId, Guid TermId, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TermId,StudentId,SubjectCode,Score from pk_Score ");
			stringBuilder.Append(" where StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 50)
			};
			array[0].Value = StudentId;
			array[1].Value = TermId;
			array[2].Value = SubjectCode;
			pk_Score pk_Score = new pk_Score();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_Score result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
