using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using KCAP.Model;
using YunEdu.DBUtility;

namespace KCAP.BLL
{
	// Token: 0x02000004 RID: 4
	public class kcap_Invigilate
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00003B28 File Offset: 0x00001D28
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_Invigilate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003B90 File Offset: 0x00001D90
		public bool Add(kcap_Invigilate model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into kcap_Invigilate(");
			stringBuilder.Append("Id,ColumnId,Columnpath,ExamRecordId,ExamSessionId,Invigilator,CreatTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@Columnpath,@ExamRecordId,@ExamSessionId,@Invigilator,@CreatTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamSessionId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Invigilator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.Columnpath;
			array[3].Value = model.ExamRecordId;
			array[4].Value = model.ExamSessionId;
			array[5].Value = model.Invigilator;
			array[6].Value = model.CreatTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003D04 File Offset: 0x00001F04
		public bool Update(kcap_Invigilate model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update kcap_Invigilate set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Columnpath=@Columnpath,");
			stringBuilder.Append("ExamRecordId=@ExamRecordId,");
			stringBuilder.Append("ExamSessionId=@ExamSessionId,");
			stringBuilder.Append("Invigilator=@Invigilator,");
			stringBuilder.Append("CreatTime=@CreatTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamSessionId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Invigilator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.Columnpath;
			array[2].Value = model.ExamRecordId;
			array[3].Value = model.ExamSessionId;
			array[4].Value = model.Invigilator;
			array[5].Value = model.CreatTime;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003EAC File Offset: 0x000020AC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_Invigilate ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003F2C File Offset: 0x0000212C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_Invigilate ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003F88 File Offset: 0x00002188
		public kcap_Invigilate GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,Columnpath,ExamRecordId,ExamSessionId,Invigilator,CreatTime from kcap_Invigilate ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			kcap_Invigilate kcap_Invigilate = new kcap_Invigilate();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_Invigilate result;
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

		// Token: 0x06000029 RID: 41 RVA: 0x00004040 File Offset: 0x00002240
		public kcap_Invigilate DataRowToModel(DataRow row)
		{
			kcap_Invigilate kcap_Invigilate = new kcap_Invigilate();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					kcap_Invigilate.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kcap_Invigilate.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					kcap_Invigilate.Columnpath = row["Columnpath"].ToString();
				}
				if (row["ExamRecordId"] != null && row["ExamRecordId"].ToString() != "")
				{
					kcap_Invigilate.ExamRecordId = new Guid(row["ExamRecordId"].ToString());
				}
				if (row["ExamSessionId"] != null && row["ExamSessionId"].ToString() != "")
				{
					kcap_Invigilate.ExamSessionId = new Guid(row["ExamSessionId"].ToString());
				}
				if (row["Invigilator"] != null && row["Invigilator"].ToString() != "")
				{
					kcap_Invigilate.Invigilator = new Guid(row["Invigilator"].ToString());
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					kcap_Invigilate.CreatTime = new DateTime?(DateTime.Parse(row["CreatTime"].ToString()));
				}
			}
			return kcap_Invigilate;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000427C File Offset: 0x0000247C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,Columnpath,ExamRecordId,ExamSessionId,Invigilator,CreatTime ");
			stringBuilder.Append(" FROM kcap_Invigilate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000042E4 File Offset: 0x000024E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,Columnpath,ExamRecordId,ExamSessionId,Invigilator,CreatTime ");
			stringBuilder.Append(" FROM kcap_Invigilate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004390 File Offset: 0x00002590
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM kcap_Invigilate ");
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

		// Token: 0x0600002D RID: 45 RVA: 0x00004404 File Offset: 0x00002604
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
			stringBuilder.Append(")AS Row, T.*  from kcap_Invigilate T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000044C8 File Offset: 0x000026C8
		public bool DeleteByRoomnumbersId(Guid roomnumbersId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_Invigilate ");
			stringBuilder.Append(" where ExamRecordId=@ExamRecordId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExamRecordId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = roomnumbersId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004548 File Offset: 0x00002748
		public kcap_Invigilate GetModel(Guid roomnumbersid, Guid subjectid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,Columnpath,ExamRecordId,ExamSessionId,Invigilator,CreatTime from kcap_Invigilate ");
			stringBuilder.Append(" where ExamRecordId=@ExamRecordId AND ExamSessionId=@ExamSessionId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExamRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExamSessionId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = roomnumbersid;
			array[1].Value = subjectid;
			kcap_Invigilate kcap_Invigilate = new kcap_Invigilate();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_Invigilate result;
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

		// Token: 0x06000030 RID: 48 RVA: 0x00004624 File Offset: 0x00002824
		public DataTable GetInvigilateTeacherByExamId(Guid examid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT UserNo FROM kcap_Invigilate ");
			stringBuilder.Append(" INNER JOIN UserInfos ON UserInfos.UserID=Invigilator ");
			stringBuilder.Append(" where ExamRecordId IN (SELECT Id FROM dbo.kcap_room_numbers WHERE ExamId='" + examid + "')");
			kcap_Invigilate kcap_Invigilate = new kcap_Invigilate();
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004690 File Offset: 0x00002890
		public DataSet GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT i.Invigilator, m.CName,e.ExamName,COUNT(Invigilator) AS 监考次数 INTO #count FROM dbo.kcap_Invigilate I LEFT JOIN dbo.aspnet_Membership M ON i.Invigilator=m.UserId LEFT JOIN dbo.kcap_exam_subject S ON i.ExamSessionId=s.Id LEFT JOIN dbo.kcap_exam E ON e.Id=s.ExamId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY i.Invigilator ,m.CName, e.ExamName ");
			stringBuilder.Append("declare @sql varchar(8000) set @sql = 'select Invigilator, CName 'select @sql = @sql + ' , max(case ExamName when ''' + ExamName + ''' then 监考次数 else 0 end) [' + ExamName + ']'from (select distinct ExamName from #count) as a set @sql = @sql + ' from #count group by Invigilator, CName'exec(@sql) DROP TABLE #count");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004704 File Offset: 0x00002904
		public DataSet GetCountSum(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT i.Invigilator, m.CName,e.ExamName,COUNT(Invigilator) AS 监考次数 INTO #count FROM dbo.kcap_Invigilate I LEFT JOIN dbo.aspnet_Membership M ON i.Invigilator=m.UserId LEFT JOIN dbo.kcap_exam_subject S ON i.ExamSessionId=s.Id LEFT JOIN dbo.kcap_exam E ON e.Id=s.ExamId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY i.Invigilator ,m.CName, e.ExamName ");
			stringBuilder.Append("select SUM(监考次数) as 总计 from #count DROP TABLE #count");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
