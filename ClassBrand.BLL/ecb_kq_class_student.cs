using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000015 RID: 21
	public class ecb_kq_class_student
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x0000C51C File Offset: 0x0000A71C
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000C584 File Offset: 0x0000A784
		public bool Add(ecb_kq_class_student model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_class_student(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@SignTime,@ClassId,@SubjectCode,@Status,@ClassNum)");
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
				new SqlParameter("@ClassNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.SignTime;
			array[5].Value = model.ClassId;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Status;
			array[8].Value = model.ClassNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000C740 File Offset: 0x0000A940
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
			stringBuilder.Append("ClassNum=@ClassNum");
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
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000C944 File Offset: 0x0000AB44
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

		// Token: 0x060000DB RID: 219 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_student ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000CA20 File Offset: 0x0000AC20
		public ecb_kq_class_student GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum from ecb_kq_class_student ");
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

		// Token: 0x060000DD RID: 221 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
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
			}
			return ecb_kq_class_student;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000CD8C File Offset: 0x0000AF8C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,ClassNum ");
			stringBuilder.Append(" FROM ecb_kq_class_student ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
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

		// Token: 0x060000E1 RID: 225 RVA: 0x0000CF14 File Offset: 0x0000B114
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
	}
}
