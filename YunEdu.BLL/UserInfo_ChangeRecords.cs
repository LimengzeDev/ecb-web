using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000096 RID: 150
	public class UserInfo_ChangeRecords
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x0002D028 File Offset: 0x0002C028
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0002D048 File Offset: 0x0002C048
		public bool Add(YunEdu.Model.UserInfo_ChangeRecords model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0002D068 File Offset: 0x0002C068
		public bool Update(YunEdu.Model.UserInfo_ChangeRecords model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002D088 File Offset: 0x0002C088
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0002D0A8 File Offset: 0x0002C0A8
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0002D0D0 File Offset: 0x0002C0D0
		public YunEdu.Model.UserInfo_ChangeRecords GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0002D0F0 File Offset: 0x0002C0F0
		public YunEdu.Model.UserInfo_ChangeRecords GetModelByCache(Guid ID)
		{
			string cacheKey = "UserInfo_ChangeRecordsModel-" + ID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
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
			return (YunEdu.Model.UserInfo_ChangeRecords)obj;
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0002D18C File Offset: 0x0002C18C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002D1AC File Offset: 0x0002C1AC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002D1CC File Offset: 0x0002C1CC
		public List<YunEdu.Model.UserInfo_ChangeRecords> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0002D200 File Offset: 0x0002C200
		public List<YunEdu.Model.UserInfo_ChangeRecords> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.UserInfo_ChangeRecords> list = new List<YunEdu.Model.UserInfo_ChangeRecords>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.UserInfo_ChangeRecords userInfo_ChangeRecords = this.dal.DataRowToModel(dt.Rows[i]);
					if (userInfo_ChangeRecords != null)
					{
						list.Add(userInfo_ChangeRecords);
					}
				}
			}
			return list;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002D278 File Offset: 0x0002C278
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0002D298 File Offset: 0x0002C298
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0002D2B8 File Offset: 0x0002C2B8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000095 RID: 149
		private readonly YunEdu.DAL.UserInfo_ChangeRecords dal = new YunEdu.DAL.UserInfo_ChangeRecords();
	}
}
