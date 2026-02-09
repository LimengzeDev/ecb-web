using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004B RID: 75
	public class JC_Tests
	{
		// Token: 0x060004E0 RID: 1248 RVA: 0x00011D54 File Offset: 0x00010D54
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00011D74 File Offset: 0x00010D74
		public bool Add(JC_Tests model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00011D94 File Offset: 0x00010D94
		public bool Update(JC_Tests model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00011DB4 File Offset: 0x00010DB4
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00011DD4 File Offset: 0x00010DD4
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00011DFC File Offset: 0x00010DFC
		public JC_Tests GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00011E1C File Offset: 0x00010E1C
		public JC_Tests GetModel(Guid ID, Guid ClassID)
		{
			return this.dal.GetModel(ID, ClassID);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00011E3C File Offset: 0x00010E3C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00011E5C File Offset: 0x00010E5C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00011E7C File Offset: 0x00010E7C
		public List<JC_Tests> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00011EB0 File Offset: 0x00010EB0
		public List<JC_Tests> DataTableToList(DataTable dt)
		{
			List<JC_Tests> list = new List<JC_Tests>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Tests jc_Tests = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Tests != null)
					{
						list.Add(jc_Tests);
					}
				}
			}
			return list;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00011F28 File Offset: 0x00010F28
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00011F48 File Offset: 0x00010F48
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00011F68 File Offset: 0x00010F68
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00011F8C File Offset: 0x00010F8C
		public bool DeleteByTestIdOrClassId(Guid testId, Guid classId)
		{
			return this.dal.DeleteByTestIdOrClassId(testId, classId);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00011FAC File Offset: 0x00010FAC
		public DataSet GetDistinctTestInfos(string strWhere)
		{
			return this.dal.GetDistinctTestInfos(strWhere);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00011FCC File Offset: 0x00010FCC
		public DataSet GetExistTestScore(string strWhere)
		{
			return this.dal.GetExistTestScore(strWhere);
		}

		// Token: 0x0400004A RID: 74
		private readonly IJC_Tests dal = DataAccess.CreateJC_Tests();
	}
}
