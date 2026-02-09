using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util.CellWalk
{
	// Token: 0x02000557 RID: 1367
	public interface ICellHandler
	{
		// Token: 0x06002DF4 RID: 11764
		void OnCell(ICell cell, ICellWalkContext ctx);
	}
}
