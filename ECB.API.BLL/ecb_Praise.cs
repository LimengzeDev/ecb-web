using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200002D RID: 45
	public class ecb_Praise
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00031824 File Offset: 0x0002FA24
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Praise");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0003188C File Offset: 0x0002FA8C
		public bool Add(ecb_Praise model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Praise(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@TypeId,@PraiseLevel,@StudentId,@PraiseDesc,@ImgPath,@ClassId,@GradeId,@TermId,@CreateUserId,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseLevel", SqlDbType.Int, 4),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TypeId;
			array[4].Value = model.PraiseLevel;
			array[5].Value = model.StudentId;
			array[6].Value = model.PraiseDesc;
			array[7].Value = model.ImgPath;
			array[8].Value = model.ClassId;
			array[9].Value = model.GradeId;
			array[10].Value = model.TermId;
			array[11].Value = model.CreateUserId;
			array[12].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00031AE4 File Offset: 0x0002FCE4
		public bool Update(ecb_Praise model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Praise set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("PraiseLevel=@PraiseLevel,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("PraiseDesc=@PraiseDesc,");
			stringBuilder.Append("ImgPath=@ImgPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseLevel", SqlDbType.Int, 4),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TypeId;
			array[3].Value = model.PraiseLevel;
			array[4].Value = model.StudentId;
			array[5].Value = model.PraiseDesc;
			array[6].Value = model.ImgPath;
			array[7].Value = model.ClassId;
			array[8].Value = model.GradeId;
			array[9].Value = model.TermId;
			array[10].Value = model.CreateUserId;
			array[11].Value = model.CreateTime;
			array[12].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00031DB4 File Offset: 0x0002FFB4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Praise ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00031E34 File Offset: 0x00030034
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Praise ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00031E90 File Offset: 0x00030090
		public ecb_Praise GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime from ecb_Praise ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_Praise ecb_Praise = new ecb_Praise();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Praise result;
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

		// Token: 0x06000328 RID: 808 RVA: 0x00031F48 File Offset: 0x00030148
		public ecb_Praise DataRowToModel(DataRow row)
		{
			ecb_Praise ecb_Praise = new ecb_Praise();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_Praise.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_Praise.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Praise.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					ecb_Praise.TypeId = new Guid(row["TypeId"].ToString());
				}
				if (row["PraiseLevel"] != null && row["PraiseLevel"].ToString() != "")
				{
					ecb_Praise.PraiseLevel = int.Parse(row["PraiseLevel"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					ecb_Praise.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["PraiseDesc"] != null)
				{
					ecb_Praise.PraiseDesc = row["PraiseDesc"].ToString();
				}
				if (row["ImgPath"] != null)
				{
					ecb_Praise.ImgPath = row["ImgPath"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_Praise.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_Praise.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					ecb_Praise.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_Praise.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_Praise.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Praise;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00032310 File Offset: 0x00030510
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_Praise ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00032378 File Offset: 0x00030578
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_Praise ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00032424 File Offset: 0x00030624
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Praise ");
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

		// Token: 0x0600032C RID: 812 RVA: 0x00032498 File Offset: 0x00030698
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Praise T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0003255C File Offset: 0x0003075C
		public DataSet GetStudentList(string StuName, string GradeId, string ClassId, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from JC_StudentInfos ");
			stringBuilder.Append(" where ClassID in( ");
			stringBuilder.Append(" select distinct b.ID from JC_Subjects a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.ColumnId=" + columnId);
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + columnId + " and IsCurrentTerm=1)) ");
			stringBuilder.Append(" and StudentName like '%" + StuName + "%' ");
			if (GradeId.Trim() != "" && GradeId.Trim() != "0")
			{
				stringBuilder.Append(" and GradeID='" + GradeId + "' ");
			}
			if (ClassId.Trim() != "" && ClassId.Trim() != "0")
			{
				stringBuilder.Append(" and ClassID='" + ClassId + "' ");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00032674 File Offset: 0x00030874
		public DataTable GetPraiseStudent(string where, int Top)
		{
			DataTable result;
			if (Top != 0)
			{
				string sqlstring = string.Concat(new object[]
				{
					"SELECT Top ",
					Top,
					" a.studentid,a.Num,b.CName,b.Photo,c.ClassName FROM (SELECT studentid,ClassId,COUNT(*) Num\r\n            FROM [ecb_Praise] WHERE ",
					where,
					" GROUP BY studentid,ClassId )a LEFT JOIN aspnet_Membership b ON a.studentid=b.UserId LEFT JOIN JC_ClassInfos c ON a.ClassId=c.ID  ORDER BY a.Num desc"
				});
				result = DbHelperSQL.Query(sqlstring, null).Tables[0];
			}
			else
			{
				string sqlstring = "SELECT a.studentid,a.Num,b.CName,b.Photo,c.ClassName FROM (SELECT studentid,ClassId,COUNT(*) Num\r\n            FROM [ecb_Praise] WHERE " + where + " GROUP BY studentid,ClassId )a LEFT JOIN aspnet_Membership b ON a.studentid=b.UserId LEFT JOIN JC_ClassInfos c ON a.ClassId=c.ID   ORDER BY a.Num desc";
				result = DbHelperSQL.Query(sqlstring, null).Tables[0];
			}
			return result;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000326FC File Offset: 0x000308FC
		public DataSet GetHistoryDescList(int ColumnId, string CreateUserId, string TypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 10 PraiseDesc,COUNT(1) as num from ecb_Praise ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  where ColumnId=",
				ColumnId,
				" and CreateUserId='",
				CreateUserId,
				"' and PraiseDesc<>'' "
			}));
			Guid guid;
			if (Guid.TryParse(TypeId, out guid))
			{
				stringBuilder.Append(" and TypeId='" + TypeId + "'");
			}
			stringBuilder.Append(" group by PraiseDesc order by num desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0003279C File Offset: 0x0003099C
		public DataSet GetPraiseByStudent(int ColumnId, string StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.CreateTime,a.PraiseDesc,b.Name,c.CName from ecb_Praise a ");
			stringBuilder.Append(" left join Ecb_PraiseType b on a.TypeId=b.ID ");
			stringBuilder.Append(" left join aspnet_Membership c on a.CreateUserId=c.UserId ");
			stringBuilder.Append(" where TermId=(select ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=" + ColumnId + ") ");
			stringBuilder.Append(" and a.StudentId='" + StudentId + "' order by a.CreateTime desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00032818 File Offset: 0x00030A18
		public DataSet GetPraiseByPage(string strWhere, string orderby, int startIndex, int endIndex)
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
			stringBuilder.Append(")AS Row, T.*  from (select a.*,b.Name,c.TName,d.ClassName from ecb_Praise a left join Ecb_PraiseType b on a.TypeId=b.ID ");
			stringBuilder.Append(" left join UserInfos c on a.CreateUserId=c.UserID left join JC_ClassInfos d on a.ClassId=d.ID ) T  ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000328E8 File Offset: 0x00030AE8
		public DataSet GetPraiseStatisticsList(string startDate, string endDate, string ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct c.ID,c.GradeName as Name,c.OrderId, ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" (select COUNT(DISTINCT StudentId) from ecb_Praise z where z.GradeId=c.ID and CONVERT(char(10),CreateTime,120)>='",
				startDate,
				"' and CONVERT(char(10),CreateTime,120)<='",
				endDate,
				"') as stuNum, "
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" (select COUNT(DISTINCT ID) from ecb_Praise z where z.GradeId=c.ID and CONVERT(char(10),CreateTime,120)>='",
				startDate,
				"' and CONVERT(char(10),CreateTime,120)<='",
				endDate,
				"') as PraiseNum, "
			}));
			stringBuilder.Append(" (select COUNT(DISTINCT ID) from JC_StudentInfos z where z.GradeId=c.ID) as PraisePer ");
			stringBuilder.Append(" from JC_Subjects a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassID=b.ID ");
			stringBuilder.Append(" left join JC_GradeInfos c on a.GradeID=c.ID ");
			stringBuilder.Append(" where a.StatusCode=1 and a.ColumnId=" + ColumnId);
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" order by c.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000329E8 File Offset: 0x00030BE8
		public DataSet GetPraiseStatisticsList(string startDate, string endDate, string ColumnId, string GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName as Name,b.OrderId, ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" (select COUNT(DISTINCT StudentId) from ecb_Praise z where z.ClassId=b.ID and CONVERT(char(10),CreateTime,120)>='",
				startDate,
				"' and CONVERT(char(10),CreateTime,120)<='",
				endDate,
				"') as stuNum, "
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" (select COUNT(DISTINCT ID) from ecb_Praise z where z.ClassId=b.ID and CONVERT(char(10),CreateTime,120)>='",
				startDate,
				"' and CONVERT(char(10),CreateTime,120)<='",
				endDate,
				"') as PraiseNum, "
			}));
			stringBuilder.Append(" (select COUNT(DISTINCT ID) from JC_StudentInfos z where z.ClassId=b.ID) as PraisePer ");
			stringBuilder.Append(" from JC_Subjects a ");
			stringBuilder.Append(" left join JC_ClassInfos b on a.ClassID=b.ID ");
			stringBuilder.Append(" left join JC_GradeInfos c on a.GradeID=c.ID and c.ID='" + GradeId + "' ");
			stringBuilder.Append(" where a.StatusCode=1 and a.ColumnId=" + ColumnId);
			stringBuilder.Append(" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1) ");
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00032AF4 File Offset: 0x00030CF4
		public DataSet GetPraiseByID(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Name,c.TName,d.ClassName from ecb_Praise a left join Ecb_PraiseType b on a.TypeId=b.ID ");
			stringBuilder.Append(" left join UserInfos c on a.CreateUserId=c.UserID left join JC_ClassInfos d on a.ClassId=d.ID ");
			stringBuilder.Append(" where a.ID ='" + Id + "' order by a.CreateTime desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00032B4C File Offset: 0x00030D4C
		public bool UpdateList(string userId, string StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set isRead = 1,read_time = GETDATE() ");
			stringBuilder.Append(" where userId='" + userId + "' and msgId in( ");
			stringBuilder.Append(" select a.id from xy_app_msg a ");
			stringBuilder.Append(" inner join ecb_Praise b on a.businessId=b.ID ");
			stringBuilder.Append(" and StudentId='" + StudentId + "' ");
			stringBuilder.Append(" inner join xy_app_msg_receive c on a.id=c.msgId and isRead=0 ");
			stringBuilder.Append(" where a.cateId='07') ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
