using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000031 RID: 49
	public class JC_SchoolInfos
	{
		// Token: 0x06000324 RID: 804 RVA: 0x0000CD3C File Offset: 0x0000BD3C
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000CD5C File Offset: 0x0000BD5C
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000CD7C File Offset: 0x0000BD7C
		public bool Add(JC_SchoolInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000CD9C File Offset: 0x0000BD9C
		public bool Update(JC_SchoolInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000CDBC File Offset: 0x0000BDBC
		public bool Delete(int ColumnID)
		{
			return this.dal.Delete(ColumnID);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000CDDC File Offset: 0x0000BDDC
		public bool DeleteList(string ColumnIDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ColumnIDlist, 0L, ','));
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000CE04 File Offset: 0x0000BE04
		public JC_SchoolInfos GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000CE24 File Offset: 0x0000BE24
		public JC_SchoolInfos GetModelByCache(int ColumnID)
		{
			string cacheKey = "JC_SchoolInfosModel-" + ColumnID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ColumnID);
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
			return (JC_SchoolInfos)obj;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000CEC0 File Offset: 0x0000BEC0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000CEE0 File Offset: 0x0000BEE0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000CF00 File Offset: 0x0000BF00
		public List<JC_SchoolInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000CF34 File Offset: 0x0000BF34
		public List<JC_SchoolInfos> DataTableToList(DataTable dt)
		{
			List<JC_SchoolInfos> list = new List<JC_SchoolInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolInfos jc_SchoolInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolInfos != null)
					{
						list.Add(jc_SchoolInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000CFAC File Offset: 0x0000BFAC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000CFCC File Offset: 0x0000BFCC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000CFEC File Offset: 0x0000BFEC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000030 RID: 48
		private readonly IJC_SchoolInfos dal = DataAccess.CreateJC_SchoolInfos();
	}
}
