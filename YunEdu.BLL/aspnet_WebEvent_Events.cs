using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007F RID: 127
	public class aspnet_WebEvent_Events
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x0001FA00 File Offset: 0x0001EA00
		public bool Exists(string EventId)
		{
			return this.dal.Exists(EventId);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001FA1E File Offset: 0x0001EA1E
		public void Add(YunEdu.Model.aspnet_WebEvent_Events model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001FA30 File Offset: 0x0001EA30
		public bool Update(YunEdu.Model.aspnet_WebEvent_Events model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001FA50 File Offset: 0x0001EA50
		public bool Delete(string EventId)
		{
			return this.dal.Delete(EventId);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001FA70 File Offset: 0x0001EA70
		public bool DeleteList(string EventIdlist)
		{
			return this.dal.DeleteList(EventIdlist);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001FA90 File Offset: 0x0001EA90
		public YunEdu.Model.aspnet_WebEvent_Events GetModel(string EventId)
		{
			return this.dal.GetModel(EventId);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001FAB0 File Offset: 0x0001EAB0
		public YunEdu.Model.aspnet_WebEvent_Events GetModelByCache(string EventId)
		{
			string cacheKey = "aspnet_WebEvent_EventsModel-" + EventId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(EventId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_WebEvent_Events)obj;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001FB48 File Offset: 0x0001EB48
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001FB68 File Offset: 0x0001EB68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001FB88 File Offset: 0x0001EB88
		public List<YunEdu.Model.aspnet_WebEvent_Events> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001FBBC File Offset: 0x0001EBBC
		public List<YunEdu.Model.aspnet_WebEvent_Events> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_WebEvent_Events> list = new List<YunEdu.Model.aspnet_WebEvent_Events>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_WebEvent_Events aspnet_WebEvent_Events = new YunEdu.Model.aspnet_WebEvent_Events();
					aspnet_WebEvent_Events.EventId = dt.Rows[i]["EventId"].ToString();
					if (dt.Rows[i]["EventTimeUtc"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventTimeUtc = DateTime.Parse(dt.Rows[i]["EventTimeUtc"].ToString());
					}
					if (dt.Rows[i]["EventTime"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventTime = DateTime.Parse(dt.Rows[i]["EventTime"].ToString());
					}
					aspnet_WebEvent_Events.EventType = dt.Rows[i]["EventType"].ToString();
					if (dt.Rows[i]["EventSequence"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventSequence = decimal.Parse(dt.Rows[i]["EventSequence"].ToString());
					}
					if (dt.Rows[i]["EventOccurrence"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventOccurrence = decimal.Parse(dt.Rows[i]["EventOccurrence"].ToString());
					}
					if (dt.Rows[i]["EventCode"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventCode = int.Parse(dt.Rows[i]["EventCode"].ToString());
					}
					if (dt.Rows[i]["EventDetailCode"].ToString() != "")
					{
						aspnet_WebEvent_Events.EventDetailCode = int.Parse(dt.Rows[i]["EventDetailCode"].ToString());
					}
					aspnet_WebEvent_Events.Message = dt.Rows[i]["Message"].ToString();
					aspnet_WebEvent_Events.ApplicationPath = dt.Rows[i]["ApplicationPath"].ToString();
					aspnet_WebEvent_Events.ApplicationVirtualPath = dt.Rows[i]["ApplicationVirtualPath"].ToString();
					aspnet_WebEvent_Events.MachineName = dt.Rows[i]["MachineName"].ToString();
					aspnet_WebEvent_Events.RequestUrl = dt.Rows[i]["RequestUrl"].ToString();
					aspnet_WebEvent_Events.ExceptionType = dt.Rows[i]["ExceptionType"].ToString();
					aspnet_WebEvent_Events.Details = dt.Rows[i]["Details"].ToString();
					list.Add(aspnet_WebEvent_Events);
				}
			}
			return list;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001FF5C File Offset: 0x0001EF5C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400007E RID: 126
		private readonly YunEdu.DAL.aspnet_WebEvent_Events dal = new YunEdu.DAL.aspnet_WebEvent_Events();
	}
}
