using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200003D RID: 61
	public class ecb_kq_class_student
	{
		// Token: 0x06000338 RID: 824 RVA: 0x0002DD50 File Offset: 0x0002BF50
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_class_student");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0002DDB4 File Offset: 0x0002BFB4
		public bool Add(ecb_kq_class_student model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_class_student(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum,Photo,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@SignTime,@ClassId,@SubjectCode,@Status,@ClassNum,@Photo,@PlaceId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.SignTime;
			array[5].Value = model.ClassId;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Status;
			array[8].Value = model.Photo;
			array[9].Value = model.ClassNum;
			array[10].Value = model.PlaceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0002DFAC File Offset: 0x0002C1AC
		public bool Update(ecb_kq_class_student model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_class_student set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignTime=@SignTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("ClassNum=@ClassNum,");
			stringBuilder.Append("Photo=@Photo,");
			stringBuilder.Append("PlaceId=@PlaceId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.SignTime;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Status;
			array[7].Value = model.ClassNum;
			array[8].Value = model.Photo;
			array[9].Value = model.PlaceId;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0002E204 File Offset: 0x0002C404
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_student ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0002E27C File Offset: 0x0002C47C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_student ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0002E2D4 File Offset: 0x0002C4D4
		public ecb_kq_class_student GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum,Photo,PlaceId from ecb_kq_class_student ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_class_student ecb_kq_class_student = new ecb_kq_class_student();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_kq_class_student result;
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

		// Token: 0x0600033E RID: 830 RVA: 0x0002E384 File Offset: 0x0002C584
		public ecb_kq_class_student DataRowToModel(DataRow row)
		{
			ecb_kq_class_student ecb_kq_class_student = new ecb_kq_class_student();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_kq_class_student.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_kq_class_student.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_kq_class_student.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag5)
				{
					ecb_kq_class_student.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag6 = row["SignTime"] != null && row["SignTime"].ToString() != "";
				if (flag6)
				{
					ecb_kq_class_student.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				bool flag7 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag7)
				{
					ecb_kq_class_student.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag8 = row["SubjectCode"] != null;
				if (flag8)
				{
					ecb_kq_class_student.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag9 = row["Status"] != null && row["Status"].ToString() != "";
				if (flag9)
				{
					ecb_kq_class_student.Status = int.Parse(row["Status"].ToString());
				}
				bool flag10 = row["ClassNum"] != null && row["ClassNum"].ToString() != "";
				if (flag10)
				{
					ecb_kq_class_student.ClassNum = int.Parse(row["ClassNum"].ToString());
				}
				bool flag11 = row["Photo"] != null;
				if (flag11)
				{
					ecb_kq_class_student.Photo = row["Photo"].ToString();
				}
				bool flag12 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag12)
				{
					ecb_kq_class_student.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_kq_class_student;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0002E6A4 File Offset: 0x0002C8A4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum,Photo,PlaceId ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0002E708 File Offset: 0x0002C908
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum ,Photo,PlaceId");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0002E7AC File Offset: 0x0002C9AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_class_student ");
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

		// Token: 0x06000342 RID: 834 RVA: 0x0002E81C File Offset: 0x0002CA1C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_class_student T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0002E8E8 File Offset: 0x0002CAE8
		public DataSet GetSubjectList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT CONVERT(NVARCHAR(10),a.Number)+' - '+b.DictText SubjectName,StartTime,EndTime,a.TermID,a.Number FROM dbo.ecb_TimeTable a left JOIN dbo.Site_Dictionary b ON a.SubjectCode=b.DictValue AND b.DictTypeId=28  LEFT JOIN dbo.JC_TimetableConfig c ON a.Weekday=c.Weekday AND a.Number=c.Number AND c.SchoolColumnID=a.ColumnId AND a.TermID=c.TermID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.Number,b.DictText,StartTime,EndTime,a.TermID ORDER BY a.Number,b.DictText");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0002E94C File Offset: 0x0002CB4C
		public DataSet GetKQSubjectList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT CONVERT(NVARCHAR(10),a.ClassNum)+' - '+d.DictText SubjectName,a.Status,COUNT(1) as count from ecb_kq_class_student a LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.Site_Dictionary d ON a.SubjectCode=d.DictValue AND d.DictTypeId=28 ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("GROUP BY d.DictText,a.ClassNum,a.Status ORDER BY a.ClassNum  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0002E9B0 File Offset: 0x0002CBB0
		public DataSet GetKQSubjectDetail(int columnId, string strWhere, string type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = !string.IsNullOrEmpty(type) && type == "stat";
			if (flag)
			{
				stringBuilder.Append("select ClassNum '节次',SUM(case when Status=1 then 1 else 0 end) '正常', SUM(case when Status=2 then 1 else 0 end) '迟到',SUM(case when Status=3 then 1 else 0 end) '缺勤',SUM(case when Status=4 then 1 else 0 end) '请假' from ");
			}
			else
			{
				stringBuilder.Append("select UserId,CName,COUNT(1) total from");
			}
			stringBuilder.Append(" (select * from (select a.UserId,b.CName,a.ClassId,a.SignTime,a.ClassNum,e.StartTime,");
			stringBuilder.Append(" case when ISNULL(m.IsPass,0)<>0  then 4 else ISNULL(a.Status,3) end Status from ecb_kq_class_student a ");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId ");
			stringBuilder.Append(" left join JC_TimetableConfig e on e.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1) and e.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=e.TermID) and e.Number=a.ClassNum");
			stringBuilder.Append(" left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId and m.BeginTime<=cast(convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), e.StartTime,114) as datetime)");
			stringBuilder.Append(" and m.EndTime>=cast( convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), e.EndTime, 114) as datetime) and m.IsPass=1 ) a ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("  ) t");
			bool flag3 = !string.IsNullOrEmpty(type) && type == "stat";
			if (flag3)
			{
				stringBuilder.Append(" group by ClassNum order by ClassNum");
			}
			else
			{
				stringBuilder.Append(" group by UserId,CName order by total desc,CName");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0002EAD4 File Offset: 0x0002CCD4
		public DataSet ExecelOut(int columnId, DateTime _beginDay, DateTime _endDay, Guid gradeId, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select t.ClassId,c.ClassName,'第'+CAST( Number as nvarchar)+'节' '节次',SUM(t.normal) '正常(人)',SUM(t.late) '迟到(人)',SUM(t.lack) '缺勤(人)',SUM(t.leave) '请假(人)' from ");
			stringBuilder.Append(" (select ClassId,Number,SUM(case when Status=1 then 1 else 0 end) normal,");
			stringBuilder.Append(" SUM(case when Status=2 then 1 else 0 end) late,SUM(case when Status=3 then 1 else 0 end) lack,");
			stringBuilder.Append(" SUM(case when Status=4 then 1 else 0 end) leave,cast(a.StartTime as time) startTime  from (");
			stringBuilder.Append(" select a.ClassId,a.ClassNum Number,case when ISNULL(m.IsPass,0)<>0  then 4 else ISNULL(a.Status,3) end Status,");
			stringBuilder.Append(" cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime) StartTime");
			stringBuilder.Append(" from ecb_kq_class_student a left join JC_TimetableConfig c on c.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1) and c.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=c.TermID) and c.Number=a.ClassNum");
			stringBuilder.Append(" left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId");
			stringBuilder.Append(" and m.BeginTime<=cast(convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append(" and m.EndTime>=cast( convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(100), c.EndTime, 114) as datetime) and m.IsPass=1");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where a.ColumnId=",
				columnId.ToString(),
				" and a.SignTime>=cast('",
				_beginDay.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"),
				"' as DateTime) and a.SignTime<=cast('",
				_endDay.ToString("yyyy-MM-dd 23:59:59"),
				"' as DateTime)) a where"
			}));
			stringBuilder.Append(" GETDATE()>( case Number when 1 then DATEADD(HOUR,-1,StartTime) else StartTime end) group by ClassId,Number,StartTime) t");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " left join JC_ClassInfos c on t.ClassId=c.ID where c.GradeId='";
			Guid guid = gradeId;
			stringBuilder2.Append(str + guid.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(where.Trim());
			if (flag)
			{
				stringBuilder.Append(" and" + where);
			}
			stringBuilder.Append(" group by ClassId,ClassName,Number order by ClassName,Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0002EC54 File Offset: 0x0002CE54
		public DataSet getClassAttend_ToDay(DateTime staDate, DateTime endDate, Guid ClassId, Guid termId, int week, string StuWorkTime, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append(" SET @staTime = CONVERT(varchar(100), '" + DateTime.Now.ToString("yyyy-MM-dd") + "', 23)");
			stringBuilder.Append(" select 1 as _count,b.ID ,a.ClassId, a.InClassStatus,StudentName,RecordDate from ecb_studentclass_history a left join JC_StudentInfos b on a.StudentId=b.ID");
			bool flag = ClassId == Guid.Empty;
			if (flag)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string[] array = new string[7];
				array[0] = "  where b.GradeID = '";
				int num = 1;
				Guid guid = GradeId;
				array[num] = guid.ToString();
				array[2] = "' AND  RecordDate >='";
				array[3] = staDate.ToString();
				array[4] = "' AND RecordDate<='";
				array[5] = endDate.ToString();
				array[6] = "' and b.ID is not null ";
				stringBuilder2.Append(string.Concat(array));
			}
			else
			{
				StringBuilder stringBuilder3 = stringBuilder;
				string[] array2 = new string[7];
				array2[0] = "  where b.ClassId='";
				int num2 = 1;
				Guid guid = ClassId;
				array2[num2] = guid.ToString();
				array2[2] = "' AND DATEDIFF(DAY,'";
				array2[3] = staDate.ToString();
				array2[4] = "',RecordDate)>=0  and DATEDIFF(DAY,'";
				array2[5] = staDate.ToString();
				array2[6] = "',RecordDate)<=0 and b.ID is not null";
				stringBuilder3.Append(string.Concat(array2));
			}
			bool flag2 = staDate <= DateTime.Now && DateTime.Now < endDate.AddDays(1.0);
			if (flag2)
			{
				stringBuilder.AppendLine(" union ");
				stringBuilder.Append("   select COUNT(1) _count, *,GETDATE() RecordDate from(");
				stringBuilder.Append("   select ID, ClassID,case when isLeave = Number then 3 when InClassStatus = 3 then 1 when InClassStatus = 2 then 2 when InClassStatus = 1 then 4 end InClassStatus, StudentName");
				stringBuilder.Append("  from(");
				stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave, MAX(d.Number) Number, isnull(AttendanceStatus,3) InClassStatus, a.ColumnID, a.ColumnPath, a.ClassID, StudentName");
				stringBuilder.Append("  FROM JC_StudentInfos a");
				stringBuilder.Append(string.Concat(new string[]
				{
					" left join  (SELECT UserId,case when CAST(MIN(SignTime) as time) > CAST('",
					StuWorkTime,
					"' as time) then 2 when CAST(MIN(SignTime) as time) <= CAST('",
					StuWorkTime,
					"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
				}));
				StringBuilder stringBuilder4 = stringBuilder;
				string[] array3 = new string[5];
				array3[0] = " left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='";
				int num3 = 1;
				Guid guid = termId;
				array3[num3] = guid.ToString();
				array3[2] = "' and Weekday='";
				array3[3] = week.ToString();
				array3[4] = "' ) d on  d.StudentId=a.ID";
				stringBuilder4.Append(string.Concat(array3));
				StringBuilder stringBuilder5 = stringBuilder;
				string[] array4 = new string[5];
				array4[0] = " left join JC_TimetableConfig c on c.TermID='";
				int num4 = 1;
				guid = termId;
				array4[num4] = guid.ToString();
				array4[2] = "' and c.Weekday='";
				array4[3] = week.ToString();
				array4[4] = "' and d.Number=c.Number";
				stringBuilder5.Append(string.Concat(array4));
				stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and  e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
				bool flag3 = ClassId == Guid.Empty;
				if (flag3)
				{
					StringBuilder stringBuilder6 = stringBuilder;
					string str = "  where  a.GradeID = '";
					guid = GradeId;
					stringBuilder6.Append(str + guid.ToString() + "' and d.StudentId is not null ");
				}
				else
				{
					StringBuilder stringBuilder7 = stringBuilder;
					string str2 = "  where  a.ClassID = '";
					guid = ClassId;
					stringBuilder7.Append(str2 + guid.ToString() + "' and d.StudentId is not null ");
				}
				stringBuilder.Append("  group by a.ID, a.ColumnID, a.ColumnPath, a.ClassID, StudentName,b.AttendanceStatus");
				stringBuilder.Append("  ) tt");
				stringBuilder.Append("  group by InClassStatus, ClassID, isLeave, Number, ID, StudentName");
				stringBuilder.Append("  )zz");
				stringBuilder.Append("  group by InClassStatus, ClassID, ID, StudentName");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
