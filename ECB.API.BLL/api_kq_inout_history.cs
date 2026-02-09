using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000003 RID: 3
	public class api_kq_inout_history
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00005B94 File Offset: 0x00003D94
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from api_kq_inout_history");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005BFC File Offset: 0x00003DFC
		public bool Add(api_kq_inout_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into api_kq_inout_history(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,UserId,ArriveMorning,OutMorning,ArriveAfternoon,OutAfternoon,RecordDate,JsonStu)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@UserId,@ArriveMorning,@OutMorning,@ArriveAfternoon,@OutAfternoon,@RecordDate,@JsonStu)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArriveMorning", SqlDbType.Int, 4),
				new SqlParameter("@OutMorning", SqlDbType.Int, 4),
				new SqlParameter("@ArriveAfternoon", SqlDbType.Int, 4),
				new SqlParameter("@OutAfternoon", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3),
				new SqlParameter("@JsonStu", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = Guid.NewGuid();
			array[4].Value = model.ArriveMorning;
			array[5].Value = model.OutMorning;
			array[6].Value = model.ArriveAfternoon;
			array[7].Value = model.OutAfternoon;
			array[8].Value = model.RecordDate;
			array[9].Value = model.JsonStu;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005DDC File Offset: 0x00003FDC
		public bool Update(api_kq_inout_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update api_kq_inout_history set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("ArriveMorning=@ArriveMorning,");
			stringBuilder.Append("OutMorning=@OutMorning,");
			stringBuilder.Append("ArriveAfternoon=@ArriveAfternoon,");
			stringBuilder.Append("OutAfternoon=@OutAfternoon,");
			stringBuilder.Append("RecordDate=@RecordDate,");
			stringBuilder.Append("JsonStu=@JsonStu");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArriveMorning", SqlDbType.Int, 4),
				new SqlParameter("@OutMorning", SqlDbType.Int, 4),
				new SqlParameter("@ArriveAfternoon", SqlDbType.Int, 4),
				new SqlParameter("@OutAfternoon", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3),
				new SqlParameter("@JsonStu", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.ArriveMorning;
			array[4].Value = model.OutMorning;
			array[5].Value = model.ArriveAfternoon;
			array[6].Value = model.OutAfternoon;
			array[7].Value = model.RecordDate;
			array[8].Value = model.JsonStu;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00006014 File Offset: 0x00004214
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout_history ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00006094 File Offset: 0x00004294
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout_history ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000060F0 File Offset: 0x000042F0
		public api_kq_inout_history GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,UserId,ArriveMorning,OutMorning,ArriveAfternoon,OutAfternoon,RecordDate,JsonStu from api_kq_inout_history ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			api_kq_inout_history api_kq_inout_history = new api_kq_inout_history();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			api_kq_inout_history result;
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

		// Token: 0x0600003D RID: 61 RVA: 0x000061A8 File Offset: 0x000043A8
		public api_kq_inout_history DataRowToModel(DataRow row)
		{
			api_kq_inout_history api_kq_inout_history = new api_kq_inout_history();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					api_kq_inout_history.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					api_kq_inout_history.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					api_kq_inout_history.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					api_kq_inout_history.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ArriveMorning"] != null && row["ArriveMorning"].ToString() != "")
				{
					api_kq_inout_history.ArriveMorning = new int?(int.Parse(row["ArriveMorning"].ToString()));
				}
				if (row["OutMorning"] != null && row["OutMorning"].ToString() != "")
				{
					api_kq_inout_history.OutMorning = new int?(int.Parse(row["OutMorning"].ToString()));
				}
				if (row["ArriveAfternoon"] != null && row["ArriveAfternoon"].ToString() != "")
				{
					api_kq_inout_history.ArriveAfternoon = new int?(int.Parse(row["ArriveAfternoon"].ToString()));
				}
				if (row["OutAfternoon"] != null && row["OutAfternoon"].ToString() != "")
				{
					api_kq_inout_history.OutAfternoon = new int?(int.Parse(row["OutAfternoon"].ToString()));
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					api_kq_inout_history.RecordDate = DateTime.Parse(row["RecordDate"].ToString());
				}
				if (row["JsonStu"] != null)
				{
					api_kq_inout_history.JsonStu = row["JsonStu"].ToString();
				}
			}
			return api_kq_inout_history;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000064B8 File Offset: 0x000046B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,UserId,ArriveMorning,OutMorning,ArriveAfternoon,OutAfternoon,RecordDate,JsonStu ");
			stringBuilder.Append(" FROM api_kq_inout_history ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00006520 File Offset: 0x00004720
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,UserId,ArriveMorning,OutMorning,ArriveAfternoon,OutAfternoon,RecordDate,JsonStu ");
			stringBuilder.Append(" FROM api_kq_inout_history ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000065CC File Offset: 0x000047CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM api_kq_inout_history ");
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

		// Token: 0x06000041 RID: 65 RVA: 0x00006640 File Offset: 0x00004840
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
			stringBuilder.Append(")AS Row, T.*  from api_kq_inout_history T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006704 File Offset: 0x00004904
		public DataSet GetTeaMouthList(string UserId, string Mouth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select RecordDate, ArriveMorning as Status ");
			stringBuilder.Append(" FROM api_kq_inout_history ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where  UserId='",
				UserId,
				"' and CONVERT(varchar(7),RecordDate,120)='",
				Mouth,
				"' "
			}));
			if (DateTime.Now.Year.ToString() == Mouth.Split(new char[]
			{
				'-'
			})[0] && Convert.ToInt32(DateTime.Now.Month.ToString()) == Convert.ToInt32(Mouth.Split(new char[]
			{
				'-'
			})[1]))
			{
				stringBuilder.Append(" union ");
				stringBuilder.Append(" select CONVERT(varchar(100), GETDATE(), 23) as RecordDate,ISNULL( max(CASE WHEN Status=1 THEN 3 ELSE 2 END),1) as Status ");
				stringBuilder.Append(" FROM ecb_kq_class_teacher ");
				stringBuilder.Append(" where  UserId='" + UserId + "' and  CONVERT(varchar(100), SignTime, 23)=CONVERT(varchar(100), GETDATE(), 23) and ClassNum=0  ");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006830 File Offset: 0x00004A30
		public DataSet GetTeaDayList(string UserId, string Day)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select '" + Day + "' as RecordDate,ISNULL( max(CASE WHEN Status=1 THEN 3 ELSE 2 END),1) as Status,MAX(SignTime) SignTime ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where  UserId='",
				UserId,
				"' and  CONVERT(varchar(100), SignTime, 23)=CONVERT(varchar(100), '",
				Day,
				"', 23) and ClassNum=0  "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000068AC File Offset: 0x00004AAC
		public DataSet GetStuMouthList(string UserId, string Mouth, int weekday, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (DateTime.Now.Year.ToString() == Mouth.Split(new char[]
			{
				'-'
			})[0] && Convert.ToInt32(DateTime.Now.Month.ToString()) == Convert.ToInt32(Mouth.Split(new char[]
			{
				'-'
			})[1]))
			{
				stringBuilder.Append(" DECLARE @ArriveMorningTime datetime");
				stringBuilder.Append(" DECLARE  @OutMorningTime datetime ");
				stringBuilder.Append(" DECLARE @ArriveAfternoonTime datetime ");
				stringBuilder.Append(" DECLARE  @OutAfternoonTime datetime  ");
				stringBuilder.Append(" select @ArriveMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString("yyyy-MM-dd") + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
				stringBuilder.Append(string.Concat(new object[]
				{
					" from JC_TimetableConfig where TermID = '",
					TermId,
					"' and Weekday = '",
					weekday,
					"' and(LessonType = 0 or LessonType = 1) "
				}));
				stringBuilder.Append(" select @OutMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString("yyyy-MM-dd") + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
				stringBuilder.Append(string.Concat(new object[]
				{
					" from JC_TimetableConfig where TermID = '",
					TermId,
					"' and Weekday = '",
					weekday,
					"' and(LessonType = 0 or LessonType = 1) "
				}));
				stringBuilder.Append(" select @ArriveAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString("yyyy-MM-dd") + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
				stringBuilder.Append(string.Concat(new object[]
				{
					" from JC_TimetableConfig where TermID = '",
					TermId,
					"' and Weekday ='",
					weekday,
					"' and LessonType = 2 "
				}));
				stringBuilder.Append(" select @OutAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString("yyyy-MM-dd") + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
				stringBuilder.Append(string.Concat(new object[]
				{
					" from JC_TimetableConfig where TermID = '",
					TermId,
					"' and Weekday = '",
					weekday,
					"' and LessonType = 2 "
				}));
			}
			stringBuilder.Append(" select  case when ArriveMorning=0 then 4 else ArriveMorning end as ArriveMorning,case when OutMorning=0 then 4 else OutMorning end as OutMorning,case when ArriveAfternoon=0 then 4 else ArriveAfternoon end as ArriveAfternoon,case when OutAfternoon=0 then 4 else OutAfternoon end as OutAfternoon, RecordDate FROM api_kq_inout_history ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where UserId = '",
				UserId,
				"' and CONVERT(varchar(7), RecordDate, 120)= '",
				Mouth,
				"' "
			}));
			if (DateTime.Now.Year.ToString() == Mouth.Split(new char[]
			{
				'-'
			})[0] && Convert.ToInt32(DateTime.Now.Month.ToString()) == Convert.ToInt32(Mouth.Split(new char[]
			{
				'-'
			})[1]))
			{
				stringBuilder.Append(" union ");
				stringBuilder.Append(" select ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@ArriveMorningTime AND  @ArriveMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append(" when COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '" + UserId + "' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), GETDATE(), 23) and AttendanceType = 1 and AttendStage = 1) as ArriveMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@OutMorningTime AND  @OutMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '" + UserId + "' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), GETDATE(), 23) and AttendanceType = 2 and AttendStage = 1) as asOutMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@ArriveAfternoonTime AND  @ArriveAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '" + UserId + "' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), GETDATE(), 23) and AttendanceType = 1 and AttendStage = 2) as asArriveAfternoon, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@OutAfternoonTime AND  @OutAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '" + UserId + "' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), GETDATE(), 23) and AttendanceType = 2 and AttendStage = 2) as asOutAfternoon, ");
				stringBuilder.Append(" CONVERT(varchar(100), GETDATE(), 23) as RecordDate ");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00006D0C File Offset: 0x00004F0C
		public DataSet GetStuDayList(string UserId, string Day, int weekday, Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" DECLARE @ArriveMorningTime datetime");
			stringBuilder.Append(" DECLARE  @OutMorningTime datetime ");
			stringBuilder.Append(" DECLARE @ArriveAfternoonTime datetime ");
			stringBuilder.Append(" DECLARE  @OutAfternoonTime datetime  ");
			stringBuilder.Append(" select @ArriveMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + Day + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" from JC_TimetableConfig where TermID = '",
				TermId,
				"' and Weekday = '",
				weekday,
				"' and(LessonType = 0 or LessonType = 1) "
			}));
			stringBuilder.Append(" select @OutMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + Day + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" from JC_TimetableConfig where TermID = '",
				TermId,
				"' and Weekday = '",
				weekday,
				"' and(LessonType = 0 or LessonType = 1) "
			}));
			stringBuilder.Append(" select @ArriveAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + Day + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" from JC_TimetableConfig where TermID = '",
				TermId,
				"' and Weekday ='",
				weekday,
				"' and LessonType = 2 "
			}));
			stringBuilder.Append(" select @OutAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + Day + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" from JC_TimetableConfig where TermID = '",
				TermId,
				"' and Weekday = '",
				weekday,
				"' and LessonType = 2 "
			}));
			stringBuilder.Append(" select ");
			stringBuilder.Append(" (select case");
			stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@ArriveMorningTime AND  @ArriveMorningTime<=EndTime )>0 THEN 3 ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" when COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '",
				UserId,
				"' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
				Day,
				"', 23) and AttendanceType = 1 and AttendStage = 1) as ArriveMorning, "
			}));
			stringBuilder.Append(" (select case");
			stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@OutMorningTime AND  @OutMorningTime<=EndTime )>0 THEN 3 ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '",
				UserId,
				"' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
				Day,
				"', 23) and AttendanceType = 2 and AttendStage = 1) as OutMorning, "
			}));
			stringBuilder.Append(" (select case");
			stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@ArriveAfternoonTime AND  @ArriveAfternoonTime<=EndTime )>0 THEN 3 ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '",
				UserId,
				"' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
				Day,
				"', 23) and AttendanceType = 1 and AttendStage = 2) as ArriveAfternoon, "
			}));
			stringBuilder.Append(" (select case");
			stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId='" + UserId + "' and IsPass=1 AND  BeginTime<=@OutAfternoonTime AND  @OutAfternoonTime<=EndTime )>0 THEN 3 ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = '",
				UserId,
				"' and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
				Day,
				"', 23) and AttendanceType = 2 and AttendStage = 2) as OutAfternoon ,"
			}));
			stringBuilder.Append(" @ArriveMorningTime as ArriveMorningTime,@OutMorningTime as OutMorningTime,@ArriveAfternoonTime as ArriveAfternoonTime,@OutAfternoonTime as OutAfternoonTime, ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" (select MIN(ReadDateTime) from api_kq_inout where AttendanceType = 1 and AttendStage = 1 and UserId = '",
				UserId,
				"' and ReadDateTime>= '",
				Day,
				"' and ReadDateTime< '",
				Convert.ToDateTime(Day).AddDays(1.0),
				"') as ArriveMorningSignTime, "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" (select MIN(ReadDateTime) from api_kq_inout where AttendanceType = 2 and AttendStage = 1 and UserId = '",
				UserId,
				"' and ReadDateTime>= '",
				Day,
				"' and ReadDateTime< '",
				Convert.ToDateTime(Day).AddDays(1.0),
				"') as OutMorningSignTime, "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" (select MIN(ReadDateTime) from api_kq_inout where AttendanceType = 1 and AttendStage = 2 and UserId = '",
				UserId,
				"' and ReadDateTime>= '",
				Day,
				"' and ReadDateTime< '",
				Convert.ToDateTime(Day).AddDays(1.0),
				"') as ArriveAfternoonSignTime, "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" (select MIN(ReadDateTime) from api_kq_inout where AttendanceType = 2 and AttendStage = 2 and UserId = '",
				UserId,
				"' and ReadDateTime>= '",
				Day,
				"' and ReadDateTime< '",
				Convert.ToDateTime(Day).AddDays(1.0),
				"') as OutAfternoonSignTime "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000719C File Offset: 0x0000539C
		public DataSet GetStuClassMouthList(string UserId, string Mouth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from ecb_studentclass_history ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"where StudentId = '",
				UserId,
				"' and CONVERT(varchar(7), RecordDate, 120)= '",
				Mouth,
				"' "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00007200 File Offset: 0x00005400
		public DataSet GetStuClassDayList(string UserId, string Day, int weekday, Guid ClassId, int StartPoint, Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select '" + Day + "' RecordDate,a.Number,b.DictText SubjectName,d.SignTime, ");
			stringBuilder.Append(" case when d.Status=1 then 4 when ISNULL(IsPass,0)!=0  then 3 when d.Status=2 then 2 else 1  end status,c.StartTime,c.EndTime,e.BeginTime , e.EndTime as leaveEndTime  ");
			stringBuilder.Append(" from ecb_TimeTable a ");
			stringBuilder.Append(" left join Site_Dictionary b ON a.SubjectCode = b.DictValue and b.DictTypeId = 28 ");
			stringBuilder.Append(" left join JC_TimetableConfig c on a.TermID=c.TermID and a.Weekday=c.Weekday and a.Number=c.Number ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join ecb_kq_class_student d on a.ClassId=d.ClassId and a.Number=d.ClassNum and a.ColumnId=d.ColumnId and d.UserId='",
				UserId,
				"' and DATEDIFF(day,SignTime,'",
				Day,
				"')=0 "
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join JC_Leaves e on e.UserId='",
				UserId,
				"' and IsPass=1 and  e.BeginTime<=cast( '",
				Day,
				" ' + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime>=cast('",
				Day,
				" ' + convert(nvarchar(100), c.StartTime, 114) as datetime)  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.Weekday=",
				weekday,
				" and a.ClassId='",
				ClassId,
				"' and a.TermID='",
				TermID,
				"'  "
			}));
			if (DateTime.Now.ToString("yyyy-MM-dd") == Day)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" and (CAST(DATEADD(MI,",
					StartPoint,
					", GETDATE()) as time)>CAST(c.StartTime as time)  OR DATEADD(MI,",
					StartPoint,
					", GETDATE()) >='",
					DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
					"') "
				}));
			}
			stringBuilder.Append(" order by a.Number ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
