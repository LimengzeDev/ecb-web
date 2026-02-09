using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200001E RID: 30
	public class aspnet_SchemaVersions
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0001E388 File Offset: 0x0001D388
		public bool Exists(string Feature, string CompatibleSchemaVersion)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Feature", SqlDbType.NVarChar, 128),
				new SqlParameter("@CompatibleSchemaVersion", SqlDbType.NVarChar, 128)
			};
			array[0].Value = Feature;
			array[1].Value = CompatibleSchemaVersion;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_SchemaVersions_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001E40C File Offset: 0x0001D40C
		public void Add(aspnet_SchemaVersions model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Feature", SqlDbType.NVarChar, 128),
				new SqlParameter("@CompatibleSchemaVersion", SqlDbType.NVarChar, 128),
				new SqlParameter("@IsCurrentVersion", SqlDbType.Bit, 1)
			};
			array[0].Value = model.Feature;
			array[1].Value = model.CompatibleSchemaVersion;
			array[2].Value = model.IsCurrentVersion;
			int num;
			DbHelperSQL.RunProcedure("aspnet_SchemaVersions_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001E4A0 File Offset: 0x0001D4A0
		public bool Update(aspnet_SchemaVersions model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Feature", SqlDbType.NVarChar, 128),
				new SqlParameter("@CompatibleSchemaVersion", SqlDbType.NVarChar, 128),
				new SqlParameter("@IsCurrentVersion", SqlDbType.Bit, 1)
			};
			array[0].Value = model.Feature;
			array[1].Value = model.CompatibleSchemaVersion;
			array[2].Value = model.IsCurrentVersion;
			DbHelperSQL.RunProcedure("aspnet_SchemaVersions_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001E550 File Offset: 0x0001D550
		public bool Delete(string Feature, string CompatibleSchemaVersion)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Feature", SqlDbType.NVarChar, 128),
				new SqlParameter("@CompatibleSchemaVersion", SqlDbType.NVarChar, 128)
			};
			array[0].Value = Feature;
			array[1].Value = CompatibleSchemaVersion;
			DbHelperSQL.RunProcedure("aspnet_SchemaVersions_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001E5D0 File Offset: 0x0001D5D0
		public aspnet_SchemaVersions GetModel(string Feature, string CompatibleSchemaVersion)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Feature", SqlDbType.NVarChar, 128),
				new SqlParameter("@CompatibleSchemaVersion", SqlDbType.NVarChar, 128)
			};
			array[0].Value = Feature;
			array[1].Value = CompatibleSchemaVersion;
			aspnet_SchemaVersions aspnet_SchemaVersions = new aspnet_SchemaVersions();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_SchemaVersions_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_SchemaVersions result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_SchemaVersions.Feature = dataSet.Tables[0].Rows[0]["Feature"].ToString();
				aspnet_SchemaVersions.CompatibleSchemaVersion = dataSet.Tables[0].Rows[0]["CompatibleSchemaVersion"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsCurrentVersion"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCurrentVersion"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCurrentVersion"].ToString().ToLower() == "true")
					{
						aspnet_SchemaVersions.IsCurrentVersion = true;
					}
					else
					{
						aspnet_SchemaVersions.IsCurrentVersion = false;
					}
				}
				result = aspnet_SchemaVersions;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001E798 File Offset: 0x0001D798
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Feature,CompatibleSchemaVersion,IsCurrentVersion ");
			stringBuilder.Append(" FROM aspnet_SchemaVersions ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0001E804 File Offset: 0x0001D804
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Feature,CompatibleSchemaVersion,IsCurrentVersion ");
			stringBuilder.Append(" FROM aspnet_SchemaVersions ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
