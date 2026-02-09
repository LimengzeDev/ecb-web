using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000019 RID: 25
	public class aspnet_Paths
	{
		// Token: 0x0600014B RID: 331 RVA: 0x0001B37C File Offset: 0x0001A37C
		public bool Exists(Guid PathId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Paths_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0001B3E4 File Offset: 0x0001A3E4
		public void Add(aspnet_Paths model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Path", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredPath", SqlDbType.NVarChar, 256)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.Path;
			array[3].Value = model.LoweredPath;
			int num;
			DbHelperSQL.RunProcedure("aspnet_Paths_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0001B49C File Offset: 0x0001A49C
		public bool Update(aspnet_Paths model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Path", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredPath", SqlDbType.NVarChar, 256)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.PathId;
			array[2].Value = model.Path;
			array[3].Value = model.LoweredPath;
			DbHelperSQL.RunProcedure("aspnet_Paths_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001B570 File Offset: 0x0001A570
		public bool Delete(Guid PathId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			DbHelperSQL.RunProcedure("aspnet_Paths_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001B5D4 File Offset: 0x0001A5D4
		public bool DeleteList(string PathIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Paths ");
			stringBuilder.Append(" where PathId in (" + PathIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0001B634 File Offset: 0x0001A634
		public aspnet_Paths GetModel(Guid PathId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			aspnet_Paths aspnet_Paths = new aspnet_Paths();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Paths_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_Paths result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Paths.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PathId"].ToString() != "")
				{
					aspnet_Paths.PathId = new Guid(dataSet.Tables[0].Rows[0]["PathId"].ToString());
				}
				aspnet_Paths.Path = dataSet.Tables[0].Rows[0]["Path"].ToString();
				aspnet_Paths.LoweredPath = dataSet.Tables[0].Rows[0]["LoweredPath"].ToString();
				result = aspnet_Paths;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001B7F0 File Offset: 0x0001A7F0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,PathId,Path,LoweredPath ");
			stringBuilder.Append(" FROM aspnet_Paths ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001B85C File Offset: 0x0001A85C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplicationId,PathId,Path,LoweredPath ");
			stringBuilder.Append(" FROM aspnet_Paths ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
