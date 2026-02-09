using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000054 RID: 84
	public class OA_Logs
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x00048EF8 File Offset: 0x000470F8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("LogId", "OA_Logs");
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00048F0C File Offset: 0x0004710C
		public bool Exists(int LogId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Logs");
			stringBuilder.Append(" where LogId=@LogId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogId", SqlDbType.Int, 4)
			};
			array[0].Value = LogId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00048F6C File Offset: 0x0004716C
		public int Add(OA_Logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Logs(");
			stringBuilder.Append("UserID,UserName,Module,CreateTime,UserIP,Summary,BeforeValue,ModifiedValue)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserID,@UserName,@Module,@CreateTime,@UserIP,@Summary,@BeforeValue,@ModifiedValue)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.VarChar, 50),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UserIP", SqlDbType.VarChar, 50),
				new SqlParameter("@Summary", SqlDbType.Text),
				new SqlParameter("@BeforeValue", SqlDbType.VarChar, 50),
				new SqlParameter("@ModifiedValue", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.UserName;
			array[2].Value = model.Module;
			array[3].Value = model.CreateTime;
			array[4].Value = model.UserIP;
			array[5].Value = model.Summary;
			array[6].Value = model.BeforeValue;
			array[7].Value = model.ModifiedValue;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000490DC File Offset: 0x000472DC
		public bool Update(OA_Logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Logs set ");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("Module=@Module,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("UserIP=@UserIP,");
			stringBuilder.Append("Summary=@Summary,");
			stringBuilder.Append("BeforeValue=@BeforeValue,");
			stringBuilder.Append("ModifiedValue=@ModifiedValue");
			stringBuilder.Append(" where LogId=@LogId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.VarChar, 50),
				new SqlParameter("@Module", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UserIP", SqlDbType.VarChar, 50),
				new SqlParameter("@Summary", SqlDbType.Text),
				new SqlParameter("@BeforeValue", SqlDbType.VarChar, 50),
				new SqlParameter("@ModifiedValue", SqlDbType.VarChar, 50),
				new SqlParameter("@LogId", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.UserName;
			array[2].Value = model.Module;
			array[3].Value = model.CreateTime;
			array[4].Value = model.UserIP;
			array[5].Value = model.Summary;
			array[6].Value = model.BeforeValue;
			array[7].Value = model.ModifiedValue;
			array[8].Value = model.LogId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000492A8 File Offset: 0x000474A8
		public bool Delete(int LogId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Logs ");
			stringBuilder.Append(" where LogId=@LogId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogId", SqlDbType.Int, 4)
			};
			array[0].Value = LogId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00049310 File Offset: 0x00047510
		public bool DeleteList(string LogIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Logs ");
			stringBuilder.Append(" where LogId in (" + LogIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0004935C File Offset: 0x0004755C
		public OA_Logs GetModel(int LogId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LogId,UserID,UserName,Module,CreateTime,UserIP,Summary,BeforeValue,ModifiedValue from OA_Logs ");
			stringBuilder.Append(" where LogId=@LogId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LogId", SqlDbType.Int, 4)
			};
			array[0].Value = LogId;
			new OA_Logs();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000493FC File Offset: 0x000475FC
		public OA_Logs DataRowToModel(DataRow row)
		{
			OA_Logs oa_Logs = new OA_Logs();
			if (row != null)
			{
				if (row["LogId"] != null && row["LogId"].ToString() != "")
				{
					oa_Logs.LogId = int.Parse(row["LogId"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_Logs.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_Logs.UserName = row["UserName"].ToString();
				}
				if (row["Module"] != null)
				{
					oa_Logs.Module = row["Module"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Logs.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["UserIP"] != null)
				{
					oa_Logs.UserIP = row["UserIP"].ToString();
				}
				if (row["Summary"] != null)
				{
					oa_Logs.Summary = row["Summary"].ToString();
				}
				if (row["BeforeValue"] != null)
				{
					oa_Logs.BeforeValue = row["BeforeValue"].ToString();
				}
				if (row["ModifiedValue"] != null)
				{
					oa_Logs.ModifiedValue = row["ModifiedValue"].ToString();
				}
			}
			return oa_Logs;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000495BC File Offset: 0x000477BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LogId,UserID,UserName,Module,CreateTime,UserIP,Summary,BeforeValue,ModifiedValue ");
			stringBuilder.Append(" FROM OA_Logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00049618 File Offset: 0x00047818
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LogId,UserID,UserName,Module,CreateTime,UserIP,Summary,BeforeValue,ModifiedValue ");
			stringBuilder.Append(" FROM OA_Logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000496B0 File Offset: 0x000478B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0004970C File Offset: 0x0004790C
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
				stringBuilder.Append("order by T.LogId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Logs T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
