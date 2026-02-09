using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000009 RID: 9
	public class aspnet_UsersInRoles
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00007D58 File Offset: 0x00005F58
		public bool Exists(Guid UserId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_UsersInRoles_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public bool Exists(Guid AppId, Guid UserId, string RoleName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AppId;
			array[1].Value = UserId;
			array[2].Value = RoleName;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007E54 File Offset: 0x00006054
		public void Add(aspnet_UsersInRoles model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			int num;
			DbHelperSQL.RunProcedure("aspnet_UsersInRoles_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007EC4 File Offset: 0x000060C4
		public void Add(Guid AppId, Guid UserId, string RoleName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AppId;
			array[1].Value = UserId;
			array[2].Value = RoleName;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Add", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007F48 File Offset: 0x00006148
		public bool Update(aspnet_UsersInRoles model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.RoleId;
			DbHelperSQL.RunProcedure("aspnet_UsersInRoles_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007FC4 File Offset: 0x000061C4
		public bool Delete(Guid UserId, Guid RoleId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			DbHelperSQL.RunProcedure("aspnet_UsersInRoles_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00008034 File Offset: 0x00006234
		public bool Delete(Guid AppId, Guid UserId, string RoleName)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AppId;
			array[1].Value = UserId;
			array[2].Value = RoleName;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersInRoles_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000080C4 File Offset: 0x000062C4
		public bool Delete(Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			string sqlstring = "delete from aspnet_UsersInRoles where RoleId=@RoleId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008118 File Offset: 0x00006318
		public aspnet_UsersInRoles GetModel(Guid UserId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = RoleId;
			aspnet_UsersInRoles aspnet_UsersInRoles = new aspnet_UsersInRoles();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_UsersInRoles_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					aspnet_UsersInRoles.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["RoleId"].ToString() != "")
				{
					aspnet_UsersInRoles.RoleId = new Guid(dataSet.Tables[0].Rows[0]["RoleId"].ToString());
				}
				return aspnet_UsersInRoles;
			}
			return null;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00008270 File Offset: 0x00006470
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,RoleId ");
			stringBuilder.Append(" FROM aspnet_UsersInRoles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000082D0 File Offset: 0x000064D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,RoleId ");
			stringBuilder.Append(" FROM aspnet_UsersInRoles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
