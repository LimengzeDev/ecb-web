using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using KCAP.Model;
using YunEdu.DBUtility;

namespace KCAP.BLL
{
	// Token: 0x02000002 RID: 2
	public class kcap_exam
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_exam");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(kcap_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into kcap_exam(");
			stringBuilder.Append("Id,ColumnId,Columnpath,TimeBegin,TimeEnd,ExamName,GradeId,TermId,Creater,CreatTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@Columnpath,@TimeBegin,@TimeEnd,@ExamName,@GradeId,@TermId,@Creater,@CreatTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TimeBegin", SqlDbType.DateTime),
				new SqlParameter("@TimeEnd", SqlDbType.DateTime),
				new SqlParameter("@ExamName", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creater", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.Columnpath;
			array[3].Value = model.TimeBegin;
			array[4].Value = model.TimeEnd;
			array[5].Value = model.ExamName;
			array[6].Value = model.GradeId;
			array[7].Value = model.TermId;
			array[8].Value = model.Creater;
			array[9].Value = model.CreatTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000022A4 File Offset: 0x000004A4
		public bool Update(kcap_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update kcap_exam set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Columnpath=@Columnpath,");
			stringBuilder.Append("TimeBegin=@TimeBegin,");
			stringBuilder.Append("TimeEnd=@TimeEnd,");
			stringBuilder.Append("ExamName=@ExamName,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("Creater=@Creater,");
			stringBuilder.Append("CreatTime=@CreatTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TimeBegin", SqlDbType.DateTime),
				new SqlParameter("@TimeEnd", SqlDbType.DateTime),
				new SqlParameter("@ExamName", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creater", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.Columnpath;
			array[2].Value = model.TimeBegin;
			array[3].Value = model.TimeEnd;
			array[4].Value = model.ExamName;
			array[5].Value = model.GradeId;
			array[6].Value = model.TermId;
			array[7].Value = model.Creater;
			array[8].Value = model.CreatTime;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000024D8 File Offset: 0x000006D8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_Invigilate ");
			stringBuilder.Append(" where ExamSessionId IN (SELECT Id FROM dbo.kcap_exam_subject WHERE ExamId=@Id) ");
			stringBuilder.Append(" delete from kcap_exam_subject ");
			stringBuilder.Append(" where ExamId=@Id ");
			stringBuilder.Append(" delete from kcap_room_numbers ");
			stringBuilder.Append(" where ExamId=@Id ");
			stringBuilder.Append(" delete from kcap_exam ");
			stringBuilder.Append("  where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000025A0 File Offset: 0x000007A0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_exam ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000025FC File Offset: 0x000007FC
		public kcap_exam GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,Columnpath,TimeBegin,TimeEnd,ExamName,GradeId,TermId,Creater,CreatTime from kcap_exam ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			kcap_exam kcap_exam = new kcap_exam();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_exam result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x000026B4 File Offset: 0x000008B4
		public kcap_exam DataRowToModel(DataRow row)
		{
			kcap_exam kcap_exam = new kcap_exam();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					kcap_exam.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kcap_exam.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					kcap_exam.Columnpath = row["Columnpath"].ToString();
				}
				if (row["TimeBegin"] != null && row["TimeBegin"].ToString() != "")
				{
					kcap_exam.TimeBegin = new DateTime?(DateTime.Parse(row["TimeBegin"].ToString()));
				}
				if (row["TimeEnd"] != null && row["TimeEnd"].ToString() != "")
				{
					kcap_exam.TimeEnd = new DateTime?(DateTime.Parse(row["TimeEnd"].ToString()));
				}
				if (row["ExamName"] != null)
				{
					kcap_exam.ExamName = row["ExamName"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					kcap_exam.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					kcap_exam.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Creater"] != null && row["Creater"].ToString() != "")
				{
					kcap_exam.Creater = new Guid(row["Creater"].ToString());
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					kcap_exam.CreatTime = new DateTime?(DateTime.Parse(row["CreatTime"].ToString()));
				}
			}
			return kcap_exam;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000029C4 File Offset: 0x00000BC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,Columnpath,TimeBegin,TimeEnd,ExamName,GradeId,TermId,Creater,CreatTime ");
			stringBuilder.Append(" FROM kcap_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002A2C File Offset: 0x00000C2C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,Columnpath,TimeBegin,TimeEnd,ExamName,GradeId,TermId,Creater,CreatTime ");
			stringBuilder.Append(" FROM kcap_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002AD8 File Offset: 0x00000CD8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM kcap_exam ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002B4C File Offset: 0x00000D4C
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
			stringBuilder.Append(")AS Row, T.*  from kcap_exam T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002C10 File Offset: 0x00000E10
		public bool Exists(Guid Id, Guid GradeId, string ExamName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_exam");
			stringBuilder.Append(" where Id!=@Id and GradeId=@GradeId and ExamName=@ExamName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Id;
			array[1].Value = GradeId;
			array[2].Value = ExamName;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public DataSet GetList(string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select e.Id,g.GradeName+e.ExamName AS Name FROM dbo.kcap_exam E LEFT  JOIN dbo.JC_GradeInfos G ON E.GradeId = G.ID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002D24 File Offset: 0x00000F24
		public bool ExistsByDate(Guid Id, Guid GradeId, DateTime BeginDate, DateTime EndDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from  dbo.kcap_exam ");
			stringBuilder.Append(" where Id!=@Id and GradeId=@GradeId  AND @BeginDate>=TimeBegin AND @EndDate<=DATEADD(d,1,TimeEnd) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime)
			};
			array[0].Value = Id;
			array[1].Value = GradeId;
			array[2].Value = BeginDate;
			array[3].Value = EndDate;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
