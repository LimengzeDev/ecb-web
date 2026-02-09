using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000077 RID: 119
	public class aspnet_Paths
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x0001D718 File Offset: 0x0001C718
		public bool Exists(Guid PathId)
		{
			return this.dal.Exists(PathId);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0001D736 File Offset: 0x0001C736
		public void Add(YunEdu.Model.aspnet_Paths model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001D748 File Offset: 0x0001C748
		public bool Update(YunEdu.Model.aspnet_Paths model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0001D768 File Offset: 0x0001C768
		public bool Delete(Guid PathId)
		{
			return this.dal.Delete(PathId);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0001D788 File Offset: 0x0001C788
		public bool DeleteList(string PathIdlist)
		{
			return this.dal.DeleteList(PathIdlist);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0001D7A8 File Offset: 0x0001C7A8
		public YunEdu.Model.aspnet_Paths GetModel(Guid PathId)
		{
			return this.dal.GetModel(PathId);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001D7C8 File Offset: 0x0001C7C8
		public YunEdu.Model.aspnet_Paths GetModelByCache(Guid PathId)
		{
			string cacheKey = "aspnet_PathsModel-" + PathId;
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
			return (YunEdu.Model.aspnet_Paths)obj;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0001D864 File Offset: 0x0001C864
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0001D884 File Offset: 0x0001C884
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0001D8A4 File Offset: 0x0001C8A4
		public List<YunEdu.Model.aspnet_Paths> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001D8D8 File Offset: 0x0001C8D8
		public List<YunEdu.Model.aspnet_Paths> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_Paths> list = new List<YunEdu.Model.aspnet_Paths>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_Paths aspnet_Paths = new YunEdu.Model.aspnet_Paths();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Paths.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					if (dt.Rows[i]["PathId"].ToString() != "")
					{
						aspnet_Paths.PathId = new Guid(dt.Rows[i]["PathId"].ToString());
					}
					aspnet_Paths.Path = dt.Rows[i]["Path"].ToString();
					aspnet_Paths.LoweredPath = dt.Rows[i]["LoweredPath"].ToString();
					list.Add(aspnet_Paths);
				}
			}
			return list;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001DA2C File Offset: 0x0001CA2C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000076 RID: 118
		private readonly YunEdu.DAL.aspnet_Paths dal = new YunEdu.DAL.aspnet_Paths();
	}
}
