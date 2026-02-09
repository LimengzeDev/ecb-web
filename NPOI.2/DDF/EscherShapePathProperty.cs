using System;

namespace NPOI.DDF
{
	// Token: 0x02000343 RID: 835
	public class EscherShapePathProperty : EscherSimpleProperty
	{
		// Token: 0x06001F82 RID: 8066 RVA: 0x0005B5AB File Offset: 0x000597AB
		public EscherShapePathProperty(short propertyNumber, int shapePath) : base(propertyNumber, false, false, shapePath)
		{
		}

		// Token: 0x04000F23 RID: 3875
		public const int LINE_OF_STRAIGHT_SEGMENTS = 0;

		// Token: 0x04000F24 RID: 3876
		public const int CLOSED_POLYGON = 1;

		// Token: 0x04000F25 RID: 3877
		public const int CURVES = 2;

		// Token: 0x04000F26 RID: 3878
		public const int CLOSED_CURVES = 3;

		// Token: 0x04000F27 RID: 3879
		public const int COMPLEX = 4;
	}
}
