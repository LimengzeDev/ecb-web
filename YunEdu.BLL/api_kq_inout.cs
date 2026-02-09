using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000002 RID: 2
	public class api_kq_inout
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00001068
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002088 File Offset: 0x00001088
		public bool Add(YunEdu.Model.api_kq_inout model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020A8 File Offset: 0x000010A8
		public bool Update(YunEdu.Model.api_kq_inout model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020C8 File Offset: 0x000010C8
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020E8 File Offset: 0x000010E8
		public YunEdu.Model.api_kq_inout GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002108 File Offset: 0x00001108
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002128 File Offset: 0x00001128
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002148 File Offset: 0x00001148
		public List<YunEdu.Model.api_kq_inout> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000217C File Offset: 0x0000117C
		public List<YunEdu.Model.api_kq_inout> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.api_kq_inout> list = new List<YunEdu.Model.api_kq_inout>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.api_kq_inout api_kq_inout = this.dal.DataRowToModel(dt.Rows[i]);
					if (api_kq_inout != null)
					{
						list.Add(api_kq_inout);
					}
				}
			}
			return list;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021F4 File Offset: 0x000011F4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002214 File Offset: 0x00001214
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002234 File Offset: 0x00001234
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000001 RID: 1
		private readonly YunEdu.DAL.api_kq_inout dal = new YunEdu.DAL.api_kq_inout();
	}
}
