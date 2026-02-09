using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class HSSFSimpleShape : HSSFShape
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x00007B33 File Offset: 0x00005D33
		public HSSFSimpleShape(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00007B44 File Offset: 0x00005D44
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00007B4C File Offset: 0x00005D4C
		public int ShapeType
		{
			get
			{
				return this.shapeType;
			}
			set
			{
				this.shapeType = value;
			}
		}

		// Token: 0x04000173 RID: 371
		public const short OBJECT_TYPE_LINE = 1;

		// Token: 0x04000174 RID: 372
		public const short OBJECT_TYPE_RECTANGLE = 2;

		// Token: 0x04000175 RID: 373
		public const short OBJECT_TYPE_OVAL = 3;

		// Token: 0x04000176 RID: 374
		public const short OBJECT_TYPE_PICTURE = 8;

		// Token: 0x04000177 RID: 375
		public const short OBJECT_TYPE_COMMENT = 25;

		// Token: 0x04000178 RID: 376
		private int shapeType = 1;
	}
}
