using System;
using System.Collections;
using System.Collections.Generic;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000519 RID: 1305
	public interface ICellRange<T> : IEnumerable<T>, IEnumerable where T : ICell
	{
		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002CE0 RID: 11488
		int Width { get; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002CE1 RID: 11489
		int Height { get; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002CE2 RID: 11490
		int Size { get; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06002CE3 RID: 11491
		string ReferenceText { get; }

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002CE4 RID: 11492
		T TopLeftCell { get; }

		// Token: 0x06002CE5 RID: 11493
		T GetCell(int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002CE6 RID: 11494
		T[] FlattenedCells { get; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002CE7 RID: 11495
		T[][] Cells { get; }
	}
}
