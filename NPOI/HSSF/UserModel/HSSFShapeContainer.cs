using System;
using System.Collections;
using System.Collections.Generic;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003A7 RID: 935
	public interface HSSFShapeContainer : IEnumerable<HSSFShape>, IEnumerable
	{
		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060023C5 RID: 9157
		IList<HSSFShape> Children { get; }

		// Token: 0x060023C6 RID: 9158
		void AddShape(HSSFShape shape);

		// Token: 0x060023C7 RID: 9159
		void SetCoordinates(int x1, int y1, int x2, int y2);

		// Token: 0x060023C8 RID: 9160
		void Clear();

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060023C9 RID: 9161
		int X1 { get; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060023CA RID: 9162
		int Y1 { get; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x060023CB RID: 9163
		int X2 { get; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060023CC RID: 9164
		int Y2 { get; }

		// Token: 0x060023CD RID: 9165
		bool RemoveShape(HSSFShape shape);
	}
}
