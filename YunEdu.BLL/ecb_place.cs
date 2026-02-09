using System;
using System.Data;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000012 RID: 18
	public class ecb_place
	{
		// Token: 0x06000122 RID: 290 RVA: 0x0000643C File Offset: 0x0000543C
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000645C File Offset: 0x0000545C
		public int Add(YunEdu.Model.ecb_place model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000647C File Offset: 0x0000547C
		public bool Update(YunEdu.Model.ecb_place model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000649C File Offset: 0x0000549C
		public bool Delete(int Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000064BC File Offset: 0x000054BC
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000064DC File Offset: 0x000054DC
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(Idlist);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000064FC File Offset: 0x000054FC
		public YunEdu.Model.ecb_place GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000651C File Offset: 0x0000551C
		public YunEdu.Model.ecb_place DataRowToModel(DataRow row)
		{
			return this.dal.DataRowToModel(row);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000653C File Offset: 0x0000553C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000655C File Offset: 0x0000555C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000657C File Offset: 0x0000557C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000659C File Offset: 0x0000559C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000065C0 File Offset: 0x000055C0
		public DataSet GetList(int columnId)
		{
			return this.dal.GetList(columnId);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000065E0 File Offset: 0x000055E0
		public DataSet GetClassPlaceList(int columnId)
		{
			return this.dal.GetClassPlaceList(columnId);
		}

		// Token: 0x04000011 RID: 17
		private readonly YunEdu.DAL.ecb_place dal = new YunEdu.DAL.ecb_place();
	}
}
