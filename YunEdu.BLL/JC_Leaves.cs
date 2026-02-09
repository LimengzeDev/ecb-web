using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000026 RID: 38
	public class JC_Leaves
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0000A5F4 File Offset: 0x000095F4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000A614 File Offset: 0x00009614
		public bool Add(JC_Leaves model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000A634 File Offset: 0x00009634
		public bool Update(JC_Leaves model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000A654 File Offset: 0x00009654
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000A674 File Offset: 0x00009674
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000A69C File Offset: 0x0000969C
		public JC_Leaves GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000A6BC File Offset: 0x000096BC
		public JC_Leaves GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_LeavesModel-" + ID;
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
			return (JC_Leaves)obj;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000A758 File Offset: 0x00009758
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000A778 File Offset: 0x00009778
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000A798 File Offset: 0x00009798
		public List<JC_Leaves> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000A7CC File Offset: 0x000097CC
		public List<JC_Leaves> DataTableToList(DataTable dt)
		{
			List<JC_Leaves> list = new List<JC_Leaves>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Leaves jc_Leaves = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Leaves != null)
					{
						list.Add(jc_Leaves);
					}
				}
			}
			return list;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000A844 File Offset: 0x00009844
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000A864 File Offset: 0x00009864
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000A884 File Offset: 0x00009884
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000A8A8 File Offset: 0x000098A8
		public bool AddStudent(JC_Leaves mode)
		{
			return this.dal.AddStudent(mode);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000A8C8 File Offset: 0x000098C8
		public bool AddTeacher(JC_Leaves mode)
		{
			return this.dal.AddTeacher(mode);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000A8E8 File Offset: 0x000098E8
		public bool UpdateLeaves(JC_Leaves mode)
		{
			return this.dal.UpdateLeaves(mode);
		}

		// Token: 0x04000025 RID: 37
		private readonly IJC_Leaves dal = DataAccess.CreateJC_Leaves();
	}
}
