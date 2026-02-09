using System;
using System.Collections;
using NPOI.DDF;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000273 RID: 627
	public class DrawingGroupRecord : AbstractEscherHolderRecord
	{
		// Token: 0x06001697 RID: 5783 RVA: 0x0003D361 File Offset: 0x0003B561
		public DrawingGroupRecord()
		{
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x0003D369 File Offset: 0x0003B569
		public DrawingGroupRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x0003D372 File Offset: 0x0003B572
		protected override string RecordName
		{
			get
			{
				return "MSODRAWINGGROUP";
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x0003D379 File Offset: 0x0003B579
		public override short Sid
		{
			get
			{
				return 235;
			}
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0003D380 File Offset: 0x0003B580
		public override int Serialize(int offset, byte[] data)
		{
			byte[] rawData = base.RawData;
			if (base.EscherRecords.Count == 0 && rawData != null)
			{
				return this.WriteData(offset, data, rawData);
			}
			byte[] array = new byte[this.RawDataSize];
			int num = 0;
			foreach (object obj in base.EscherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.Serialize(num, array);
			}
			return this.WriteData(offset, data, array);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0003D3F4 File Offset: 0x0003B5F4
		public void ProcessChildRecords()
		{
			base.ConvertRawBytesToEscherRecords();
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x0003D3FC File Offset: 0x0003B5FC
		public override int RecordSize
		{
			get
			{
				return DrawingGroupRecord.GrossSizeFromDataSize(this.RawDataSize);
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x0003D40C File Offset: 0x0003B60C
		public int RawDataSize
		{
			get
			{
				IList escherRecords = base.EscherRecords;
				byte[] rawData = base.RawData;
				if (escherRecords.Count == 0 && rawData != null)
				{
					return rawData.Length;
				}
				int num = 0;
				foreach (object obj in escherRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					num += escherRecord.RecordSize;
				}
				return num;
			}
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0003D461 File Offset: 0x0003B661
		public static int GrossSizeFromDataSize(int dataSize)
		{
			return dataSize + ((dataSize - 1) / DrawingGroupRecord.MAX_DATA_SIZE + 1) * 4;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0003D474 File Offset: 0x0003B674
		private int WriteData(int offset, byte[] data, byte[] rawData)
		{
			int num = 0;
			int i = 0;
			while (i < rawData.Length)
			{
				int num2 = Math.Min(rawData.Length - i, DrawingGroupRecord.MAX_DATA_SIZE);
				if (i / DrawingGroupRecord.MAX_DATA_SIZE >= 2)
				{
					this.WriteContinueHeader(data, offset, num2);
				}
				else
				{
					this.WriteHeader(data, offset, num2);
				}
				num += 4;
				offset += 4;
				Array.Copy(rawData, i, data, offset, num2);
				offset += num2;
				i += num2;
				num += num2;
			}
			return num;
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0003D4DC File Offset: 0x0003B6DC
		private void WriteHeader(byte[] data, int offset, int sizeExcludingHeader)
		{
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)sizeExcludingHeader);
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0003D4F6 File Offset: 0x0003B6F6
		private void WriteContinueHeader(byte[] data, int offset, int sizeExcludingHeader)
		{
			LittleEndian.PutShort(data, offset, 60);
			LittleEndian.PutShort(data, 2 + offset, (short)sizeExcludingHeader);
		}

		// Token: 0x040009FB RID: 2555
		public const short sid = 235;

		// Token: 0x040009FC RID: 2556
		private static int MAX_RECORD_SIZE = 8228;

		// Token: 0x040009FD RID: 2557
		private static int MAX_DATA_SIZE = DrawingGroupRecord.MAX_RECORD_SIZE - 4;
	}
}
