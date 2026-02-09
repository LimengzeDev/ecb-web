using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000050 RID: 80
	public interface IPKC_Rooms
	{
		// Token: 0x0600041F RID: 1055
		bool Exists(Guid RoomId);

		// Token: 0x06000420 RID: 1056
		bool Add(PKC_Rooms model);

		// Token: 0x06000421 RID: 1057
		bool Update(PKC_Rooms model);

		// Token: 0x06000422 RID: 1058
		bool Delete(Guid RoomId);

		// Token: 0x06000423 RID: 1059
		bool DeleteList(string RoomIdlist);

		// Token: 0x06000424 RID: 1060
		PKC_Rooms GetModel(Guid RoomId);

		// Token: 0x06000425 RID: 1061
		PKC_Rooms DataRowToModel(DataRow row);

		// Token: 0x06000426 RID: 1062
		DataSet GetList(string strWhere);

		// Token: 0x06000427 RID: 1063
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000428 RID: 1064
		int GetRecordCount(string strWhere);

		// Token: 0x06000429 RID: 1065
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
