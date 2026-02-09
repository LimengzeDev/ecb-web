using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000049 RID: 73
	public class OAuth_UserLogon : IOAuth_UserLogon
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x00047AC4 File Offset: 0x00045CC4
		public bool Exists(int LogonID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OAuth_UserLogon");
			stringBuilder.Append(" where LogonID=@LogonID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogonID", SqlDbType.Int, 4)
			};
			array[0].Value = LogonID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00047B2C File Offset: 0x00045D2C
		public int Add(OAuth_UserLogon model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OAuth_UserLogon(");
			stringBuilder.Append("Ticket,AppKey,LogonTime,LastUpdateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Ticket,@AppKey,@LogonTime,@LastUpdateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Ticket", SqlDbType.VarChar, 20),
				new SqlParameter("@AppKey", SqlDbType.VarChar, 10),
				new SqlParameter("@LogonTime", SqlDbType.DateTime),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Ticket;
			array[1].Value = model.AppKey;
			array[2].Value = model.LogonTime;
			array[3].Value = model.LastUpdateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000414 RID: 1044 RVA: 0x00047C40 File Offset: 0x00045E40
		public bool Update(OAuth_UserLogon model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OAuth_UserLogon set ");
			stringBuilder.Append("Ticket=@Ticket,");
			stringBuilder.Append("AppKey=@AppKey,");
			stringBuilder.Append("LogonTime=@LogonTime,");
			stringBuilder.Append("LastUpdateTime=@LastUpdateTime");
			stringBuilder.Append(" where LogonID=@LogonID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Ticket", SqlDbType.VarChar, 20),
				new SqlParameter("@AppKey", SqlDbType.VarChar, 10),
				new SqlParameter("@LogonTime", SqlDbType.DateTime),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
				new SqlParameter("@LogonID", SqlDbType.Int, 4)
			};
			array[0].Value = model.Ticket;
			array[1].Value = model.AppKey;
			array[2].Value = model.LogonTime;
			array[3].Value = model.LastUpdateTime;
			array[4].Value = model.LogonID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00047D80 File Offset: 0x00045F80
		public bool Delete(int LogonID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_UserLogon ");
			stringBuilder.Append(" where LogonID=@LogonID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogonID", SqlDbType.Int, 4)
			};
			array[0].Value = LogonID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00047E00 File Offset: 0x00046000
		public bool DeleteList(string LogonIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OAuth_UserLogon ");
			stringBuilder.Append(" where LogonID in (" + LogonIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00047E5C File Offset: 0x0004605C
		public OAuth_UserLogon GetModel(int LogonID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LogonID,Ticket,AppKey,LogonTime,LastUpdateTime from OAuth_UserLogon ");
			stringBuilder.Append(" where LogonID=@LogonID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogonID", SqlDbType.Int, 4)
			};
			array[0].Value = LogonID;
			OAuth_UserLogon oauth_UserLogon = new OAuth_UserLogon();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OAuth_UserLogon result;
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

		// Token: 0x06000418 RID: 1048 RVA: 0x00047F14 File Offset: 0x00046114
		public OAuth_UserLogon DataRowToModel(DataRow row)
		{
			OAuth_UserLogon oauth_UserLogon = new OAuth_UserLogon();
			if (row != null)
			{
				if (row["LogonID"] != null && row["LogonID"].ToString() != "")
				{
					oauth_UserLogon.LogonID = int.Parse(row["LogonID"].ToString());
				}
				if (row["Ticket"] != null)
				{
					oauth_UserLogon.Ticket = row["Ticket"].ToString();
				}
				if (row["AppKey"] != null)
				{
					oauth_UserLogon.AppKey = row["AppKey"].ToString();
				}
				if (row["LogonTime"] != null && row["LogonTime"].ToString() != "")
				{
					oauth_UserLogon.LogonTime = new DateTime?(DateTime.Parse(row["LogonTime"].ToString()));
				}
				if (row["LastUpdateTime"] != null && row["LastUpdateTime"].ToString() != "")
				{
					oauth_UserLogon.LastUpdateTime = new DateTime?(DateTime.Parse(row["LastUpdateTime"].ToString()));
				}
			}
			return oauth_UserLogon;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0004808C File Offset: 0x0004628C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LogonID,Ticket,AppKey,LogonTime,LastUpdateTime ");
			stringBuilder.Append(" FROM OAuth_UserLogon ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000480F8 File Offset: 0x000462F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LogonID,Ticket,AppKey,LogonTime,LastUpdateTime ");
			stringBuilder.Append(" FROM OAuth_UserLogon ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000481A8 File Offset: 0x000463A8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OAuth_UserLogon ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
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

		// Token: 0x0600041C RID: 1052 RVA: 0x00048220 File Offset: 0x00046420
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
				stringBuilder.Append("order by T.LogonID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OAuth_UserLogon T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
