using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200001A RID: 26
	public class aspnet_PersonalizationAllUsers
	{
		// Token: 0x06000154 RID: 340 RVA: 0x0001B918 File Offset: 0x0001A918
		public bool Exists(Guid PathId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_PersonalizationAllUsers_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001B980 File Offset: 0x0001A980
		public void Add(aspnet_PersonalizationAllUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSettings", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.PageSettings;
			array[2].Value = model.LastUpdatedDate;
			int num;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationAllUsers_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001BA10 File Offset: 0x0001AA10
		public bool Update(aspnet_PersonalizationAllUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PageSettings", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = model.PathId;
			array[1].Value = model.PageSettings;
			array[2].Value = model.LastUpdatedDate;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationAllUsers_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001BAB8 File Offset: 0x0001AAB8
		public bool Delete(Guid PathId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			DbHelperSQL.RunProcedure("aspnet_PersonalizationAllUsers_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001BB1C File Offset: 0x0001AB1C
		public bool DeleteList(string PathIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_PersonalizationAllUsers ");
			stringBuilder.Append(" where PathId in (" + PathIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001BB7C File Offset: 0x0001AB7C
		public aspnet_PersonalizationAllUsers GetModel(Guid PathId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PathId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PathId;
			aspnet_PersonalizationAllUsers aspnet_PersonalizationAllUsers = new aspnet_PersonalizationAllUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_PersonalizationAllUsers_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_PersonalizationAllUsers result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["PathId"].ToString() != "")
				{
					aspnet_PersonalizationAllUsers.PathId = new Guid(dataSet.Tables[0].Rows[0]["PathId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PageSettings"].ToString() != "")
				{
					aspnet_PersonalizationAllUsers.PageSettings = (byte[])dataSet.Tables[0].Rows[0]["PageSettings"];
				}
				if (dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString() != "")
				{
					aspnet_PersonalizationAllUsers.LastUpdatedDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString());
				}
				result = aspnet_PersonalizationAllUsers;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001BD44 File Offset: 0x0001AD44
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select PathId,PageSettings,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_PersonalizationAllUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001BDB0 File Offset: 0x0001ADB0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" PathId,PageSettings,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_PersonalizationAllUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
