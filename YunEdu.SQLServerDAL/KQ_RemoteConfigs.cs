using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000047 RID: 71
	public class KQ_RemoteConfigs : IKQ_RemoteConfigs
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x00046340 File Offset: 0x00044540
		public bool Exists(Guid ConfigID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_KQ_RemoteConfigs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000463A4 File Offset: 0x000445A4
		public bool Add(KQ_RemoteConfigs model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConnectionType", SqlDbType.Int, 4),
				new SqlParameter("@ConnectionStrings", SqlDbType.NVarChar, 200),
				new SqlParameter("@MatchTableName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchStartTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchEndTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchUserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ConfigName;
			array[2].Value = model.StartTime;
			array[3].Value = model.TryTimes;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.ConnectionType;
			array[9].Value = model.ConnectionStrings;
			array[10].Value = model.MatchTableName;
			array[11].Value = model.MatchStartTime;
			array[12].Value = model.MatchEndTime;
			array[13].Value = model.MatchUserName;
			int num;
			DbHelperSQL.RunProcedure("UP_KQ_RemoteConfigs_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000465CC File Offset: 0x000447CC
		public bool Update(KQ_RemoteConfigs model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConnectionType", SqlDbType.Int, 4),
				new SqlParameter("@ConnectionStrings", SqlDbType.NVarChar, 200),
				new SqlParameter("@MatchTableName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchStartTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchEndTime", SqlDbType.NVarChar, 50),
				new SqlParameter("@MatchUserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.ConfigName;
			array[2].Value = model.StartTime;
			array[3].Value = model.TryTimes;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.ConnectionType;
			array[9].Value = model.ConnectionStrings;
			array[10].Value = model.MatchTableName;
			array[11].Value = model.MatchStartTime;
			array[12].Value = model.MatchEndTime;
			array[13].Value = model.MatchUserName;
			DbHelperSQL.RunProcedure("UP_KQ_RemoteConfigs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000467F4 File Offset: 0x000449F4
		public bool Delete(Guid ConfigID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			DbHelperSQL.RunProcedure("UP_KQ_RemoteConfigs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00046854 File Offset: 0x00044A54
		public bool DeleteList(string ConfigIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from KQ_RemoteConfigs ");
			stringBuilder.Append(" where ConfigID in (" + ConfigIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000468B0 File Offset: 0x00044AB0
		public KQ_RemoteConfigs GetModel(Guid ConfigID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			KQ_RemoteConfigs kq_RemoteConfigs = new KQ_RemoteConfigs();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_KQ_RemoteConfigs_GetModel", array, "ds", null);
			KQ_RemoteConfigs result;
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

		// Token: 0x060003FE RID: 1022 RVA: 0x0004694C File Offset: 0x00044B4C
		public KQ_RemoteConfigs DataRowToModel(DataRow row)
		{
			KQ_RemoteConfigs kq_RemoteConfigs = new KQ_RemoteConfigs();
			if (row != null)
			{
				if (row["ConfigID"] != null && row["ConfigID"].ToString() != "")
				{
					kq_RemoteConfigs.ConfigID = new Guid(row["ConfigID"].ToString());
				}
				if (row["ConfigName"] != null)
				{
					kq_RemoteConfigs.ConfigName = row["ConfigName"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					kq_RemoteConfigs.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["TryTimes"] != null && row["TryTimes"].ToString() != "")
				{
					kq_RemoteConfigs.TryTimes = new int?(int.Parse(row["TryTimes"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kq_RemoteConfigs.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					kq_RemoteConfigs.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					kq_RemoteConfigs.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					kq_RemoteConfigs.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["ConnectionType"] != null && row["ConnectionType"].ToString() != "")
				{
					kq_RemoteConfigs.ConnectionType = new int?(int.Parse(row["ConnectionType"].ToString()));
				}
				if (row["ConnectionStrings"] != null)
				{
					kq_RemoteConfigs.ConnectionStrings = row["ConnectionStrings"].ToString();
				}
				if (row["MatchTableName"] != null)
				{
					kq_RemoteConfigs.MatchTableName = row["MatchTableName"].ToString();
				}
				if (row["MatchStartTime"] != null)
				{
					kq_RemoteConfigs.MatchStartTime = row["MatchStartTime"].ToString();
				}
				if (row["MatchEndTime"] != null)
				{
					kq_RemoteConfigs.MatchEndTime = row["MatchEndTime"].ToString();
				}
				if (row["MatchUserName"] != null)
				{
					kq_RemoteConfigs.MatchUserName = row["MatchUserName"].ToString();
				}
			}
			return kq_RemoteConfigs;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00046CE8 File Offset: 0x00044EE8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigID,ConfigName,StartTime,TryTimes,ColumnId,ColumnPath,CreateTime,CreateUserId,ConnectionType,ConnectionStrings,MatchTableName,MatchStartTime,MatchEndTime,MatchUserName ");
			stringBuilder.Append(" FROM KQ_RemoteConfigs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00046D50 File Offset: 0x00044F50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigID,ConfigName,StartTime,TryTimes,ColumnId,ColumnPath,CreateTime,CreateUserId,ConnectionType,ConnectionStrings,MatchTableName,MatchStartTime,MatchEndTime,MatchUserName ");
			stringBuilder.Append(" FROM KQ_RemoteConfigs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00046DFC File Offset: 0x00044FFC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM KQ_RemoteConfigs ");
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

		// Token: 0x06000402 RID: 1026 RVA: 0x00046E70 File Offset: 0x00045070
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
				stringBuilder.Append("order by T.ConfigID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from KQ_RemoteConfigs T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00046F34 File Offset: 0x00045134
		public bool Delete(string columnId, DateTime begin, DateTime end)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = begin;
			array[2].Value = end;
			string sqlstring = "DELETE KQ_Records WHERE ColumnId=@ColumnId AND KQ_Time between @BeginTime AND @EndTime";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}
	}
}
