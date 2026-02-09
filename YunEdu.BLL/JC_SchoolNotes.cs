using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000033 RID: 51
	public class JC_SchoolNotes
	{
		// Token: 0x06000343 RID: 835 RVA: 0x0000D2EC File Offset: 0x0000C2EC
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000D30C File Offset: 0x0000C30C
		public bool Add(JC_SchoolNotes model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000D32C File Offset: 0x0000C32C
		public bool Update(JC_SchoolNotes model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000D34C File Offset: 0x0000C34C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000D36C File Offset: 0x0000C36C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000D394 File Offset: 0x0000C394
		public JC_SchoolNotes GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000D3B4 File Offset: 0x0000C3B4
		public JC_SchoolNotes GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SchoolNotesModel-" + ID;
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
			return (JC_SchoolNotes)obj;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000D450 File Offset: 0x0000C450
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000D470 File Offset: 0x0000C470
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000D490 File Offset: 0x0000C490
		public List<JC_SchoolNotes> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000D4C4 File Offset: 0x0000C4C4
		public List<JC_SchoolNotes> DataTableToList(DataTable dt)
		{
			List<JC_SchoolNotes> list = new List<JC_SchoolNotes>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolNotes jc_SchoolNotes = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolNotes != null)
					{
						list.Add(jc_SchoolNotes);
					}
				}
			}
			return list;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000D53C File Offset: 0x0000C53C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000D55C File Offset: 0x0000C55C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000D57C File Offset: 0x0000C57C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000032 RID: 50
		private readonly IJC_SchoolNotes dal = DataAccess.CreateJC_SchoolNotes();
	}
}
