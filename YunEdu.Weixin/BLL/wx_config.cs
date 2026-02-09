using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Weixin.Entities.Model;

namespace YunEdu.Weixin.BLL
{
	// Token: 0x02000007 RID: 7
	internal class wx_config
	{
		// Token: 0x06000025 RID: 37 RVA: 0x0000266C File Offset: 0x0000086C
		public bool Exists(Guid ConfigId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wx_config");
			stringBuilder.Append(" where ConfigId=@ConfigId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000026CC File Offset: 0x000008CC
		public bool Add(wx_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wx_config(");
			stringBuilder.Append("ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath,CorpToken,EncodingAESKey)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ConfigId,@ConfigName,@DomainName,@CorpID,@Secret,@IsEnabled,@Indate,@ColumnId,@ColumnPath,@CorpToken,@EncodingAESKey)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 256),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@CorpID", SqlDbType.NVarChar, 100),
				new SqlParameter("@Secret", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CorpToken", SqlDbType.NVarChar, 256),
				new SqlParameter("@EncodingAESKey", SqlDbType.NVarChar, 256)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ConfigName;
			array[2].Value = model.DomainName;
			array[3].Value = model.CorpID;
			array[4].Value = model.Secret;
			array[5].Value = model.IsEnabled;
			array[6].Value = model.Indate;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.CorpToken;
			array[10].Value = model.EncodingAESKey;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000028A8 File Offset: 0x00000AA8
		public bool Update(wx_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wx_config set ");
			stringBuilder.Append("ConfigName=@ConfigName,");
			stringBuilder.Append("DomainName=@DomainName,");
			stringBuilder.Append("CorpID=@CorpID,");
			stringBuilder.Append("Secret=@Secret,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("Indate=@Indate,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CorpToken=@CorpToken,");
			stringBuilder.Append("EncodingAESKey=@EncodingAESKey");
			stringBuilder.Append(" where ConfigId=@ConfigId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 256),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@CorpID", SqlDbType.NVarChar, 100),
				new SqlParameter("@Secret", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CorpToken", SqlDbType.NVarChar, 256),
				new SqlParameter("@EncodingAESKey", SqlDbType.NVarChar, 256),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ConfigName;
			array[1].Value = model.DomainName;
			array[2].Value = model.CorpID;
			array[3].Value = model.Secret;
			array[4].Value = model.IsEnabled;
			array[5].Value = model.Indate;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.CorpToken;
			array[9].Value = model.EncodingAESKey;
			array[10].Value = model.ConfigId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002AE4 File Offset: 0x00000CE4
		public bool Delete(Guid ConfigId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_config ");
			stringBuilder.Append(" where ConfigId=@ConfigId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B4C File Offset: 0x00000D4C
		public bool DeleteList(string ConfigIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_config ");
			stringBuilder.Append(" where ConfigId in (" + ConfigIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B98 File Offset: 0x00000D98
		public wx_config GetModel(Guid ConfigId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath,CorpToken,EncodingAESKey from wx_config ");
			stringBuilder.Append(" where ConfigId=@ConfigId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			new wx_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002C38 File Offset: 0x00000E38
		public wx_config DataRowToModel(DataRow row)
		{
			wx_config wx_config = new wx_config();
			if (row != null)
			{
				if (row["ConfigId"] != null && row["ConfigId"].ToString() != "")
				{
					wx_config.ConfigId = new Guid(row["ConfigId"].ToString());
				}
				if (row["ConfigName"] != null)
				{
					wx_config.ConfigName = row["ConfigName"].ToString();
				}
				if (row["DomainName"] != null)
				{
					wx_config.DomainName = row["DomainName"].ToString();
				}
				if (row["CorpID"] != null)
				{
					wx_config.CorpID = row["CorpID"].ToString();
				}
				if (row["Secret"] != null)
				{
					wx_config.Secret = row["Secret"].ToString();
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						wx_config.IsEnabled = true;
					}
					else
					{
						wx_config.IsEnabled = false;
					}
				}
				if (row["Indate"] != null)
				{
					wx_config.Indate = row["Indate"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wx_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wx_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CorpToken"] != null)
				{
					wx_config.CorpToken = row["CorpToken"].ToString();
				}
				if (row["EncodingAESKey"] != null)
				{
					wx_config.EncodingAESKey = row["EncodingAESKey"].ToString();
				}
			}
			return wx_config;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E70 File Offset: 0x00001070
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath,CorpToken,EncodingAESKey ");
			stringBuilder.Append(" FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002ECC File Offset: 0x000010CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath,CorpToken,EncodingAESKey ");
			stringBuilder.Append(" FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002F64 File Offset: 0x00001164
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wx_config ");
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

		// Token: 0x0600002F RID: 47 RVA: 0x00002FC0 File Offset: 0x000011C0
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
				stringBuilder.Append("order by T.ConfigId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wx_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003074 File Offset: 0x00001274
		public DataSet GetWxList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigId,ConfigName");
			stringBuilder.Append(" FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000030D0 File Offset: 0x000012D0
		public wx_config GetModel(string domainName)
		{
			DataSet list = this.GetList(string.Format("DomainName='{0}'", DESEncrypt.Encrypt(domainName, "Xue@Yun%66")));
			if (list.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
