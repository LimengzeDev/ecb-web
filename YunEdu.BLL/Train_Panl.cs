using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008D RID: 141
	public class Train_Panl
	{
		// Token: 0x06000966 RID: 2406 RVA: 0x00028210 File Offset: 0x00027210
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00028230 File Offset: 0x00027230
		public bool Exists(int PanlID)
		{
			return this.dal.Exists(PanlID);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002824E File Offset: 0x0002724E
		public void Add(YunEdu.Model.Train_Panl model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00028260 File Offset: 0x00027260
		public bool Update(YunEdu.Model.Train_Panl model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00028280 File Offset: 0x00027280
		public bool Delete(int PanlID)
		{
			return this.dal.Delete(PanlID);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x000282A0 File Offset: 0x000272A0
		public bool DeleteList(string PanlIDlist)
		{
			return this.dal.DeleteList(PanlIDlist);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000282C0 File Offset: 0x000272C0
		public YunEdu.Model.Train_Panl GetModel(int PanlID)
		{
			return this.dal.GetModel(PanlID);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000282E0 File Offset: 0x000272E0
		public YunEdu.Model.Train_Panl GetModelByCache(int PanlID)
		{
			string cacheKey = "Train_PanlModel-" + PanlID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(PanlID);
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
			return (YunEdu.Model.Train_Panl)obj;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002837C File Offset: 0x0002737C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002839C File Offset: 0x0002739C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000283BC File Offset: 0x000273BC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000283DC File Offset: 0x000273DC
		public List<YunEdu.Model.Train_Panl> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00028410 File Offset: 0x00027410
		public List<YunEdu.Model.Train_Panl> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Panl> list = new List<YunEdu.Model.Train_Panl>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Panl train_Panl = new YunEdu.Model.Train_Panl();
					if (dt.Rows[i]["PanlID"].ToString() != "")
					{
						train_Panl.PanlID = int.Parse(dt.Rows[i]["PanlID"].ToString());
					}
					train_Panl.PanlTitle = dt.Rows[i]["PanlTitle"].ToString();
					train_Panl.PanlSummary = dt.Rows[i]["PanlSummary"].ToString();
					if (dt.Rows[i]["PanlScore"].ToString() != "")
					{
						train_Panl.PanlScore = int.Parse(dt.Rows[i]["PanlScore"].ToString());
					}
					list.Add(train_Panl);
				}
			}
			return list;
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00028564 File Offset: 0x00027564
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400008C RID: 140
		private readonly YunEdu.DAL.Train_Panl dal = new YunEdu.DAL.Train_Panl();
	}
}
