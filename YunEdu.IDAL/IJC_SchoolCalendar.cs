using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000022 RID: 34
	public interface IJC_SchoolCalendar
	{
		// Token: 0x060001B5 RID: 437
		bool Exists(Guid ID);

		// Token: 0x060001B6 RID: 438
		bool Add(JC_SchoolCalendar model);

		// Token: 0x060001B7 RID: 439
		bool Update(JC_SchoolCalendar model);

		// Token: 0x060001B8 RID: 440
		bool Delete(Guid ID);

		// Token: 0x060001B9 RID: 441
		bool DeleteList(string IDlist);

		// Token: 0x060001BA RID: 442
		JC_SchoolCalendar GetModel(Guid ID);

		// Token: 0x060001BB RID: 443
		JC_SchoolCalendar DataRowToModel(DataRow row);

		// Token: 0x060001BC RID: 444
		DataSet GetList(string strWhere);

		// Token: 0x060001BD RID: 445
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001BE RID: 446
		int GetRecordCount(string strWhere);

		// Token: 0x060001BF RID: 447
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
