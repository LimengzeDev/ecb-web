using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000006 RID: 6
	public class aspnet_RolesAuthority
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000062E0 File Offset: 0x000044E0
		public bool Exists(Guid AppId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006350 File Offset: 0x00004550
		public bool Add(aspnet_RolesAuthority model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000642C File Offset: 0x0000462C
		public bool Update(aspnet_RolesAuthority model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000650C File Offset: 0x0000470C
		public bool Delete(Guid AppId, Guid RoleId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000657C File Offset: 0x0000477C
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_RolesAuthority  where AppId='{0}' and RoleId in ({1}) ", AppId, RoleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000065B8 File Offset: 0x000047B8
		public aspnet_RolesAuthority GetModel(Guid AppId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			new aspnet_RolesAuthority();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006660 File Offset: 0x00004860
		public aspnet_RolesAuthority DataRowToModel(DataRow row)
		{
			aspnet_RolesAuthority aspnet_RolesAuthority = new aspnet_RolesAuthority();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_RolesAuthority.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_RolesAuthority.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_RolesAuthority.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_RolesAuthority.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_RolesAuthority.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return aspnet_RolesAuthority;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000067B4 File Offset: 0x000049B4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppId,RoleId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006814 File Offset: 0x00004A14
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppId,RoleId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000068B0 File Offset: 0x00004AB0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthority ");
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

		// Token: 0x06000055 RID: 85 RVA: 0x00006910 File Offset: 0x00004B10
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
				stringBuilder.Append("order by T.RoleId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_RolesAuthority T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000069C8 File Offset: 0x00004BC8
		public string GetRoleAuthorityByUser(string AppId, string userId)
		{
			string result = "";
			string text = "";
			string strWhere = string.Format(" AppId='{0}' and RoleId in (select RoleId from aspnet_UsersInRoles where UserId='{1}')", AppId, userId);
			DataSet list = this.GetList(strWhere);
			if (list != null && list.Tables.Count > 0)
			{
				DataTable dataTable = list.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["ModuleStr"].ToString()))
					{
						text += dataRow["ModuleStr"].ToString();
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}
	}
}
