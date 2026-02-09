using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000026 RID: 38
	public class Site_Logs
	{
		// Token: 0x06000200 RID: 512 RVA: 0x0002533C File Offset: 0x0002433C
		public bool Exists(int logID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@logID", SqlDbType.Int, 4)
			};
			array[0].Value = logID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Site_Logs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0002539C File Offset: 0x0002439C
		public int Add(Site_Logs model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@logID", SqlDbType.Int, 4),
				new SqlParameter("@TbName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PrimaryKeyValue", SqlDbType.NVarChar, 50),
				new SqlParameter("@OtherKeyValue", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModifyFields", SqlDbType.NVarChar, 300),
				new SqlParameter("@BeforeValue", SqlDbType.NVarChar, 300),
				new SqlParameter("@ModifiedValue", SqlDbType.NVarChar, 300),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Module", SqlDbType.NVarChar, 200),
				new SqlParameter("@time", SqlDbType.DateTime),
				new SqlParameter("@UserIP", SqlDbType.NVarChar, 15)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.TbName;
			array[2].Value = model.PrimaryKeyValue;
			array[3].Value = model.OtherKeyValue;
			array[4].Value = model.ModifyFields;
			array[5].Value = model.BeforeValue;
			array[6].Value = model.ModifiedValue;
			array[7].Value = model.UserID;
			array[8].Value = model.Module;
			array[9].Value = model.time;
			array[10].Value = model.UserIP;
			int num;
			DbHelperSQL.RunProcedure("Site_Logs_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00025544 File Offset: 0x00024544
		public bool Update(Site_Logs model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@logID", SqlDbType.Int, 4),
				new SqlParameter("@TbName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PrimaryKeyValue", SqlDbType.NVarChar, 50),
				new SqlParameter("@OtherKeyValue", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModifyFields", SqlDbType.NVarChar, 300),
				new SqlParameter("@BeforeValue", SqlDbType.NVarChar, 300),
				new SqlParameter("@ModifiedValue", SqlDbType.NVarChar, 300),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Module", SqlDbType.NVarChar, 200),
				new SqlParameter("@time", SqlDbType.DateTime),
				new SqlParameter("@UserIP", SqlDbType.NVarChar, 15)
			};
			array[0].Value = model.logID;
			array[1].Value = model.TbName;
			array[2].Value = model.PrimaryKeyValue;
			array[3].Value = model.OtherKeyValue;
			array[4].Value = model.ModifyFields;
			array[5].Value = model.BeforeValue;
			array[6].Value = model.ModifiedValue;
			array[7].Value = model.UserID;
			array[8].Value = model.Module;
			array[9].Value = model.time;
			array[10].Value = model.UserIP;
			DbHelperSQL.RunProcedure("Site_Logs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00025700 File Offset: 0x00024700
		public bool Delete(int logID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@logID", SqlDbType.Int, 4)
			};
			array[0].Value = logID;
			DbHelperSQL.RunProcedure("Site_Logs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00025760 File Offset: 0x00024760
		public bool DeleteList(string logIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Site_Logs ");
			stringBuilder.Append(" where logID in (" + logIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000257BC File Offset: 0x000247BC
		public Site_Logs GetModel(int logID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@logID", SqlDbType.Int, 4)
			};
			array[0].Value = logID;
			Site_Logs site_Logs = new Site_Logs();
			DataSet dataSet = DbHelperSQL.RunProcedure("Site_Logs_GetModel", array, "ds", null);
			Site_Logs result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["logID"].ToString() != "")
				{
					site_Logs.logID = int.Parse(dataSet.Tables[0].Rows[0]["logID"].ToString());
				}
				site_Logs.TbName = dataSet.Tables[0].Rows[0]["TbName"].ToString();
				site_Logs.PrimaryKeyValue = dataSet.Tables[0].Rows[0]["PrimaryKeyValue"].ToString();
				site_Logs.OtherKeyValue = dataSet.Tables[0].Rows[0]["OtherKeyValue"].ToString();
				site_Logs.ModifyFields = dataSet.Tables[0].Rows[0]["ModifyFields"].ToString();
				site_Logs.BeforeValue = dataSet.Tables[0].Rows[0]["BeforeValue"].ToString();
				site_Logs.ModifiedValue = dataSet.Tables[0].Rows[0]["ModifiedValue"].ToString();
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					site_Logs.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				site_Logs.Module = dataSet.Tables[0].Rows[0]["Module"].ToString();
				if (dataSet.Tables[0].Rows[0]["time"].ToString() != "")
				{
					site_Logs.time = DateTime.Parse(dataSet.Tables[0].Rows[0]["time"].ToString());
				}
				site_Logs.UserIP = dataSet.Tables[0].Rows[0]["UserIP"].ToString();
				result = site_Logs;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00025AEC File Offset: 0x00024AEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select logID,TbName,PrimaryKeyValue,OtherKeyValue,ModifyFields,BeforeValue,ModifiedValue,UserID,Module,time,UserIP ");
			stringBuilder.Append(" FROM Site_Logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00025B54 File Offset: 0x00024B54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" logID,TbName,PrimaryKeyValue,OtherKeyValue,ModifyFields,BeforeValue,ModifiedValue,UserID,Module,time,UserIP ");
			stringBuilder.Append(" FROM Site_Logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
