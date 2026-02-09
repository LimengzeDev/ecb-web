using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200003C RID: 60
	public class ecb_TimeTable_stu
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0003DAE4 File Offset: 0x0003BCE4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_TimeTable_stu");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0003DB4C File Offset: 0x0003BD4C
		public bool Add(ecb_TimeTable_stu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_TimeTable_stu(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermID,@StudentId,@ClassId,@ClassTypeCode,@SubjectNo,@SubjectType,@TeacherId,@Weekday,@Number,@LastEditTime,@PlaceId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectType", SqlDbType.Int, 4),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermID;
			array[4].Value = model.StudentId;
			array[5].Value = model.ClassId;
			array[6].Value = model.ClassTypeCode;
			array[7].Value = model.SubjectNo;
			array[8].Value = model.SubjectType;
			array[9].Value = model.TeacherId;
			array[10].Value = model.Weekday;
			array[11].Value = model.Number;
			array[12].Value = model.LastEditTime;
			array[13].Value = model.PlaceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0003DDC8 File Offset: 0x0003BFC8
		public bool Update(ecb_TimeTable_stu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_TimeTable_stu set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ClassTypeCode=@ClassTypeCode,");
			stringBuilder.Append("SubjectNo=@SubjectNo,");
			stringBuilder.Append("SubjectType=@SubjectType,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("PlaceId=@PlaceId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassTypeCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SubjectType", SqlDbType.Int, 4),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermID;
			array[3].Value = model.StudentId;
			array[4].Value = model.ClassId;
			array[5].Value = model.ClassTypeCode;
			array[6].Value = model.SubjectNo;
			array[7].Value = model.SubjectType;
			array[8].Value = model.TeacherId;
			array[9].Value = model.Weekday;
			array[10].Value = model.Number;
			array[11].Value = model.LastEditTime;
			array[12].Value = model.PlaceId;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0003E0C8 File Offset: 0x0003C2C8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0003E148 File Offset: 0x0003C348
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0003E1A4 File Offset: 0x0003C3A4
		public ecb_TimeTable_stu GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime,PlaceId from ecb_TimeTable_stu ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_TimeTable_stu ecb_TimeTable_stu = new ecb_TimeTable_stu();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_TimeTable_stu result;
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

		// Token: 0x06000415 RID: 1045 RVA: 0x0003E25C File Offset: 0x0003C45C
		public ecb_TimeTable_stu DataRowToModel(DataRow row)
		{
			ecb_TimeTable_stu ecb_TimeTable_stu = new ecb_TimeTable_stu();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_TimeTable_stu.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_TimeTable_stu.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_TimeTable_stu.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					ecb_TimeTable_stu.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					ecb_TimeTable_stu.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_TimeTable_stu.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ClassTypeCode"] != null)
				{
					ecb_TimeTable_stu.ClassTypeCode = row["ClassTypeCode"].ToString();
				}
				if (row["SubjectNo"] != null)
				{
					ecb_TimeTable_stu.SubjectNo = row["SubjectNo"].ToString();
				}
				if (row["SubjectType"] != null && row["SubjectType"].ToString() != "")
				{
					ecb_TimeTable_stu.SubjectType = new int?(int.Parse(row["SubjectType"].ToString()));
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					ecb_TimeTable_stu.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["Weekday"] != null && row["Weekday"].ToString() != "")
				{
					ecb_TimeTable_stu.Weekday = new int?(int.Parse(row["Weekday"].ToString()));
				}
				if (row["Number"] != null && row["Number"].ToString() != "")
				{
					ecb_TimeTable_stu.Number = new int?(int.Parse(row["Number"].ToString()));
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					ecb_TimeTable_stu.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_TimeTable_stu.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_TimeTable_stu;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0003E68C File Offset: 0x0003C88C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime,PlaceId ");
			stringBuilder.Append(" FROM ecb_TimeTable_stu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0003E6F4 File Offset: 0x0003C8F4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermID,StudentId,ClassId,ClassTypeCode,SubjectNo,SubjectType,TeacherId,Weekday,Number,LastEditTime,PlaceId ");
			stringBuilder.Append(" FROM ecb_TimeTable_stu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0003E7A0 File Offset: 0x0003C9A0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_TimeTable_stu ");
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

		// Token: 0x06000419 RID: 1049 RVA: 0x0003E814 File Offset: 0x0003CA14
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
			stringBuilder.Append(")AS Row, T.*  from ecb_TimeTable_stu T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0003E8D8 File Offset: 0x0003CAD8
		public DataTable GetMaxNumberTimeTableConfig(Guid tableId, Guid termId, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT a.Number,b.StartTime,b.EndTime FROM ecb_TimeTable_stu a LEFT JOIN JC_TimetableConfig b ON a.TermID = b.TermID AND a.Weekday = b.Weekday AND a.Number = b.Number  WHERE(a.StudentId = '{0}' OR PlaceId = '{0}')  AND b.TermID = '{1}' ", tableId, termId);
			if (!string.IsNullOrEmpty(where))
			{
				stringBuilder.Append(" AND " + where);
			}
			stringBuilder.Append("  GROUP BY a.Number,b.StartTime,b.EndTime ORDER BY  a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0003E94C File Offset: 0x0003CB4C
		public DataTable GetStudentTimetable(int ColumnId, string UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Number Class,a.Weekday,isnull(b.DictText,'') SubjectName,c.ClassName,c.ID as classId,e.StartTime UpTime,e.EndTime DnTime ");
			stringBuilder.Append("  from ecb_TimeTable_stu a");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectNo=b.DictValue ");
			stringBuilder.Append(" left join JC_ClassInfos c on a.ClassId=c.ID ");
			stringBuilder.Append(" left join JC_Subjects d on a.ClassId=d.ClassID and a.SubjectNo=d.SubjectCode ");
			stringBuilder.Append(" LEFT JOIN JC_TimetableConfig e ON a.TermID=e.TermID and a.Weekday=e.Weekday and a.Number=e.Number ");
			stringBuilder.Append(" where d.StatusCode=1 and a.TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" and a.weekday<=7 and a.StudentId='" + UserId + "' AND StartTime IS NOT NULL ORDER BY a.Weekday, a.Number");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0003E9F8 File Offset: 0x0003CBF8
		public DataTable GetTimeTableByWeek(Guid placeId, Guid termId, int week)
		{
			string text = string.Format("SELECT SubjectNo,a.Weekday,a.Number,b.StartTime,b.EndTime,ClassId\r\n              FROM ecb_TimeTable_stu a LEFT JOIN JC_TimetableConfig b ON a.TermID=b.TermID AND a.Weekday=b.Weekday AND a.Number=b.Number\r\n            WHERE a.PlaceId='{0}'  AND b.TermID='{1}' AND b.Weekday={2} \r\n           group by SubjectNo,a.Weekday,a.Number,b.StartTime,b.EndTime,ClassId ORDER BY a.Weekday, a.Number", placeId, termId, week);
			return DbHelperSQL.Query(text.ToString(), null).Tables[0];
		}
	}
}
