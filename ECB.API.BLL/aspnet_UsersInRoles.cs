using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000008 RID: 8
	public class aspnet_UsersInRoles
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000CEB4 File Offset: 0x0000B0B4
		public bool Exists(Guid UserId, Guid RoleId, int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			array[2].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000CF58 File Offset: 0x0000B158
		public bool Exists(Guid UserId, string RoleName, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = RoleName;
			array[2].Value = ColumnId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Exists_byRoleName", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		public bool Add(aspnet_UsersInRoles model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ColumnID;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ColumnDepth;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000D0EC File Offset: 0x0000B2EC
		public bool Update(aspnet_UsersInRoles model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ColumnID;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ColumnDepth;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		public bool Delete(Guid RoleId, int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnID;
			string sqlstring = "delete from aspnet_UsersInRoles where RoleId=@RoleId and ColumnID=@ColumnId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000D264 File Offset: 0x0000B464
		public bool Delete(Guid UserId, Guid RoleId, int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			array[2].Value = ColumnID;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000D304 File Offset: 0x0000B504
		public bool Delete(Guid UserId, string RoleName, int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = RoleName;
			array[2].Value = ColumnID;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Delete_byRoleName", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000D3A0 File Offset: 0x0000B5A0
		public aspnet_UsersInRoles GetModel(Guid UserId, Guid RoleId, int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			array[2].Value = ColumnID;
			aspnet_UsersInRoles aspnet_UsersInRoles = new aspnet_UsersInRoles();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_GetModel", array, "ds", null);
			aspnet_UsersInRoles result;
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

		// Token: 0x060000B8 RID: 184 RVA: 0x0000D47C File Offset: 0x0000B67C
		public aspnet_UsersInRoles DataRowToModel(DataRow row)
		{
			aspnet_UsersInRoles aspnet_UsersInRoles = new aspnet_UsersInRoles();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					aspnet_UsersInRoles.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_UsersInRoles.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					aspnet_UsersInRoles.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_UsersInRoles.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnDepth"] != null && row["ColumnDepth"].ToString() != "")
				{
					aspnet_UsersInRoles.ColumnDepth = int.Parse(row["ColumnDepth"].ToString());
				}
			}
			return aspnet_UsersInRoles;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000D610 File Offset: 0x0000B810
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,RoleId,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_UsersInRoles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000D678 File Offset: 0x0000B878
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,RoleId,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_UsersInRoles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000D724 File Offset: 0x0000B924
		public bool DeleteSchoolRoles(Guid UserId, int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserId;
			array[1].Value = ColumnID;
			string sqlstring = "delete from aspnet_UsersInRoles where UserId=@UserId and ColumnID=@ColumnId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		public bool AddUserToRole(string RoleName, int ColumnId, Guid UserId)
		{
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			DataSet list = aspnet_Roles.GetList(string.Format("RoleName='{0}' and ColumnID={1}", RoleName, ColumnId));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = list.Tables[0].Rows[0];
				if (this.Add(new aspnet_UsersInRoles
				{
					ColumnDepth = (int)dataRow["ColumnDepth"],
					ColumnID = ColumnId,
					ColumnPath = dataRow["ColumnPath"].ToString(),
					RoleId = new Guid(dataRow["RoleId"].ToString()),
					UserId = UserId
				}))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		public bool RemoveUserFromRole(string RoleName, int ColumnId, Guid UserId)
		{
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			DataSet list = aspnet_Roles.GetList(string.Format("RoleName='{0}' and ColumnID={1}", RoleName, ColumnId));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = list.Tables[0].Rows[0];
				if (this.Delete(UserId, new Guid(dataRow["RoleId"].ToString()), ColumnId))
				{
					return true;
				}
			}
			return false;
		}
	}
}
