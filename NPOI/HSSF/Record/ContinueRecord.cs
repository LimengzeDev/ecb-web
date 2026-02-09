using System;
using System.Globalization;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000237 RID: 567
	public class ContinueRecord : StandardRecord, ICloneable
	{
		// Token: 0x06001464 RID: 5220 RVA: 0x0004B503 File Offset: 0x00049703
		private ContinueRecord()
		{
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0004B50B File Offset: 0x0004970B
		public ContinueRecord(byte[] data)
		{
			this.field_1_data = data;
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0004B51A File Offset: 0x0004971A
		public ContinueRecord(RecordInputStream in1)
		{
			this.field_1_data = in1.ReadRemainder();
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x0004B52E File Offset: 0x0004972E
		protected override int DataSize
		{
			get
			{
				return this.field_1_data.Length;
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0004B538 File Offset: 0x00049738
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this.field_1_data);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0004B546 File Offset: 0x00049746
		[Obsolete]
		public static int Write(byte[] destBuf, int destOffset, byte? initialDataByte, byte[] srcData)
		{
			return ContinueRecord.Write(destBuf, destOffset, initialDataByte, srcData, 0, srcData.Length);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0004B558 File Offset: 0x00049758
		[Obsolete]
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
				LittleEndian.PutByte(destBuf, num3, (int)Convert.ToByte(initialDataByte, CultureInfo.InvariantCulture));
				num3++;
			}
			Array.Copy(srcData, srcOffset, destBuf, num3, len);
			return 4 + num2;
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x0004B60A File Offset: 0x0004980A
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x0004B612 File Offset: 0x00049812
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

		// Token: 0x0600146D RID: 5229 RVA: 0x0004B61C File Offset: 0x0004981C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CONTINUE RECORD]\n");
			stringBuilder.Append("    .data        = ").Append(StringUtil.ToHexString(60)).Append("\n");
			stringBuilder.Append("[/CONTINUE RECORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0004B66F File Offset: 0x0004986F
		public override short Sid
		{
			get
			{
				return 60;
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0004B674 File Offset: 0x00049874
		public override object Clone()
		{
			return new ContinueRecord
			{
				Data = this.field_1_data
			};
		}

		// Token: 0x04000B8B RID: 2955
		public const short sid = 60;

		// Token: 0x04000B8C RID: 2956
		private byte[] field_1_data;
	}
}
