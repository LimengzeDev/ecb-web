using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000041 RID: 65
	public abstract class StandardRecord : Record
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000111 RID: 273
		protected abstract int DataSize { get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00007A70 File Offset: 0x00005C70
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007A7C File Offset: 0x00005C7C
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

		// Token: 0x06000114 RID: 276
		public abstract void Serialize(ILittleEndianOutput out1);
	}
}
