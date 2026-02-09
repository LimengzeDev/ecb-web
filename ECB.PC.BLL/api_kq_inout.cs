using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000002 RID: 2
	public class api_kq_inout
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from api_kq_inout");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000002C0
		public bool Add(api_kq_inout model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into api_kq_inout(");
			stringBuilder.Append("Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CardNo,@UserId,@Name,@IdCardNo,@AttendanceType,@DeviceNo,@Place,@PlaceType,@ReadDateTime,@SendDateTime,@ColumnId,@IsPush,@Company,@ColumnPath,@TeacherNo,@ClassId,@ClassName,@GradeId,@SendResault,@AttendanceStatus,@AttendStage)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 25),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@AttendanceType", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceType", SqlDbType.Int, 4),
				new SqlParameter("@ReadDateTime", SqlDbType.DateTime),
				new SqlParameter("@SendDateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@IsPush", SqlDbType.Int, 4),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 250),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 250),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 250),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendResault", SqlDbType.NVarChar, 250),
				new SqlParameter("@AttendanceStatus", SqlDbType.Int, 4),
				new SqlParameter("@AttendStage", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CardNo;
			array[2].Value = model.UserId;
			array[3].Value = model.Name;
			array[4].Value = model.IdCardNo;
			array[5].Value = model.AttendanceType;
			array[6].Value = model.DeviceNo;
			array[7].Value = model.Place;
			array[8].Value = model.PlaceType;
			array[9].Value = model.ReadDateTime;
			array[10].Value = model.SendDateTime;
			array[11].Value = model.ColumnId;
			array[12].Value = model.IsPush;
			array[13].Value = model.Company;
			array[14].Value = model.ColumnPath;
			array[15].Value = model.TeacherNo;
			array[16].Value = model.ClassId;
			array[17].Value = model.ClassName;
			array[18].Value = model.GradeId;
			array[19].Value = model.SendResault;
			array[20].Value = model.AttendanceStatus;
			array[21].Value = model.AttendStage;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002444 File Offset: 0x00000644
		public bool Update(api_kq_inout model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update api_kq_inout set ");
			stringBuilder.Append("CardNo=@CardNo,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("IdCardNo=@IdCardNo,");
			stringBuilder.Append("AttendanceType=@AttendanceType,");
			stringBuilder.Append("DeviceNo=@DeviceNo,");
			stringBuilder.Append("Place=@Place,");
			stringBuilder.Append("PlaceType=@PlaceType,");
			stringBuilder.Append("ReadDateTime=@ReadDateTime,");
			stringBuilder.Append("SendDateTime=@SendDateTime,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("IsPush=@IsPush,");
			stringBuilder.Append("Company=@Company,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ClassName=@ClassName,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("SendResault=@SendResault,");
			stringBuilder.Append("AttendanceStatus=@AttendanceStatus,");
			stringBuilder.Append("AttendStage=@AttendStage");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 25),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@AttendanceType", SqlDbType.NVarChar, 20),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceType", SqlDbType.Int, 4),
				new SqlParameter("@ReadDateTime", SqlDbType.DateTime),
				new SqlParameter("@SendDateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@IsPush", SqlDbType.Int, 4),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 250),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 250),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 250),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendResault", SqlDbType.NVarChar, 250),
				new SqlParameter("@AttendanceStatus", SqlDbType.Int, 4),
				new SqlParameter("@AttendStage", SqlDbType.Int, 4)
			};
			array[0].Value = model.CardNo;
			array[1].Value = model.UserId;
			array[2].Value = model.Name;
			array[3].Value = model.IdCardNo;
			array[4].Value = model.AttendanceType;
			array[5].Value = model.DeviceNo;
			array[6].Value = model.Place;
			array[7].Value = model.PlaceType;
			array[8].Value = model.ReadDateTime;
			array[9].Value = model.SendDateTime;
			array[10].Value = model.ColumnId;
			array[11].Value = model.IsPush;
			array[12].Value = model.Company;
			array[13].Value = model.Id;
			array[14].Value = model.ColumnPath;
			array[15].Value = model.TeacherNo;
			array[16].Value = model.ClassId;
			array[17].Value = model.ClassName;
			array[18].Value = model.GradeId;
			array[19].Value = model.SendResault;
			array[20].Value = model.AttendanceStatus;
			array[21].Value = model.AttendStage;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000028AC File Offset: 0x00000AAC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002924 File Offset: 0x00000B24
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from api_kq_inout ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000297C File Offset: 0x00000B7C
		public api_kq_inout GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage from api_kq_inout ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			api_kq_inout api_kq_inout = new api_kq_inout();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			api_kq_inout result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002A2C File Offset: 0x00000C2C
		public api_kq_inout DataRowToModel(DataRow row)
		{
			api_kq_inout api_kq_inout = new api_kq_inout();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					api_kq_inout.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["CardNo"] != null;
				if (flag3)
				{
					api_kq_inout.CardNo = row["CardNo"].ToString();
				}
				bool flag4 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag4)
				{
					api_kq_inout.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag5 = row["Name"] != null;
				if (flag5)
				{
					api_kq_inout.Name = row["Name"].ToString();
				}
				bool flag6 = row["IdCardNo"] != null;
				if (flag6)
				{
					api_kq_inout.IdCardNo = row["IdCardNo"].ToString();
				}
				bool flag7 = row["AttendanceType"] != null;
				if (flag7)
				{
					api_kq_inout.AttendanceType = row["AttendanceType"].ToString();
				}
				bool flag8 = row["DeviceNo"] != null;
				if (flag8)
				{
					api_kq_inout.DeviceNo = row["DeviceNo"].ToString();
				}
				bool flag9 = row["Place"] != null;
				if (flag9)
				{
					api_kq_inout.Place = row["Place"].ToString();
				}
				bool flag10 = row["PlaceType"] != null && row["PlaceType"].ToString() != "";
				if (flag10)
				{
					api_kq_inout.PlaceType = new int?(int.Parse(row["PlaceType"].ToString()));
				}
				bool flag11 = row["ReadDateTime"] != null && row["ReadDateTime"].ToString() != "";
				if (flag11)
				{
					api_kq_inout.ReadDateTime = new DateTime?(DateTime.Parse(row["ReadDateTime"].ToString()));
				}
				bool flag12 = row["SendDateTime"] != null && row["SendDateTime"].ToString() != "";
				if (flag12)
				{
					api_kq_inout.SendDateTime = new DateTime?(DateTime.Parse(row["SendDateTime"].ToString()));
				}
				bool flag13 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag13)
				{
					api_kq_inout.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag14 = row["IsPush"] != null && row["IsPush"].ToString() != "";
				if (flag14)
				{
					api_kq_inout.IsPush = new int?(int.Parse(row["IsPush"].ToString()));
				}
				bool flag15 = row["Company"] != null;
				if (flag15)
				{
					api_kq_inout.Company = row["Company"].ToString();
				}
				bool flag16 = row["ColumnPath"] != null;
				if (flag16)
				{
					api_kq_inout.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag17 = row["TeacherNo"] != null;
				if (flag17)
				{
					api_kq_inout.TeacherNo = row["TeacherNo"].ToString();
				}
				bool flag18 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag18)
				{
					api_kq_inout.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag19 = row["ClassName"] != null;
				if (flag19)
				{
					api_kq_inout.ClassName = row["ClassName"].ToString();
				}
				bool flag20 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag20)
				{
					api_kq_inout.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag21 = row["SendResault"] != null;
				if (flag21)
				{
					api_kq_inout.SendResault = row["SendResault"].ToString();
				}
				bool flag22 = row["AttendanceStatus"] != null && row["AttendanceStatus"].ToString() != "";
				if (flag22)
				{
					api_kq_inout.AttendanceStatus = int.Parse(row["AttendanceStatus"].ToString());
				}
				bool flag23 = row["AttendStage"] != null && row["AttendStage"].ToString() != "";
				if (flag23)
				{
					api_kq_inout.AttendStage = int.Parse(row["AttendStage"].ToString());
				}
			}
			return api_kq_inout;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002FAC File Offset: 0x000011AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage ");
			stringBuilder.Append(" FROM api_kq_inout ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003010 File Offset: 0x00001210
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CardNo,UserId,Name,IdCardNo,AttendanceType,DeviceNo,Place,PlaceType,ReadDateTime,SendDateTime,ColumnId,IsPush,Company,ColumnPath,TeacherNo,ClassId,ClassName,GradeId,SendResault,AttendanceStatus,AttendStage ");
			stringBuilder.Append(" FROM api_kq_inout ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000030B4 File Offset: 0x000012B4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM api_kq_inout ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003124 File Offset: 0x00001324
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from api_kq_inout T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000031F0 File Offset: 0x000013F0
		public int GetAttendanceStatus(Guid GradeId, DateTime ReadTime, string AttendanceType, out int AttendStage)
		{
			ReadTime = Convert.ToDateTime(ReadTime.ToString("yyyy-MM-dd HH:mm"));
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@AttendanceType", SqlDbType.NVarChar, 50),
				new SqlParameter("@AttendStage", SqlDbType.Int)
			};
			array[0].Value = GradeId;
			array[1].Value = ReadTime;
			array[2].Value = AttendanceType;
			array[3].Direction = ParameterDirection.Output;
			string storedProcName = "UP_GetAttendanceStatus";
			IDataParameter[] parameters = array;
			int num;
			int result = DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			AttendStage = (int)((array[3].Value.ToString() == "") ? 0 : array[3].Value);
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000032D4 File Offset: 0x000014D4
		public DataSet GetClassDayList(string classId, DateTime staDate, DateTime endDate, int weekday, Guid TermId, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" DECLARE @ArriveMorningTime datetime");
			stringBuilder.Append(" DECLARE  @OutMorningTime datetime ");
			stringBuilder.Append(" DECLARE @ArriveAfternoonTime datetime ");
			stringBuilder.Append(" DECLARE  @OutAfternoonTime datetime  ");
			stringBuilder.Append(" select @ArriveMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " from JC_TimetableConfig where TermID = '";
			int num = 1;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[2] = "' and Weekday = '";
			array[3] = weekday.ToString();
			array[4] = "' and(LessonType = 0 or LessonType = 1) ";
			stringBuilder2.Append(string.Concat(array));
			stringBuilder.Append(" select @OutMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			StringBuilder stringBuilder3 = stringBuilder;
			string[] array2 = new string[5];
			array2[0] = " from JC_TimetableConfig where TermID = '";
			int num2 = 1;
			guid = TermId;
			array2[num2] = guid.ToString();
			array2[2] = "' and Weekday = '";
			array2[3] = weekday.ToString();
			array2[4] = "' and(LessonType = 0 or LessonType = 1) ";
			stringBuilder3.Append(string.Concat(array2));
			stringBuilder.Append(" select @ArriveAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			StringBuilder stringBuilder4 = stringBuilder;
			string[] array3 = new string[5];
			array3[0] = " from JC_TimetableConfig where TermID = '";
			int num3 = 1;
			guid = TermId;
			array3[num3] = guid.ToString();
			array3[2] = "' and Weekday ='";
			array3[3] = weekday.ToString();
			array3[4] = "' and LessonType = 2 ";
			stringBuilder4.Append(string.Concat(array3));
			stringBuilder.Append(" select @OutAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			StringBuilder stringBuilder5 = stringBuilder;
			string[] array4 = new string[5];
			array4[0] = " from JC_TimetableConfig where TermID = '";
			int num4 = 1;
			guid = TermId;
			array4[num4] = guid.ToString();
			array4[2] = "' and Weekday = '";
			array4[3] = weekday.ToString();
			array4[4] = "' and LessonType = 2 ";
			stringBuilder5.Append(string.Concat(array4));
			bool flag = !string.IsNullOrEmpty(StuWorkTime);
			if (flag)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" set @ArriveMorningTime=CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'",
					DateTime.Now.ToString(),
					"'),23)+' '+CONVERT(nvarchar(100),'",
					StuWorkTime,
					"',24)),120) "
				}));
			}
			stringBuilder.Append("  select case when ArriveMorning=0 then 4 else ArriveMorning end as ArriveMorning,case when OutMorning=0 then 4 else OutMorning end as OutMorning,case when ArriveAfternoon=0 then 4 else ArriveAfternoon end as ArriveAfternoon,case when OutAfternoon=0 then 4 else OutAfternoon end as OutAfternoon,ClassID,RecordDate from JC_StudentInfos a  ");
			stringBuilder.Append("  left join api_kq_inout_history  b on a.ID=b.UserId  ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  where  ClassID = '",
				classId,
				"' AND DATEDIFF(DAY,'",
				staDate.ToString(),
				"',RecordDate)>=0  and DATEDIFF(DAY,'",
				staDate.ToString(),
				"',RecordDate)<=0 and a.ID is not null "
			}));
			bool flag2 = staDate <= DateTime.Now && DateTime.Now < endDate.AddDays(1.0);
			if (flag2)
			{
				stringBuilder.AppendLine(" union ");
				stringBuilder.Append(" select ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@ArriveMorningTime AND  @ArriveMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append(" when COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 1 and AttendStage = 1) as ArriveMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@OutMorningTime AND  @OutMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 2 and AttendStage = 1) as OutMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@ArriveAfternoonTime AND  @ArriveAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 1 and AttendStage = 2) as ArriveAfternoon, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@OutAfternoonTime AND  @OutAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append(string.Concat(new string[]
				{
					"  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
					DateTime.Now.ToString(),
					"', 23) and AttendanceType = 2 and AttendStage = 2) as OutAfternoon,ClassID,'",
					DateTime.Now.ToString(),
					"' RecordDate "
				}));
				stringBuilder.Append(" from JC_StudentInfos stu  where ClassID='" + classId + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000036FC File Offset: 0x000018FC
		public DataSet GetGradeDayList(string gradeId, DateTime staDate, DateTime endDate, int weekday, Guid TermId, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" DECLARE @ArriveMorningTime datetime");
			stringBuilder.Append(" DECLARE  @OutMorningTime datetime ");
			stringBuilder.Append(" DECLARE @ArriveAfternoonTime datetime ");
			stringBuilder.Append(" DECLARE  @OutAfternoonTime datetime  ");
			stringBuilder.Append(" select @ArriveMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " from JC_TimetableConfig where TermID = '";
			int num = 1;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[2] = "' and Weekday = '";
			array[3] = weekday.ToString();
			array[4] = "' and(LessonType = 0 or LessonType = 1) ";
			stringBuilder2.Append(string.Concat(array));
			stringBuilder.Append(" select @OutMorningTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			StringBuilder stringBuilder3 = stringBuilder;
			string[] array2 = new string[5];
			array2[0] = " from JC_TimetableConfig where TermID = '";
			int num2 = 1;
			guid = TermId;
			array2[num2] = guid.ToString();
			array2[2] = "' and Weekday = '";
			array2[3] = weekday.ToString();
			array2[4] = "' and(LessonType = 0 or LessonType = 1) ";
			stringBuilder3.Append(string.Concat(array2));
			stringBuilder.Append(" select @ArriveAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),min(StartTime),24)),120) ");
			StringBuilder stringBuilder4 = stringBuilder;
			string[] array3 = new string[5];
			array3[0] = " from JC_TimetableConfig where TermID = '";
			int num3 = 1;
			guid = TermId;
			array3[num3] = guid.ToString();
			array3[2] = "' and Weekday ='";
			array3[3] = weekday.ToString();
			array3[4] = "' and LessonType = 2 ";
			stringBuilder4.Append(string.Concat(array3));
			stringBuilder.Append(" select @OutAfternoonTime = CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'" + DateTime.Now.ToString() + "'),23)+' '+CONVERT(nvarchar(100),max(EndTime),24)),120) ");
			StringBuilder stringBuilder5 = stringBuilder;
			string[] array4 = new string[5];
			array4[0] = " from JC_TimetableConfig where TermID = '";
			int num4 = 1;
			guid = TermId;
			array4[num4] = guid.ToString();
			array4[2] = "' and Weekday = '";
			array4[3] = weekday.ToString();
			array4[4] = "' and LessonType = 2 ";
			stringBuilder5.Append(string.Concat(array4));
			bool flag = !string.IsNullOrEmpty(StuWorkTime);
			if (flag)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" set @ArriveMorningTime=CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,'",
					DateTime.Now.ToString(),
					"'),23)+' '+CONVERT(nvarchar(100),'",
					StuWorkTime,
					"',24)),120) "
				}));
			}
			stringBuilder.Append("  select case when ArriveMorning=0 then 4 else ArriveMorning end as ArriveMorning,case when OutMorning=0 then 4 else OutMorning end as OutMorning,case when ArriveAfternoon=0 then 4 else ArriveAfternoon end as ArriveAfternoon,case when OutAfternoon=0 then 4 else OutAfternoon end as OutAfternoon,ClassID,RecordDate from JC_StudentInfos a  ");
			stringBuilder.Append("  left join api_kq_inout_history  b on a.ID=b.UserId  ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  where GradeID = '",
				gradeId,
				"' and DATEDIFF(DAY,'",
				staDate.ToString(),
				"',RecordDate)>=0  and DATEDIFF(DAY,'",
				staDate.ToString(),
				"',RecordDate)<=0 and a.ID is not null "
			}));
			bool flag2 = staDate <= DateTime.Now && DateTime.Now < endDate.AddDays(1.0);
			if (flag2)
			{
				stringBuilder.AppendLine(" union ");
				stringBuilder.Append(" select ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@ArriveMorningTime AND  @ArriveMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append(" when COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 1 and AttendStage = 1) as ArriveMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@OutMorningTime AND  @OutMorningTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 2 and AttendStage = 1) as OutMorning, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@ArriveAfternoonTime AND  @ArriveAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append("  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '" + DateTime.Now.ToString() + "', 23) and AttendanceType = 1 and AttendStage = 2) as ArriveAfternoon, ");
				stringBuilder.Append(" (select case");
				stringBuilder.Append("  WHEN  (SELECT count(1) FROM JC_Leaves a WHERE a.UserId=stu.ID and IsPass=1 AND  BeginTime<=@OutAfternoonTime AND  @OutAfternoonTime<=EndTime )>0 THEN 3 ");
				stringBuilder.Append(string.Concat(new string[]
				{
					"  WHEN COUNT(1) = 0 then 1 when MAX(AttendanceStatus) = 1 then 2 else 4 end from api_kq_inout where UserId = stu.ID and  CONVERT(varchar(100), ReadDateTime, 23) = CONVERT(varchar(100), '",
					DateTime.Now.ToString(),
					"', 23) and AttendanceType = 2 and AttendStage = 2) as OutAfternoon,ClassID,'",
					DateTime.Now.ToString(),
					"' RecordDate "
				}));
				stringBuilder.Append(" from JC_StudentInfos stu  where GradeID='" + gradeId + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003B24 File Offset: 0x00001D24
		public void UpdateStudentAttendClassRecord(int columnId, DateTime day, int prestatus, int status)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@prestatus", SqlDbType.Int),
				new SqlParameter("@status", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = prestatus;
			array[3].Value = status;
			string storedProcName = "UP_UpdateStudentAttendClass";
			IDataParameter[] parameters = array;
			DbHelperSQL.RunProcedureReturnMoreDateTable(storedProcName, parameters, null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003BC0 File Offset: 0x00001DC0
		public void UpdateTeacherAttendClassRecord(int columnId, DateTime day, int prestatus, int status)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@prestatus", SqlDbType.Int),
				new SqlParameter("@status", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = prestatus;
			array[3].Value = status;
			string storedProcName = "UP_UpdateTeacherAttendClass";
			IDataParameter[] parameters = array;
			DbHelperSQL.RunProcedureReturnMoreDateTable(storedProcName, parameters, null);
		}
	}
}
