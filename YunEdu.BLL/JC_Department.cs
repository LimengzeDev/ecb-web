using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001B RID: 27
	public class JC_Department
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00007988 File Offset: 0x00006988
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000079A8 File Offset: 0x000069A8
		public bool Exists(int ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000079C8 File Offset: 0x000069C8
		public bool Add(JC_Department model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000079E8 File Offset: 0x000069E8
		public bool Update(JC_Department model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00007A08 File Offset: 0x00006A08
		public bool Delete(int ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00007A28 File Offset: 0x00006A28
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00007A50 File Offset: 0x00006A50
		public JC_Department GetModel(int ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00007A70 File Offset: 0x00006A70
		public JC_Department GetModelByCache(int ID)
		{
			string cacheKey = "JC_DepartmentModel-" + ID;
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
			return (JC_Department)obj;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00007B0C File Offset: 0x00006B0C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007B2C File Offset: 0x00006B2C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00007B4C File Offset: 0x00006B4C
		public List<JC_Department> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007B80 File Offset: 0x00006B80
		public List<JC_Department> DataTableToList(DataTable dt)
		{
			List<JC_Department> list = new List<JC_Department>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Department jc_Department = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Department != null)
					{
						list.Add(jc_Department);
					}
				}
			}
			return list;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007BF8 File Offset: 0x00006BF8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00007C18 File Offset: 0x00006C18
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007C38 File Offset: 0x00006C38
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007C5C File Offset: 0x00006C5C
		public bool Add(JC_Department model, ref int deptId)
		{
			return this.dal.Add(model, ref deptId);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007C7C File Offset: 0x00006C7C
		public bool DeleteByColumnId(int columnId)
		{
			return this.dal.DeleteByColumnId(columnId);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00007C9C File Offset: 0x00006C9C
		public DataSet GetList(int columnId)
		{
			return this.dal.GetList(columnId);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00007CBC File Offset: 0x00006CBC
		public DataSet GetList(int columnId, int parentId)
		{
			return this.dal.GetList(columnId, parentId);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00007CDC File Offset: 0x00006CDC
		public DataSet GetListByDepth(int columnId, int depth)
		{
			return this.dal.GetListByDepth(columnId, depth);
		}

		// Token: 0x0400001A RID: 26
		private readonly IJC_Department dal = DataAccess.CreateJC_Department();
	}
}
