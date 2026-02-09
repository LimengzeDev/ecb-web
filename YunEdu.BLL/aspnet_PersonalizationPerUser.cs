using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000079 RID: 121
	public class aspnet_PersonalizationPerUser
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x0001DDB8 File Offset: 0x0001CDB8
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0001DDD6 File Offset: 0x0001CDD6
		public void Add(YunEdu.Model.aspnet_PersonalizationPerUser model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0001DDE8 File Offset: 0x0001CDE8
		public bool Update(YunEdu.Model.aspnet_PersonalizationPerUser model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0001DE08 File Offset: 0x0001CE08
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0001DE28 File Offset: 0x0001CE28
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(Idlist);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0001DE48 File Offset: 0x0001CE48
		public YunEdu.Model.aspnet_PersonalizationPerUser GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001DE68 File Offset: 0x0001CE68
		public YunEdu.Model.aspnet_PersonalizationPerUser GetModelByCache(Guid Id)
		{
			string cacheKey = "aspnet_PersonalizationPerUserModel-" + Id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (YunEdu.Model.aspnet_PersonalizationPerUser)obj;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001DF04 File Offset: 0x0001CF04
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001DF24 File Offset: 0x0001CF24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001DF44 File Offset: 0x0001CF44
		public List<YunEdu.Model.aspnet_PersonalizationPerUser> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0001DF78 File Offset: 0x0001CF78
		public List<YunEdu.Model.aspnet_PersonalizationPerUser> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_PersonalizationPerUser> list = new List<YunEdu.Model.aspnet_PersonalizationPerUser>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_PersonalizationPerUser aspnet_PersonalizationPerUser = new YunEdu.Model.aspnet_PersonalizationPerUser();
					if (dt.Rows[i]["Id"].ToString() != "")
					{
						aspnet_PersonalizationPerUser.Id = new Guid(dt.Rows[i]["Id"].ToString());
					}
					if (dt.Rows[i]["PathId"].ToString() != "")
					{
						aspnet_PersonalizationPerUser.PathId = new Guid(dt.Rows[i]["PathId"].ToString());
					}
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						aspnet_PersonalizationPerUser.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["PageSettings"].ToString() != "")
					{
						aspnet_PersonalizationPerUser.PageSettings = (byte[])dt.Rows[i]["PageSettings"];
					}
					if (dt.Rows[i]["LastUpdatedDate"].ToString() != "")
					{
						aspnet_PersonalizationPerUser.LastUpdatedDate = DateTime.Parse(dt.Rows[i]["LastUpdatedDate"].ToString());
					}
					list.Add(aspnet_PersonalizationPerUser);
				}
			}
			return list;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0001E188 File Offset: 0x0001D188
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000078 RID: 120
		private readonly YunEdu.DAL.aspnet_PersonalizationPerUser dal = new YunEdu.DAL.aspnet_PersonalizationPerUser();
	}
}
