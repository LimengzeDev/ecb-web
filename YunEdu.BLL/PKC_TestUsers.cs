using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000063 RID: 99
	public class PKC_TestUsers
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x0001759C File Offset: 0x0001659C
		public bool Exists(Guid TestUserId)
		{
			return this.dal.Exists(TestUserId);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000175BC File Offset: 0x000165BC
		public bool Add(PKC_TestUsers model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000175DC File Offset: 0x000165DC
		public bool Update(PKC_TestUsers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000175FC File Offset: 0x000165FC
		public bool Delete(Guid TestUserId)
		{
			return this.dal.Delete(TestUserId);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001761C File Offset: 0x0001661C
		public bool DeleteList(string TestUserIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(TestUserIdlist, 0L, ','));
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00017644 File Offset: 0x00016644
		public PKC_TestUsers GetModel(Guid TestUserId)
		{
			return this.dal.GetModel(TestUserId);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00017664 File Offset: 0x00016664
		public PKC_TestUsers GetModelByCache(Guid TestUserId)
		{
			string cacheKey = "PKC_TestUsersModel-" + TestUserId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TestUserId);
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
			return (PKC_TestUsers)obj;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00017700 File Offset: 0x00016700
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00017720 File Offset: 0x00016720
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00017740 File Offset: 0x00016740
		public List<PKC_TestUsers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00017774 File Offset: 0x00016774
		public List<PKC_TestUsers> DataTableToList(DataTable dt)
		{
			List<PKC_TestUsers> list = new List<PKC_TestUsers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_TestUsers pkc_TestUsers = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_TestUsers != null)
					{
						list.Add(pkc_TestUsers);
					}
				}
			}
			return list;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000177EC File Offset: 0x000167EC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001780C File Offset: 0x0001680C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001782C File Offset: 0x0001682C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00017850 File Offset: 0x00016850
		public DataTable getAllStudent(Guid TestId)
		{
			return this.dal.getAllStudent(TestId);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00017870 File Offset: 0x00016870
		public bool DeleteByTestId(Guid guid)
		{
			return this.dal.DeleteByTestId(guid);
		}

		// Token: 0x04000062 RID: 98
		private readonly IPKC_TestUsers dal = DataAccess.CreatePKC_TestUsers();
	}
}
