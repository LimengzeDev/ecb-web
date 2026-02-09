using System;

namespace NPOI.DDF
{
	// Token: 0x02000409 RID: 1033
	public class EscherPropertyMetaData
	{
		// Token: 0x0600252B RID: 9515 RVA: 0x00070892 File Offset: 0x0006EA92
		public EscherPropertyMetaData(string description)
		{
			this.description = description;
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x000708A1 File Offset: 0x0006EAA1
		public EscherPropertyMetaData(string description, byte type)
		{
			this.description = description;
			this.type = type;
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x000708B7 File Offset: 0x0006EAB7
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x000708BF File Offset: 0x0006EABF
		public byte Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x040012A3 RID: 4771
		public const byte TYPE_UNKNOWN = 0;

		// Token: 0x040012A4 RID: 4772
		public const byte TYPE_bool = 1;

		// Token: 0x040012A5 RID: 4773
		public const byte TYPE_RGB = 2;

		// Token: 0x040012A6 RID: 4774
		public const byte TYPE_SHAPEPATH = 3;

		// Token: 0x040012A7 RID: 4775
		public const byte TYPE_SIMPLE = 4;

		// Token: 0x040012A8 RID: 4776
		public const byte TYPE_ARRAY = 5;

		// Token: 0x040012A9 RID: 4777
		private string description;

		// Token: 0x040012AA RID: 4778
		private byte type;
	}
}
