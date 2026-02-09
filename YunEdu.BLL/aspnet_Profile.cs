using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007A RID: 122
	public class aspnet_Profile
	{
		// Token: 0x0600080C RID: 2060 RVA: 0x0001E1BC File Offset: 0x0001D1BC
		public bool Exists(Guid UserId)
		{
			return this.dal.Exists(UserId);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0001E1DA File Offset: 0x0001D1DA
		public void Add(YunEdu.Model.aspnet_Profile model)
		{
			this.dal.Add(model);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0001E1EC File Offset: 0x0001D1EC
		public bool Update(YunEdu.Model.aspnet_Profile model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0001E20C File Offset: 0x0001D20C
		public bool Delete(Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0001E22C File Offset: 0x0001D22C
		public bool DeleteList(string UserIdlist)
		{
			return this.dal.DeleteList(UserIdlist);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0001E24C File Offset: 0x0001D24C
		public YunEdu.Model.aspnet_Profile GetModel(Guid UserId)
		{
			return this.dal.GetModel(UserId);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0001E26C File Offset: 0x0001D26C
		public YunEdu.Model.aspnet_Profile GetModelByCache(Guid UserId)
		{
			string cacheKey = "aspnet_ProfileModel-" + UserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId);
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
			return (YunEdu.Model.aspnet_Profile)obj;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0001E308 File Offset: 0x0001D308
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0001E328 File Offset: 0x0001D328
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0001E348 File Offset: 0x0001D348
		public List<YunEdu.Model.aspnet_Profile> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0001E37C File Offset: 0x0001D37C
		public List<YunEdu.Model.aspnet_Profile> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Profile> list = new List<YunEdu.Model.aspnet_Profile>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Profile aspnet_Profile = new YunEdu.Model.aspnet_Profile();
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						aspnet_Profile.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					aspnet_Profile.PropertyNames = dt.Rows[i]["PropertyNames"].ToString();
					aspnet_Profile.PropertyValuesString = dt.Rows[i]["PropertyValuesString"].ToString();
					if (dt.Rows[i]["PropertyValuesBinary"].ToString() != "")
					{
						aspnet_Profile.PropertyValuesBinary = (byte[])dt.Rows[i]["PropertyValuesBinary"];
					}
					if (dt.Rows[i]["LastUpdatedDate"].ToString() != "")
					{
						aspnet_Profile.LastUpdatedDate = DateTime.Parse(dt.Rows[i]["LastUpdatedDate"].ToString());
					}
					list.Add(aspnet_Profile);
				}
			}
			return list;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0001E524 File Offset: 0x0001D524
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000079 RID: 121
		private readonly YunEdu.DAL.aspnet_Profile dal = new YunEdu.DAL.aspnet_Profile();
	}
}
