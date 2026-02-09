using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001F RID: 31
	public class JC_ElectiveCourses
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x00008F04 File Offset: 0x00007F04
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00008F24 File Offset: 0x00007F24
		public bool Add(JC_ElectiveCourses model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00008F44 File Offset: 0x00007F44
		public bool Update(JC_ElectiveCourses model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008F64 File Offset: 0x00007F64
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00008F84 File Offset: 0x00007F84
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00008FAC File Offset: 0x00007FAC
		public JC_ElectiveCourses GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00008FCC File Offset: 0x00007FCC
		public JC_ElectiveCourses GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_ElectiveCoursesModel-" + ID;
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
			return (JC_ElectiveCourses)obj;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009068 File Offset: 0x00008068
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009088 File Offset: 0x00008088
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000090A8 File Offset: 0x000080A8
		public List<JC_ElectiveCourses> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000090DC File Offset: 0x000080DC
		public List<JC_ElectiveCourses> DataTableToList(DataTable dt)
		{
			List<JC_ElectiveCourses> list = new List<JC_ElectiveCourses>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_ElectiveCourses jc_ElectiveCourses = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_ElectiveCourses != null)
					{
						list.Add(jc_ElectiveCourses);
					}
				}
			}
			return list;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009154 File Offset: 0x00008154
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009174 File Offset: 0x00008174
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00009194 File Offset: 0x00008194
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400001E RID: 30
		private readonly IJC_ElectiveCourses dal = DataAccess.CreateJC_ElectiveCourses();
	}
}
