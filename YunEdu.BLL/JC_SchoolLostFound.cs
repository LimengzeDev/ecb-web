using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000032 RID: 50
	public class JC_SchoolLostFound
	{
		// Token: 0x06000334 RID: 820 RVA: 0x0000D024 File Offset: 0x0000C024
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000D044 File Offset: 0x0000C044
		public bool Add(JC_SchoolLostFound model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000D064 File Offset: 0x0000C064
		public bool Update(JC_SchoolLostFound model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000D084 File Offset: 0x0000C084
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000D0A4 File Offset: 0x0000C0A4
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000D0CC File Offset: 0x0000C0CC
		public JC_SchoolLostFound GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000D0EC File Offset: 0x0000C0EC
		public JC_SchoolLostFound GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SchoolLostFoundModel-" + ID;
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
			return (JC_SchoolLostFound)obj;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000D188 File Offset: 0x0000C188
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000D1A8 File Offset: 0x0000C1A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000D1C8 File Offset: 0x0000C1C8
		public List<JC_SchoolLostFound> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000D1FC File Offset: 0x0000C1FC
		public List<JC_SchoolLostFound> DataTableToList(DataTable dt)
		{
			List<JC_SchoolLostFound> list = new List<JC_SchoolLostFound>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolLostFound jc_SchoolLostFound = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolLostFound != null)
					{
						list.Add(jc_SchoolLostFound);
					}
				}
			}
			return list;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000D274 File Offset: 0x0000C274
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000D294 File Offset: 0x0000C294
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000D2B4 File Offset: 0x0000C2B4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000031 RID: 49
		private readonly IJC_SchoolLostFound dal = DataAccess.CreateJC_SchoolLostFound();
	}
}
