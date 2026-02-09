using System;

namespace NPOI.DDF
{
	// Token: 0x02000134 RID: 308
	public class EscherPropertyMetaData
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x0002286F File Offset: 0x00020A6F
		public EscherPropertyMetaData(string description)
		{
			this.description = description;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002287E File Offset: 0x00020A7E
		public EscherPropertyMetaData(string description, byte type)
		{
			this.description = description;
			this.type = type;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00022894 File Offset: 0x00020A94
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0002289C File Offset: 0x00020A9C
		public byte Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x04000673 RID: 1651
		public const byte TYPE_UNKNOWN = 0;

		// Token: 0x04000674 RID: 1652
		public const byte TYPE_bool = 1;

		// Token: 0x04000675 RID: 1653
		public const byte TYPE_RGB = 2;

		// Token: 0x04000676 RID: 1654
		public const byte TYPE_SHAPEPATH = 3;

		// Token: 0x04000677 RID: 1655
		public const byte TYPE_SIMPLE = 4;

		// Token: 0x04000678 RID: 1656
		public const byte TYPE_ARRAY = 5;

		// Token: 0x04000679 RID: 1657
		private string description;

		// Token: 0x0400067A RID: 1658
		private byte type;
	}
}
