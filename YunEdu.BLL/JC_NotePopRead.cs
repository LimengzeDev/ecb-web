using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002C RID: 44
	public class JC_NotePopRead
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x0000BEE8 File Offset: 0x0000AEE8
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000BF08 File Offset: 0x0000AF08
		public bool Add(JC_NotePopRead model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000BF28 File Offset: 0x0000AF28
		public bool Update(JC_NotePopRead model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000BF48 File Offset: 0x0000AF48
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000BF68 File Offset: 0x0000AF68
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000BF90 File Offset: 0x0000AF90
		public JC_NotePopRead GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000BFB0 File Offset: 0x0000AFB0
		public JC_NotePopRead GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_NotePopReadModel-" + Id;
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
			return (JC_NotePopRead)obj;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000C04C File Offset: 0x0000B04C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000C06C File Offset: 0x0000B06C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000C08C File Offset: 0x0000B08C
		public List<JC_NotePopRead> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000C0C0 File Offset: 0x0000B0C0
		public List<JC_NotePopRead> DataTableToList(DataTable dt)
		{
			List<JC_NotePopRead> list = new List<JC_NotePopRead>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_NotePopRead jc_NotePopRead = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_NotePopRead != null)
					{
						list.Add(jc_NotePopRead);
					}
				}
			}
			return list;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000C138 File Offset: 0x0000B138
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000C158 File Offset: 0x0000B158
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000C178 File Offset: 0x0000B178
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000C19C File Offset: 0x0000B19C
		public bool IsReaded(Guid userId, Guid notePopId)
		{
			return this.dal.IsReaded(userId, notePopId);
		}

		// Token: 0x0400002B RID: 43
		private readonly IJC_NotePopRead dal = DataAccess.CreateJC_NotePopRead();
	}
}
