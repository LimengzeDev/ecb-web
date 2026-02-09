using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000091 RID: 145
	public class UserGroup
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x0002A404 File Offset: 0x00029404
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002A424 File Offset: 0x00029424
		public bool Add(UserGroup model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002A444 File Offset: 0x00029444
		public bool Update(UserGroup model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002A464 File Offset: 0x00029464
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002A484 File Offset: 0x00029484
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0002A4AC File Offset: 0x000294AC
		public UserGroup GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0002A4CC File Offset: 0x000294CC
		public UserGroup GetModelByCache(Guid Id)
		{
			string cacheKey = "UserGroupModel-" + Id;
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
			return (UserGroup)obj;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002A568 File Offset: 0x00029568
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002A588 File Offset: 0x00029588
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002A5A8 File Offset: 0x000295A8
		public List<UserGroup> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0002A5DC File Offset: 0x000295DC
		public List<UserGroup> DataTableToList(DataTable dt)
		{
			List<UserGroup> list = new List<UserGroup>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					UserGroup userGroup = this.dal.DataRowToModel(dt.Rows[i]);
					if (userGroup != null)
					{
						list.Add(userGroup);
					}
				}
			}
			return list;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002A654 File Offset: 0x00029654
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002A674 File Offset: 0x00029674
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002A694 File Offset: 0x00029694
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0002A6B8 File Offset: 0x000296B8
		public DataSet GetList(string strWhere, string fields)
		{
			return this.dal.GetList(strWhere, fields);
		}

		// Token: 0x04000090 RID: 144
		private readonly IUserGroup dal = DataAccess.CreateUserGroup();
	}
}
