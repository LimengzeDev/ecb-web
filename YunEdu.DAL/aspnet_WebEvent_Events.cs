using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000021 RID: 33
	public class aspnet_WebEvent_Events
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x00020734 File Offset: 0x0001F734
		public bool Exists(string EventId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EventId", SqlDbType.Char, 32)
			};
			array[0].Value = EventId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_WebEvent_Events_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00020794 File Offset: 0x0001F794
		public void Add(aspnet_WebEvent_Events model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EventId", SqlDbType.Char, 32),
				new SqlParameter("@EventTimeUtc", SqlDbType.DateTime),
				new SqlParameter("@EventTime", SqlDbType.DateTime),
				new SqlParameter("@EventType", SqlDbType.NVarChar, 256),
				new SqlParameter("@EventSequence", SqlDbType.Decimal, 9),
				new SqlParameter("@EventOccurrence", SqlDbType.Decimal, 9),
				new SqlParameter("@EventCode", SqlDbType.Int, 4),
				new SqlParameter("@EventDetailCode", SqlDbType.Int, 4),
				new SqlParameter("@Message", SqlDbType.NVarChar, 1024),
				new SqlParameter("@ApplicationPath", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationVirtualPath", SqlDbType.NVarChar, 256),
				new SqlParameter("@MachineName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RequestUrl", SqlDbType.NVarChar, 1024),
				new SqlParameter("@ExceptionType", SqlDbType.NVarChar, 256),
				new SqlParameter("@Details", SqlDbType.NText)
			};
			array[0].Value = model.EventId;
			array[1].Value = model.EventTimeUtc;
			array[2].Value = model.EventTime;
			array[3].Value = model.EventType;
			array[4].Value = model.EventSequence;
			array[5].Value = model.EventOccurrence;
			array[6].Value = model.EventCode;
			array[7].Value = model.EventDetailCode;
			array[8].Value = model.Message;
			array[9].Value = model.ApplicationPath;
			array[10].Value = model.ApplicationVirtualPath;
			array[11].Value = model.MachineName;
			array[12].Value = model.RequestUrl;
			array[13].Value = model.ExceptionType;
			array[14].Value = model.Details;
			int num;
			DbHelperSQL.RunProcedure("aspnet_WebEvent_Events_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000209D0 File Offset: 0x0001F9D0
		public bool Update(aspnet_WebEvent_Events model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EventId", SqlDbType.Char, 32),
				new SqlParameter("@EventTimeUtc", SqlDbType.DateTime),
				new SqlParameter("@EventTime", SqlDbType.DateTime),
				new SqlParameter("@EventType", SqlDbType.NVarChar, 256),
				new SqlParameter("@EventSequence", SqlDbType.Decimal, 9),
				new SqlParameter("@EventOccurrence", SqlDbType.Decimal, 9),
				new SqlParameter("@EventCode", SqlDbType.Int, 4),
				new SqlParameter("@EventDetailCode", SqlDbType.Int, 4),
				new SqlParameter("@Message", SqlDbType.NVarChar, 1024),
				new SqlParameter("@ApplicationPath", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationVirtualPath", SqlDbType.NVarChar, 256),
				new SqlParameter("@MachineName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RequestUrl", SqlDbType.NVarChar, 1024),
				new SqlParameter("@ExceptionType", SqlDbType.NVarChar, 256),
				new SqlParameter("@Details", SqlDbType.NText)
			};
			array[0].Value = model.EventId;
			array[1].Value = model.EventTimeUtc;
			array[2].Value = model.EventTime;
			array[3].Value = model.EventType;
			array[4].Value = model.EventSequence;
			array[5].Value = model.EventOccurrence;
			array[6].Value = model.EventCode;
			array[7].Value = model.EventDetailCode;
			array[8].Value = model.Message;
			array[9].Value = model.ApplicationPath;
			array[10].Value = model.ApplicationVirtualPath;
			array[11].Value = model.MachineName;
			array[12].Value = model.RequestUrl;
			array[13].Value = model.ExceptionType;
			array[14].Value = model.Details;
			DbHelperSQL.RunProcedure("aspnet_WebEvent_Events_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00020C28 File Offset: 0x0001FC28
		public bool Delete(string EventId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EventId", SqlDbType.Char, 32)
			};
			array[0].Value = EventId;
			DbHelperSQL.RunProcedure("aspnet_WebEvent_Events_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00020C88 File Offset: 0x0001FC88
		public bool DeleteList(string EventIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_WebEvent_Events ");
			stringBuilder.Append(" where EventId in (" + EventIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00020CE8 File Offset: 0x0001FCE8
		public aspnet_WebEvent_Events GetModel(string EventId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EventId", SqlDbType.Char, 32)
			};
			array[0].Value = EventId;
			aspnet_WebEvent_Events aspnet_WebEvent_Events = new aspnet_WebEvent_Events();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_WebEvent_Events_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_WebEvent_Events result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_WebEvent_Events.EventId = dataSet.Tables[0].Rows[0]["EventId"].ToString();
				if (dataSet.Tables[0].Rows[0]["EventTimeUtc"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventTimeUtc = DateTime.Parse(dataSet.Tables[0].Rows[0]["EventTimeUtc"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["EventTime"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["EventTime"].ToString());
				}
				aspnet_WebEvent_Events.EventType = dataSet.Tables[0].Rows[0]["EventType"].ToString();
				if (dataSet.Tables[0].Rows[0]["EventSequence"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventSequence = decimal.Parse(dataSet.Tables[0].Rows[0]["EventSequence"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["EventOccurrence"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventOccurrence = decimal.Parse(dataSet.Tables[0].Rows[0]["EventOccurrence"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["EventCode"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventCode = int.Parse(dataSet.Tables[0].Rows[0]["EventCode"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["EventDetailCode"].ToString() != "")
				{
					aspnet_WebEvent_Events.EventDetailCode = int.Parse(dataSet.Tables[0].Rows[0]["EventDetailCode"].ToString());
				}
				aspnet_WebEvent_Events.Message = dataSet.Tables[0].Rows[0]["Message"].ToString();
				aspnet_WebEvent_Events.ApplicationPath = dataSet.Tables[0].Rows[0]["ApplicationPath"].ToString();
				aspnet_WebEvent_Events.ApplicationVirtualPath = dataSet.Tables[0].Rows[0]["ApplicationVirtualPath"].ToString();
				aspnet_WebEvent_Events.MachineName = dataSet.Tables[0].Rows[0]["MachineName"].ToString();
				aspnet_WebEvent_Events.RequestUrl = dataSet.Tables[0].Rows[0]["RequestUrl"].ToString();
				aspnet_WebEvent_Events.ExceptionType = dataSet.Tables[0].Rows[0]["ExceptionType"].ToString();
				aspnet_WebEvent_Events.Details = dataSet.Tables[0].Rows[0]["Details"].ToString();
				result = aspnet_WebEvent_Events;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0002118C File Offset: 0x0002018C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select EventId,EventTimeUtc,EventTime,EventType,EventSequence,EventOccurrence,EventCode,EventDetailCode,Message,ApplicationPath,ApplicationVirtualPath,MachineName,RequestUrl,ExceptionType,Details ");
			stringBuilder.Append(" FROM aspnet_WebEvent_Events ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000211F8 File Offset: 0x000201F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" EventId,EventTimeUtc,EventTime,EventType,EventSequence,EventOccurrence,EventCode,EventDetailCode,Message,ApplicationPath,ApplicationVirtualPath,MachineName,RequestUrl,ExceptionType,Details ");
			stringBuilder.Append(" FROM aspnet_WebEvent_Events ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
