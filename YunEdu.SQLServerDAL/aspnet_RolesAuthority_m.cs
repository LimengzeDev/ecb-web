using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000005 RID: 5
	public class aspnet_RolesAuthority_m : Iaspnet_RolesAuthority_m
	{
		// Token: 0x0600003D RID: 61 RVA: 0x000061FC File Offset: 0x000043FC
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00006284 File Offset: 0x00004484
		public bool Add(aspnet_RolesAuthority_m model)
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
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00006378 File Offset: 0x00004578
		public bool Update(aspnet_RolesAuthority_m model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnDepth;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000064D8 File Offset: 0x000046D8
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000657C File Offset: 0x0000477C
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_RolesAuthority_m  where AppId='{0}' and RoleId in ({1}) ", AppId, RoleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000065C8 File Offset: 0x000047C8
		public aspnet_RolesAuthority_m GetModel(Guid AppId, Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new aspnet_RolesAuthority_m();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_RolesAuthority_m result;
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

		// Token: 0x06000043 RID: 67 RVA: 0x000066A8 File Offset: 0x000048A8
		public aspnet_RolesAuthority_m DataRowToModel(DataRow row)
		{
			aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new aspnet_RolesAuthority_m();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_RolesAuthority_m.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_RolesAuthority_m.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_RolesAuthority_m.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_RolesAuthority_m.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_RolesAuthority_m.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					aspnet_RolesAuthority_m.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_RolesAuthority_m.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnDepth"] != null && row["ColumnDepth"].ToString() != "")
				{
					aspnet_RolesAuthority_m.ColumnDepth = int.Parse(row["ColumnDepth"].ToString());
				}
			}
			return aspnet_RolesAuthority_m;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000690C File Offset: 0x00004B0C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00006978 File Offset: 0x00004B78
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006A28 File Offset: 0x00004C28
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthority_m ");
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

		// Token: 0x06000047 RID: 71 RVA: 0x00006AA0 File Offset: 0x00004CA0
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
			stringBuilder.Append(")AS Row, T.*  from aspnet_RolesAuthority_m T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006B68 File Offset: 0x00004D68
		public string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority_m a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and (@ColumnPath+'|'  like ColumnPath+'|%' or columnid=0)) b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = userId;
			array[1].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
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
