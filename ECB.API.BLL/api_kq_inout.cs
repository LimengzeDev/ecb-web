using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000002 RID: 2
	public class api_kq_inout
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public DataSet GetAttendSchoolStudentStat(int columnId, Guid termId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date, int weekDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @TotalNum int");
			stringBuilder.AppendLine("declare @WeekDay int");
			stringBuilder.AppendLine("declare @start datetime");
			stringBuilder.AppendLine("declare @end datetime");
			stringBuilder.AppendLine("declare @dateStr nvarchar(10)");
			stringBuilder.AppendLine("set datefirst 1");
			stringBuilder.AppendLine("set @WeekDay=datepart(weekday, @date)");
			stringBuilder.AppendLine("set @dateStr=convert(nvarchar(20),@date,23)");
			stringBuilder.AppendLine("select @start=min(StartTime),@end=max(endtime) from ");
			stringBuilder.AppendLine("(select case LessonType when 0 then 1 else LessonType end LessonType,StartTime,endtime from JC_TimetableConfig where TermID=@TermID and Weekday=@WeekDay) a ");
			stringBuilder.AppendLine("where a.LessonType=@AttendStage group by LessonType");
			stringBuilder.AppendLine("set @start=cast(@dateStr + ' ' + convert(nvarchar(100), @start, 114) as datetime)");
			stringBuilder.AppendLine("set @end=cast(@dateStr + ' ' + convert(nvarchar(100), @end, 114) as datetime)");
			stringBuilder.AppendLine("select @TotalNum=COUNT(1) from JC_StudentInfos a where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2  and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=@weekDay)");
			stringBuilder.AppendLine("select @AttendStage AttendStage,@AttendanceType AttendanceType,@TotalNum TotalNum,* from");
			stringBuilder.AppendLine("(select COUNT(1) [absent] from JC_StudentInfos a where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2 ");
			stringBuilder.AppendLine(" and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=@weekDay)");
			stringBuilder.AppendLine(" and not exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType)) aa");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) normal from JC_StudentInfos a where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2 ");
			stringBuilder.AppendLine(" and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=@weekDay)");
			stringBuilder.AppendLine(" and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=0)) bb on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) late from JC_StudentInfos a where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2 ");
			stringBuilder.AppendLine(" and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=@weekDay)");
			stringBuilder.AppendLine(" and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=1)) cc on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) leave from JC_StudentInfos a where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2 ");
			stringBuilder.AppendLine(" and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=@weekDay)");
			stringBuilder.AppendFormat(" and exists(select * from JC_Leaves b where b.UserId=a.ID and b.IsPass=1 and b.BeginTime<={0} and b.EndTime>={0})) dd on 1=1", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@weekDay", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = (int)stage;
			array[2].Value = (int)attendanceType;
			array[3].Value = date;
			array[4].Value = termId;
			array[5].Value = weekDay;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000022AC File Offset: 0x000004AC
		public DataSet GetStudentStat(Guid classId, Guid termId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @TotalNum int");
			stringBuilder.AppendLine("declare @WeekDay int");
			stringBuilder.AppendLine("declare @start datetime");
			stringBuilder.AppendLine("declare @end datetime");
			stringBuilder.AppendLine("declare @dateStr nvarchar(10)");
			stringBuilder.AppendLine("set datefirst 1");
			stringBuilder.AppendLine("set @WeekDay=datepart(weekday, @date)");
			stringBuilder.AppendLine("set @dateStr=convert(nvarchar(20),@date,23)");
			stringBuilder.AppendLine("select @start=min(StartTime),@end=max(endtime) from ");
			stringBuilder.AppendLine("(select case LessonType when 0 then 1 else LessonType end LessonType,StartTime,endtime from JC_TimetableConfig where TermID=@TermID and Weekday=@WeekDay) a ");
			stringBuilder.AppendLine("where a.LessonType=@AttendStage group by LessonType");
			stringBuilder.AppendLine("set @start=cast(@dateStr + ' ' + convert(nvarchar(100), @start, 114) as datetime)");
			stringBuilder.AppendLine("set @end=cast(@dateStr + ' ' + convert(nvarchar(100), @end, 114) as datetime)");
			stringBuilder.AppendLine("select @TotalNum=COUNT(1) from JC_StudentInfos a where a.ClassID=@ClassID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("select @AttendStage AttendStage,@AttendanceType AttendanceType,@TotalNum TotalNum,* from");
			stringBuilder.AppendLine("(select COUNT(1) [absent] from JC_StudentInfos a where a.ClassID=@ClassID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and not exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType)) aa");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) normal from JC_StudentInfos a where a.ClassID=@ClassID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=0)) bb on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) late from JC_StudentInfos a where a.ClassID=@ClassID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=1)) cc on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) leave from JC_StudentInfos a where a.ClassID=@ClassID and a.AttendSchoolCode='1'");
			stringBuilder.AppendFormat(" and exists(select * from JC_Leaves b where b.UserId=a.ID and b.IsPass=1 and b.BeginTime<={0} and b.EndTime>={0})) dd on 1=1", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			array[1].Value = (int)stage;
			array[2].Value = (int)attendanceType;
			array[3].Value = date;
			array[4].Value = termId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000024C0 File Offset: 0x000006C0
		public DataSet GetStudentGradeStat(Guid gradeId, Guid termId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @TotalNum int");
			stringBuilder.AppendLine("declare @WeekDay int");
			stringBuilder.AppendLine("declare @start datetime");
			stringBuilder.AppendLine("declare @end datetime");
			stringBuilder.AppendLine("declare @dateStr nvarchar(10)");
			stringBuilder.AppendLine("set datefirst 1");
			stringBuilder.AppendLine("set @WeekDay=datepart(weekday, @date)");
			stringBuilder.AppendLine("set @dateStr=convert(nvarchar(20),@date,23)");
			stringBuilder.AppendLine("select @start=min(StartTime),@end=max(endtime) from ");
			stringBuilder.AppendLine("(select case LessonType when 0 then 1 else LessonType end LessonType,StartTime,endtime from JC_TimetableConfig where TermID=@TermID and Weekday=@WeekDay) a ");
			stringBuilder.AppendLine("where a.LessonType=@AttendStage group by LessonType");
			stringBuilder.AppendLine("set @start=cast(@dateStr + ' ' + convert(nvarchar(100), @start, 114) as datetime)");
			stringBuilder.AppendLine("set @end=cast(@dateStr + ' ' + convert(nvarchar(100), @end, 114) as datetime)");
			stringBuilder.AppendLine("select @TotalNum=COUNT(1) from JC_StudentInfos a where a.GradeID=@GradeID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("select @AttendStage AttendStage,@AttendanceType AttendanceType,@TotalNum TotalNum,* from");
			stringBuilder.AppendLine("(select COUNT(1) [absent] from JC_StudentInfos a where a.GradeID=@GradeID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and not exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType)) aa");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) normal from JC_StudentInfos a where a.GradeID=@GradeID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=0)) bb on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) late from JC_StudentInfos a where a.GradeID=@GradeID and a.AttendSchoolCode='1'");
			stringBuilder.AppendLine("and exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,@date)=0 and b.AttendStage=@AttendStage and b.AttendanceType=@AttendanceType and b.AttendanceStatus=1)) cc on 1=1");
			stringBuilder.AppendLine("join ");
			stringBuilder.AppendLine("(select COUNT(1) leave from JC_StudentInfos a where a.GradeID=@GradeID and a.AttendSchoolCode='1'");
			stringBuilder.AppendFormat(" and exists(select * from JC_Leaves b where b.UserId=a.ID and b.IsPass=1 and b.BeginTime<={0} and b.EndTime>={0})) dd on 1=1", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gradeId;
			array[1].Value = (int)stage;
			array[2].Value = (int)attendanceType;
			array[3].Value = date;
			array[4].Value = termId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000026D4 File Offset: 0x000008D4
		public DataSet GetStudentAttendSchoolGradeForDay(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date, Guid gradeId, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			array[2].Value = (int)attendanceType;
			array[3].Value = (int)stage;
			array[4].Value = gradeId;
			array[5].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_grade_ForDay", array, null);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027B4 File Offset: 0x000009B4
		public DataSet GetStudentAttendSchoolGrade(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime begin, DateTime end, Guid gradeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = (int)attendanceType;
			array[4].Value = (int)stage;
			array[5].Value = gradeId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_grade", array, null);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000028F0 File Offset: 0x00000AF0
		public DataTable GetStudentAttendSchoolGradeStatis(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime begin, DateTime end, Guid gradeId)
		{
			DataSet studentAttendSchoolGrade = this.GetStudentAttendSchoolGrade(columnId, stage, attendanceType, begin, end, gradeId);
			DataTable result = null;
			if (studentAttendSchoolGrade != null && studentAttendSchoolGrade.Tables.Count > 0)
			{
				if (studentAttendSchoolGrade.Tables.Count > 1)
				{
					if (studentAttendSchoolGrade.Tables[0].Rows.Count > 0 && studentAttendSchoolGrade.Tables[1].Rows.Count > 0)
					{
						foreach (object obj in studentAttendSchoolGrade.Tables[1].Rows)
						{
							DataRow row = (DataRow)obj;
							int AttendanceType = row.Field("AttendanceType");
							int AttendStage = row.Field("AttendStage");
							int num = row.Field("lack");
							int num2 = row.Field("normal");
							int num3 = row.Field("late");
							int num4 = row.Field("Leave");
							Guid ID = row.Field("ID");
							string value = row.Field("Name");
							EnumerableRowCollection<DataRow> source = from stat in studentAttendSchoolGrade.Tables[0].AsEnumerable()
							where stat.Field("AttendanceType") == AttendanceType && stat.Field("AttendStage") == AttendStage && stat.Field("ID") == ID
							select stat;
							if (source.Count<DataRow>() > 0)
							{
								source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + num;
								source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + num2;
								source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + num3;
								source.First<DataRow>()["Leave"] = source.First<DataRow>().Field("Leave") + num4;
							}
							else
							{
								DataRow dataRow = studentAttendSchoolGrade.Tables[0].NewRow();
								dataRow["ID"] = ID;
								dataRow["Name"] = value;
								dataRow["AttendanceType"] = AttendanceType;
								dataRow["AttendStage"] = AttendStage;
								dataRow["lack"] = num;
								dataRow["late"] = num3;
								dataRow["normal"] = num2;
								dataRow["Leave"] = num4;
								studentAttendSchoolGrade.Tables[0].Rows.Add(dataRow);
							}
						}
						result = studentAttendSchoolGrade.Tables[0];
					}
					if (studentAttendSchoolGrade.Tables[0].Rows.Count == 0 && studentAttendSchoolGrade.Tables[1].Rows.Count > 0)
					{
						result = studentAttendSchoolGrade.Tables[1].Copy();
					}
					if (studentAttendSchoolGrade.Tables[1].Rows.Count == 0 && studentAttendSchoolGrade.Tables[0].Rows.Count > 0)
					{
						result = studentAttendSchoolGrade.Tables[0].Copy();
					}
				}
				else
				{
					result = studentAttendSchoolGrade.Tables[0].Copy();
				}
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002D1C File Offset: 0x00000F1C
		public DataSet GetStudentAttendSchoolLack(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime begin, DateTime end, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = (int)attendanceType;
			array[4].Value = (int)stage;
			array[5].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_Lack", array, null);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002DFC File Offset: 0x00000FFC
		public DataSet GetStudentAttendSchoolList(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime begin, DateTime end, Guid userId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = (int)attendanceType;
			array[4].Value = (int)stage;
			array[5].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_Lack_list", array, null);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002EDC File Offset: 0x000010DC
		public DataSet GetStudentAttendSchoolDayDetail(int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			array[2].Value = (int)attendanceType;
			array[3].Value = (int)stage;
			array[4].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendSchool_ForDay_Detail", array, null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002F9C File Offset: 0x0000119C
		public DataSet GetStudentLeaveList(Guid termId, int columnId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date, int Weekday)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @start datetime");
			stringBuilder.AppendLine("declare @end datetime");
			stringBuilder.AppendLine("declare @dateStr nvarchar(10)");
			stringBuilder.AppendLine("set @dateStr=convert(nvarchar(20),@date,23)");
			stringBuilder.AppendLine("select @start=min(StartTime),@end=max(endtime) from ");
			stringBuilder.AppendLine("(select case LessonType when 0 then 1 else LessonType end LessonType,StartTime,endtime from JC_TimetableConfig where TermID=@TermID and Weekday=@Weekday) a ");
			stringBuilder.AppendLine("where a.LessonType=@AttendStage group by LessonType");
			stringBuilder.AppendLine("set @start=cast(@dateStr + ' ' + convert(nvarchar(100), @start, 114) as datetime)");
			stringBuilder.AppendLine("set @end=cast(@dateStr + ' ' + convert(nvarchar(100), @end, 114) as datetime)");
			stringBuilder.AppendLine("SELECT a.ID UserId,b.CName,b.Photo,d.ClassName,MIN(c.BeginTime) BeginTime,MAX(c.EndTime) EndTime from JC_StudentInfos a  ");
			stringBuilder.AppendLine(" LEFT JOIN dbo.aspnet_Membership b ON  a.ID=b.UserID LEFT JOIN dbo.JC_Leaves c ON a.ID=c.UserID and IsPass=1");
			stringBuilder.AppendLine(" left join JC_ClassInfos d on a.ClassID=d.ID");
			stringBuilder.AppendFormat(" where a.ColumnId=@ColumnId and a.AttendSchoolCode<>2 AND c.BeginTime<={0} and c.EndTime>={0} GROUP BY a.ID,b.CName,b.Photo,d.ClassName", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@Weekday", SqlDbType.Int)
			};
			array[0].Value = termId;
			array[1].Value = columnId;
			array[2].Value = (int)stage;
			array[3].Value = date;
			array[4].Value = Weekday;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003110 File Offset: 0x00001310
		public DataSet GetSubjectCounts(int columnId, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Weekday,a.Number,COUNT(1) SubjectCount,CAST(b.StartTime as time) StartTime,CAST(b.EndTime as time) EndTime from ");
			stringBuilder.Append("ecb_TimeTable a left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number ");
			stringBuilder.Append("where ColumnId=@ColumnId and a.TermID=@TermID group by a.Weekday,a.Number,CAST(b.StartTime as time),CAST(b.EndTime as time) ");
			stringBuilder.Append("order by a.Weekday,a.Number");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = termId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000031AC File Offset: 0x000013AC
		public DataSet GetSubjectCountsGroupByGrade(int columnId, Guid termId, int weekDay, DateTime day, int startPoint)
		{
			bool flag = DateTime.Now.ToString("yyyy-MM-dd").Equals(day.ToString("yyyy-MM-dd"));
			if (flag)
			{
				day = DateTime.Now;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.GradeId,COUNT(1) SubjectCount from ecb_TimeTable a ");
			stringBuilder.Append("left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number ");
			stringBuilder.Append("where ColumnId=@ColumnId and a.TermID=@TermID and a.Weekday=@Weekday ");
			if (flag)
			{
				stringBuilder.AppendLine("and CAST(DATEADD(MI,@StartPoint,b.StartTime) as time)<CAST(@time as time)");
			}
			stringBuilder.Append("group by a.GradeId order by a.GradeId");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int)
			};
			list[0].Value = columnId;
			list[1].Value = termId;
			list[2].Value = weekDay;
			if (flag)
			{
				SqlParameter sqlParameter = new SqlParameter("@time", SqlDbType.NVarChar, 10);
				sqlParameter.Value = day.ToString("HH:mm");
				SqlParameter sqlParameter2 = new SqlParameter("@StartPoint", SqlDbType.Int);
				sqlParameter2.Value = startPoint;
				list.Add(sqlParameter);
				list.Add(sqlParameter2);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003334 File Offset: 0x00001534
		public DataSet GetTeacherSubjectStat(int columnId, DateTime day)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select Number,sum(actual) total,sum(normal) normal,sum(late) late from (");
			stringBuilder.AppendLine("select ClassNum Number,COUNT(1) actual,");
			stringBuilder.AppendLine("case when status=1 then sum(1) else sum(0) end as normal,");
			stringBuilder.AppendLine("case when status=2 then sum(1) else sum(0) end as late ");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a where ColumnId=@ColumnId ");
			stringBuilder.AppendLine("and datediff(day,SignTime,@date)=0 and ClassNum>0 and exists (select * from aspnet_Membership b where b.UserID=a.UserId)");
			stringBuilder.AppendLine("group by ClassNum,Status) a group by Number order by Number");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000033F0 File Offset: 0x000015F0
		public DataSet GetTeacherSubjectStatGroupByGrade(int columnId, DateTime day)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select GradeId,GradeName,sum(actual) actual,sum(normal) normal,sum(late) late from (");
			stringBuilder.AppendLine("select b.GradeId,c.GradeName,COUNT(1) actual,");
			stringBuilder.AppendLine("case when status=1 then sum(1) else sum(0) end as normal,");
			stringBuilder.AppendLine("case when status=2 then sum(1) else sum(0) end as late");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a left join JC_ClassInfos b on a.ClassId=b.ID left join JC_GradeInfos c on b.GradeId=c.ID where a.ColumnId=@ColumnId and b.ID is not null ");
			stringBuilder.AppendLine("and datediff(day,SignTime,@date)=0 and a.ClassNum>0 and exists (select * from aspnet_Membership b where b.UserID=a.UserId)");
			stringBuilder.AppendLine("group by b.GradeId,c.GradeName,Status) a group by GradeId,GradeName order by GradeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000034AC File Offset: 0x000016AC
		public DataSet GetTeacherSubjectStatGroupByGrade(int columnId, DateTime begin, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select GradeId,GradeName,sum(actual) actual,sum(normal) normal,sum(late) late from (");
			stringBuilder.AppendLine("select b.GradeId,c.GradeName,COUNT(1) actual,");
			stringBuilder.AppendLine("case when status=1 then sum(1) else sum(0) end as normal,");
			stringBuilder.AppendLine("case when status=2 then sum(1) else sum(0) end as late");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a left join JC_ClassInfos b on a.ClassId=b.ID left join JC_GradeInfos c on b.GradeId=c.ID where a.ColumnId=@ColumnId and b.ID is not null ");
			stringBuilder.AppendLine("and (SignTime between @start and @end) and a.ClassNum>0 and exists (select * from aspnet_Membership b where b.UserID=a.UserId)");
			stringBuilder.AppendLine("group by b.GradeId,c.GradeName,Status) a group by GradeId,GradeName order by GradeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@start", SqlDbType.DateTime),
				new SqlParameter("@end", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003588 File Offset: 0x00001788
		public DataSet GetTeacherSubjectTotalStat(int columnId, Guid termId, DateTime day, int startPoint)
		{
			bool flag = DateTime.Now.ToString("yyyy-MM-dd").Equals(day.ToString("yyyy-MM-dd"));
			if (flag)
			{
				day = DateTime.Now;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @Actual int");
			stringBuilder.AppendLine("declare @Normal int");
			stringBuilder.AppendLine("declare @Late int");
			stringBuilder.AppendLine("declare @WeekDay int");
			stringBuilder.AppendLine("declare @Total int");
			stringBuilder.AppendLine("set datefirst 1");
			stringBuilder.AppendLine("set @WeekDay=datepart(weekday, @date)");
			stringBuilder.AppendLine("select @Total=COUNT(1) from ecb_TimeTable a left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number ");
			stringBuilder.AppendLine("where ColumnId=@ColumnId and a.TermID=@TermID and a.Weekday=@WeekDay ");
			if (flag)
			{
				stringBuilder.AppendLine("and CAST(DATEADD(MI,@StartPoint,b.StartTime) as time)<CAST(@time as time)");
			}
			stringBuilder.AppendLine("select @Actual=SUM(actual),@Normal=SUM(normal),@Late=SUM(late) from ( ");
			stringBuilder.AppendLine("select ColumnId,COUNT(1) actual,case when status=1 then sum(1) else sum(0) end normal,case when status=2 then sum(1) else sum(0) end late");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a where ColumnId=@ColumnId and datediff(day,SignTime,@date)=0 and ClassNum>0 and exists (select * from aspnet_Membership b where b.UserID=a.UserId)");
			stringBuilder.AppendLine("group by ColumnId,Status) a group by ColumnId");
			stringBuilder.AppendLine("set @Actual=isnull(@Actual,0)");
			stringBuilder.AppendLine("set @Normal=ISNULL(@Normal,0)");
			stringBuilder.AppendLine("set @Late=ISNULL(@Late,0)");
			stringBuilder.AppendLine("select @Total total,@Actual actual,@Total-@Actual absent,@Normal normal,@Late late");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			list[0].Value = columnId;
			list[1].Value = termId;
			list[2].Value = day;
			if (flag)
			{
				SqlParameter sqlParameter = new SqlParameter("@time", SqlDbType.NVarChar, 10);
				sqlParameter.Value = day.ToString("HH:mm");
				SqlParameter sqlParameter2 = new SqlParameter("@StartPoint", SqlDbType.Int);
				sqlParameter2.Value = startPoint;
				list.Add(sqlParameter);
				list.Add(sqlParameter2);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000037AC File Offset: 0x000019AC
		public DataSet GetTeacherSubjectTotalStat(int columnId, Guid termId, int weekDay, DateTime day, int startPoint)
		{
			bool flag = DateTime.Now.ToString("yyyy-MM-dd").Equals(day.ToString("yyyy-MM-dd"));
			if (flag)
			{
				day = DateTime.Now;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @Actual int");
			stringBuilder.AppendLine("declare @Normal int");
			stringBuilder.AppendLine("declare @Late int");
			stringBuilder.AppendLine("declare @Total int");
			stringBuilder.AppendLine("select @Total=COUNT(1) from ecb_TimeTable a left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number ");
			stringBuilder.AppendLine("where ColumnId=@ColumnId and a.TermID=@TermID and a.Weekday=@WeekDay ");
			if (flag)
			{
				stringBuilder.AppendLine("and CAST(DATEADD(MI,@StartPoint,b.StartTime) as time)<CAST(@time as time)");
			}
			stringBuilder.AppendLine("select @Actual=SUM(actual),@Normal=SUM(normal),@Late=SUM(late) from ( ");
			stringBuilder.AppendLine("select ColumnId,COUNT(1) actual,case when status=1 then sum(1) else sum(0) end normal,case when status=2 then sum(1) else sum(0) end late");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a where ColumnId=@ColumnId and datediff(day,SignTime,@date)=0 and ClassNum>0 and exists (select * from aspnet_Membership b where b.UserID=a.UserId)");
			stringBuilder.AppendLine("group by ColumnId,Status) a group by ColumnId");
			stringBuilder.AppendLine("set @Actual=isnull(@Actual,0)");
			stringBuilder.AppendLine("set @Normal=ISNULL(@Normal,0)");
			stringBuilder.AppendLine("set @Late=ISNULL(@Late,0)");
			stringBuilder.AppendLine("select @Total total,@Actual actual,@Total-@Actual absent,@Normal normal,@Late late");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@WeekDay", SqlDbType.Int, 4)
			};
			list[0].Value = columnId;
			list[1].Value = termId;
			list[2].Value = day;
			list[3].Value = weekDay;
			if (flag)
			{
				SqlParameter sqlParameter = new SqlParameter("@time", SqlDbType.NVarChar, 10);
				sqlParameter.Value = day.ToString("HH:mm");
				SqlParameter sqlParameter2 = new SqlParameter("@StartPoint", SqlDbType.Int);
				sqlParameter2.Value = startPoint;
				list.Add(sqlParameter);
				list.Add(sqlParameter2);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000039D4 File Offset: 0x00001BD4
		public DataSet GetTeacherAttendSchoolTotalStat(int columnId, DateTime day)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @Actual int");
			stringBuilder.AppendLine("declare @Normal int");
			stringBuilder.AppendLine("declare @Late int");
			stringBuilder.AppendLine("declare @Total int");
			stringBuilder.AppendLine("select @Total=COUNT(1) from UserInfos a where ColumnId=@ColumnId and exists (select * from aspnet_Membership where UserID=a.UserId)");
			stringBuilder.AppendLine("select @Actual=SUM(actual),@Normal=SUM(normal),@Late=SUM(late) from ( ");
			stringBuilder.AppendLine("select ColumnId, SUM(1) actual,case when status=1 then sum(1) else sum(0) end normal,");
			stringBuilder.AppendLine("case when status=2 then sum(1) else sum(0) end late");
			stringBuilder.AppendLine("from ecb_kq_class_teacher a where ColumnId=@ColumnId and datediff(day,SignTime,@date)=0 and ClassNum=0 and exists (select * from UserInfos where UserID=a.UserId)");
			stringBuilder.AppendLine("group by ColumnId,Status) a group by ColumnId");
			stringBuilder.AppendLine("set @Actual=isnull(@Actual,0)");
			stringBuilder.AppendLine("set @Normal=ISNULL(@Normal,0)");
			stringBuilder.AppendLine("set @Late=ISNULL(@Late,0)");
			stringBuilder.AppendLine("select @Total total,@Actual actual,@Total-@Actual absent,@Normal normal,@Late late");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			list[0].Value = columnId;
			list[1].Value = day;
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public DataSet getTeacherSchoolEarlyAttend(int ColumnId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select top 10 a.UserId,a.SignTime,b.Photo,b.CName,c.UserTypeName from ecb_kq_class_teacher a ");
			stringBuilder.Append(" left join aspnet_Membership b on a.UserId=b.UserId left join UserInfos c on a.UserId=c.UserID");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where ClassNum=0 and datediff(day,SignTime,'",
				date,
				"')=0 and a.ColumnId=",
				ColumnId,
				" order  by SignTime "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003B74 File Offset: 0x00001D74
		public DataSet GetTeacherAttendSchoolStatLate(int columnId, DateTime firstDay, DateTime lastDay, int status)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select  t.*,t2.CName,Photo,t2.MobilePhone,t3.UserTypeName,t3.UserNo from  ( ");
			stringBuilder.AppendLine(" select UserId,COUNT(1) number from ecb_kq_class_teacher where Status=@Status and SignTime between @FirstDay and @LastDay and ClassNum=0 and ColumnId=@ColumnId group  by UserId");
			stringBuilder.AppendLine(") t left join aspnet_Membership t2 on t.UserId=t2.UserId left join UserInfos t3 on t.UserId=t3.UserID order by number desc,CName");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Status", SqlDbType.Int)
			};
			list[0].Value = columnId;
			list[1].Value = firstDay;
			list[2].Value = lastDay;
			list[3].Value = status;
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003C64 File Offset: 0x00001E64
		public DataSet GetTeacherAttendSchoolStatLateList(int columnId, DateTime firstDay, DateTime lastDay, Guid userId, int status)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select SignTime RecordDate from ecb_kq_class_teacher where SignTime between @FirstDay and @LastDay");
			stringBuilder.AppendLine(" and UserId=@UserId and ClassNum=0 and Status=@Status order by SignTime ");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Status", SqlDbType.Int)
			};
			list[0].Value = columnId;
			list[1].Value = firstDay;
			list[2].Value = lastDay;
			list[3].Value = userId;
			list[4].Value = status;
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003D70 File Offset: 0x00001F70
		public DataSet GetTeacherAttendSchoolStatLack(int columnId, DateTime firstDay, DateTime lastDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select  t1.*,t2.CName,Photo,t2.MobilePhone,t3.UserTypeName,t3.UserNo from  ( ");
			stringBuilder.AppendLine(" select UserId,sum(num) number from (select UserId,count(1) num from api_kq_inout_history a ");
			stringBuilder.AppendLine(" where exists (select * from UserInfos where UserID=a.UserId) and exists (select * from aspnet_Membership where UserID=a.UserId)");
			stringBuilder.AppendLine(" and ColumnId=@ColumnId and ArriveMorning=1 and RecordDate between @FirstDay and @LastDay group by UserId");
			if (lastDay >= DateTime.Now && DateTime.Now >= firstDay)
			{
				DateTime now = DateTime.Now;
				ecb_Event ecb_Event = new ecb_Event();
				ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(columnId, now);
				int num;
				if (replaceSubject != null && replaceSubject.EndDate != null)
				{
					num = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
				}
				else
				{
					num = Convert.ToInt32(now.DayOfWeek);
				}
				if (num == 0)
				{
					num = 7;
				}
				ecb_TimeTable ecb_TimeTable = new ecb_TimeTable();
				if (ecb_TimeTable.GetList(string.Concat(new object[]
				{
					" ColumnId=",
					columnId,
					" and Weekday=",
					num
				})).Tables[0].Rows.Count > 0 && ecb_Event.GetHolidayCount(columnId, now) <= 0)
				{
					stringBuilder.AppendLine(" union all select UserId,count(1) num from UserInfos a where not exists (select * from  ecb_kq_class_teacher where UserId=a.UserId and datediff(day,SignTime,getdate())=0 and ClassNum=0) and exists (select * from aspnet_Membership where UserID=a.UserId) and ColumnId=@ColumnId group by UserId");
				}
			}
			stringBuilder.AppendLine(" ) t group by t.UserId ) t1 left join aspnet_Membership t2 on t1.UserId=t2.UserId left join UserInfos t3 on t1.UserId=t3.UserID order by number desc,CName");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			list[0].Value = columnId;
			list[1].Value = firstDay;
			list[2].Value = lastDay;
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003F8C File Offset: 0x0000218C
		public DataSet GetTeacherAttendSchoolStatLackList(int columnId, DateTime firstDay, DateTime lastDay, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select RecordDate from api_kq_inout_history where UserId=@UserId and ArriveMorning=1 and RecordDate");
			stringBuilder.AppendLine(" between @FirstDay and @LastDay and ColumnId=@ColumnId order by RecordDate ");
			List<SqlParameter> list = new List<SqlParameter>
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			list[0].Value = columnId;
			list[1].Value = firstDay;
			list[2].Value = lastDay;
			list[3].Value = userId;
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004070 File Offset: 0x00002270
		public DataSet GetMyAttendSchoolByStudent(int columnId, Guid termId, Guid studentId, CommonEnums.AttendStage stage, CommonEnums.AttendanceType attendanceType, DateTime date, int weekDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" set datefirst 1 ");
			stringBuilder.AppendLine("declare @start datetime");
			stringBuilder.AppendLine("declare @end datetime");
			stringBuilder.AppendLine("declare @dateStr nvarchar(10)");
			stringBuilder.AppendLine("set @dateStr=convert(nvarchar(20),@date,23)");
			stringBuilder.AppendLine("select @start=min(StartTime),@end=max(endtime) from ");
			stringBuilder.AppendLine("(select case LessonType when 0 then 1 else LessonType end LessonType,CAST(StartTime as time) StartTime,CAST(endtime as time) endtime from JC_TimetableConfig where TermID=@TermID and Weekday=@WeekDay) a ");
			stringBuilder.AppendLine("where a.LessonType=@AttendStage group by LessonType");
			stringBuilder.AppendLine("set @start=cast(@dateStr + ' ' + convert(nvarchar(100), @start, 114) as datetime)");
			stringBuilder.AppendLine("set @end=cast(@dateStr + ' ' + convert(nvarchar(100), @end, 114) as datetime)");
			stringBuilder.AppendLine("declare @SX_DX_Time datetime");
			stringBuilder.AppendLine("declare @SX_LX_Time datetime");
			stringBuilder.AppendLine("declare @XW_DX_Time datetime");
			stringBuilder.AppendLine("declare @XW_LX_Time datetime");
			stringBuilder.AppendLine("declare @Start_Time datetime");
			stringBuilder.AppendLine("declare @End_Time datetime");
			stringBuilder.AppendLine("set @Start_Time=cast(@dateStr + ' 00:00:00' as datetime)");
			stringBuilder.AppendLine("set @End_Time=cast(@dateStr + ' 23:59:59' as datetime)");
			stringBuilder.AppendFormat("select @SX_DX_Time=cast(@dateStr + ' ' + convert(nvarchar(8), MIN(CAST(b.StartTime as time)), 114) as datetime),", new object[0]);
			stringBuilder.AppendFormat(" @SX_LX_Time=cast(@dateStr + ' ' + convert(nvarchar(8), MAX(CAST(b.EndTime as time)), 114) as datetime)", new object[0]);
			stringBuilder.AppendFormat(" from dbo.JC_TimetableConfig b where b.LessonType BETWEEN 0 AND 1 AND b.Weekday=datepart(weekday,GETDATE()) and SchoolColumnID=@ColumnId GROUP BY b.SchoolColumnID ", new object[0]);
			stringBuilder.AppendFormat("select @XW_DX_Time=cast(@dateStr + ' ' + convert(nvarchar(8), MIN(CAST(b.StartTime as time)), 114) as datetime),", new object[0]);
			stringBuilder.AppendFormat(" @XW_LX_Time=cast(@dateStr + ' ' + convert(nvarchar(8), MAX(CAST(b.EndTime as time)), 114) as datetime)", new object[0]);
			stringBuilder.AppendFormat(" from dbo.JC_TimetableConfig b where b.LessonType=2 AND b.Weekday=datepart(weekday,GETDATE()) and SchoolColumnID=@ColumnId GROUP BY b.SchoolColumnID ", new object[0]);
			stringBuilder.AppendLine(" select a.ID,a.StudentName,d.Photo,a.AttendSchoolCode,b.ClassName,@AttendStage AttendStage,@AttendanceType AttendanceType,");
			stringBuilder.AppendFormat(" {0} AttendTime,e.BeginTime,e.EndTime,c.ReadDateTime,c.AttendanceStatus,e.Id leaveId from JC_StudentInfos a ", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			stringBuilder.AppendLine(" left join JC_ClassInfos b on a.ClassID=b.ID  LEFT JOIN dbo.aspnet_Membership d ON a.ID=d.UserID  ");
			stringBuilder.AppendFormat(" left join JC_Leaves e on a.ID=e.UserID and e.IsPass=1 and e.BeginTime<={0} and e.EndTime>={0}", (attendanceType == CommonEnums.AttendanceType.IN) ? "@start" : "@end");
			stringBuilder.AppendFormat(" left join ( SELECT TOP 1 * FROM dbo.api_kq_inout WHERE UserId=@StudentID  AND ReadDateTime>={0} AND ReadDateTime<={1} and AttendanceType=@AttendanceType and AttendStage=@AttendStage ORDER BY AttendanceStatus desc,ReadDateTime desc) c on a.ID=c.UserId  where a.ColumnId=@ColumnId and a.Id=@StudentID ", (attendanceType == CommonEnums.AttendanceType.IN) ? ((stage == CommonEnums.AttendStage.morning) ? "@Start_Time" : "@SX_LX_Time") : ((stage == CommonEnums.AttendStage.morning) ? "@SX_LX_Time" : "@XW_LX_Time"), (attendanceType == CommonEnums.AttendanceType.IN) ? ((stage == CommonEnums.AttendStage.morning) ? "@SX_LX_Time" : "@XW_LX_Time") : ((stage == CommonEnums.AttendStage.morning) ? "@XW_DX_Time" : "@End_Time"));
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@AttendStage", SqlDbType.Int),
				new SqlParameter("@AttendanceType", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekDay", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = (int)stage;
			array[2].Value = (int)attendanceType;
			array[3].Value = date;
			array[4].Value = termId;
			array[5].Value = studentId;
			array[6].Value = weekDay;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004370 File Offset: 0x00002570
		public DataSet GetTeacherAttendClassGradeStat(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClassStat_Grade", array, null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000043F0 File Offset: 0x000025F0
		public DataSet GetTeacherAttendClassSchoolStatForDay(int columnId, DateTime date)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClassStat_School_Day", array, null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004454 File Offset: 0x00002654
		public DataSet GetTeacherAttendClassSchoolStatForWeek(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClassStat_School_Week", array, null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000044D4 File Offset: 0x000026D4
		public DataSet GetTeacherAttendClassSchoolStatForWeekDetail(int columnId, Guid gradeId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = gradeId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClassStat_Grade_Week", array, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004578 File Offset: 0x00002778
		public DataSet GetTeacherAttendClassSchoolStatForMonth(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClassStat_School_Month", array, null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000045F8 File Offset: 0x000027F8
		public DataSet GetTeacherAttendClassNormal(int columnId, int number, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Normal", array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004698 File Offset: 0x00002898
		public DataSet GetTeacherAttendClassNormal(int columnId, Guid gradeId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Normal", array, null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000473C File Offset: 0x0000293C
		public DataSet GetTeacherAttendClassNormalList(int columnId, int number, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Normal_List", array, null);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000047FC File Offset: 0x000029FC
		public DataSet GetTeacherAttendClassNormalList(int columnId, Guid gradeId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Normal_List", array, null);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000048C0 File Offset: 0x00002AC0
		public DataSet GetTeacherAttendClassLack(int columnId, int number, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Lack", array, null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004960 File Offset: 0x00002B60
		public DataSet GetTeacherAttendClassLack(int columnId, Guid gradeId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Lack", array, null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004A04 File Offset: 0x00002C04
		public DataSet GetTeacherAttendClassLackList(int columnId, Guid gradeId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Lack_List", array, null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004AC8 File Offset: 0x00002CC8
		public DataSet GetTeacherAttendClassLackList(int columnId, int number, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Lack_List", array, null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004B88 File Offset: 0x00002D88
		public DataSet GetTeacherAttendClassLate(int columnId, Guid gradeId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Late", array, null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004C2C File Offset: 0x00002E2C
		public DataSet GetTeacherAttendClassLate(int columnId, int number, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Late", array, null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004CCC File Offset: 0x00002ECC
		public DataSet GetTeacherAttendClassLateList(int columnId, Guid gradeId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_Grade_Late_List", array, null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004D90 File Offset: 0x00002F90
		public DataSet GetTeacherAttendClassLateList(int columnId, int number, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@Number", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = number;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Late_List", array, null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004E50 File Offset: 0x00003050
		public DataSet GetTeacherAttendClassLateList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendClass_School_Late_List", array, null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004EF4 File Offset: 0x000030F4
		public DataSet getClasskqInout(DateTime staTime, DateTime endTime, Guid GradeId, Guid termId, int week)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  declare @endTime DATETIME ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), GETDATE(), 23) ");
			stringBuilder.Append("  select a.ClassID,case when COUNT(e.ID)=COUNT(c.ID) then 3 when  AttendanceStatus is null then 1 when AttendanceStatus=0 then 4 else 2 end   AttendanceStatus from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  ( SELECT UserId,MAX(AttendanceStatus) AS AttendanceStatus  FROM dbo.api_kq_inout WHERE datediff(day,ReadDateTime,@staTime)=0  and AttendStage=1 and AttendanceType=1  GROUP BY UserId ) b on a.ID=b.UserId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join (select StudentId,Weekday,Number,TermID from ecb_TimeTable_stu where  TermID = '",
				termId,
				"' AND Weekday = '",
				week,
				"') d on d.StudentId = a.ID "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join JC_TimetableConfig c on c.TermID = '",
				termId,
				"' and c.Weekday = '",
				week,
				"' and c.Number = d.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.GradeID='" + GradeId + "'  and AttendSchoolCode <> 2  and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID, a.ClassID,AttendanceStatus ");
			stringBuilder.Append("  select ClassID, COUNT(b.ID) _count,ArriveMorning from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  (select ID,UserId,CASE WHEN ArriveMorning =3 and ArriveAfternoon=3 and OutMorning=3 and OutAfternoon=3 then 3 WHEN ArriveMorning>ArriveAfternoon then ArriveAfternoon else ArriveMorning end as ArriveMorning,RecordDate from api_kq_inout_history) b on a.ID=b.UserId  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  where ArriveMorning is not null  and GradeID = '",
				GradeId,
				"' and RecordDate >= '",
				staTime,
				"' and RecordDate <= '",
				endTime,
				"'  "
			}));
			stringBuilder.Append("  group by ClassID,ArriveMorning  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000507C File Offset: 0x0000327C
		public DataSet GetTeacherAttendSchoolStatForDay(int columnId, DateTime day)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendSchool_Day", array, null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000050E0 File Offset: 0x000032E0
		public DataSet GetTeacherAttendSchoolStatForDays(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_TeacherAttendSchool_Days", array, null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005160 File Offset: 0x00003360
		public void Excute(string strSql)
		{
			DbHelperSQL.ExecuteSql(strSql, null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000516C File Offset: 0x0000336C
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

		// Token: 0x06000030 RID: 48 RVA: 0x0000550C File Offset: 0x0000370C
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
			int num;
			int result = DbHelperSQL.RunProcedure("UP_GetAttendanceStatus", array, out num, null);
			AttendStage = (int)((array[3].Value.ToString() == "") ? 0 : array[3].Value);
			return result;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000055F4 File Offset: 0x000037F4
		public DataSet getClasskqInout_ToDay(DateTime Date, Guid ClassId, string StuWorkTime, Guid termId, int week)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), '" + Date.ToString("yyyy-MM-dd") + "', 23) ");
			stringBuilder.Append("  select a.ID,a.StudentName, a.ClassID,case when COUNT(e.ID)=COUNT(c.ID) then 3 when  AttendanceStatus is null then 1 when AttendanceStatus=0 then 4 else 2 end   AttendanceStatus from JC_StudentInfos a  ");
			stringBuilder.Append(string.Concat(new string[]
			{
				"  left join  (SELECT UserId,case when CAST(MIN(ReadDateTime) as time) > CAST('",
				StuWorkTime,
				"' as time) then 1 when CAST(MIN(ReadDateTime) as time) <= CAST('",
				StuWorkTime,
				"' as time) then 0 end as AttendanceStatus  FROM dbo.api_kq_inout WHERE datediff(day, ReadDateTime, @staTime) = 0   GROUP BY UserId ) b on a.ID = b.UserId"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join (select StudentId,Weekday,Number,TermID from ecb_TimeTable_stu where ClassId='",
				ClassId,
				"'  and TermID = '",
				termId,
				"' AND Weekday = '",
				week,
				"') d on  d.StudentId = a.ID "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join JC_TimetableConfig c on c.TermID = '",
				termId,
				"' and c.Weekday = '",
				week,
				"' and c.Number = d.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.ClassID='" + ClassId + "'  and AttendSchoolCode <> 2  and a.IsGraduation=0 and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID, a.ClassID,AttendanceStatus,a.StudentName ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000574C File Offset: 0x0000394C
		public DataSet getSchoolkqInout_ToDay(DateTime Date, int columnId, int LeaveTypeCode, int week, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), '" + Date.ToString("yyyy-MM-dd") + "', 23) ");
			stringBuilder.Append("  select a.ID, a.ClassID,_class.ClassName,case when COUNT(e.ID)=COUNT(c.ID) then 3 when  AttendanceStatus is null then 1 when AttendanceStatus=0 then 4 else 2 end   AttendanceStatus from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  ( SELECT UserId,MAX(AttendanceStatus) AS AttendanceStatus  FROM dbo.api_kq_inout WHERE datediff(day,ReadDateTime,@staTime)=0  and AttendStage=1 and AttendanceType=1  GROUP BY UserId ) b on a.ID=b.UserId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join (select StudentId,Weekday,Number,TermID from ecb_TimeTable_stu where  ColumnId='",
				columnId,
				"' and TermID = '",
				termId,
				"' AND Weekday = '",
				week,
				"') d on d.StudentId = a.ID "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join JC_TimetableConfig c on c.TermID = '",
				termId,
				"' and c.Weekday = '",
				week,
				"' and c.Number = d.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			if (LeaveTypeCode != 0)
			{
				stringBuilder.Append("  AND  LeaveTypeCode='" + LeaveTypeCode + "'");
			}
			stringBuilder.Append("  left join JC_ClassInfos _class on a.ClassId=_class.ID ");
			stringBuilder.Append("  where  a.ColumnId='" + columnId + "'  and AttendSchoolCode <> 2 and a.IsGraduation=0  and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID, a.ClassID,AttendanceStatus,_class.ClassName ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000058B0 File Offset: 0x00003AB0
		public DataSet getInClasskqInout(DateTime Date, Guid ClassId, int week, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), '" + Date.ToString("yyyy-MM-dd") + "', 23) ");
			stringBuilder.Append("  select a.ID,StudentName, a.ClassID,mem.Photo, case when COUNT(e.ID)=COUNT(c.ID) then 1 else 0 end as leave, case when  AttendanceStatus is null then 3 when AttendanceStatus=0 then 1 else 2 end   attendStatus from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  ( SELECT UserId,MAX(AttendanceStatus) AS AttendanceStatus  FROM dbo.api_kq_inout WHERE datediff(day,ReadDateTime,@staTime)=0  and AttendStage=1 and AttendanceType=1  GROUP BY UserId ) b on a.ID=b.UserId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join (select StudentId,Weekday,Number,TermID from ecb_TimeTable_stu where ClassId='",
				ClassId,
				"'  and TermID = '",
				termId,
				"' AND Weekday = '",
				week,
				"') d on  d.StudentId = a.ID "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join JC_TimetableConfig c on c.TermID = '",
				termId,
				"' and c.Weekday = '",
				week,
				"' and c.Number = d.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  left join aspnet_Membership mem on a.ID=mem.UserId ");
			stringBuilder.Append("  where  a.ClassID='" + ClassId + "'  and AttendSchoolCode <> 2  and a.IsGraduation=0 and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID, a.ClassID,AttendanceStatus ,StudentName,mem.Photo ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000059EC File Offset: 0x00003BEC
		public DataSet getInSchoolkqInout(DateTime staTime, DateTime endTime, Guid ClassId, Guid termId, int week, bool isNow)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  declare @endTime DATETIME ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), GETDATE(), 23) ");
			stringBuilder.Append("  select  a.ID,StudentName,cast( @staTime as date) RecordDate,case when COUNT(e.ID)=COUNT(c.ID) then 3 when  AttendanceStatus is null then 1 when AttendanceStatus=0 then 4 else 2 end  AttendanceStatus from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  ( SELECT UserId,MAX(AttendanceStatus) AS AttendanceStatus  FROM dbo.api_kq_inout WHERE datediff(day,ReadDateTime,@staTime)=0  and AttendStage=1 and AttendanceType=1  GROUP BY UserId ) b on a.ID=b.UserId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join (select StudentId,Weekday,Number,TermID from ecb_TimeTable_stu where  TermID = '",
				termId,
				"' AND Weekday = '",
				week,
				"') d on d.StudentId = a.ID "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  left join JC_TimetableConfig c on c.TermID = '",
				termId,
				"' and c.Weekday = '",
				week,
				"' and c.Number = d.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.ClassID='" + ClassId + "'  and AttendSchoolCode <> 2  and  a.ID is not null ");
			stringBuilder.Append("  group by a.ID,AttendanceStatus,StudentName  ");
			if (isNow)
			{
				stringBuilder.Append(" union");
			}
			stringBuilder.Append("  select a.ID,StudentName,RecordDate,AttendanceStatus from JC_StudentInfos a  ");
			stringBuilder.Append("  left join  (select ID,UserId,CASE WHEN ArriveMorning =3 and ArriveAfternoon=3 and OutMorning=3 and OutAfternoon=3 then 3 WHEN ArriveMorning>ArriveAfternoon then ArriveAfternoon else ArriveMorning end as AttendanceStatus,RecordDate from api_kq_inout_history) b on a.ID=b.UserId  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  where AttendanceStatus is not null  and ClassID = '",
				ClassId,
				"' and RecordDate >= '",
				staTime,
				"' and RecordDate <= '",
				endTime,
				"' and a.ID is not null "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
