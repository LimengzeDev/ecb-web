using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000092 RID: 146
	public class UserGroup_detail
	{
		// Token: 0x060009B6 RID: 2486 RVA: 0x0002A6F0 File Offset: 0x000296F0
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002A710 File Offset: 0x00029710
		public bool Add(UserGroup_detail model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002A730 File Offset: 0x00029730
		public bool Update(UserGroup_detail model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0002A750 File Offset: 0x00029750
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002A770 File Offset: 0x00029770
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0002A798 File Offset: 0x00029798
		public UserGroup_detail GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0002A7B8 File Offset: 0x000297B8
		public UserGroup_detail GetModelByCache(Guid Id)
		{
			string cacheKey = "UserGroup_detailModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (UserGroup_detail)obj;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0002A854 File Offset: 0x00029854
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0002A874 File Offset: 0x00029874
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002A894 File Offset: 0x00029894
		public List<UserGroup_detail> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002A8C8 File Offset: 0x000298C8
		public List<UserGroup_detail> DataTableToList(DataTable dt)
		{
			List<UserGroup_detail> list = new List<UserGroup_detail>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					UserGroup_detail userGroup_detail = this.dal.DataRowToModel(dt.Rows[i]);
					if (userGroup_detail != null)
					{
						list.Add(userGroup_detail);
					}
				}
			}
			return list;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0002A940 File Offset: 0x00029940
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0002A960 File Offset: 0x00029960
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002A980 File Offset: 0x00029980
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002A9A4 File Offset: 0x000299A4
		public bool DeleteByGroupId(Guid groupId)
		{
			return this.dal.DeleteByGroupId(groupId);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002A9C4 File Offset: 0x000299C4
		public DataSet GetListByGroupId(Guid groupId)
		{
			return this.dal.GetListByGroupId(groupId);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002A9E4 File Offset: 0x000299E4
		public DataSet GetNodeList(Guid groupId)
		{
			return this.dal.GetNodeList(groupId);
		}

		// Token: 0x04000091 RID: 145
		private readonly IUserGroup_detail dal = DataAccess.CreateUserGroup_detail();
	}
}
