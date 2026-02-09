using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200036A RID: 874
	public class ContinueRecord : Record, ICloneable
	{
		// Token: 0x06002054 RID: 8276 RVA: 0x0005DCEB File Offset: 0x0005BEEB
		public ContinueRecord()
		{
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0005DCF3 File Offset: 0x0005BEF3
		public ContinueRecord(RecordInputStream in1)
		{
			this.field_1_data = in1.ReadRemainder();
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0005DD08 File Offset: 0x0005BF08
		public sealed override byte[] Serialize()
		{
			byte[] array = new byte[this.field_1_data.Length + 4];
			this.Serialize(0, array);
			return array;
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0005DD2F File Offset: 0x0005BF2F
		public static int Write(byte[] destBuf, int destOffset, byte? initialDataByte, byte[] srcData)
		{
			return ContinueRecord.Write(destBuf, destOffset, initialDataByte, srcData, 0, srcData.Length);
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0005DD40 File Offset: 0x0005BF40
		public static int Write(byte[] destBuf, int destOffset, byte? initialDataByte, byte[] srcData, int srcOffset, int len)
		{
			byte? b = initialDataByte;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			int num2 = len + ((num == null) ? 0 : 1);
			LittleEndian.PutUShort(destBuf, destOffset, 60);
			LittleEndian.PutUShort(destBuf, destOffset + 2, num2);
			int num3 = destOffset + 4;
			byte? b2 = initialDataByte;
			int? num4 = (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null;
			if (num4 != null)
			{
				LittleEndian.PutByte(destBuf, num3, (int)Convert.ToByte(initialDataByte));
				num3++;
			}
			Array.Copy(srcData, srcOffset, destBuf, num3, len);
			return 4 + num2;
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0005DDF0 File Offset: 0x0005BFF0
		public override int Serialize(int offset, byte[] data)
		{
			return ContinueRecord.Write(data, offset, null, this.field_1_data);
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x0600205A RID: 8282 RVA: 0x0005DE13 File Offset: 0x0005C013
		// (set) Token: 0x0600205B RID: 8283 RVA: 0x0005DE1B File Offset: 0x0005C01B
		public byte[] Data
		{
			get
			{
				return this.field_1_data;
			}
			set
			{
				this.field_1_data = value;
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0005DE24 File Offset: 0x0005C024
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CONTINUE RECORD]\n");
			stringBuilder.Append("    .id        = ").Append(StringUtil.ToHexString(60)).Append("\n");
			stringBuilder.Append("[/CONTINUE RECORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x0600205D RID: 8285 RVA: 0x0005DE77 File Offset: 0x0005C077
		public override short Sid
		{
			get
			{
				return 60;
			}
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0005DE7C File Offset: 0x0005C07C
		public override object Clone()
		{
			return new ContinueRecord
			{
				Data = this.field_1_data
			};
		}

		// Token: 0x04000F8B RID: 3979
		public const short sid = 60;

		// Token: 0x04000F8C RID: 3980
		private byte[] field_1_data;
	}
}
