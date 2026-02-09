using System;

namespace NPOI.DDF
{
	// Token: 0x02000137 RID: 311
	public class EscherShapePathProperty : EscherSimpleProperty
	{
		// Token: 0x06000885 RID: 2181 RVA: 0x0002298B File Offset: 0x00020B8B
		public EscherShapePathProperty(short propertyNumber, int shapePath) : base(propertyNumber, false, false, shapePath)
		{
		}

		// Token: 0x0400067B RID: 1659
		public const int LINE_OF_STRAIGHT_SEGMENTS = 0;

		// Token: 0x0400067C RID: 1660
		public const int CLOSED_POLYGON = 1;

		// Token: 0x0400067D RID: 1661
		public const int CURVES = 2;

		// Token: 0x0400067E RID: 1662
		public const int CLOSED_CURVES = 3;

		// Token: 0x0400067F RID: 1663
		public const int COMPLEX = 4;
	}
}
