using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000019 RID: 25
	public class JC_ClassNotes
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000731C File Offset: 0x0000631C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000733C File Offset: 0x0000633C
		public bool Add(JC_ClassNotes model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000735C File Offset: 0x0000635C
		public bool Update(JC_ClassNotes model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000737C File Offset: 0x0000637C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000739C File Offset: 0x0000639C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000073C4 File Offset: 0x000063C4
		public JC_ClassNotes GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000073E4 File Offset: 0x000063E4
		public JC_ClassNotes GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_ClassNotesModel-" + ID;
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
			return (JC_ClassNotes)obj;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007480 File Offset: 0x00006480
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000074A0 File Offset: 0x000064A0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000074C0 File Offset: 0x000064C0
		public List<JC_ClassNotes> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000074F4 File Offset: 0x000064F4
		public List<JC_ClassNotes> DataTableToList(DataTable dt)
		{
			List<JC_ClassNotes> list = new List<JC_ClassNotes>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_ClassNotes jc_ClassNotes = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_ClassNotes != null)
					{
						list.Add(jc_ClassNotes);
					}
				}
			}
			return list;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000756C File Offset: 0x0000656C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000758C File Offset: 0x0000658C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000075AC File Offset: 0x000065AC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000075D0 File Offset: 0x000065D0
		public DataSet GetDetailInfo(Guid id)
		{
			return this.dal.GetDetailInfo(id);
		}

		// Token: 0x04000018 RID: 24
		private readonly IJC_ClassNotes dal = DataAccess.CreateJC_ClassNotes();
	}
}
