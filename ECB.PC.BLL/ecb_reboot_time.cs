using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002D RID: 45
	public class ecb_reboot_time
	{
		// Token: 0x06000259 RID: 601 RVA: 0x00022564 File Offset: 0x00020764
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

		// Token: 0x0600025A RID: 602 RVA: 0x000225C8 File Offset: 0x000207C8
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

		// Token: 0x0600025B RID: 603 RVA: 0x000226E8 File Offset: 0x000208E8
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

		// Token: 0x0600025C RID: 604 RVA: 0x00022820 File Offset: 0x00020A20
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

		// Token: 0x0600025D RID: 605 RVA: 0x00022898 File Offset: 0x00020A98
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_time ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000228F0 File Offset: 0x00020AF0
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_time result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000229A0 File Offset: 0x00020BA0
		public ecb_reboot_time DataRowToModel(DataRow row)
		{
			ecb_reboot_time ecb_reboot_time = new ecb_reboot_time();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_reboot_time.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["RuleId"] != null && row["RuleId"].ToString() != "";
				if (flag3)
				{
					ecb_reboot_time.RuleId = new Guid(row["RuleId"].ToString());
				}
				bool flag4 = row["WeekId"] != null && row["WeekId"].ToString() != "";
				if (flag4)
				{
					ecb_reboot_time.WeekId = new int?(int.Parse(row["WeekId"].ToString()));
				}
				bool flag5 = row["BootTime"] != null && row["BootTime"].ToString() != "";
				if (flag5)
				{
					ecb_reboot_time.BootTime = new DateTime?(DateTime.Parse(row["BootTime"].ToString()));
				}
				bool flag6 = row["OffTime"] != null && row["OffTime"].ToString() != "";
				if (flag6)
				{
					ecb_reboot_time.OffTime = new DateTime?(DateTime.Parse(row["OffTime"].ToString()));
				}
			}
			return ecb_reboot_time;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00022B5C File Offset: 0x00020D5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,RuleId,WeekId,BootTime,OffTime ");
			stringBuilder.Append(" FROM ecb_reboot_time ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00022BC0 File Offset: 0x00020DC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,RuleId,WeekId,BootTime,OffTime ");
			stringBuilder.Append(" FROM ecb_reboot_time ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00022C64 File Offset: 0x00020E64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_time ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00022CD4 File Offset: 0x00020ED4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_time T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00022DA0 File Offset: 0x00020FA0
		public ecb_reboot_time GetModel(Guid RuleId, int WeekId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,RuleId,WeekId,BootTime,OffTime from ecb_reboot_time ");
			stringBuilder.Append(" where RuleId=@RuleId AND  WeekId=@WeekId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekId", SqlDbType.Int, 4)
			};
			array[0].Value = RuleId;
			array[1].Value = WeekId;
			ecb_reboot_time ecb_reboot_time = new ecb_reboot_time();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_time result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00022E70 File Offset: 0x00021070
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
