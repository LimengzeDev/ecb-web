using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000097 RID: 151
	public class UserInfo_KaoHes
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x0002D2F0 File Offset: 0x0002C2F0
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0002D310 File Offset: 0x0002C310
		public bool Exists(int KaoHeId)
		{
			return this.dal.Exists(KaoHeId);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0002D330 File Offset: 0x0002C330
		public int Add(YunEdu.Model.UserInfo_KaoHes model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0002D350 File Offset: 0x0002C350
		public bool Update(YunEdu.Model.UserInfo_KaoHes model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0002D370 File Offset: 0x0002C370
		public bool Delete(int KaoHeId)
		{
			return this.dal.Delete(KaoHeId);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0002D390 File Offset: 0x0002C390
		public bool DeleteList(string KaoHeIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(KaoHeIdlist, 0L, ','));
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0002D3B8 File Offset: 0x0002C3B8
		public YunEdu.Model.UserInfo_KaoHes GetModel(int KaoHeId)
		{
			return this.dal.GetModel(KaoHeId);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0002D3D8 File Offset: 0x0002C3D8
		public YunEdu.Model.UserInfo_KaoHes GetModelByCache(int KaoHeId)
		{
			string cacheKey = "UserInfo_KaoHesModel-" + KaoHeId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(KaoHeId);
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
			return (YunEdu.Model.UserInfo_KaoHes)obj;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002D474 File Offset: 0x0002C474
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0002D494 File Offset: 0x0002C494
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002D4B4 File Offset: 0x0002C4B4
		public List<YunEdu.Model.UserInfo_KaoHes> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002D4E8 File Offset: 0x0002C4E8
		public List<YunEdu.Model.UserInfo_KaoHes> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfo_KaoHes> list = new List<YunEdu.Model.UserInfo_KaoHes>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfo_KaoHes userInfo_KaoHes = this.dal.DataRowToModel(dt.Rows[i]);
					if (userInfo_KaoHes != null)
					{
						list.Add(userInfo_KaoHes);
					}
				}
			}
			return list;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0002D560 File Offset: 0x0002C560
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002D580 File Offset: 0x0002C580
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002D5A0 File Offset: 0x0002C5A0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000096 RID: 150
		private readonly YunEdu.DAL.UserInfo_KaoHes dal = new YunEdu.DAL.UserInfo_KaoHes();
	}
}
