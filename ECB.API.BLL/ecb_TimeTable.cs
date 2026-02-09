using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200003B RID: 59
	public class ecb_TimeTable
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0003C3DC File Offset: 0x0003A5DC
		public bool Add(ecb_TimeTable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_TimeTable(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermID,@GradeId,@ClassId,@LessonTime,@Weekday,@Number,@SubjectCode,@TeacherId,@PlaceId,@IsCover,@WeekType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LessonTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCover", SqlDbType.Bit, 1),
				new SqlParameter("@WeekType", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.LessonTime;
			array[7].Value = model.Weekday;
			array[8].Value = model.Number;
			array[9].Value = model.SubjectCode;
			array[10].Value = model.TeacherId;
			array[11].Value = model.PlaceId;
			array[12].Value = model.IsCover;
			array[13].Value = model.WeekType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0003C658 File Offset: 0x0003A858
		public bool Update(ecb_TimeTable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_TimeTable set ");
			stringBuilder.Append("Id=@Id,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("LessonTime=@LessonTime,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("IsCover=@IsCover,");
			stringBuilder.Append("WeekType=@WeekType");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LessonTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCover", SqlDbType.Bit, 1),
				new SqlParameter("@WeekType", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.LessonTime;
			array[7].Value = model.Weekday;
			array[8].Value = model.Number;
			array[9].Value = model.SubjectCode;
			array[10].Value = model.TeacherId;
			array[11].Value = model.PlaceId;
			array[12].Value = model.IsCover;
			array[13].Value = model.WeekType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0003C964 File Offset: 0x0003AB64
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0003C9C0 File Offset: 0x0003ABC0
		public ecb_TimeTable GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType from ecb_TimeTable ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			ecb_TimeTable ecb_TimeTable = new ecb_TimeTable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			ecb_TimeTable result;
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

		// Token: 0x060003F9 RID: 1017 RVA: 0x0003CA54 File Offset: 0x0003AC54
		public ecb_TimeTable DataRowToModel(DataRow row)
		{
			ecb_TimeTable ecb_TimeTable = new ecb_TimeTable();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_TimeTable.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_TimeTable.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_TimeTable.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					ecb_TimeTable.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_TimeTable.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_TimeTable.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["LessonTime"] != null)
				{
					ecb_TimeTable.LessonTime = row["LessonTime"].ToString();
				}
				if (row["Weekday"] != null && row["Weekday"].ToString() != "")
				{
					ecb_TimeTable.Weekday = int.Parse(row["Weekday"].ToString());
				}
				if (row["Number"] != null && row["Number"].ToString() != "")
				{
					ecb_TimeTable.Number = int.Parse(row["Number"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_TimeTable.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					ecb_TimeTable.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_TimeTable.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["IsCover"] != null && row["IsCover"].ToString() != "")
				{
					if (row["IsCover"].ToString() == "1" || row["IsCover"].ToString().ToLower() == "true")
					{
						ecb_TimeTable.IsCover = true;
					}
					else
					{
						ecb_TimeTable.IsCover = false;
					}
				}
				if (row["WeekType"] != null)
				{
					ecb_TimeTable.WeekType = row["WeekType"].ToString();
				}
			}
			return ecb_TimeTable;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0003CE88 File Offset: 0x0003B088
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType ");
			stringBuilder.Append(" FROM ecb_TimeTable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0003CEF0 File Offset: 0x0003B0F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermID,GradeId,ClassId,LessonTime,Weekday,Number,SubjectCode,TeacherId,PlaceId,IsCover,WeekType ");
			stringBuilder.Append(" FROM ecb_TimeTable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0003CF9C File Offset: 0x0003B19C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_TimeTable ");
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

		// Token: 0x060003FD RID: 1021 RVA: 0x0003D010 File Offset: 0x0003B210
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_TimeTable T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0003D0D4 File Offset: 0x0003B2D4
		public DataSet GetFreeTeacher(int columnId, Guid termId, int weekday, int num)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.TeacherId,b.CName,isnull(b.MobilePhone,'') MobilePhone,isnull(b.Photo,'') Photo,isnull(c.DictText,'') SubjectName ");
			stringBuilder.Append("from ecb_TimeTable a left join aspnet_Membership b on a.TeacherId=b.UserId left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ");
			stringBuilder.Append("where a.ColumnId=@ColumnID and a.TermId=@TermId and not exists(select * from ecb_TimeTable where ColumnId=@ColumnID and TermId=@TermId and weekday=@Weekday and Number=@Number and TeacherId=a.TeacherId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = termId;
			array[2].Value = weekday;
			array[3].Value = num;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0003D1A4 File Offset: 0x0003B3A4
		public DataSet GetFreeTeacher(int columnId, string TeacherNo, int weekday, int num, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.UserId as TeacherId,b.TName as CName,c.DictText as SubjectName,isnull(d.MobilePhone,'') MobilePhone,isnull(d.Photo,'') Photo from ( ");
			stringBuilder.Append(" SELECT TeacherNo,a.SubjectCode from ecb_TimeTable a ");
			stringBuilder.Append(" LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode WHERE ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" TeacherNo NOT IN (SELECT TeacherNo FROM ecb_TimeTable a  LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID and a.SubjectCode=b.SubjectCode WHERE b.StatusCode=1 and Weekday=",
				weekday,
				" AND Number=",
				num,
				") "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" and b.StatusCode=1 and TeacherNo !='",
				TeacherNo,
				"' and a.TermID=(select ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				columnId,
				") and a.GradeId='",
				GradeId,
				"' "
			}));
			stringBuilder.Append(" GROUP BY TeacherNo,a.SubjectCode) a left join UserInfos b on a.TeacherNo=b.UserNo left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ");
			stringBuilder.Append(" left join aspnet_Membership d on a.TeacherNo=d.TeacherNo ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0003D290 File Offset: 0x0003B490
		public DataTable GetPlaceTimeTableByWeek(Guid PlaceId, Guid termId, int week)
		{
			string text = string.Format("SELECT a.*,b.StartTime,b.EndTime,c.DictText,d.CName,e.ClassName\r\n              FROM ecb_TimeTable a LEFT JOIN JC_TimetableConfig b ON a.TermID=b.TermID AND a.Weekday=b.Weekday AND a.Number=b.Number\r\n              left join Site_Dictionary c on a.SubjectCode=c.DictValue and c.DictTypeId=28\r\n              left join aspnet_Membership d on a.TeacherId=d.UserId\r\n              left join JC_ClassInfos e on a.ClassId=e.ID\r\n            WHERE a.PlaceId='{0}'  AND b.TermID='{1}' AND b.Weekday={2}\r\n            ORDER BY a.Weekday, a.Number", PlaceId, termId, week);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0003D2D8 File Offset: 0x0003B4D8
		public DataTable GetPlaceTimeTableAllWeek(Guid PlaceId, Guid termId, int week)
		{
			string text = string.Format("SELECT a.*,b.StartTime,b.EndTime,c.DictText,d.CName,e.ClassName\r\n              FROM JC_TimetableConfig b LEFT JOIN ecb_TimeTable a ON a.TermID=b.TermID AND a.Weekday=b.Weekday AND a.Number=b.Number AND a.PlaceId='{0}'\r\n              left join Site_Dictionary c on a.SubjectCode=c.DictValue and c.DictTypeId=28\r\n              left join aspnet_Membership d on a.TeacherId=d.UserId\r\n              left join JC_ClassInfos e on a.ClassId=e.ID\r\n            WHERE  b.TermID='{1}' AND b.Weekday={2}\r\n            ORDER BY CAST(StartTime as time)", PlaceId, termId, week);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0003D320 File Offset: 0x0003B520
		public DataSet GetTeacherTimeTable(Guid userId, Guid termId, int weekday)
		{
			string text = "select a.*,isnull(b.DictText,'') SubjectName,c.ClassName from ecb_TimeTable a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue left join JC_ClassInfos c on a.ClassId=c.ID where a.TermId=@TermId and a.weekday=@Weekday and a.TeacherId=@TeacherId order by Number";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4)
			};
			array[0].Value = userId;
			array[1].Value = termId;
			array[2].Value = weekday;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0003D3AC File Offset: 0x0003B5AC
		public DataSet GetTeacherTimeTable(Guid userId, Guid termId)
		{
			string text = "select a.*,isnull(b.DictText,'') SubjectName,c.ClassName from ecb_TimeTable a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue left join JC_ClassInfos c on a.ClassId=c.ID where a.TermId=@TermId and a.TeacherId=@TeacherId order by weekday,Number";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			array[1].Value = termId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0003D41C File Offset: 0x0003B61C
		public DataSet GetTeacherTimetableLess(Guid userId, Guid termId, int weekday)
		{
			string text = "select a.*,isnull(b.DictText,'') SubjectName,c.ClassName from ecb_TimeTable a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue left join JC_ClassInfos c on a.ClassId=c.ID where a.TermId=@TermId and a.TeacherId=@TeacherId and weekday<=@weekday order by weekday,Number";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4)
			};
			array[0].Value = userId;
			array[1].Value = termId;
			array[2].Value = weekday;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0003D4A8 File Offset: 0x0003B6A8
		public DataSet GetTeacherTimetableLess(Guid userId, int ColumnId, int weekday)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId,ISNULL(e.RoomName,'') PlaceName from ecb_TimeTable a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join ecb_FunctionRoom e on a.PlaceId=e.ID ");
			stringBuilder.Append(" where a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and a.weekday<=",
				weekday,
				" and a.TeacherId='",
				userId,
				"' "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0003D558 File Offset: 0x0003B758
		public DataSet GetStudentTimetableLess(Guid studentId, int ColumnId, int weekday)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Weekday,a.Number,a.SubjectNo SubjectCode,isnull(b.DictText,'') SubjectName,");
			stringBuilder.Append(" ISNULL(c.Name,'') PlaceName,d.CName TName from ecb_TimeTable_stu a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectNo=b.DictValue");
			stringBuilder.Append(" left join ecb_place c on a.PlaceId=c.Id");
			stringBuilder.Append(" left join aspnet_Membership d on a.TeacherId=d.UserId");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.weekday<=",
				weekday,
				" and StudentId='",
				studentId,
				"'"
			}));
			stringBuilder.Append(" and a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1)  order by Weekday,Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0003D614 File Offset: 0x0003B814
		public DataSet GetCurretntDayTimeTable(Guid ClasssId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("set datefirst 1");
			stringBuilder.Append(" SELECT a.Number,isnull(b.DictText,'') SubjectName FROM ecb_TimeTable a");
			stringBuilder.Append(" LEFT JOIN Site_Dictionary b ON a.SubjectCode = b.DictValue ");
			stringBuilder.Append("  WHERE a.ClassId=@ClassId AND b.DictTypeId = 28 AND Weekday =(select datepart(weekday, getdate())) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			stringBuilder.Append(" order by a.Number ");
			array[0].Value = ClasssId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0003D6A0 File Offset: 0x0003B8A0
		public DataTable GetFunctionTimeTable(Guid FunctionId, Guid termId, int weekday)
		{
			string text = string.Format("SELECT a.*,b.StartTime,b.EndTime\r\n              FROM ecb_TimeTable a LEFT JOIN JC_TimetableConfig b ON a.TermID=b.TermID AND a.Weekday=b.Weekday AND a.Number=b.Number\r\n            WHERE a.PlaceId='{0}'  AND b.TermID='{1}' AND b.Weekday={2}\r\n            ORDER BY a.Weekday, a.Number", FunctionId, termId, weekday);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0003D6E8 File Offset: 0x0003B8E8
		public DataSet GetStateByDay(Guid classId, DateTime day, int weekDay, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select a.Number,SubjectName,SUM(case when Status=1 then 1 else 0 end) normal,");
			stringBuilder.Append(" SUM(case when Status=2 then 1 else 0 end) late,SUM(case when Status=3 then 1 else 0 end) absent,");
			stringBuilder.Append(" SUM(case when Status=4 then 1 else 0 end) leave,StartTime,EndTime from (");
			stringBuilder.Append(" select a.ClassNum Number,d.DictText SubjectName,case when ISNULL(m.IsPass,0)<>0 then 4 else ISNULL(a.Status,3) end Status,a.UserId,");
			stringBuilder.Append(" cast(convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime) StartTime,");
			stringBuilder.Append(" cast(convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.EndTime, 114) as datetime) EndTime ");
			stringBuilder.Append(" from ecb_kq_class_student a left join ecb_TimeTable b on a.ClassNum=b.Number and a.ClassId=b.ClassId and b.Weekday=@Weekday");
			stringBuilder.Append(" left join JC_TimetableConfig c on c.TermID=(select Id from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1)  and c.Number=a.ClassNum and c.Weekday=@Weekday");
			stringBuilder.Append(" left  join Site_Dictionary d on b.SubjectCode=d.DictValue and DictTypeId=28\t");
			stringBuilder.Append(" left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId");
			stringBuilder.Append(" and m.BeginTime<=cast(convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append(" and m.EndTime>=cast( convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.EndTime, 114) as datetime) and m.IsPass=1");
			stringBuilder.Append(" where DATEDIFF(day,SignTime,@date)=0 and a.ClassId=@ClassId) ");
			stringBuilder.Append(" a where GETDATE()>( case Number when 1 then DATEADD(HOUR,-1,StartTime) else DATEADD(MINUTE,-(select top 1 StartPoint from ecb_config where ColumnId=@ColumnId),StartTime) end)");
			stringBuilder.Append(" group by a.Number,subjectName,a.StartTime,a.EndTime");
			stringBuilder.Append(" order by a.Number");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = classId;
			array[1].Value = day;
			array[2].Value = weekDay;
			array[3].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0003D850 File Offset: 0x0003BA50
		public DataSet GetFunctionRoomTimetable(int ColumnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Weekday,a.Number,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId from ecb_TimeTable a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectCode=d.SubjectCode ");
			stringBuilder.Append(" where d.StatusCode=1 and a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0003D8EC File Offset: 0x0003BAEC
		public DataSet GetClassTimetable(Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,b.ID 'ClassId',b.GradeId,c.DictText SubjectName,d.CName TName,ISNULL(e.RoomName,'') PlaceName");
			stringBuilder.Append(" FROM ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on DictTypeId=28 AND a.SubjectCode=c.DictValue");
			stringBuilder.Append(" left join aspnet_Membership d on a.TeacherId=d.UserId");
			stringBuilder.Append(" left join ecb_FunctionRoom e on a.PlaceId=e.ID ");
			stringBuilder.Append(" where a.ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = classId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0003D984 File Offset: 0x0003BB84
		public DataSet GetFunctionRoomCurrentSubject(Guid TermID, Guid PlaceId, int Weekday)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.StartTime,b.EndTime,c.TeacherNo,d.DictText,e.UserID,e.TName,f.ClassName from ");
			stringBuilder.Append(" ecb_TimeTable a left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number ");
			stringBuilder.Append(" left join JC_Subjects c on c.StatusCode=1 and c.TermID=a.TermID and c.ClassID=a.ClassId and c.SubjectCode=a.SubjectCode ");
			stringBuilder.Append(" left join Site_Dictionary d on d.DictTypeId=28 and d.DictValue=a.SubjectCode ");
			stringBuilder.Append(" left join UserInfos e on c.TeacherNo=e.UserNo ");
			stringBuilder.Append(" left join JC_ClassInfos f on a.ClassId=f.ID ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.TermID='",
				TermID,
				"' and a.PlaceId='",
				PlaceId,
				"' and a.Weekday=",
				Weekday,
				" "
			}));
			stringBuilder.Append(" order by a.Weekday,a.Number ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0003DA4C File Offset: 0x0003BC4C
		public DataSet GetPlaceTimetable(Guid placeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,b.ID 'ClassId',b.GradeId,c.DictText SubjectName,d.CName TName");
			stringBuilder.Append(" FROM ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on DictTypeId=28 AND a.SubjectCode=c.DictValue");
			stringBuilder.Append(" left join aspnet_Membership d on a.TeacherId=d.UserId");
			stringBuilder.Append(" where a.PlaceId=@PlaceId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = placeId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
