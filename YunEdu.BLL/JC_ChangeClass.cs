using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000016 RID: 22
	public class JC_ChangeClass
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00006A24 File Offset: 0x00005A24
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006A44 File Offset: 0x00005A44
		public bool Add(JC_ChangeClass model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006A64 File Offset: 0x00005A64
		public bool Update(JC_ChangeClass model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006A84 File Offset: 0x00005A84
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006AA4 File Offset: 0x00005AA4
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006ACC File Offset: 0x00005ACC
		public JC_ChangeClass GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006AEC File Offset: 0x00005AEC
		public JC_ChangeClass GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_ChangeClassModel-" + Id;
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
			return (JC_ChangeClass)obj;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006B88 File Offset: 0x00005B88
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006BA8 File Offset: 0x00005BA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006BC8 File Offset: 0x00005BC8
		public List<JC_ChangeClass> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006BFC File Offset: 0x00005BFC
		public List<JC_ChangeClass> DataTableToList(DataTable dt)
		{
			List<JC_ChangeClass> list = new List<JC_ChangeClass>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_ChangeClass jc_ChangeClass = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_ChangeClass != null)
					{
						list.Add(jc_ChangeClass);
					}
				}
			}
			return list;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006C74 File Offset: 0x00005C74
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006C94 File Offset: 0x00005C94
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006CB4 File Offset: 0x00005CB4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000015 RID: 21
		private readonly IJC_ChangeClass dal = DataAccess.CreateJC_ChangeClass();
	}
}
