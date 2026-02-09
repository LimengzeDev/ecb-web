using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000008 RID: 8
	public class BD_StudentScore
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00007494 File Offset: 0x00005694
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_StudentScore");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000074FC File Offset: 0x000056FC
		public bool Add(BD_StudentScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_StudentScore(");
			stringBuilder.Append("Id,StudentId,ColumnId,ColumnPath,SchoolYear,SubjectCode,Score)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StudentId,@ColumnId,@ColumnPath,@SchoolYear,@SubjectCode,@Score)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Score", SqlDbType.Decimal, 5)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.StudentId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Score;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007668 File Offset: 0x00005868
		public bool Update(BD_StudentScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_StudentScore set ");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Score=@Score");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Score", SqlDbType.Decimal, 5),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StudentId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.Score;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007804 File Offset: 0x00005A04
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_StudentScore ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007884 File Offset: 0x00005A84
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_StudentScore ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000078E0 File Offset: 0x00005AE0
		public BD_StudentScore GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentId,ColumnId,ColumnPath,SchoolYear,SubjectCode,Score from BD_StudentScore ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			BD_StudentScore bd_StudentScore = new BD_StudentScore();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_StudentScore result;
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

		// Token: 0x0600005B RID: 91 RVA: 0x00007998 File Offset: 0x00005B98
		public BD_StudentScore DataRowToModel(DataRow row)
		{
			BD_StudentScore bd_StudentScore = new BD_StudentScore();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					bd_StudentScore.Id = new Guid(row["Id"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					bd_StudentScore.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bd_StudentScore.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					bd_StudentScore.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					bd_StudentScore.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["SubjectCode"] != null)
				{
					bd_StudentScore.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					bd_StudentScore.Score = new decimal?(decimal.Parse(row["Score"].ToString()));
				}
			}
			return bd_StudentScore;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00007B8C File Offset: 0x00005D8C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StudentId,ColumnId,ColumnPath,SchoolYear,SubjectCode,Score ");
			stringBuilder.Append(" FROM BD_StudentScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007BF4 File Offset: 0x00005DF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StudentId,ColumnId,ColumnPath,SchoolYear,SubjectCode,Score ");
			stringBuilder.Append(" FROM BD_StudentScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007CA0 File Offset: 0x00005EA0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_StudentScore ");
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

		// Token: 0x0600005F RID: 95 RVA: 0x00007D14 File Offset: 0x00005F14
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BD_StudentScore T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007DD8 File Offset: 0x00005FD8
		public BD_StudentScore GetModel(Guid StudentId, int SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentId,ColumnId,ColumnPath,SchoolYear,SubjectCode,Score from BD_StudentScore ");
			stringBuilder.Append(" where StudentId=@StudentId and SubjectCode=@SubjectCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.Int, 32)
			};
			array[0].Value = StudentId;
			array[1].Value = SubjectCode;
			BD_StudentScore bd_StudentScore = new BD_StudentScore();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_StudentScore result;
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

		// Token: 0x06000061 RID: 97 RVA: 0x00007EB0 File Offset: 0x000060B0
		public bool DeleteByStudent(Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_StudentScore ");
			stringBuilder.Append(" where StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
