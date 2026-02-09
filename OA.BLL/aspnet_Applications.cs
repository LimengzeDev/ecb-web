using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000002 RID: 2
	public class aspnet_Applications
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool Exists(Guid ApplicationId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Applications_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A8 File Offset: 0x000002A8
		public bool Exists(string ApplicationName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			stringBuilder.Append("select count(0) FROM aspnet_Applications where ApplicationName=@ApplicationName");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002100 File Offset: 0x00000300
		public bool Add(aspnet_Applications model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ApplicationName;
			array[1].Value = model.LoweredApplicationName;
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.Description;
			array[4].Value = model.SortId;
			DbHelperSQL.RunProcedure("aspnet_Applications_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021E0 File Offset: 0x000003E0
		public bool Update(aspnet_Applications model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ApplicationName;
			array[1].Value = model.LoweredApplicationName;
			array[2].Value = model.ApplicationId;
			array[3].Value = model.Description;
			array[4].Value = model.SortId;
			DbHelperSQL.RunProcedure("aspnet_Applications_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022C0 File Offset: 0x000004C0
		public bool Delete(Guid ApplicationId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			DbHelperSQL.RunProcedure("aspnet_Applications_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002314 File Offset: 0x00000514
		public bool DeleteList(string ApplicationIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Applications ");
			stringBuilder.Append(" where ApplicationId in (" + ApplicationIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002364 File Offset: 0x00000564
		public aspnet_Applications GetModel(Guid ApplicationId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Applications_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_Applications.ApplicationName = dataSet.Tables[0].Rows[0]["ApplicationName"].ToString();
				aspnet_Applications.LoweredApplicationName = dataSet.Tables[0].Rows[0]["LoweredApplicationName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Applications.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				aspnet_Applications.Description = dataSet.Tables[0].Rows[0]["Description"].ToString();
				if (dataSet.Tables[0].Rows[0]["SortId"] != null && dataSet.Tables[0].Rows[0]["SortId"].ToString() != "")
				{
					aspnet_Applications.SortId = int.Parse(dataSet.Tables[0].Rows[0]["SortId"].ToString());
				}
				return aspnet_Applications;
			}
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002544 File Offset: 0x00000744
		public aspnet_Applications GetModel(string ApplicationName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			string sqlstring = "select SortId, ApplicationName, LoweredApplicationName, ApplicationId, Description from aspnet_Applications where ApplicationName=@ApplicationName";
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_Applications.ApplicationName = dataSet.Tables[0].Rows[0]["ApplicationName"].ToString();
				aspnet_Applications.LoweredApplicationName = dataSet.Tables[0].Rows[0]["LoweredApplicationName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Applications.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				aspnet_Applications.Description = dataSet.Tables[0].Rows[0]["Description"].ToString();
				if (dataSet.Tables[0].Rows[0]["SortId"] != null && dataSet.Tables[0].Rows[0]["SortId"].ToString() != "")
				{
					aspnet_Applications.SortId = int.Parse(dataSet.Tables[0].Rows[0]["SortId"].ToString());
				}
				return aspnet_Applications;
			}
			return null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002720 File Offset: 0x00000920
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SortId,ApplicationName,LoweredApplicationName,ApplicationId,Description ");
			stringBuilder.Append(" FROM aspnet_Applications ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortid  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000278C File Offset: 0x0000098C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SortId,ApplicationName,LoweredApplicationName,ApplicationId,Description ");
			stringBuilder.Append(" FROM aspnet_Applications ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002828 File Offset: 0x00000A28
		public Guid GetApplicationId()
		{
			Guid applicationId;
			try
			{
				string text = "cache_aspnet_Applications";
				aspnet_Applications aspnet_Applications = DataCache.Get<aspnet_Applications>(text);
				if (aspnet_Applications == null)
				{
					string applicationName = ConfigurationManager.AppSettings["ApplicationName"];
					aspnet_Applications = this.GetModel(applicationName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				applicationId = aspnet_Applications.ApplicationId;
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return applicationId;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002898 File Offset: 0x00000A98
		public string GetApplicationName()
		{
			string result;
			try
			{
				result = ConfigurationManager.AppSettings["ApplicationName"];
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000028E0 File Offset: 0x00000AE0
		public List<aspnet_Applications> DataTableToList(DataTable dt)
		{
			List<aspnet_Applications> list = new List<aspnet_Applications>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Applications aspnet_Applications = new aspnet_Applications();
					aspnet_Applications.ApplicationName = dt.Rows[i]["ApplicationName"].ToString();
					aspnet_Applications.LoweredApplicationName = dt.Rows[i]["LoweredApplicationName"].ToString();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Applications.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					aspnet_Applications.Description = dt.Rows[i]["Description"].ToString();
					list.Add(aspnet_Applications);
				}
			}
			return list;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000029D8 File Offset: 0x00000BD8
		public Guid GetApplicationId(string appName)
		{
			Guid applicationId;
			try
			{
				string text = "cache_aspnet_Applications_" + appName;
				aspnet_Applications aspnet_Applications = DataCache.Get<aspnet_Applications>(text);
				if (aspnet_Applications == null)
				{
					aspnet_Applications = this.GetModel(appName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				applicationId = aspnet_Applications.ApplicationId;
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return applicationId;
		}
	}
}
