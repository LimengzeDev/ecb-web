using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200003D RID: 61
	public abstract class StandardRecord : Record
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001DB RID: 475
		protected abstract int DataSize { get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00005604 File Offset: 0x00003804
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00005610 File Offset: 0x00003810
		public override int Serialize(int offset, byte[] data)
		{
			int dataSize = this.DataSize;
			int num = 4 + dataSize;
			LittleEndianByteArrayOutputStream littleEndianByteArrayOutputStream = new LittleEndianByteArrayOutputStream(data, offset, num);
			littleEndianByteArrayOutputStream.WriteShort((int)this.Sid);
			littleEndianByteArrayOutputStream.WriteShort(dataSize);
			this.Serialize(littleEndianByteArrayOutputStream);
			if (littleEndianByteArrayOutputStream.WriteIndex - offset != num)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Error in serialization of (",
					base.GetType().Name,
					"): Incorrect number of bytes written - expected ",
					num,
					" but got ",
					littleEndianByteArrayOutputStream.WriteIndex - offset
				}));
			}
			return num;
		}

		// Token: 0x060001DE RID: 478
		public abstract void Serialize(LittleEndianOutput out1);
	}
}
