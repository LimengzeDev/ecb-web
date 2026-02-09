using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000008 RID: 8
	public class aspnet_UsersAuthority
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00007664 File Offset: 0x00005864
		public bool Exists(Guid AppId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = AppId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000076D4 File Offset: 0x000058D4
		public bool Add(aspnet_UsersAuthority model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.UserId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000077B0 File Offset: 0x000059B0
		public bool Update(aspnet_UsersAuthority model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.UserId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007890 File Offset: 0x00005A90
		public bool Delete(Guid AppId, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = AppId;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007900 File Offset: 0x00005B00
		public bool DeleteList(Guid AppId, string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_UsersAuthority where AppId='{0}'and UserId in ({1}) ", AppId, UserIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007940 File Offset: 0x00005B40
		public aspnet_UsersAuthority GetModel(Guid AppId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = AppId;
			new aspnet_UsersAuthority();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000079E8 File Offset: 0x00005BE8
		public aspnet_UsersAuthority DataRowToModel(DataRow row)
		{
			aspnet_UsersAuthority aspnet_UsersAuthority = new aspnet_UsersAuthority();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_UsersAuthority.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					aspnet_UsersAuthority.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_UsersAuthority.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_UsersAuthority.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_UsersAuthority.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return aspnet_UsersAuthority;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007B3C File Offset: 0x00005D3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppId,UserId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_UsersAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00007B9C File Offset: 0x00005D9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppId,UserId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_UsersAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00007C38 File Offset: 0x00005E38
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_UsersAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00007C98 File Offset: 0x00005E98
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_UsersAuthority T ");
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
