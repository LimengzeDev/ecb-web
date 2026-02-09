using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000003 RID: 3
	public class shrz_duty_users
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002124 File Offset: 0x00000324
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from shrz_duty_users");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000218C File Offset: 0x0000038C
		public bool Add(shrz_duty_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into shrz_duty_users(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeCode,UserId,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeCode,@UserId,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeCode;
			array[4].Value = model.UserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022FC File Offset: 0x000004FC
		public bool Update(shrz_duty_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update shrz_duty_users set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeCode=@GradeCode,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeCode;
			array[3].Value = model.UserId;
			array[4].Value = model.CreateTime;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000249C File Offset: 0x0000069C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_duty_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000251C File Offset: 0x0000071C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_duty_users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002578 File Offset: 0x00000778
		public shrz_duty_users GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeCode,UserId,CreateTime,CreateUserId from shrz_duty_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			shrz_duty_users shrz_duty_users = new shrz_duty_users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			shrz_duty_users result;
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002630 File Offset: 0x00000830
		public shrz_duty_users DataRowToModel(DataRow row)
		{
			shrz_duty_users shrz_duty_users = new shrz_duty_users();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					shrz_duty_users.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					shrz_duty_users.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					shrz_duty_users.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeCode"] != null)
				{
					shrz_duty_users.GradeCode = row["GradeCode"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					shrz_duty_users.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					shrz_duty_users.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					shrz_duty_users.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return shrz_duty_users;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002848 File Offset: 0x00000A48
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM shrz_duty_users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000028B0 File Offset: 0x00000AB0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM shrz_duty_users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000295C File Offset: 0x00000B5C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM shrz_duty_users ");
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

		// Token: 0x0600000E RID: 14 RVA: 0x000029D0 File Offset: 0x00000BD0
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
			stringBuilder.Append(")AS Row, T.*  from shrz_duty_users T ");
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
