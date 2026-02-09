using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000017 RID: 23
	public class JC_ClassInfos
	{
		// Token: 0x0600015A RID: 346 RVA: 0x00006CEC File Offset: 0x00005CEC
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006D0C File Offset: 0x00005D0C
		public bool Add(JC_ClassInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006D2C File Offset: 0x00005D2C
		public bool Update(JC_ClassInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006D4C File Offset: 0x00005D4C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006D6C File Offset: 0x00005D6C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006D94 File Offset: 0x00005D94
		public JC_ClassInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006DB4 File Offset: 0x00005DB4
		public JC_ClassInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_ClassInfosModel-" + ID;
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
			return (JC_ClassInfos)obj;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006E50 File Offset: 0x00005E50
		public DataSet GetList(string strWhere, string Field = "*", string SortOrder = "OrderId")
		{
			return this.dal.GetList(strWhere, Field, SortOrder);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006E70 File Offset: 0x00005E70
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006E90 File Offset: 0x00005E90
		public List<JC_ClassInfos> GetModelList(string strWhere, string Field = "*", string SortOrder = "OrderId")
		{
			DataSet list = this.dal.GetList(strWhere, Field, SortOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006EC4 File Offset: 0x00005EC4
		public List<JC_ClassInfos> DataTableToList(DataTable dt)
		{
			List<JC_ClassInfos> list = new List<JC_ClassInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_ClassInfos jc_ClassInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_ClassInfos != null)
					{
						list.Add(jc_ClassInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006F3C File Offset: 0x00005F3C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006F5C File Offset: 0x00005F5C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006F80 File Offset: 0x00005F80
		public bool Update(string strSet, string strWhere)
		{
			return this.dal.Update(strSet, strWhere);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006FA0 File Offset: 0x00005FA0
		public bool DeleteAll(Guid ClassID)
		{
			return this.dal.DeleteAll(ClassID);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006FC0 File Offset: 0x00005FC0
		public JC_ClassInfos GetModel(string className, string schoolId)
		{
			return this.dal.GetModel(className, schoolId);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006FE0 File Offset: 0x00005FE0
		public DataSet GetClassByTeacherNo(string TeacherNo)
		{
			return this.dal.GetClassByTeacherNo(TeacherNo);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007000 File Offset: 0x00006000
		public DataSet GetListByOrder(string ColumnID)
		{
			return this.dal.GetListByOrder(ColumnID);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007020 File Offset: 0x00006020
		public string GetClassName(Guid id)
		{
			return this.dal.GetClassName(id);
		}

		// Token: 0x04000016 RID: 22
		private readonly IJC_ClassInfos dal = DataAccess.CreateJC_ClassInfos();
	}
}
