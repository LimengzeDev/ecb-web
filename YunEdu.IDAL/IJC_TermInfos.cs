using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003A RID: 58
	public interface IJC_TermInfos
	{
		// Token: 0x060002EB RID: 747
		bool Exists(Guid ID);

		// Token: 0x060002EC RID: 748
		bool Add(JC_TermInfos model);

		// Token: 0x060002ED RID: 749
		bool Update(JC_TermInfos model);

		// Token: 0x060002EE RID: 750
		bool Delete(Guid ID);

		// Token: 0x060002EF RID: 751
		bool DeleteList(string IDlist);

		// Token: 0x060002F0 RID: 752
		JC_TermInfos GetModel(Guid ID);

		// Token: 0x060002F1 RID: 753
		JC_TermInfos DataRowToModel(DataRow row);

		// Token: 0x060002F2 RID: 754
		DataSet GetList(string strWhere);

		// Token: 0x060002F3 RID: 755
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002F4 RID: 756
		int GetRecordCount(string strWhere);

		// Token: 0x060002F5 RID: 757
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060002F6 RID: 758
		DataSet GetCurrentTerm(string SchoolColumnId);

		// Token: 0x060002F7 RID: 759
		bool Exists(int schoolColumnId, string schoolYear, string TypeCode, Guid termId);

		// Token: 0x060002F8 RID: 760
		DataSet GetHistoryList(int schoolColumnId);

		// Token: 0x060002F9 RID: 761
		DataSet GetTermList(int schoolColumnId);

		// Token: 0x060002FA RID: 762
		string GetTermName(Guid id);
	}
}
