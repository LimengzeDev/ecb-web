using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000052 RID: 82
	public class PKC_TeacherSubjects : IPKC_TeacherSubjects
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x0004F62C File Offset: 0x0004D82C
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

		// Token: 0x06000488 RID: 1160 RVA: 0x0004F694 File Offset: 0x0004D894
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

		// Token: 0x06000489 RID: 1161 RVA: 0x0004F830 File Offset: 0x0004DA30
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

		// Token: 0x0600048A RID: 1162 RVA: 0x0004FA08 File Offset: 0x0004DC08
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

		// Token: 0x0600048B RID: 1163 RVA: 0x0004FA88 File Offset: 0x0004DC88
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TeacherSubjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0004FAE4 File Offset: 0x0004DCE4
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

		// Token: 0x0600048D RID: 1165 RVA: 0x0004FB9C File Offset: 0x0004DD9C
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

		// Token: 0x0600048E RID: 1166 RVA: 0x0004FE28 File Offset: 0x0004E028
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

		// Token: 0x0600048F RID: 1167 RVA: 0x0004FE90 File Offset: 0x0004E090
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

		// Token: 0x06000490 RID: 1168 RVA: 0x0004FF3C File Offset: 0x0004E13C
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

		// Token: 0x06000491 RID: 1169 RVA: 0x0004FFB0 File Offset: 0x0004E1B0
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

		// Token: 0x06000492 RID: 1170 RVA: 0x00050074 File Offset: 0x0004E274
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

		// Token: 0x06000493 RID: 1171 RVA: 0x000500F4 File Offset: 0x0004E2F4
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

		// Token: 0x06000494 RID: 1172 RVA: 0x00050194 File Offset: 0x0004E394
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
