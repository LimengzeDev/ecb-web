using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000094 RID: 148
	public class UserInfos_Summarys
	{
		// Token: 0x060009D6 RID: 2518 RVA: 0x0002C408 File Offset: 0x0002B408
		public bool Exists(Guid UserId)
		{
			return this.dal.Exists(UserId);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002C428 File Offset: 0x0002B428
		public bool Add(YunEdu.Model.UserInfos_Summarys model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002C448 File Offset: 0x0002B448
		public bool Update(YunEdu.Model.UserInfos_Summarys model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002C468 File Offset: 0x0002B468
		public bool Delete(Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002C488 File Offset: 0x0002B488
		public bool DeleteList(string UserIdlist)
		{
			return this.dal.DeleteList(UserIdlist);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0002C4A8 File Offset: 0x0002B4A8
		public YunEdu.Model.UserInfos_Summarys GetModel(Guid UserId)
		{
			return this.dal.GetModel(UserId);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002C4C8 File Offset: 0x0002B4C8
		public YunEdu.Model.UserInfos_Summarys GetModelByCache(Guid UserId)
		{
			string cacheKey = "UserInfos_SummarysModel-" + UserId;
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
			return (YunEdu.Model.UserInfos_Summarys)obj;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002C564 File Offset: 0x0002B564
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002C584 File Offset: 0x0002B584
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0002C5A4 File Offset: 0x0002B5A4
		public List<YunEdu.Model.UserInfos_Summarys> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002C5D8 File Offset: 0x0002B5D8
		public List<YunEdu.Model.UserInfos_Summarys> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfos_Summarys> list = new List<YunEdu.Model.UserInfos_Summarys>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfos_Summarys userInfos_Summarys = this.dal.DataRowToModel(dt.Rows[i]);
					if (userInfos_Summarys != null)
					{
						list.Add(userInfos_Summarys);
					}
				}
			}
			return list;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002C650 File Offset: 0x0002B650
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002C670 File Offset: 0x0002B670
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002C690 File Offset: 0x0002B690
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000093 RID: 147
		private readonly YunEdu.DAL.UserInfos_Summarys dal = new YunEdu.DAL.UserInfos_Summarys();
	}
}
