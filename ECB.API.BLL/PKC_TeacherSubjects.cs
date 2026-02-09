using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200006F RID: 111
	public class PKC_TeacherSubjects
	{
		// Token: 0x06000766 RID: 1894 RVA: 0x000716E0 File Offset: 0x0006F8E0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_TeacherSubjects");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00071748 File Offset: 0x0006F948
		public bool Add(PKC_TeacherSubjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_TeacherSubjects(");
			stringBuilder.Append("ID,TeacherId,RoomId,SubjectId,SameNum,TestId,CreateTime,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@TeacherId,@RoomId,@SubjectId,@SameNum,@TestId,@CreateTime,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SameNum", SqlDbType.Int, 4),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TeacherId;
			array[2].Value = model.RoomId;
			array[3].Value = model.SubjectId;
			array[4].Value = model.SameNum;
			array[5].Value = model.TestId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x000718E4 File Offset: 0x0006FAE4
		public bool Update(PKC_TeacherSubjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_TeacherSubjects set ");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("SubjectId=@SubjectId,");
			stringBuilder.Append("SameNum=@SameNum,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SameNum", SqlDbType.Int, 4),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.TeacherId;
			array[1].Value = model.RoomId;
			array[2].Value = model.SubjectId;
			array[3].Value = model.SameNum;
			array[4].Value = model.TestId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.SchoolYear;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00071ABC File Offset: 0x0006FCBC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00071B3C File Offset: 0x0006FD3C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00071B98 File Offset: 0x0006FD98
		public PKC_TeacherSubjects GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,TeacherId,RoomId,SubjectId,SameNum,TestId,CreateTime,SchoolYear from PKC_TeacherSubjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			PKC_TeacherSubjects pkc_TeacherSubjects = new PKC_TeacherSubjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_TeacherSubjects result;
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

		// Token: 0x0600076C RID: 1900 RVA: 0x00071C50 File Offset: 0x0006FE50
		public PKC_TeacherSubjects DataRowToModel(DataRow row)
		{
			PKC_TeacherSubjects pkc_TeacherSubjects = new PKC_TeacherSubjects();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					pkc_TeacherSubjects.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					pkc_TeacherSubjects.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					pkc_TeacherSubjects.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["SubjectId"] != null && row["SubjectId"].ToString() != "")
				{
					pkc_TeacherSubjects.SubjectId = new Guid(row["SubjectId"].ToString());
				}
				if (row["SameNum"] != null && row["SameNum"].ToString() != "")
				{
					pkc_TeacherSubjects.SameNum = new int?(int.Parse(row["SameNum"].ToString()));
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_TeacherSubjects.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					pkc_TeacherSubjects.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					pkc_TeacherSubjects.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_TeacherSubjects;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00071EDC File Offset: 0x000700DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherId,RoomId,SubjectId,SameNum,TestId,CreateTime,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TeacherSubjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00071F44 File Offset: 0x00070144
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherId,RoomId,SubjectId,SameNum,TestId,CreateTime,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TeacherSubjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00071FF0 File Offset: 0x000701F0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_TeacherSubjects ");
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

		// Token: 0x06000770 RID: 1904 RVA: 0x00072064 File Offset: 0x00070264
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
			stringBuilder.Append(")AS Row, T.*  from PKC_TeacherSubjects T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00072128 File Offset: 0x00070328
		public bool DeleteAll(Guid testid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = testid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000721A8 File Offset: 0x000703A8
		public bool DeleteBySubject(Guid testid, Guid subjectid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where TestId=@TestId and SubjectId=@SubjectId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = testid;
			array[1].Value = subjectid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00072248 File Offset: 0x00070448
		public bool DeleteByTeacherId(Guid TeacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where TeacherId=@TeacherId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TeacherId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
