using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000084 RID: 132
	public class Site_Logs
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x0002289C File Offset: 0x0002189C
		public bool Exists(int logID)
		{
			return this.dal.Exists(logID);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x000228BC File Offset: 0x000218BC
		public int Add(YunEdu.Model.Site_Logs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x000228DC File Offset: 0x000218DC
		public bool Update(YunEdu.Model.Site_Logs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x000228FC File Offset: 0x000218FC
		public bool Delete(int logID)
		{
			return this.dal.Delete(logID);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0002291C File Offset: 0x0002191C
		public bool DeleteList(string logIDlist)
		{
			return this.dal.DeleteList(logIDlist);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0002293C File Offset: 0x0002193C
		public YunEdu.Model.Site_Logs GetModel(int logID)
		{
			return this.dal.GetModel(logID);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0002295C File Offset: 0x0002195C
		public YunEdu.Model.Site_Logs GetModelByCache(int logID)
		{
			string cacheKey = "Site_LogsModel-" + logID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(logID);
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
			return (YunEdu.Model.Site_Logs)obj;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x000229F8 File Offset: 0x000219F8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00022A18 File Offset: 0x00021A18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00022A38 File Offset: 0x00021A38
		public List<YunEdu.Model.Site_Logs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00022A6C File Offset: 0x00021A6C
		public List<YunEdu.Model.Site_Logs> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Site_Logs> list = new List<YunEdu.Model.Site_Logs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Site_Logs site_Logs = new YunEdu.Model.Site_Logs();
					if (dt.Rows[i]["logID"].ToString() != "")
					{
						site_Logs.logID = int.Parse(dt.Rows[i]["logID"].ToString());
					}
					site_Logs.TbName = dt.Rows[i]["TbName"].ToString();
					site_Logs.PrimaryKeyValue = dt.Rows[i]["PrimaryKeyValue"].ToString();
					site_Logs.OtherKeyValue = dt.Rows[i]["OtherKeyValue"].ToString();
					site_Logs.ModifyFields = dt.Rows[i]["ModifyFields"].ToString();
					site_Logs.BeforeValue = dt.Rows[i]["BeforeValue"].ToString();
					site_Logs.ModifiedValue = dt.Rows[i]["ModifiedValue"].ToString();
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						site_Logs.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					site_Logs.Module = dt.Rows[i]["Module"].ToString();
					if (dt.Rows[i]["time"].ToString() != "")
					{
						site_Logs.time = DateTime.Parse(dt.Rows[i]["time"].ToString());
					}
					site_Logs.UserIP = dt.Rows[i]["UserIP"].ToString();
					list.Add(site_Logs);
				}
			}
			return list;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00022CE4 File Offset: 0x00021CE4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000083 RID: 131
		private readonly YunEdu.DAL.Site_Logs dal = new YunEdu.DAL.Site_Logs();
	}
}
