using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000020 RID: 32
	public class aspnet_UsersInRoles
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x0001FC5C File Offset: 0x0001EC5C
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001FD04 File Offset: 0x0001ED04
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Exists_byRoleName", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001FDA8 File Offset: 0x0001EDA8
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
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001FEA0 File Offset: 0x0001EEA0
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
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001FF98 File Offset: 0x0001EF98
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
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00020020 File Offset: 0x0001F020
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
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000200C4 File Offset: 0x0001F0C4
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
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Delete_byRoleName", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00020164 File Offset: 0x0001F164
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
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_GetModel", array, "ds", DbHelperSQL.CommonConnection);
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

		// Token: 0x060001BC RID: 444 RVA: 0x00020244 File Offset: 0x0001F244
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

		// Token: 0x060001BD RID: 445 RVA: 0x000203D8 File Offset: 0x0001F3D8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,RoleId,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_UsersInRoles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00020444 File Offset: 0x0001F444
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
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000204F4 File Offset: 0x0001F4F4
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
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0002057C File Offset: 0x0001F57C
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

		// Token: 0x060001C1 RID: 449 RVA: 0x0002067C File Offset: 0x0001F67C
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
