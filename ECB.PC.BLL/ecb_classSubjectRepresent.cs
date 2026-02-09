using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000F RID: 15
	public class ecb_classSubjectRepresent
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000C828 File Offset: 0x0000AA28
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classSubjectRepresent");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public bool Add(ecb_classSubjectRepresent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_classSubjectRepresent(");
			stringBuilder.Append("ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SubjectCode,@ClassId,@StudentId,@CreatDate,@CreatUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SubjectCode;
			array[2].Value = model.ClassId;
			array[3].Value = model.StudentId;
			array[4].Value = model.CreatDate;
			array[5].Value = model.CreatUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000CA14 File Offset: 0x0000AC14
		public bool Update(ecb_classSubjectRepresent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_classSubjectRepresent set ");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CreatDate=@CreatDate,");
			stringBuilder.Append("CreatUserId=@CreatUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SubjectCode;
			array[1].Value = model.ClassId;
			array[2].Value = model.StudentId;
			array[3].Value = model.CreatDate;
			array[4].Value = model.CreatUserId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000CC50 File Offset: 0x0000AE50
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		public ecb_classSubjectRepresent GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_classSubjectRepresent ecb_classSubjectRepresent = new ecb_classSubjectRepresent();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_classSubjectRepresent result;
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

		// Token: 0x060000BB RID: 187 RVA: 0x0000CD58 File Offset: 0x0000AF58
		public ecb_classSubjectRepresent DataRowToModel(DataRow row)
		{
			ecb_classSubjectRepresent ecb_classSubjectRepresent = new ecb_classSubjectRepresent();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_classSubjectRepresent.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["SubjectCode"] != null;
				if (flag3)
				{
					ecb_classSubjectRepresent.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag4 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag4)
				{
					ecb_classSubjectRepresent.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag5 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag5)
				{
					ecb_classSubjectRepresent.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag6 = row["CreatDate"] != null && row["CreatDate"].ToString() != "";
				if (flag6)
				{
					ecb_classSubjectRepresent.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				bool flag7 = row["CreatUserId"] != null && row["CreatUserId"].ToString() != "";
				if (flag7)
				{
					ecb_classSubjectRepresent.CreatUserId = new Guid(row["CreatUserId"].ToString());
				}
				bool flag8 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag8)
				{
					ecb_classSubjectRepresent.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag9 = row["ColumnPath"] != null;
				if (flag9)
				{
					ecb_classSubjectRepresent.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_classSubjectRepresent;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_classSubjectRepresent ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D018 File Offset: 0x0000B218
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SubjectCode,ClassId,StudentId,CreatDate,CreatUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_classSubjectRepresent ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_classSubjectRepresent ");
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

		// Token: 0x060000BF RID: 191 RVA: 0x0000D12C File Offset: 0x0000B32C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_classSubjectRepresent T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		public DataSet GetList(string fileName, string tabName, string strWhere, string orderName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append("  FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = orderName.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" ORDER BY  " + orderName);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000D294 File Offset: 0x0000B494
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,StudentName ");
			stringBuilder.Append(" FROM dbo.ecb_classSubjectRepresent a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public bool Delete(Guid ClassId, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classSubjectRepresent ");
			stringBuilder.Append(" where ClassId=@ClassId AND SubjectCode=@SubjectCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = ClassId;
			array[1].Value = SubjectCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
