using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000043 RID: 67
	public interface IJK_Manages
	{
		// Token: 0x06000384 RID: 900
		bool Exists(Guid JK_ID);

		// Token: 0x06000385 RID: 901
		bool Add(JK_Manages model);

		// Token: 0x06000386 RID: 902
		bool Update(int sortId, string JK_ID);

		// Token: 0x06000387 RID: 903
		bool Update(JK_Manages model);

		// Token: 0x06000388 RID: 904
		bool Delete(Guid JK_ID);

		// Token: 0x06000389 RID: 905
		bool DeleteList(string JK_IDlist);

		// Token: 0x0600038A RID: 906
		JK_Manages GetModel(Guid JK_ID);

		// Token: 0x0600038B RID: 907
		JK_Manages DataRowToModel(DataRow row);

		// Token: 0x0600038C RID: 908
		DataSet GetList(string strWhere);

		// Token: 0x0600038D RID: 909
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600038E RID: 910
		int GetRecordCount(string strWhere);

		// Token: 0x0600038F RID: 911
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
