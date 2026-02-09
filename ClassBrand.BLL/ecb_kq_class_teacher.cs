using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000016 RID: 22
	public class ecb_kq_class_teacher
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x0000CFE4 File Offset: 0x0000B1E4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_class_teacher");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000D04C File Offset: 0x0000B24C
		public bool Add(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_class_teacher(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@SignTime,@ClassId,@SubjectCode,@Status,@IsSubstitute,@ClassNum)");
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
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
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
			array[8].Value = model.IsSubstitute;
			array[9].Value = model.ClassNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000D22C File Offset: 0x0000B42C
		public bool Update(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_class_teacher set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignTime=@SignTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsSubstitute=@IsSubstitute,");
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
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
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
			array[7].Value = model.IsSubstitute;
			array[8].Value = model.ClassNum;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000D464 File Offset: 0x0000B664
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000D540 File Offset: 0x0000B740
		public ecb_kq_class_teacher GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_kq_class_teacher result;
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

		// Token: 0x060000E9 RID: 233 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		public ecb_kq_class_teacher DataRowToModel(DataRow row)
		{
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_kq_class_teacher.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_kq_class_teacher.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_kq_class_teacher.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_kq_class_teacher.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignTime"] != null && row["SignTime"].ToString() != "")
				{
					ecb_kq_class_teacher.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_kq_class_teacher.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_kq_class_teacher.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					ecb_kq_class_teacher.Status = int.Parse(row["Status"].ToString());
				}
				if (row["IsSubstitute"] != null && row["IsSubstitute"].ToString() != "")
				{
					ecb_kq_class_teacher.IsSubstitute = int.Parse(row["IsSubstitute"].ToString());
				}
				if (row["ClassNum"] != null && row["ClassNum"].ToString() != "")
				{
					ecb_kq_class_teacher.ClassNum = int.Parse(row["ClassNum"].ToString());
				}
			}
			return ecb_kq_class_teacher;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000D964 File Offset: 0x0000BB64
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000DA10 File Offset: 0x0000BC10
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_class_teacher ");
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

		// Token: 0x060000ED RID: 237 RVA: 0x0000DA84 File Offset: 0x0000BC84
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_class_teacher T ");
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
