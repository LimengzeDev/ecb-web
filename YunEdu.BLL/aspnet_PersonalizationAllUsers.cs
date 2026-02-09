using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000078 RID: 120
	public class aspnet_PersonalizationAllUsers
	{
		// Token: 0x060007F2 RID: 2034 RVA: 0x0001DA60 File Offset: 0x0001CA60
		public bool Exists(Guid PathId)
		{
			return this.dal.Exists(PathId);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001DA7E File Offset: 0x0001CA7E
		public void Add(YunEdu.Model.aspnet_PersonalizationAllUsers model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0001DA90 File Offset: 0x0001CA90
		public bool Update(YunEdu.Model.aspnet_PersonalizationAllUsers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001DAB0 File Offset: 0x0001CAB0
		public bool Delete(Guid PathId)
		{
			return this.dal.Delete(PathId);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0001DAD0 File Offset: 0x0001CAD0
		public bool DeleteList(string PathIdlist)
		{
			return this.dal.DeleteList(PathIdlist);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001DAF0 File Offset: 0x0001CAF0
		public YunEdu.Model.aspnet_PersonalizationAllUsers GetModel(Guid PathId)
		{
			return this.dal.GetModel(PathId);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0001DB10 File Offset: 0x0001CB10
		public YunEdu.Model.aspnet_PersonalizationAllUsers GetModelByCache(Guid PathId)
		{
			string cacheKey = "aspnet_PersonalizationAllUsersModel-" + PathId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(PathId);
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
			return (YunEdu.Model.aspnet_PersonalizationAllUsers)obj;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001DBAC File Offset: 0x0001CBAC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0001DBCC File Offset: 0x0001CBCC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0001DBEC File Offset: 0x0001CBEC
		public List<YunEdu.Model.aspnet_PersonalizationAllUsers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001DC20 File Offset: 0x0001CC20
		public List<YunEdu.Model.aspnet_PersonalizationAllUsers> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_PersonalizationAllUsers> list = new List<YunEdu.Model.aspnet_PersonalizationAllUsers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_PersonalizationAllUsers aspnet_PersonalizationAllUsers = new YunEdu.Model.aspnet_PersonalizationAllUsers();
					if (dt.Rows[i]["PathId"].ToString() != "")
					{
						aspnet_PersonalizationAllUsers.PathId = new Guid(dt.Rows[i]["PathId"].ToString());
					}
					if (dt.Rows[i]["PageSettings"].ToString() != "")
					{
						aspnet_PersonalizationAllUsers.PageSettings = (byte[])dt.Rows[i]["PageSettings"];
					}
					if (dt.Rows[i]["LastUpdatedDate"].ToString() != "")
					{
						aspnet_PersonalizationAllUsers.LastUpdatedDate = DateTime.Parse(dt.Rows[i]["LastUpdatedDate"].ToString());
					}
					list.Add(aspnet_PersonalizationAllUsers);
				}
			}
			return list;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0001DD84 File Offset: 0x0001CD84
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000077 RID: 119
		private readonly YunEdu.DAL.aspnet_PersonalizationAllUsers dal = new YunEdu.DAL.aspnet_PersonalizationAllUsers();
	}
}
