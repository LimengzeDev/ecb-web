using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000017 RID: 23
	public class ecb_kq_exam
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000DB54 File Offset: 0x0000BD54
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_exam");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000DBBC File Offset: 0x0000BDBC
		public bool Add(ecb_kq_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_exam(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TestId,@PlaceId,@SubjectCode,@UserId,@SignInTime,@SignOutTime,@Status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TestId;
			array[4].Value = model.PlaceId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.UserId;
			array[7].Value = model.SignInTime;
			array[8].Value = model.SignOutTime;
			array[9].Value = model.Status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		public bool Update(ecb_kq_exam model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_exam set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignInTime=@SignInTime,");
			stringBuilder.Append("SignOutTime=@SignOutTime,");
			stringBuilder.Append("Status=@Status");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TestId;
			array[3].Value = model.PlaceId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.UserId;
			array[6].Value = model.SignInTime;
			array[7].Value = model.SignOutTime;
			array[8].Value = model.Status;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_exam ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E058 File Offset: 0x0000C258
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_exam ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		public ecb_kq_exam GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status from ecb_kq_exam ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_exam ecb_kq_exam = new ecb_kq_exam();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_kq_exam result;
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

		// Token: 0x060000F5 RID: 245 RVA: 0x0000E16C File Offset: 0x0000C36C
		public ecb_kq_exam DataRowToModel(DataRow row)
		{
			ecb_kq_exam ecb_kq_exam = new ecb_kq_exam();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_kq_exam.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_kq_exam.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_kq_exam.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					ecb_kq_exam.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_kq_exam.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					ecb_kq_exam.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_kq_exam.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignInTime"] != null && row["SignInTime"].ToString() != "")
				{
					ecb_kq_exam.SignInTime = new DateTime?(DateTime.Parse(row["SignInTime"].ToString()));
				}
				if (row["SignOutTime"] != null && row["SignOutTime"].ToString() != "")
				{
					ecb_kq_exam.SignOutTime = new DateTime?(DateTime.Parse(row["SignOutTime"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					ecb_kq_exam.Status = int.Parse(row["Status"].ToString());
				}
			}
			return ecb_kq_exam;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000E474 File Offset: 0x0000C674
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000E588 File Offset: 0x0000C788
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_exam ");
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

		// Token: 0x060000F9 RID: 249 RVA: 0x0000E5FC File Offset: 0x0000C7FC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_exam T ");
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
