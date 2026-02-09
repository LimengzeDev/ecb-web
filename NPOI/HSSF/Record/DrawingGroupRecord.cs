using System;
using System.Collections;
using NPOI.DDF;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024C RID: 588
	public class DrawingGroupRecord : AbstractEscherHolderRecord
	{
		// Token: 0x06001528 RID: 5416 RVA: 0x0004D02C File Offset: 0x0004B22C
		public DrawingGroupRecord()
		{
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0004D034 File Offset: 0x0004B234
		public DrawingGroupRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0004D03D File Offset: 0x0004B23D
		protected override string RecordName
		{
			get
			{
				return "MSODRAWINGGROUP";
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0004D044 File Offset: 0x0004B244
		public override short Sid
		{
			get
			{
				return 235;
			}
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0004D04C File Offset: 0x0004B24C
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
				num += escherRecord.Serialize(num, array, new NullEscherSerializationListener());
			}
			return this.WriteData(offset, data, array);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0004D0CA File Offset: 0x0004B2CA
		public void ProcessChildRecords()
		{
			base.ConvertRawBytesToEscherRecords();
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0004D0D2 File Offset: 0x0004B2D2
		public override int RecordSize
		{
			get
			{
				return DrawingGroupRecord.GrossSizeFromDataSize(this.RawDataSize);
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0004D0E0 File Offset: 0x0004B2E0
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

		// Token: 0x06001530 RID: 5424 RVA: 0x0004D135 File Offset: 0x0004B335
		public static int GrossSizeFromDataSize(int dataSize)
		{
			return dataSize + ((dataSize - 1) / 8224 + 1) * 4;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0004D148 File Offset: 0x0004B348
		private int WriteData(int offset, byte[] data, byte[] rawData)
		{
			int num = 0;
			int i = 0;
			while (i < rawData.Length)
			{
				int num2 = Math.Min(rawData.Length - i, 8224);
				if (i / 8224 >= 2)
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

		// Token: 0x06001532 RID: 5426 RVA: 0x0004D1B0 File Offset: 0x0004B3B0
		private void WriteHeader(byte[] data, int offset, int sizeExcludingHeader)
		{
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)sizeExcludingHeader);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0004D1CA File Offset: 0x0004B3CA
		private void WriteContinueHeader(byte[] data, int offset, int sizeExcludingHeader)
		{
			LittleEndian.PutShort(data, offset, 60);
			LittleEndian.PutShort(data, 2 + offset, (short)sizeExcludingHeader);
		}

		// Token: 0x04000BCA RID: 3018
		public const short sid = 235;

		// Token: 0x04000BCB RID: 3019
		private const int MAX_RECORD_SIZE = 8228;

		// Token: 0x04000BCC RID: 3020
		private const int MAX_DATA_SIZE = 8224;
	}
}
