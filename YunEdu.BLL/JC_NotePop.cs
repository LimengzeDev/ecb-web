using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002B RID: 43
	public class JC_NotePop
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0000BBA8 File Offset: 0x0000ABA8
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000BBC8 File Offset: 0x0000ABC8
		public bool Add(JC_NotePop model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000BBE8 File Offset: 0x0000ABE8
		public bool Update(JC_NotePop model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000BC08 File Offset: 0x0000AC08
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000BC28 File Offset: 0x0000AC28
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000BC50 File Offset: 0x0000AC50
		public JC_NotePop GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000BC70 File Offset: 0x0000AC70
		public JC_NotePop GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_NotePopModel-" + Id;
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
			return (JC_NotePop)obj;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000BD0C File Offset: 0x0000AD0C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000BD2C File Offset: 0x0000AD2C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000BD4C File Offset: 0x0000AD4C
		public List<JC_NotePop> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000BD80 File Offset: 0x0000AD80
		public List<JC_NotePop> DataTableToList(DataTable dt)
		{
			List<JC_NotePop> list = new List<JC_NotePop>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_NotePop jc_NotePop = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_NotePop != null)
					{
						list.Add(jc_NotePop);
					}
				}
			}
			return list;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000BDF8 File Offset: 0x0000ADF8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000BE18 File Offset: 0x0000AE18
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000BE38 File Offset: 0x0000AE38
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000BE5C File Offset: 0x0000AE5C
		public JC_NotePop GetEnabled(int columnId)
		{
			return this.dal.GetEnabled(columnId);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000BE7C File Offset: 0x0000AE7C
		public bool SetDisabled(Guid id)
		{
			bool result = false;
			JC_NotePop model = this.GetModel(id);
			if (model != null)
			{
				model.IsEnable = false;
				result = this.Update(model);
			}
			return result;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000BEB4 File Offset: 0x0000AEB4
		public bool SetEnabled(Guid id)
		{
			return this.dal.SetEnabled(id);
		}

		// Token: 0x0400002A RID: 42
		private readonly IJC_NotePop dal = DataAccess.CreateJC_NotePop();
	}
}
