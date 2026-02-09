using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000034 RID: 52
	public class ecb_reboot_time
	{
		// Token: 0x06000390 RID: 912 RVA: 0x000370CC File Offset: 0x000352CC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_time");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00037134 File Offset: 0x00035334
		public bool Add(ecb_reboot_time model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_time(");
			stringBuilder.Append("Id,RuleId,WeekId,BootTime,OffTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@RuleId,@WeekId,@BootTime,@OffTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RuleId;
			array[2].Value = model.WeekId;
			array[3].Value = model.BootTime;
			array[4].Value = model.OffTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00037260 File Offset: 0x00035460
		public bool Update(ecb_reboot_time model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_reboot_time set ");
			stringBuilder.Append("RuleId=@RuleId,");
			stringBuilder.Append("WeekId=@WeekId,");
			stringBuilder.Append("BootTime=@BootTime,");
			stringBuilder.Append("OffTime=@OffTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.RuleId;
			array[1].Value = model.WeekId;
			array[2].Value = model.BootTime;
			array[3].Value = model.OffTime;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000373A4 File Offset: 0x000355A4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_time ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00037424 File Offset: 0x00035624
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_time ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00037480 File Offset: 0x00035680
		public ecb_reboot_time GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,RuleId,WeekId,BootTime,OffTime from ecb_reboot_time ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_reboot_time ecb_reboot_time = new ecb_reboot_time();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_reboot_time result;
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

		// Token: 0x06000396 RID: 918 RVA: 0x00037538 File Offset: 0x00035738
		public ecb_reboot_time DataRowToModel(DataRow row)
		{
			ecb_reboot_time ecb_reboot_time = new ecb_reboot_time();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_reboot_time.Id = new Guid(row["Id"].ToString());
				}
				if (row["RuleId"] != null && row["RuleId"].ToString() != "")
				{
					ecb_reboot_time.RuleId = new Guid(row["RuleId"].ToString());
				}
				if (row["WeekId"] != null && row["WeekId"].ToString() != "")
				{
					ecb_reboot_time.WeekId = new int?(int.Parse(row["WeekId"].ToString()));
				}
				if (row["BootTime"] != null && row["BootTime"].ToString() != "")
				{
					ecb_reboot_time.BootTime = new DateTime?(DateTime.Parse(row["BootTime"].ToString()));
				}
				if (row["OffTime"] != null && row["OffTime"].ToString() != "")
				{
					ecb_reboot_time.OffTime = new DateTime?(DateTime.Parse(row["OffTime"].ToString()));
				}
			}
			return ecb_reboot_time;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00037700 File Offset: 0x00035900
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,RuleId,WeekId,BootTime,OffTime ");
			stringBuilder.Append(" FROM ecb_reboot_time ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00037768 File Offset: 0x00035968
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,RuleId,WeekId,BootTime,OffTime ");
			stringBuilder.Append(" FROM ecb_reboot_time ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0003782C File Offset: 0x00035A2C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_time ");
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

		// Token: 0x0600039A RID: 922 RVA: 0x000378A0 File Offset: 0x00035AA0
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
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_time T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00037964 File Offset: 0x00035B64
		public DataSet GetRebootByWeek(int Week, Guid ClassId, int BrandsType, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select MIN(REPLACE(CONVERT(char(24),BootTime,21),CONVERT(char(10),BootTime,23),CONVERT(char(10),getdate(),23))) as BootTime, ");
			stringBuilder.Append(" MAX(REPLACE(CONVERT(char(24),OffTime,21),CONVERT(char(10),OffTime,23),CONVERT(char(10),getdate(),23))) as OffTime from ecb_reboot_rule a  ");
			stringBuilder.Append(" left join ecb_reboot_time b on a.Id=b.RuleId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where WeekId=",
				Week,
				" and a.ColumnId='",
				columnId,
				"' AND "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" (CHARINDEX(cast('",
				ClassId,
				"' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(",
				BrandsType,
				" as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00037A2C File Offset: 0x00035C2C
		public bool DeletebyRule(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_time ");
			stringBuilder.Append(" where RuleId=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
