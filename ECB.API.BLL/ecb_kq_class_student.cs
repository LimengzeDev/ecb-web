using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000023 RID: 35
	public class ecb_kq_class_student
	{
		// Token: 0x06000253 RID: 595 RVA: 0x00025B70 File Offset: 0x00023D70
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

		// Token: 0x06000254 RID: 596 RVA: 0x00025BD8 File Offset: 0x00023DD8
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
			array[0].Value = model.Id;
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

		// Token: 0x06000255 RID: 597 RVA: 0x00025DE4 File Offset: 0x00023FE4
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

		// Token: 0x06000256 RID: 598 RVA: 0x00026050 File Offset: 0x00024250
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

		// Token: 0x06000257 RID: 599 RVA: 0x000260D0 File Offset: 0x000242D0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_student ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0002612C File Offset: 0x0002432C
		public ecb_kq_class_student GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_kq_class_student ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_class_student ecb_kq_class_student = new ecb_kq_class_student();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_kq_class_student result;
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

		// Token: 0x06000259 RID: 601 RVA: 0x000261E4 File Offset: 0x000243E4
		public ecb_kq_class_student DataRowToModel(DataRow row)
		{
			ecb_kq_class_student ecb_kq_class_student = new ecb_kq_class_student();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_kq_class_student.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_kq_class_student.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_kq_class_student.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_kq_class_student.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignTime"] != null && row["SignTime"].ToString() != "")
				{
					ecb_kq_class_student.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_kq_class_student.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_kq_class_student.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					ecb_kq_class_student.Status = int.Parse(row["Status"].ToString());
				}
				if (row["ClassNum"] != null && row["ClassNum"].ToString() != "")
				{
					ecb_kq_class_student.ClassNum = int.Parse(row["ClassNum"].ToString());
				}
				if (row["Photo"] != null && row["Photo"].ToString() != "")
				{
					ecb_kq_class_student.Photo = row["Photo"].ToString();
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_kq_class_student.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_kq_class_student;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00026530 File Offset: 0x00024730
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00026598 File Offset: 0x00024798
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00026644 File Offset: 0x00024844
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_class_student ");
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

		// Token: 0x0600025D RID: 605 RVA: 0x000266B8 File Offset: 0x000248B8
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_class_student T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002677C File Offset: 0x0002497C
		public DataSet Getusercount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(Status) as count,Status  ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000267F0 File Offset: 0x000249F0
		public DataSet GetDetail(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.SignTime,c.CName,s.DictText,(select datepart(weekday, a.SignTime)) as week,a.ClassNum,c.Photo,a.Status");
			stringBuilder.Append(" FROM ecb_kq_class_student a LEFT JOIN JC_ClassInfos b ON a.ClassId = b.ID LEFT JOIN aspnet_Membership c ON a.UserId = c.UserId LEFT JOIN Site_Dictionary s ON a.SubjectCode = s.DictValue AND s.DictTypeId = 28");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order BY Status");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00026864 File Offset: 0x00024A64
		public DataSet GetStudentList(Guid classId, int classNum, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.SignTime,c.CName,s.DictText,(select datepart(weekday, a.SignTime)) as week,a.ClassNum,c.Photo,a.Status");
			stringBuilder.Append(" FROM (select *, row_number() over(partition by UserId order by SignTime) as rn FROM");
			stringBuilder.Append(" ecb_kq_class_student where ClassId=@ClassId and ClassNum=@ClassNum and DATEDIFF(day,SignTime,@Date)=0) a");
			stringBuilder.Append(" LEFT JOIN JC_ClassInfos b ON a.ClassId = b.ID LEFT JOIN aspnet_Membership c ON a.UserId = c.UserId LEFT JOIN Site_Dictionary s ON a.SubjectCode = s.DictValue AND s.DictTypeId = 28 where a.rn = 1 order by a.SignTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@Date", SqlDbType.DateTime)
			};
			array[0].Value = classId;
			array[1].Value = classNum;
			array[2].Value = date;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00026920 File Offset: 0x00024B20
		public DataSet GetLackStudentList(Guid classId, int classNum, DateTime start, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName,b.UserId,b.Photo from JC_StudentInfos a left join aspnet_Membership b on a.ID=b.UserId ");
			stringBuilder.Append("where a.ClassId=@ClassId ");
			stringBuilder.Append("and ID not in (select UserId from  ecb_kq_class_student where ClassID=@ClassId and ClassNum=@ClassNum and DATEDIFF(day,SignTime,@StartTime)=0) ");
			stringBuilder.Append("and ID not in (select UserID from JC_Leaves a where a.ClassID=@ClassId AND a.UserTypeCode=4 AND ((@StartTime>a.BeginTime and @StartTime<a.EndTime) or (@EndTime>a.BeginTime and @EndTime<a.EndTime)) AND IsPass=1) ");
			stringBuilder.Append("order by b.CName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = classId;
			array[1].Value = classNum;
			array[2].Value = start;
			array[3].Value = end;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00026A04 File Offset: 0x00024C04
		public DataSet GetkqStudentList(Guid classId, int classNum, DateTime date, int columnId, int weekday)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select CName,Photo,UserId,Status from ( select a.ClassNum Number,b.CName,b.Photo,case when ISNULL(m.IsPass,0)<>0 then 4 else ISNULL(a.Status,3) end Status,b.UserId,");
			stringBuilder.Append(" cast(convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime) StartTime");
			stringBuilder.Append(" from ecb_kq_class_student a left join aspnet_Membership b on a.UserId=b.UserId ");
			stringBuilder.Append(" left join JC_TimetableConfig c on c.TermID=(select Id from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1)  and c.Number=a.ClassNum and c.Weekday=@Weekday");
			stringBuilder.Append(" left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId and");
			stringBuilder.Append(" m.BeginTime<=cast(convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append(" and m.EndTime>=cast( convert(nvarchar(20),@date,23)+ ' ' + convert(nvarchar(100), c.EndTime, 114) as datetime) and m.IsPass=1");
			stringBuilder.Append(" where DATEDIFF(day,SignTime,@date)=0 and a.ClassId=@ClassId) a where GETDATE()>( case Number when 1 then DATEADD(HOUR,-1,StartTime) else DATEADD(MINUTE,-(select top 1 StartPoint from ecb_config where ColumnId=@ColumnId),StartTime) end) and Number=@ClassNum ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@date", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Weekday", SqlDbType.Int, 4)
			};
			array[0].Value = classId;
			array[1].Value = classNum;
			array[2].Value = date;
			array[3].Value = columnId;
			array[4].Value = weekday;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00026B2C File Offset: 0x00024D2C
		public DataSet Getclass(int ColoumnId, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM JC_ClassInfos ");
			stringBuilder.Append("WHERE SchoolId =@ColoumnId AND TeacherNo =@TeacherNo AND SchoolYear IN (SELECT SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1 AND SchoolColumnId =@ColoumnId)");
			stringBuilder.Append(" ORDER BY OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColoumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = ColoumnId;
			array[1].Value = TeacherNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00026BBC File Offset: 0x00024DBC
		public DataSet GetDay(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT CONVERT(varchar(10),SignTime,120) as day from ecb_kq_class_student");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00026C18 File Offset: 0x00024E18
		public DataSet GetStudentKQList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.ClassName,c.DictText,CONVERT(varchar(10),SignTime,120) as day from ecb_kq_class_student a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassId=b.ID ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by a.SignTime,a.Status desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00026C98 File Offset: 0x00024E98
		public DataSet GetCurrentList(Guid ClassId, DateTime dtime)
		{
			string text = string.Format("SELECT TOP 20 a.*,b.CName,c.DictText FROM (SELECT ClassId,ClassNum,UserId,SignTime,Status,SubjectCode FROM ecb_kq_class_student  \r\n            where (ClassId='{0}' or PlaceId='{0}') AND SignTime>'{1}' AND SignTime<='{2}' UNION ALL\r\n            SELECT ClassId,ClassNum,UserId,SignTime,Status,SubjectCode FROM ecb_kq_class_teacher where (ClassId='{0}' or PlaceId='{0}') AND SignTime>'{1}' AND SignTime<='{2}')a LEFT JOIN\r\n            aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.Site_Dictionary c ON a.SubjectCode=c.DictValue AND DictTypeId=28  order by SignTime desc", ClassId, dtime.Date, DateTime.Now.AddMinutes(1.0));
			return DbHelperSQL.Query(text.ToString(), null);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00026CF0 File Offset: 0x00024EF0
		public DataSet GetStudentPersonalAttendClassForDay(int columnId, Guid userId, DateTime day)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = day;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Day", array, null);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00026D74 File Offset: 0x00024F74
		public DataSet GetStudentPersonalAttendClassForWeek(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Week", array, null);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00026E18 File Offset: 0x00025018
		public DataSet GetStudentPersonalAttendClassForDays(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Days", array, null);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00026EBC File Offset: 0x000250BC
		public DataSet GetStudentPersonalAttendClassSubjectNormalStat(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_NormalStat", array, null);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00026F7C File Offset: 0x0002517C
		public DataSet GetStudentPersonalAttendClassSubjectNormalList(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_NormalList", array, null);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0002703C File Offset: 0x0002523C
		public DataSet GetStudentPersonalAttendClassSubjectLackStat(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_LackStat", array, null);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000270FC File Offset: 0x000252FC
		public DataSet GetStudentPersonalAttendClassSubjectLackList(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_LackList", array, null);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000271BC File Offset: 0x000253BC
		public DataSet GetStudentPersonalAttendClassSubjectLateStat(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_LateStat", array, null);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0002727C File Offset: 0x0002547C
		public DataSet GetStudentPersonalAttendClassSubjectLateList(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_LateList", array, null);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0002733C File Offset: 0x0002553C
		public DataSet StudentSubmitAttendance(int columnId, Guid userId, Guid PlaceId, string Photo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@columnId", SqlDbType.Int),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 500)
			};
			array[0].Value = userId;
			array[1].Value = PlaceId;
			array[2].Value = columnId;
			array[3].Value = Photo;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentClassAttendance", array, null);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000273E0 File Offset: 0x000255E0
		public DataSet GetStudentPersonalAttendClassSubjectLeaveList(int columnId, Guid userId, int classNum, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.DateTime),
				new SqlParameter("@LastDay", SqlDbType.DateTime),
				new SqlParameter("@ClassNum", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			array[4].Value = classNum;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_Subject_LeaveList", array, null);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000274A0 File Offset: 0x000256A0
		public DataSet GetStudentPersonalAttendClassLackList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_LackList", array, null);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00027544 File Offset: 0x00025744
		public DataSet GetStudentPersonalAttendClassLateList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_LateList", array, null);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000275E8 File Offset: 0x000257E8
		public DataSet GetStudentPersonalAttendClassLeaveList(int columnId, Guid userId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FirstDay", SqlDbType.DateTime),
				new SqlParameter("@LastDay", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = begin;
			array[3].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentPersonalAttendClass_LeaveList", array, null);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00027688 File Offset: 0x00025888
		public DataSet GetStudentAttendClassForDay(int columnId, DateTime day, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_ForDay", array, null);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0002770C File Offset: 0x0002590C
		public DataSet GetStudentAttendClassForDayLackList(int columnId, int num, DateTime day, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = num;
			array[3].Value = pageSize;
			array[4].Value = pageIndex;
			array[5].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Lack_list_day", array, null);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000277E8 File Offset: 0x000259E8
		public DataSet GetStudentAttendClassForDayNormalList(int columnId, int num, DateTime day, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = num;
			array[3].Value = pageSize;
			array[4].Value = pageIndex;
			array[5].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Normal_list_day", array, null);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000278C4 File Offset: 0x00025AC4
		public DataSet GetStudentAttendClassForDayLateList(int columnId, int num, DateTime day, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = day;
			array[2].Value = num;
			array[3].Value = pageSize;
			array[4].Value = pageIndex;
			array[5].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Late_list_day", array, null);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x000279A0 File Offset: 0x00025BA0
		public DataSet GetStudentAttendClassForWeek(int columnId, DateTime begin, DateTime end, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_ForWeek", array, null);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00027A44 File Offset: 0x00025C44
		public DataSet GetStudentAttendClassLackList(int columnId, int num, DateTime begin, DateTime end, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = num;
			array[4].Value = pageSize;
			array[5].Value = pageIndex;
			array[6].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Lack", array, null);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00027B40 File Offset: 0x00025D40
		public DataSet GetStudentAttendClassNormalList(int columnId, int num, DateTime begin, DateTime end, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = num;
			array[4].Value = pageSize;
			array[5].Value = pageIndex;
			array[6].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Normal", array, null);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00027C3C File Offset: 0x00025E3C
		public DataSet GetStudentAttendClassLateList(int columnId, int num, DateTime begin, DateTime end, int pageSize, int pageIndex, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = num;
			array[4].Value = pageSize;
			array[5].Value = pageIndex;
			array[6].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Late", array, null);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00027D38 File Offset: 0x00025F38
		public DataSet GetStudentAttendClassLateList(int columnId, int num, DateTime begin, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select a. *,c.CName,C.Photo,d.ClassName from (select UserId,COUNT(1) Count from ecb_kq_class_student where Status=2 and ClassNum=@num");
			stringBuilder.Append(" and ColumnId=@ColumnId and SignTime between @FirstDay and @LastDay group by UserId)");
			stringBuilder.Append(" a left join JC_StudentInfos b on a.UserId=b.ID left join aspnet_Membership c on a.UserId=c.UserId  left join JC_ClassInfos d on b.ClassID=d.ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = num;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00027E04 File Offset: 0x00026004
		public DataSet GetStudentAttendClassList(int columnId, int num, DateTime begin, DateTime end, Guid userId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@FirstDay", SqlDbType.Date),
				new SqlParameter("@LastDay", SqlDbType.Date),
				new SqlParameter("@num", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = num;
			array[4].Value = userId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendClass_Lack_list", array, null);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00027EC4 File Offset: 0x000260C4
		public DataSet GetStudentAttendInClassLackList(int columnId, DateTime begin, DateTime end)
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
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClass_Lack", array, null);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00027F44 File Offset: 0x00026144
		public DataSet getCountyAttend(string ColumnID, DateTime staTime, DateTime endTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  set datefirst 1  ");
			stringBuilder.Append("  DECLARE  @all INT");
			stringBuilder.Append("  DECLARE  @normal INT");
			stringBuilder.Append("  DECLARE  @lack INT");
			stringBuilder.Append("  DECLARE  @leave INT");
			stringBuilder.Append("  DECLARE  @late INT");
			stringBuilder.Append("  DECLARE  @week INT");
			stringBuilder.Append(" select @week = datepart(weekday, '" + DateTime.Now.ToString("yyyy-MM-dd 0:0:0") + "')");
			stringBuilder.Append(string.Concat(new string[]
			{
				" if (select count(1) from ecb_Event where RecordId = (select TOP 1 ID from ecb_Record where TermId = (select TOP 1 ID from JC_TermInfos where IsCurrentTerm = 1 and SchoolColumnId =  '",
				ColumnID,
				"')) AND StaDate = '",
				DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
				"' and EndDate is not null and Type = 2 )> 0"
			}));
			stringBuilder.Append(" begin ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" select @week = datepart(weekday, EndDate) from ecb_Event where RecordId = (select TOP 1 ID from ecb_Record where TermId = (select TOP 1 ID from JC_TermInfos where IsCurrentTerm = 1 and SchoolColumnId ='",
				ColumnID,
				"')) AND StaDate = '",
				DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
				"' and EndDate is not null and Type = 2 "
			}));
			stringBuilder.Append(" end ");
			stringBuilder.Append("  SELECT @all= COUNT(1)  FROM dbo.JC_StudentInfos WHERE ColumnID= '" + ColumnID + "'  ");
			stringBuilder.Append("  SELECT @late=COUNT(1)  FROM (  SELECT UserId FROM ecb_kq_class_student a   ");
			stringBuilder.Append("  LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.JC_TimetableConfig c ON (SELECT TOP 1 TermID FROM dbo.JC_GradeInfos WHERE ID=b.GradeId)=c.TermID AND  Weekday=@week  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  WHERE a.ColumnID= '",
				ColumnID,
				"'   AND SignTime<='",
				DateTime.Now,
				"' AND SignTime>='",
				DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
				"'"
			}));
			stringBuilder.Append("  group by UserId,b.GradeId,CONVERT(varchar(100), SignTime, 111)   ");
			stringBuilder.Append("  having min(CONVERT(varchar(100), SignTime, 114))>min(CONVERT(varchar(100), c.StartTime, 114))   ");
			stringBuilder.Append("  ) tt  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  SELECT @leave=COUNT(1) FROM dbo.JC_Leaves WHERE SchoolColumnID  = '",
				ColumnID,
				"' AND UserTypeCode=4 AND  IsPass=1 AND BeginTime<='",
				DateTime.Now,
				"' AND EndTime>='",
				DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
				"' "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"  SELECT @lack=COUNT(1) FROM dbo.JC_StudentInfos WHERE ID NOT IN (SELECT UserId FROM ecb_kq_class_student WHERE ColumnID= '",
				ColumnID,
				"' and Status <>3 AND SignTime<='",
				DateTime.Now,
				"' AND SignTime>='",
				DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
				"') AND ColumnID= '",
				ColumnID,
				"' "
			}));
			stringBuilder.Append("   SET @lack=@lack-@leave  ");
			stringBuilder.Append("  SET @normal=@all-@lack-@leave-@late  ");
			stringBuilder.Append("  SELECT SUM([ALL])[ALL],SUM(Late)Late,SUM(Leave)Leave,SUM(Lack)Lack,SUM(Normal)Normal FROM (  ");
			stringBuilder.Append("  SELECT @all [ALL],@late Late,@leave Leave,@lack Lack,@normal Normal ");
			stringBuilder.Append("  UNION  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  select  sum(_count) [ALL],SUM(case when InClassStatus=2 then _count else 0 end) Late,SUM(case when InClassStatus=3 then _count else 0 end) Leave,SUM(case when InClassStatus=4 then _count else 0 end) Lack,SUM(case when InClassStatus=1 then _count else 0 end) Normal from ( SELECT ClassID ,InClassStatus,COUNT(1) _count FROM  ecb_studentclass_history  WHERE ColumnId='",
				ColumnID,
				"' AND  RecordDate >='",
				staTime,
				"' AND RecordDate<='",
				endTime,
				"'   group by ClassID ,InClassStatus ) tt group by ClassID"
			}));
			stringBuilder.Append("  ) CountyAttend  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000282AC File Offset: 0x000264AC
		public DataSet getGradeAttend(DateTime staTime, DateTime endTime, Guid GradeId, Guid termId, int week, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  declare @endTime DATETIME ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), GETDATE(), 23) ");
			stringBuilder.Append("  SET @endTime= CONVERT(varchar(100), DATEADD(DAY,1,GETDATE()), 23) ");
			stringBuilder.Append("  select COUNT(1) _count, * from ( ");
			stringBuilder.Append("  select  ClassID,case when isLeave=Number then 3 when InClassStatus=3 then 1 when InClassStatus=2 then 2 when InClassStatus=1 then 4 end InClassStatus ");
			stringBuilder.Append("  from ( ");
			stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave,MAX(d.Number) Number,isnull(AttendanceStatus,3) InClassStatus,a.ColumnID,a.ColumnPath,a.ClassID ");
			stringBuilder.Append("  FROM JC_StudentInfos a ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and  e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.GradeID='" + GradeId + "'  and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID,a.ColumnID,a.ColumnPath,a.ClassID,b.AttendanceStatus");
			stringBuilder.Append("  ) tt ");
			stringBuilder.Append("  group by InClassStatus,ClassID,isLeave,Number,ID ");
			stringBuilder.Append("  )zz  ");
			stringBuilder.Append("  group by InClassStatus,ClassID ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"   select  sum(_count) [ALL],SUM(case when InClassStatus=2 then _count else 0 end) Late,SUM(case when InClassStatus=3 then _count else 0 end) Leave,SUM(case when InClassStatus=4 then _count else 0 end) Lack,SUM(case when InClassStatus=1 then _count else 0 end) Normal,ClassID from ( SELECT ClassID, InClassStatus, COUNT(1) _count FROM  ecb_studentclass_history  WHERE ClassID in (select  ID from JC_ClassInfos where GradeId='",
				GradeId,
				"') AND  RecordDate >='",
				staTime,
				"' AND RecordDate<='",
				endTime,
				"'  group by ClassID ,InClassStatus ) tt group by ClassID "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000284A8 File Offset: 0x000266A8
		public DataSet getClassAttend_ToDay(DateTime date, Guid ClassId, Guid termId, int week, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append(" SET @staTime = CONVERT(varchar(100), '" + date.ToString("yyyy-MM-dd") + "', 23)");
			stringBuilder.Append("   select COUNT(1) _count, *from(");
			stringBuilder.Append("   select ID, ClassID,case when isLeave = Number then 3 when InClassStatus = 3 then 1 when InClassStatus = 2 then 2 when InClassStatus = 1 then 4 end InClassStatus, StudentName");
			stringBuilder.Append("  from(");
			stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave, MAX(d.Number) Number, isnull(AttendanceStatus,3) InClassStatus, a.ColumnID, a.ColumnPath, a.ClassID, StudentName");
			stringBuilder.Append("  FROM JC_StudentInfos a");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and  e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.ClassID = '" + ClassId + "' and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID, a.ColumnID, a.ColumnPath, a.ClassID, StudentName,b.AttendanceStatus");
			stringBuilder.Append("  ) tt");
			stringBuilder.Append("  group by InClassStatus, ClassID, isLeave, Number, ID, StudentName");
			stringBuilder.Append("  )zz");
			stringBuilder.Append("  group by InClassStatus, ClassID, ID, StudentName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00028650 File Offset: 0x00026850
		public DataSet getSchoolAttend_ToDay(DateTime date, int columnId, int LeaveTypeCode, Guid termId, int week, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100),'" + date.ToString("yyyy-MM-dd") + "', 23) ");
			stringBuilder.Append("  select COUNT(1) _count, * from ( ");
			stringBuilder.Append("  select ID,ClassID,ClassName,case when isLeave=Number then 3 when InClassStatus=3 then 1 when InClassStatus=2 then 2 when InClassStatus=1 then 4 end InClassStatus ");
			stringBuilder.Append("  from ( ");
			stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave,MAX(d.Number) Number,isnull(AttendanceStatus,3) InClassStatus,a.ColumnID,a.ColumnPath,a.ClassID,ClassName ");
			stringBuilder.Append("  FROM JC_StudentInfos a ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId=a.ID and IsPass=1 and  e.BeginTime<=cast( @staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime>=cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime) ");
			if (LeaveTypeCode != 0)
			{
				stringBuilder.Append("  AND  LeaveTypeCode='" + LeaveTypeCode + "'");
			}
			stringBuilder.Append("  left join JC_ClassInfos _class on a.ClassId=_class.ID ");
			stringBuilder.Append("  where  a.ColumnId='" + columnId + "'  and d.StudentId is not null ");
			stringBuilder.Append("  group by a.ID,a.ColumnID,a.ColumnPath,a.ClassID,ClassName,b.AttendanceStatus ");
			stringBuilder.Append("  ) tt ");
			stringBuilder.Append("  group by InClassStatus,ClassID,isLeave,Number,ID,ClassName ");
			stringBuilder.Append("  )zz  ");
			stringBuilder.Append("  group by InClassStatus,ClassID,ID,ClassName ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002882C File Offset: 0x00026A2C
		public DataSet getClassAttendStudentList(int schoolId, int week, int number, Guid classId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id,b.CName,b.Photo,a.Status,a.StartTime from (");
			stringBuilder.Append(" (select case when ISNULL(m.IsPass,0)<>0  then 4 else ISNULL(a.Status,3) end Status,a.UserId,a.Id,cast(c.StartTime as time) StartTime from ecb_kq_class_student a ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID=(select Id from JC_TermInfos where SchoolColumnId=",
				schoolId,
				" and IsCurrentTerm=1) and c.Weekday=",
				week,
				" and c.Number=",
				number
			}));
			stringBuilder.Append(" left join JC_Leaves m on a.ColumnId=m.SchoolColumnID and m.UserID=a.UserId and m.IsPass=1 and");
			stringBuilder.Append(" m.BeginTime<=cast(convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(8),cast(c.StartTime as time), 114) as datetime)and m.EndTime>=cast(convert(nvarchar(20),a.SignTime,23)+ ' ' + convert(nvarchar(8),cast(c.EndTime as time), 114) as datetime) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where DATEDIFF(day,SignTime,'",
				date,
				"')=0  and ClassNum=",
				number,
				" and a.ClassId='",
				classId,
				"') a"
			}));
			stringBuilder.Append(" left join aspnet_Membership b on a.UserId=b.UserId ) where Status!=4 order by Status desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00028924 File Offset: 0x00026B24
		public DataSet getInClassAttend(DateTime date, Guid ClassId, Guid termId, int week, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" declare @staTime DATETIME ");
			stringBuilder.Append(" SET @staTime= CONVERT(varchar(100),'" + date.ToString("yyyy-MM-dd") + "', 23)");
			stringBuilder.Append(" select ID, StudentName,case when isLeave = Number then 1 else 0 end leave,  InClassStatus as attendStatus,Photo");
			stringBuilder.Append(" from (");
			stringBuilder.Append(" SELECT a.ID, COUNT(e.ID) isLeave,MAX(d.Number) Number,isnull(AttendanceStatus,3) InClassStatus, a.ColumnID, a.ColumnPath, a.StudentName, mem.Photo");
			stringBuilder.Append(" FROM JC_StudentInfos a");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append(" left join JC_Leaves e on e.UserId=a.ID and IsPass=1 and  e.BeginTime<=cast( @staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime>=cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append(" left  join aspnet_Membership mem on a.ID=mem.UserId  ");
			stringBuilder.Append(" where  a.ClassID='" + ClassId + "' and d.StudentId is not null");
			stringBuilder.Append(" group by a.ID,a.ColumnID,a.ColumnPath,a.StudentName,mem.Photo,b.AttendanceStatus");
			stringBuilder.Append(" ) tt");
			stringBuilder.Append(" group by InClassStatus,StudentName,isLeave,Number,ID,Photo");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00028AB4 File Offset: 0x00026CB4
		public DataSet GetStudentAttendInClassStat(int columnId, DateTime begin, DateTime end, Guid classId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BeginDate", SqlDbType.Date),
				new SqlParameter("@EndDate", SqlDbType.Date),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = classId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClass", array, null);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00028B58 File Offset: 0x00026D58
		public DataSet GetStudentAttendInClassByGradeStat(int columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BeginDate", SqlDbType.Date),
				new SqlParameter("@EndDate", SqlDbType.Date)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClassByGrade", array, null);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00028BD8 File Offset: 0x00026DD8
		public DataSet GetStudentAttendInClassByClassStat(int columnId, DateTime begin, DateTime end, Guid gradeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BeginDate", SqlDbType.Date),
				new SqlParameter("@EndDate", SqlDbType.Date),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = gradeId;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClassByClass", array, null);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00028C7C File Offset: 0x00026E7C
		public DataSet GetStudentAttendInClassDayList(int columnId, Guid classId, int status, DateTime date, int pageSize, int pageIndex, out int recordCount)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@Date", SqlDbType.Date),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@Status", SqlDbType.Int),
				new SqlParameter("@RecordCount", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			array[2].Value = classId;
			array[3].Value = pageSize;
			array[4].Value = pageIndex;
			array[5].Value = status;
			array[6].Direction = ParameterDirection.Output;
			DataSet result = DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClass_DayList", array, null);
			int.TryParse(array[6].Value.ToString(), out recordCount);
			return result;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00028D88 File Offset: 0x00026F88
		public DataSet GetStudentAttendInClassDaysList(int columnId, Guid classId, int status, DateTime begin, DateTime end, int pageSize, int pageIndex, out int recordCount)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BeginDate", SqlDbType.Date),
				new SqlParameter("@EndDate", SqlDbType.Date),
				new SqlParameter("@classId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@Status", SqlDbType.Int),
				new SqlParameter("@RecordCount", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = classId;
			array[4].Value = pageSize;
			array[5].Value = pageIndex;
			array[6].Value = status;
			array[7].Direction = ParameterDirection.Output;
			DataSet result = DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClass_DaysList", array, null);
			int.TryParse(array[7].Value.ToString(), out recordCount);
			return result;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00028EB4 File Offset: 0x000270B4
		public DataSet GetStudentAttendInClassDetailList(int columnId, Guid userId, int status, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BeginDate", SqlDbType.Date),
				new SqlParameter("@EndDate", SqlDbType.Date),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Status", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			array[3].Value = userId;
			array[4].Value = status;
			return DbHelperSQL.RunProcedureReturnMoreDateTable("UP_StudentAttendInClass_DetailList", array, null);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00028F74 File Offset: 0x00027174
		public DataSet getInSchoolKqClass(DateTime staTime, DateTime endTime, Guid ClassId, Guid termId, int week, string StuWorkTime, bool isNow)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  declare @endTime DATETIME ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), GETDATE(), 23) ");
			stringBuilder.Append("  SET @endTime= CONVERT(varchar(100), DATEADD(DAY,1,GETDATE()), 23) ");
			stringBuilder.Append("   select  *,CAST(@staTime as date) RecordDate from (  ");
			stringBuilder.Append("   select  case when isLeave=Number then 3 when InClassStatus=3 then 1 when InClassStatus=2 then 2 when InClassStatus=1 then 4 end AttendanceStatus ,StudentName ");
			stringBuilder.Append("  from ( ");
			stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave,MAX(d.Number) Number,isnull(AttendanceStatus,3) InClassStatus,a.ColumnID,a.ColumnPath,a.StudentName ");
			stringBuilder.Append("  FROM JC_StudentInfos a ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and  e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.ClassID='" + ClassId + "'  and  a.ID is not null ");
			stringBuilder.Append("  group by a.ID,a.ColumnID,a.ColumnPath,b.AttendanceStatus,StudentName");
			stringBuilder.Append("  ) tt ");
			stringBuilder.Append("  group by InClassStatus,isLeave,Number,ID,StudentName ");
			stringBuilder.Append("  )zz  ");
			stringBuilder.Append("  group by AttendanceStatus ,StudentName ");
			if (isNow)
			{
				stringBuilder.Append(" union");
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				" select a.InClassStatus as AttendanceStatus,StudentName,RecordDate from ecb_studentclass_history a left join JC_StudentInfos b on a.StudentId=b.ID where a.ClassId='",
				ClassId,
				"' AND  RecordDate >='",
				staTime,
				"' AND RecordDate<='",
				endTime,
				"' and b.ID is not null"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00029188 File Offset: 0x00027388
		public DataSet getInClassAttendByStu(DateTime date, Guid UserId, Guid termId, int week, string StuWorkTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  declare @staTime DATETIME  ");
			stringBuilder.Append("  declare @endTime DATETIME ");
			stringBuilder.Append("  SET @staTime= CONVERT(varchar(100), GETDATE(), 23) ");
			stringBuilder.Append("  SET @endTime= CONVERT(varchar(100), DATEADD(DAY,1,GETDATE()), 23) ");
			stringBuilder.Append("   select  *,CAST(@staTime as date) RecordDate from (  ");
			stringBuilder.Append("   select  case when isLeave=Number then 3 when InClassStatus=3 then 1 when InClassStatus=2 then 2 when InClassStatus=1 then 4 end AttendanceStatus ,StudentName,SignTime ");
			stringBuilder.Append("  from ( ");
			stringBuilder.Append("  SELECT a.ID, COUNT(e.ID) isLeave,MAX(d.Number) Number,isnull(AttendanceStatus,3) InClassStatus,a.ColumnID,a.ColumnPath,a.StudentName,SignTime ");
			stringBuilder.Append("  FROM JC_StudentInfos a ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" left join  (SELECT UserId,case when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) >= CAST('",
				StuWorkTime,
				"' as time) then 2 when CAST(DATEADD(MI,-1,MIN(SignTime)) as time) < CAST('",
				StuWorkTime,
				"' as time) then 1 end as AttendanceStatus,MIN(SignTime) AS SignTime  FROM dbo.ecb_kq_class_student WHERE datediff(day, SignTime, @staTime) = 0 and Status<>3 GROUP BY UserId ) b on a.ID = b.UserId  "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join  (select TermID,StudentId,Weekday,Number from ecb_TimeTable_stu where TermID='",
				termId,
				"' and Weekday='",
				week,
				"' ) d on  d.StudentId=a.ID"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" left join JC_TimetableConfig c on c.TermID='",
				termId,
				"' and c.Weekday='",
				week,
				"' and d.Number=c.Number"
			}));
			stringBuilder.Append("  left join JC_Leaves e on e.UserId = a.ID and IsPass = 1 and  e.BeginTime <= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)  AND e.EndTime >= cast(@staTime + convert(nvarchar(100), c.StartTime, 114) as datetime)");
			stringBuilder.Append("  where  a.ID='" + UserId + "' ");
			stringBuilder.Append("  group by a.ID,a.ColumnID,a.ColumnPath,b.AttendanceStatus,StudentName,SignTime");
			stringBuilder.Append("  ) tt ");
			stringBuilder.Append("  group by InClassStatus,isLeave,Number,ID,StudentName,SignTime ");
			stringBuilder.Append("  )zz  ");
			stringBuilder.Append("  group by AttendanceStatus ,StudentName,SignTime ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
