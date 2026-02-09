using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace WeiXin.BLL
{
	// Token: 0x02000003 RID: 3
	public class aspnet_RolesAuthority_m
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000030B8 File Offset: 0x000012B8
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

		// Token: 0x06000015 RID: 21 RVA: 0x00003128 File Offset: 0x00001328
		public bool Add(WeiXin.Model.aspnet_RolesAuthority_m model)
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

		// Token: 0x06000016 RID: 22 RVA: 0x00003204 File Offset: 0x00001404
		public bool Update(WeiXin.Model.aspnet_RolesAuthority_m model)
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

		// Token: 0x06000017 RID: 23 RVA: 0x00003348 File Offset: 0x00001548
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

		// Token: 0x06000018 RID: 24 RVA: 0x000033D8 File Offset: 0x000015D8
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_RolesAuthority_m  where AppId='{0}' and RoleId in ({1}) ", AppId, RoleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003414 File Offset: 0x00001614
		public WeiXin.Model.aspnet_RolesAuthority_m GetModel(Guid AppId, Guid RoleId, int ColumnId)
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
			new YunEdu.Model.aspnet_RolesAuthority_m();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_m_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000034DC File Offset: 0x000016DC
		public WeiXin.Model.aspnet_RolesAuthority_m DataRowToModel(DataRow row)
		{
			WeiXin.Model.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.Model.aspnet_RolesAuthority_m();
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

		// Token: 0x0600001B RID: 27 RVA: 0x000036DC File Offset: 0x000018DC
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

		// Token: 0x0600001C RID: 28 RVA: 0x0000373C File Offset: 0x0000193C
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

		// Token: 0x0600001D RID: 29 RVA: 0x000037D8 File Offset: 0x000019D8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthority_m ");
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

		// Token: 0x0600001E RID: 30 RVA: 0x00003838 File Offset: 0x00001A38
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

		// Token: 0x0600001F RID: 31 RVA: 0x000038F0 File Offset: 0x00001AF0
		public string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority_m a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and @ColumnPath+'|'  like ColumnPath+'|%') b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on a.AppId=c.ApplicationId and c.ApplicationId=@AppId and b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = AppId;
			array[1].Value = userId;
			array[2].Value = ColumnPath;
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

		// Token: 0x06000020 RID: 32 RVA: 0x00003A3C File Offset: 0x00001C3C
		public string GetRoleAuthorityByUser(Guid userId, string ColumnPath)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority_m a \r\n            inner join ( select * from aspnet_UsersInRoles where UserId=@UserId and (@ColumnPath+'|'  like ColumnPath+'|%' or columnid=0)) b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\n            inner join aspnet_Roles c on b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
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

		// Token: 0x06000021 RID: 33 RVA: 0x00003B68 File Offset: 0x00001D68
		public WeiXin.Model.aspnet_RolesAuthority_m GetModel(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			string sqlstring = "SELECT AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth FROM aspnet_RolesAuthority_m\r\n\t         WHERE RoleId=@RoleId and  ColumnId=@ColumnId";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
