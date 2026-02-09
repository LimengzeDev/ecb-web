using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x0200000D RID: 13
	public class xk_record
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00009F30 File Offset: 0x00008130
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00009F98 File Offset: 0x00008198
		public int Add(xk_record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xk_record(Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime)");
			stringBuilder.Append("values(@Id,@ColumnId,@ColumnPath,@TermId,@StudentId,@CourseId,@SelectTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.StudentId;
			array[5].Value = model.CourseId;
			array[6].Value = model.SelectTime;
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000A0D8 File Offset: 0x000082D8
		public bool Update(xk_record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xk_record set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CourseId=@CourseId,");
			stringBuilder.Append("SelectTime=@SelectTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.StudentId;
			array[4].Value = model.CourseId;
			array[5].Value = model.SelectTime;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000A280 File Offset: 0x00008480
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000A300 File Offset: 0x00008500
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000A35C File Offset: 0x0000855C
		public xk_record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime from xk_record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			xk_record xk_record = new xk_record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_record result;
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

		// Token: 0x060000B0 RID: 176 RVA: 0x0000A414 File Offset: 0x00008614
		public xk_record DataRowToModel(DataRow row)
		{
			xk_record xk_record = new xk_record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xk_record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xk_record.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					xk_record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					xk_record.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					xk_record.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CourseId"] != null && row["CourseId"].ToString() != "")
				{
					xk_record.CourseId = new Guid(row["CourseId"].ToString());
				}
				if (row["SelectTime"] != null && row["SelectTime"].ToString() != "")
				{
					xk_record.SelectTime = new DateTime?(DateTime.Parse(row["SelectTime"].ToString()));
				}
			}
			return xk_record;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000A650 File Offset: 0x00008850
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime ");
			stringBuilder.Append(" FROM xk_record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000A6B8 File Offset: 0x000088B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime ");
			stringBuilder.Append(" FROM xk_record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000A764 File Offset: 0x00008964
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xk_record ");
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

		// Token: 0x060000B4 RID: 180 RVA: 0x0000A7D8 File Offset: 0x000089D8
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
			stringBuilder.Append(")AS Row, T.*  from xk_record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000A89C File Offset: 0x00008A9C
		public int Add(xk_record model, Dictionary<Guid, int> CourseList)
		{
			int num = 0;
			DataTable dataTable = this.GetList("").Tables[0];
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (Guid guid in CourseList.Keys)
					{
						stringBuilder.Clear();
						stringBuilder.Append("select count(1) from xk_record where CourseId=@CourseId");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier)
						};
						array[0].Value = guid;
						xk_record.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
						object obj = sqlCommand.ExecuteScalar();
						sqlCommand.Parameters.Clear();
						if (obj != null)
						{
							int num2 = int.Parse(obj.ToString());
							if (num2 >= CourseList[guid])
							{
								throw new Exception("有门课程人数已满!");
							}
						}
						stringBuilder.Clear();
						stringBuilder.Append("insert into xk_record(Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime)");
						stringBuilder.Append("values(@Id,@ColumnId,@ColumnPath,@TermId,@StudentId,@CourseId,@SelectTime)");
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@ColumnId", SqlDbType.Int, 4),
							new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
							new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@SelectTime", SqlDbType.DateTime)
						};
						array2[0].Value = Guid.NewGuid();
						array2[1].Value = model.ColumnId;
						array2[2].Value = model.ColumnPath;
						array2[3].Value = model.TermId;
						array2[4].Value = model.StudentId;
						array2[5].Value = guid;
						array2[6].Value = model.SelectTime;
						xk_record.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
						num += sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public bool DeleteByCourseId(Guid CourseId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_record ");
			stringBuilder.Append(" where CourseId=@CourseId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CourseId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000AC78 File Offset: 0x00008E78
		public bool DeleteByGradeId(Guid GradeId, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" delete from xk_record where StudentId in (Select Id from fb_students where GradeId =@GradeId) and TermId =@TermId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GradeId;
			array[1].Value = TermId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000AD0C File Offset: 0x00008F0C
		public bool DeleteByStudentId(Guid StudentId, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" delete from xk_record where StudentId = @StudentId and TermId =@TermId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			array[1].Value = TermId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		public xk_record GetModel(Guid StudentId, Guid CourseId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,StudentId,CourseId,SelectTime from xk_record ");
			stringBuilder.Append(" where StudentId=@StudentId AND CourseId=@CourseId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			array[1].Value = CourseId;
			xk_record xk_record = new xk_record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_record result;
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

		// Token: 0x060000BA RID: 186 RVA: 0x0000AE7C File Offset: 0x0000907C
		public DataSet GetListAllRecord(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select StudentID,dbo.getCode(StudentID) AS _Subjects,r.ColumnId,GradeId INTO #Subject from xk_record R LEFT JOIN dbo.fb_students S ON r.StudentId=s.Id group by StudentID,r.ColumnId,GradeId  ORDER BY _Subjects");
			stringBuilder.Append(" SELECT  _Subjects,COUNT(_Subjects) AS _Count from #Subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY  _Subjects,ColumnId  ORDER BY _Subjects,_Count DESC");
			stringBuilder.Append(" DROP TABLE #Subject");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000AEFC File Offset: 0x000090FC
		public int GetRecordCountbyGrade(Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(distinct a.StudentId) as _count from xk_record a left join fb_students b on a.StudentId = b.Id ");
			stringBuilder.Append(" where b.GradeId=@GradeId  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GradeId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x060000BC RID: 188 RVA: 0x0000AF80 File Offset: 0x00009180
		public int GetRecordCountAndSigle(string strwhere, string strwhere1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select StudentID,StudentName,Sex,ClassId,dbo.getCode(StudentID) AS _Subjects,R.ColumnId,GradeId,IdCardNo INTO #Subject from xk_record R  LEFT JOIN dbo.fb_students S ON S.Id=R.StudentId GROUP BY StudentId,StudentName,Sex,ClassId,R.ColumnId,GradeId,IdCardNo");
			stringBuilder.AppendLine(" select COUNT(distinct StudentId) as _count from #Subject ");
			if (strwhere.Trim() != "" && strwhere1.Trim() != "")
			{
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					" where ",
					strwhere,
					"   and _Subjects  ",
					strwhere1,
					" "
				}));
			}
			stringBuilder.AppendLine(" DROP TABLE #Subject");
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

		// Token: 0x060000BD RID: 189 RVA: 0x0000B04C File Offset: 0x0000924C
		public bool Exists(Guid StudentId, Guid CourseId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_record");
			stringBuilder.Append(" where StudentId=@StudentId and CourseId=@CourseId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CourseId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			array[1].Value = CourseId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000B0D4 File Offset: 0x000092D4
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}
	}
}
