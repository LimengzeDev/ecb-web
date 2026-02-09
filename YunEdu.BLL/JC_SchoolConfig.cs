using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002F RID: 47
	public class JC_SchoolConfig
	{
		// Token: 0x06000304 RID: 772 RVA: 0x0000C764 File Offset: 0x0000B764
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000C784 File Offset: 0x0000B784
		public bool Add(JC_SchoolConfig model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000C7A4 File Offset: 0x0000B7A4
		public bool Update(JC_SchoolConfig model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000C7C4 File Offset: 0x0000B7C4
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000C7E4 File Offset: 0x0000B7E4
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000C80C File Offset: 0x0000B80C
		public JC_SchoolConfig GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000C82C File Offset: 0x0000B82C
		public JC_SchoolConfig GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SchoolConfigModel-" + ID;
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
			return (JC_SchoolConfig)obj;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C8C8 File Offset: 0x0000B8C8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C8E8 File Offset: 0x0000B8E8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C908 File Offset: 0x0000B908
		public List<JC_SchoolConfig> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000C93C File Offset: 0x0000B93C
		public List<JC_SchoolConfig> DataTableToList(DataTable dt)
		{
			List<JC_SchoolConfig> list = new List<JC_SchoolConfig>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolConfig jc_SchoolConfig = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolConfig != null)
					{
						list.Add(jc_SchoolConfig);
					}
				}
			}
			return list;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C9B4 File Offset: 0x0000B9B4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000C9D4 File Offset: 0x0000B9D4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C9F4 File Offset: 0x0000B9F4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000CA18 File Offset: 0x0000BA18
		public JC_SchoolConfig GetModel(string columnId, string enterSchoolYear)
		{
			return this.dal.GetModel(columnId, enterSchoolYear);
		}

		// Token: 0x0400002E RID: 46
		private readonly IJC_SchoolConfig dal = DataAccess.CreateJC_SchoolConfig();
	}
}
