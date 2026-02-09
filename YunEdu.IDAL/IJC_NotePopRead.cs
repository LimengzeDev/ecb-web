using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000020 RID: 32
	public interface IJC_NotePopRead
	{
		// Token: 0x0600019E RID: 414
		bool Exists(Guid Id);

		// Token: 0x0600019F RID: 415
		bool Add(JC_NotePopRead model);

		// Token: 0x060001A0 RID: 416
		bool Update(JC_NotePopRead model);

		// Token: 0x060001A1 RID: 417
		bool Delete(Guid Id);

		// Token: 0x060001A2 RID: 418
		bool DeleteList(string Idlist);

		// Token: 0x060001A3 RID: 419
		JC_NotePopRead GetModel(Guid Id);

		// Token: 0x060001A4 RID: 420
		JC_NotePopRead DataRowToModel(DataRow row);

		// Token: 0x060001A5 RID: 421
		DataSet GetList(string strWhere);

		// Token: 0x060001A6 RID: 422
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001A7 RID: 423
		int GetRecordCount(string strWhere);

		// Token: 0x060001A8 RID: 424
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060001A9 RID: 425
		bool IsReaded(Guid userId, Guid notePopId);
	}
}
