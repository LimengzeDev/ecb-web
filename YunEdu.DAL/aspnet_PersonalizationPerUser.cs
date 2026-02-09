using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200001B RID: 27
	public class aspnet_PersonalizationPerUser
	{
		// Token: 0x0600015D RID: 349 RVA: 0x0001BE6C File Offset: 0x0001AE6C
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_PersonalizationPerUser_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001BED4 File Offset: 0x0001AED4
		public void Add(aspnet_PersonalizationPerUser model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSettings", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.PageSettings;
			array[4].Value = model.LastUpdatedDate;
			int num;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationPerUser_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001BFAC File Offset: 0x0001AFAC
		public bool Update(aspnet_PersonalizationPerUser model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSettings", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.PathId;
			array[2].Value = model.UserId;
			array[3].Value = model.PageSettings;
			array[4].Value = model.LastUpdatedDate;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationPerUser_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001C0A0 File Offset: 0x0001B0A0
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationPerUser_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001C104 File Offset: 0x0001B104
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_PersonalizationPerUser ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001C164 File Offset: 0x0001B164
		public aspnet_PersonalizationPerUser GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			aspnet_PersonalizationPerUser aspnet_PersonalizationPerUser = new aspnet_PersonalizationPerUser();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_PersonalizationPerUser_GetModel", array, "ds", null);
			aspnet_PersonalizationPerUser result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["Id"].ToString() != "")
				{
					aspnet_PersonalizationPerUser.Id = new Guid(dataSet.Tables[0].Rows[0]["Id"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PathId"].ToString() != "")
				{
					aspnet_PersonalizationPerUser.PathId = new Guid(dataSet.Tables[0].Rows[0]["PathId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					aspnet_PersonalizationPerUser.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PageSettings"].ToString() != "")
				{
					aspnet_PersonalizationPerUser.PageSettings = (byte[])dataSet.Tables[0].Rows[0]["PageSettings"];
				}
				if (dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString() != "")
				{
					aspnet_PersonalizationPerUser.LastUpdatedDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString());
				}
				result = aspnet_PersonalizationPerUser;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001C404 File Offset: 0x0001B404
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,PathId,UserId,PageSettings,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_PersonalizationPerUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0001C470 File Offset: 0x0001B470
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,PathId,UserId,PageSettings,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_PersonalizationPerUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
