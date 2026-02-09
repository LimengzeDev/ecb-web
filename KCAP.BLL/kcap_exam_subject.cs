using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using KCAP.Model;
using YunEdu.DBUtility;

namespace KCAP.BLL
{
	// Token: 0x02000003 RID: 3
	public class kcap_exam_subject
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002DF0 File Offset: 0x00000FF0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_exam_subject");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002E58 File Offset: 0x00001058
		public bool Add(kcap_exam_subject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into kcap_exam_subject(");
			stringBuilder.Append("Id,ColumnId,Columnpath,ExamSubject,BeginTime,EndTime,ExamId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@Columnpath,@ExamSubject,@BeginTime,@EndTime,@ExamId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamSubject", SqlDbType.NVarChar, 100),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.Columnpath;
			array[3].Value = model.ExamSubject;
			array[4].Value = model.BeginTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.ExamId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002FC4 File Offset: 0x000011C4
		public bool Update(kcap_exam_subject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update kcap_exam_subject set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Columnpath=@Columnpath,");
			stringBuilder.Append("ExamSubject=@ExamSubject,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("ExamId=@ExamId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamSubject", SqlDbType.NVarChar, 100),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.Columnpath;
			array[2].Value = model.ExamSubject;
			array[3].Value = model.BeginTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.ExamId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003164 File Offset: 0x00001364
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_exam_subject ");
			stringBuilder.Append(" where Id=@Id ");
			stringBuilder.Append(" delete from kcap_Invigilate ");
			stringBuilder.Append(" where ExamSessionId=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000031FC File Offset: 0x000013FC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_exam_subject ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003258 File Offset: 0x00001458
		public kcap_exam_subject GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,Columnpath,ExamSubject,BeginTime,EndTime,ExamId from kcap_exam_subject ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			kcap_exam_subject kcap_exam_subject = new kcap_exam_subject();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_exam_subject result;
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

		// Token: 0x06000017 RID: 23 RVA: 0x00003310 File Offset: 0x00001510
		public kcap_exam_subject DataRowToModel(DataRow row)
		{
			kcap_exam_subject kcap_exam_subject = new kcap_exam_subject();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					kcap_exam_subject.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kcap_exam_subject.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					kcap_exam_subject.Columnpath = row["Columnpath"].ToString();
				}
				if (row["ExamSubject"] != null)
				{
					kcap_exam_subject.ExamSubject = row["ExamSubject"].ToString();
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					kcap_exam_subject.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					kcap_exam_subject.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["ExamId"] != null && row["ExamId"].ToString() != "")
				{
					kcap_exam_subject.ExamId = new Guid(row["ExamId"].ToString());
				}
			}
			return kcap_exam_subject;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000352C File Offset: 0x0000172C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,Columnpath,ExamSubject,BeginTime,EndTime,ExamId ");
			stringBuilder.Append(" FROM kcap_exam_subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003594 File Offset: 0x00001794
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,Columnpath,ExamSubject,BeginTime,EndTime,ExamId ");
			stringBuilder.Append(" FROM kcap_exam_subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003640 File Offset: 0x00001840
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM kcap_exam_subject ");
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

		// Token: 0x0600001B RID: 27 RVA: 0x000036B4 File Offset: 0x000018B4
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
			stringBuilder.Append(")AS Row, T.*  from kcap_exam_subject T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003778 File Offset: 0x00001978
		public bool Exists(Guid Id, Guid ExamId, string ExamSubject)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_exam_subject");
			stringBuilder.Append(" where Id!=@Id and ExamId=@ExamId and ExamSubject=@ExamSubject");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamSubject", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Id;
			array[1].Value = ExamId;
			array[2].Value = ExamSubject;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000381C File Offset: 0x00001A1C
		public bool ExistsByDate(Guid Id, DateTime BeginDate, DateTime EndDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from  dbo.kcap_exam ");
			stringBuilder.Append(" where Id=@Id  AND @BeginDate>=TimeBegin AND @EndDate<=DATEADD(d,1,TimeEnd) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime)
			};
			array[0].Value = Id;
			array[1].Value = BeginDate;
			array[2].Value = EndDate;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000038BC File Offset: 0x00001ABC
		public bool ExistsByTime(Guid Id, Guid ExamId, DateTime BeginDate, DateTime EndDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_exam_subject ");
			stringBuilder.Append(" where Id!=@Id and ExamId=@ExamId AND ( (CONVERT(DATETIME,@BeginDate,120) between BeginTime AND EndTime) OR (CONVERT(DATETIME,@EndDate,120) between BeginTime AND EndTime))");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime)
			};
			array[0].Value = Id;
			array[1].Value = ExamId;
			array[2].Value = BeginDate;
			array[3].Value = EndDate;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003980 File Offset: 0x00001B80
		public DataTable GetExamsubjectByDistinctDate(Guid examId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ExamSubject,CONVERT(varchar(5),BeginTime,8)begintime,CONVERT(varchar(5),EndTime,8)endtime,CONVERT(varchar(100),BeginTime,23)date FROM kcap_exam_subject ");
			stringBuilder.Append(" where examId='" + examId + "'");
			stringBuilder.Append(" order by date,BeginTime");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000039E4 File Offset: 0x00001BE4
		public bool DeleteByExamId(Guid ExamId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_Invigilate ");
			stringBuilder.Append(" where ExamSessionId IN (SELECT Id FROM dbo.kcap_exam_subject WHERE ExamId=@ExamId) ");
			stringBuilder.Append(" delete from kcap_exam_subject ");
			stringBuilder.Append(" where ExamId=@ExamId ");
			stringBuilder.Append(" delete from kcap_room_numbers ");
			stringBuilder.Append(" where ExamId=@ExamId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExamId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003A94 File Offset: 0x00001C94
		public kcap_exam_subject GetModel(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,Columnpath,ExamSubject,BeginTime,EndTime,ExamId from kcap_exam_subject ");
			stringBuilder.Append(" where " + strWhere);
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			kcap_exam_subject result;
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
