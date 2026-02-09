using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000042 RID: 66
	public class face_logs
	{
		// Token: 0x0600037E RID: 894 RVA: 0x00031AB0 File Offset: 0x0002FCB0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from face_logs");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00031B14 File Offset: 0x0002FD14
		public bool Add(face_logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into face_logs(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CreateDate,@TotalNum,@SucessNum,@FailedNum,@Comment)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CreateDate;
			array[4].Value = model.TotalNum;
			array[5].Value = model.SucessNum;
			array[6].Value = model.FailedNum;
			array[7].Value = model.Comment;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00031C98 File Offset: 0x0002FE98
		public bool Update(face_logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update face_logs set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("TotalNum=@TotalNum,");
			stringBuilder.Append("SucessNum=@SucessNum,");
			stringBuilder.Append("FailedNum=@FailedNum,");
			stringBuilder.Append("Comment=@Comment");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CreateDate;
			array[3].Value = model.TotalNum;
			array[4].Value = model.SucessNum;
			array[5].Value = model.FailedNum;
			array[6].Value = model.Comment;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00031E58 File Offset: 0x00030058
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_logs ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00031ED0 File Offset: 0x000300D0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_logs ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00031F28 File Offset: 0x00030128
		public face_logs GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment from face_logs ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			face_logs face_logs = new face_logs();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			face_logs result;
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

		// Token: 0x06000384 RID: 900 RVA: 0x00031FD8 File Offset: 0x000301D8
		public face_logs DataRowToModel(DataRow row)
		{
			face_logs face_logs = new face_logs();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					face_logs.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					face_logs.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					face_logs.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag5)
				{
					face_logs.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				bool flag6 = row["TotalNum"] != null && row["TotalNum"].ToString() != "";
				if (flag6)
				{
					face_logs.TotalNum = new int?(int.Parse(row["TotalNum"].ToString()));
				}
				bool flag7 = row["SucessNum"] != null && row["SucessNum"].ToString() != "";
				if (flag7)
				{
					face_logs.SucessNum = new int?(int.Parse(row["SucessNum"].ToString()));
				}
				bool flag8 = row["FailedNum"] != null && row["FailedNum"].ToString() != "";
				if (flag8)
				{
					face_logs.FailedNum = new int?(int.Parse(row["FailedNum"].ToString()));
				}
				bool flag9 = row["Comment"] != null;
				if (flag9)
				{
					face_logs.Comment = row["Comment"].ToString();
				}
			}
			return face_logs;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00032244 File Offset: 0x00030444
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment ");
			stringBuilder.Append(" FROM face_logs ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000322A8 File Offset: 0x000304A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment ");
			stringBuilder.Append(" FROM face_logs ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0003234C File Offset: 0x0003054C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM face_logs ");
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

		// Token: 0x06000388 RID: 904 RVA: 0x000323BC File Offset: 0x000305BC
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
			stringBuilder.Append(")AS Row, T.*  from face_logs T ");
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
