using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000064 RID: 100
	public class wx_config : Iwx_config
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x0005D72C File Offset: 0x0005B92C
		public bool Exists(Guid ConfigId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_wx_config_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0005D790 File Offset: 0x0005B990
		public bool Add(wx_config model)
		{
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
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
			int num;
			DbHelperSQL.RunProcedure("UP_wx_config_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0005D908 File Offset: 0x0005BB08
		public bool Update(wx_config model)
		{
			int num = 0;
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.ConfigId;
			array[1].Value = model.ConfigName;
			array[2].Value = model.DomainName;
			array[3].Value = model.CorpID;
			array[4].Value = model.Secret;
			array[5].Value = model.IsEnabled;
			array[6].Value = model.Indate;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			DbHelperSQL.RunProcedure("UP_wx_config_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0005DA84 File Offset: 0x0005BC84
		public bool Delete(Guid ConfigId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			DbHelperSQL.RunProcedure("UP_wx_config_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0005DAE4 File Offset: 0x0005BCE4
		public bool DeleteList(string ConfigIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_config ");
			stringBuilder.Append(" where ConfigId in (" + ConfigIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0005DB40 File Offset: 0x0005BD40
		public wx_config GetModel(Guid ConfigId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigId;
			wx_config wx_config = new wx_config();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_wx_config_GetModel", array, "ds", null);
			wx_config result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0005DBDC File Offset: 0x0005BDDC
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
			}
			return wx_config;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0005DE3C File Offset: 0x0005C03C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0005DEA4 File Offset: 0x0005C0A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigId,ConfigName,DomainName,CorpID,Secret,IsEnabled,Indate,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0005DF50 File Offset: 0x0005C150
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wx_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0005DFC4 File Offset: 0x0005C1C4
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

		// Token: 0x06000575 RID: 1397 RVA: 0x0005E088 File Offset: 0x0005C288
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
	}
}
