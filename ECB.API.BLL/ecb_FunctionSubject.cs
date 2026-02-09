using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200001F RID: 31
	public class ecb_FunctionSubject
	{
		// Token: 0x06000213 RID: 531 RVA: 0x000225E0 File Offset: 0x000207E0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_FunctionSubject");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00022648 File Offset: 0x00020848
		public bool Add(ecb_FunctionSubject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_FunctionSubject(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime,WeekDay,Number)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@RoomId,@ClassId,@SubjectCode,@StaTime,@EndTime,@CreateUserId,@CreateTime,@WeekDay,@Number)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@WeekDay", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RoomId;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.StaTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.CreateUserId;
			array[9].Value = model.CreateTime;
			array[10].Value = model.WeekDay;
			array[11].Value = model.Number;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00022878 File Offset: 0x00020A78
		public bool Update(ecb_FunctionSubject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_FunctionSubject set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("StaTime=@StaTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("WeekDay=@WeekDay,");
			stringBuilder.Append("Number=@Number");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekDay", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RoomId;
			array[3].Value = model.ClassId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.StaTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ID;
			array[10].Value = model.WeekDay;
			array[11].Value = model.Number;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00022B14 File Offset: 0x00020D14
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00022B94 File Offset: 0x00020D94
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00022BF0 File Offset: 0x00020DF0
		public ecb_FunctionSubject GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_FunctionSubject ecb_FunctionSubject = new ecb_FunctionSubject();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_FunctionSubject result;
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

		// Token: 0x06000219 RID: 537 RVA: 0x00022CA8 File Offset: 0x00020EA8
		public ecb_FunctionSubject DataRowToModel(DataRow row)
		{
			ecb_FunctionSubject ecb_FunctionSubject = new ecb_FunctionSubject();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_FunctionSubject.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_FunctionSubject.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_FunctionSubject.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					ecb_FunctionSubject.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_FunctionSubject.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_FunctionSubject.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["StaTime"] != null && row["StaTime"].ToString() != "")
				{
					ecb_FunctionSubject.StaTime = DateTime.Parse(row["StaTime"].ToString());
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					ecb_FunctionSubject.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_FunctionSubject.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_FunctionSubject.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["WeekDay"] != null && row["WeekDay"].ToString() != "")
				{
					ecb_FunctionSubject.WeekDay = int.Parse(row["WeekDay"].ToString());
				}
				if (row["Number"] != null && row["Number"].ToString() != "")
				{
					ecb_FunctionSubject.Number = int.Parse(row["Number"].ToString());
				}
			}
			return ecb_FunctionSubject;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00023044 File Offset: 0x00021244
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_FunctionSubject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000230AC File Offset: 0x000212AC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_FunctionSubject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00023158 File Offset: 0x00021358
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_FunctionSubject ");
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

		// Token: 0x0600021D RID: 541 RVA: 0x000231CC File Offset: 0x000213CC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_FunctionSubject T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00023290 File Offset: 0x00021490
		public DataSet functionRoomRecord(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.StaTime,b.EndTime,c.ClassName,d.DictText from ecb_FunctionRoom a left join ecb_FunctionSubject b on a.ID=b.RoomId ");
			stringBuilder.Append(" left join JC_ClassInfos c on b.ClassId=c.ID ");
			stringBuilder.Append(" left join Site_Dictionary d on d.DictTypeId=28 and b.SubjectCode=d.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by b.EndTime desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00023310 File Offset: 0x00021510
		public DataSet functionRoomRecordByClassId(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.StaTime,b.EndTime,c.ClassName,d.DictText ,case when b.StaTime>GETDATE() then 1 else 0 end as isgt ");
			stringBuilder.Append(" from ecb_FunctionRoom a left join ecb_FunctionSubject b on a.ID=b.RoomId ");
			stringBuilder.Append(" left join JC_ClassInfos c on b.ClassId=c.ID ");
			stringBuilder.Append(" left join Site_Dictionary d on d.DictTypeId=28 and b.SubjectCode=d.DictValue ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by b.StaTime desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0002339C File Offset: 0x0002159C
		public DataSet ClassInfo(string TeacherNo, int SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName,b.OrderId,c.ID as GradeId,d.DictText,e.ID as headteaId,e.ClassName as headtea,a.SubjectCode from JC_Subjects a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" left join Site_Dictionary d on d.DictTypeId=28 and a.SubjectCode=d.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos e on a.TeacherNo=e.TeacherNo ");
			stringBuilder.Append(" where a.StatusCode=1 and a.TeacherNo='" + TeacherNo + "' ");
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" order by OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00023430 File Offset: 0x00021630
		public DataSet getGradeInfo(string TeacherNo, int SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct c.ID,c.GradeName,c.GradeCode,c.OrderId from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.ColumnId=" + SchoolColumnId);
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1)  ");
			if (TeacherNo.Trim() != "")
			{
				stringBuilder.Append(" and a.TeacherNo='" + TeacherNo + "' ");
			}
			stringBuilder.Append(" order by c.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000234D0 File Offset: 0x000216D0
		public DataSet getClassInfo(string TeacherNo, int SchoolColumnId, string gradeid = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName,b.OrderId,c.OrderId as sort,c.ID as GradeId from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.ColumnId=" + SchoolColumnId);
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1)  ");
			if (TeacherNo.Trim() != "")
			{
				stringBuilder.Append(" and a.TeacherNo='" + TeacherNo + "' ");
			}
			if (gradeid.Trim() != "")
			{
				stringBuilder.Append(" and c.ID='" + gradeid + "' ");
			}
			stringBuilder.AppendLine("UNION ");
			stringBuilder.AppendLine("select a.ID,a.ClassName,a.OrderId,b.OrderId as sort, b.ID as GradeId from JC_ClassInfos a  ");
			stringBuilder.AppendLine("inner join JC_GradeInfos b on a.GradeId=b.ID and b.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"where a.TeacherNo='",
				TeacherNo,
				"'and SchoolId=",
				SchoolColumnId,
				" "
			}));
			if (gradeid.Trim() != "")
			{
				stringBuilder.Append(" and b.ID='" + gradeid + "' ");
			}
			stringBuilder.Append(" order by sort,OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0002363C File Offset: 0x0002183C
		public DataSet getHeadClassInfo(string TeacherNo, int SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName,b.OrderId,c.ID as GradeId,c.GradeName from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" where a.StatusCode=1 ");
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1)  ");
			stringBuilder.Append(" and b.TeacherNo='" + TeacherNo + "' ");
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000236B8 File Offset: 0x000218B8
		public DataSet TimeTableInfo(string RoomId, int SchoolColumnId, string TeacherId, int weekday, string StaTime, string EndTime, string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.CreateUserId,b.ClassName as activeClass,b.SubjectName as activeSubject from ( ");
			stringBuilder.Append(" select a.*,isnull(b.DictText,'') SubjectName,replace(replace(c.ClassName,'（','('),'）',')') as ClassName,e.StartTime,e.EndTime from ecb_TimeTable a  ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue  ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectCode=d.SubjectCode ");
			stringBuilder.Append(" left join JC_TimetableConfig e on a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" where d.StatusCode=1 and a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + SchoolColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and a.weekday<=",
				weekday,
				" and d.ClassID='",
				ClassId,
				"' "
			}));
			if (TeacherId.Trim() != "")
			{
				stringBuilder.Append(" and d.TeacherId = '" + TeacherId + "' ");
			}
			stringBuilder.Append(" ) a left join ( ");
			stringBuilder.Append(" select a.*,isnull(b.DictText,'') SubjectName,replace(replace(c.ClassName,'（','('),'）',')') as ClassName from ecb_FunctionSubject a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" ) b on b.RoomId='" + RoomId + "' ");
			stringBuilder.Append(" and a.Weekday=b.WeekDay and a.Number=b.Number ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" and CONVERT(varchar(100),b.StaTime, 23)>='",
				StaTime,
				"' and CONVERT(varchar(100),b.EndTime, 23)<='",
				EndTime,
				"' "
			}));
			stringBuilder.Append(" order by a.weekday,a.Number ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
