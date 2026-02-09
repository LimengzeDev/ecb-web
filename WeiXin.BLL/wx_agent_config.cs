using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.DBUtility;

namespace WeiXin.BLL
{
	// Token: 0x02000005 RID: 5
	public class wx_agent_config
	{
		// Token: 0x06000033 RID: 51 RVA: 0x000049B8 File Offset: 0x00002BB8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wx_agent_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004A18 File Offset: 0x00002C18
		public bool Add(wx_agent_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wx_agent_config(");
			stringBuilder.Append("Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ConfigId,@AgentName,@AgentId,@Secret,@Token,@EncodingAESKey)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@AgentId", SqlDbType.Int, 4),
				new SqlParameter("@Secret", SqlDbType.NVarChar, 256),
				new SqlParameter("@Token", SqlDbType.NVarChar, 256),
				new SqlParameter("@EncodingAESKey", SqlDbType.NVarChar, 256)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ConfigId;
			array[2].Value = model.AgentName;
			array[3].Value = model.AgentId;
			array[4].Value = model.Secret;
			array[5].Value = model.Token;
			array[6].Value = model.EncodingAESKey;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004B68 File Offset: 0x00002D68
		public bool Update(wx_agent_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wx_agent_config set ");
			stringBuilder.Append("ConfigId=@ConfigId,");
			stringBuilder.Append("AgentName=@AgentName,");
			stringBuilder.Append("AgentId=@AgentId,");
			stringBuilder.Append("Secret=@Secret,");
			stringBuilder.Append("Token=@Token,");
			stringBuilder.Append("EncodingAESKey=@EncodingAESKey");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@AgentId", SqlDbType.Int, 4),
				new SqlParameter("@Secret", SqlDbType.NVarChar, 256),
				new SqlParameter("@Token", SqlDbType.NVarChar, 256),
				new SqlParameter("@EncodingAESKey", SqlDbType.NVarChar, 256),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ConfigId;
			array[1].Value = model.AgentName;
			array[2].Value = model.AgentId;
			array[3].Value = model.Secret;
			array[4].Value = model.Token;
			array[5].Value = model.EncodingAESKey;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_agent_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004D50 File Offset: 0x00002F50
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_agent_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004D9C File Offset: 0x00002F9C
		public wx_agent_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey from wx_agent_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wx_agent_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004E3C File Offset: 0x0000303C
		public wx_agent_config DataRowToModel(DataRow row)
		{
			wx_agent_config wx_agent_config = new wx_agent_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wx_agent_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ConfigId"] != null && row["ConfigId"].ToString() != "")
				{
					wx_agent_config.ConfigId = new Guid(row["ConfigId"].ToString());
				}
				if (row["AgentName"] != null)
				{
					wx_agent_config.AgentName = row["AgentName"].ToString();
				}
				if (row["AgentId"] != null && row["AgentId"].ToString() != "")
				{
					wx_agent_config.AgentId = int.Parse(row["AgentId"].ToString());
				}
				if (row["Secret"] != null)
				{
					wx_agent_config.Secret = row["Secret"].ToString();
				}
				if (row["Token"] != null)
				{
					wx_agent_config.Token = row["Token"].ToString();
				}
				if (row["EncodingAESKey"] != null)
				{
					wx_agent_config.EncodingAESKey = row["EncodingAESKey"].ToString();
				}
			}
			return wx_agent_config;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004FB0 File Offset: 0x000031B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey ");
			stringBuilder.Append(" FROM wx_agent_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000500C File Offset: 0x0000320C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey ");
			stringBuilder.Append(" FROM wx_agent_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000050A4 File Offset: 0x000032A4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wx_agent_config ");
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

		// Token: 0x0600003D RID: 61 RVA: 0x00005100 File Offset: 0x00003300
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wx_agent_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000051B4 File Offset: 0x000033B4
		public wx_agent_config GetModel(Guid configId, int agentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey from wx_agent_config ");
			stringBuilder.Append(" where ConfigId=@ConfigId and AgentId=@AgentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentId", SqlDbType.Int, 4)
			};
			array[0].Value = configId;
			array[1].Value = agentId;
			new wx_agent_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005270 File Offset: 0x00003470
		public List<wx_agent_config> GetModelList(Guid configId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ConfigId,AgentName,AgentId,Secret,Token,EncodingAESKey from wx_agent_config ");
			stringBuilder.Append(" where ConfigId=@ConfigId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = configId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<wx_agent_config> list = new List<wx_agent_config>();
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					wx_agent_config item = this.DataRowToModel(row);
					list.Add(item);
				}
			}
			return list;
		}
	}
}
