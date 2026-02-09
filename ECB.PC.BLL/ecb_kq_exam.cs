using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200003F RID: 63
	public class ecb_kq_exam
	{
		// Token: 0x06000359 RID: 857 RVA: 0x0002FD8C File Offset: 0x0002DF8C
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

		// Token: 0x0600035A RID: 858 RVA: 0x0002FDF0 File Offset: 0x0002DFF0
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

		// Token: 0x0600035B RID: 859 RVA: 0x0002FFC4 File Offset: 0x0002E1C4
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

		// Token: 0x0600035C RID: 860 RVA: 0x000301EC File Offset: 0x0002E3EC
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

		// Token: 0x0600035D RID: 861 RVA: 0x00030264 File Offset: 0x0002E464
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_exam ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000302BC File Offset: 0x0002E4BC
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_kq_exam result;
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

		// Token: 0x0600035F RID: 863 RVA: 0x0003036C File Offset: 0x0002E56C
		public ecb_kq_exam DataRowToModel(DataRow row)
		{
			ecb_kq_exam ecb_kq_exam = new ecb_kq_exam();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_kq_exam.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_kq_exam.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_kq_exam.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TestId"] != null && row["TestId"].ToString() != "";
				if (flag5)
				{
					ecb_kq_exam.TestId = new Guid(row["TestId"].ToString());
				}
				bool flag6 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag6)
				{
					ecb_kq_exam.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				bool flag7 = row["SubjectCode"] != null;
				if (flag7)
				{
					ecb_kq_exam.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag8 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag8)
				{
					ecb_kq_exam.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag9 = row["SignInTime"] != null && row["SignInTime"].ToString() != "";
				if (flag9)
				{
					ecb_kq_exam.SignInTime = new DateTime?(DateTime.Parse(row["SignInTime"].ToString()));
				}
				bool flag10 = row["SignOutTime"] != null && row["SignOutTime"].ToString() != "";
				if (flag10)
				{
					ecb_kq_exam.SignOutTime = new DateTime?(DateTime.Parse(row["SignOutTime"].ToString()));
				}
				bool flag11 = row["Status"] != null && row["Status"].ToString() != "";
				if (flag11)
				{
					ecb_kq_exam.Status = int.Parse(row["Status"].ToString());
				}
			}
			return ecb_kq_exam;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00030664 File Offset: 0x0002E864
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000306C8 File Offset: 0x0002E8C8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TestId,PlaceId,SubjectCode,UserId,SignInTime,SignOutTime,Status ");
			stringBuilder.Append(" FROM ecb_kq_exam ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0003076C File Offset: 0x0002E96C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_exam ");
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

		// Token: 0x06000363 RID: 867 RVA: 0x000307DC File Offset: 0x0002E9DC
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_exam T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
