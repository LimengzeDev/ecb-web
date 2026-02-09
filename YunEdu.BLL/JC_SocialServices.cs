using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000034 RID: 52
	public class JC_SocialServices
	{
		// Token: 0x06000352 RID: 850 RVA: 0x0000D5B4 File Offset: 0x0000C5B4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000D5D4 File Offset: 0x0000C5D4
		public bool Add(JC_SocialServices model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000D5F4 File Offset: 0x0000C5F4
		public bool Update(JC_SocialServices model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000D614 File Offset: 0x0000C614
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000D634 File Offset: 0x0000C634
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000D65C File Offset: 0x0000C65C
		public JC_SocialServices GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000D67C File Offset: 0x0000C67C
		public JC_SocialServices GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SocialServicesModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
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
			return (JC_SocialServices)obj;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000D718 File Offset: 0x0000C718
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000D738 File Offset: 0x0000C738
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000D758 File Offset: 0x0000C758
		public List<JC_SocialServices> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000D78C File Offset: 0x0000C78C
		public List<JC_SocialServices> DataTableToList(DataTable dt)
		{
			List<JC_SocialServices> list = new List<JC_SocialServices>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SocialServices jc_SocialServices = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SocialServices != null)
					{
						list.Add(jc_SocialServices);
					}
				}
			}
			return list;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000D804 File Offset: 0x0000C804
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D824 File Offset: 0x0000C824
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000D844 File Offset: 0x0000C844
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000033 RID: 51
		private readonly IJC_SocialServices dal = DataAccess.CreateJC_SocialServices();
	}
}
