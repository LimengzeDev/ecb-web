using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024D RID: 589
	public class DrawingRecord : StandardRecord
	{
		// Token: 0x06001534 RID: 5428 RVA: 0x0004D1E0 File Offset: 0x0004B3E0
		public DrawingRecord()
		{
			this.recordData = DrawingRecord.EMPTY_BYTE_ARRAY;
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0004D1F3 File Offset: 0x0004B3F3
		public DrawingRecord(RecordInputStream in1)
		{
			this.recordData = in1.ReadRemainder();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0004D207 File Offset: 0x0004B407
		[Obsolete]
		public void ProcessContinueRecord(byte[] record)
		{
			this.contd = record;
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0004D210 File Offset: 0x0004B410
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this.recordData);
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x0004D21E File Offset: 0x0004B41E
		protected override int DataSize
		{
			get
			{
				return this.recordData.Length;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x0004D228 File Offset: 0x0004B428
		public override short Sid
		{
			get
			{
				return 236;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x0004D22F File Offset: 0x0004B42F
		// (set) Token: 0x0600153B RID: 5435 RVA: 0x0004D237 File Offset: 0x0004B437
		public byte[] Data
		{
			get
			{
				return this.recordData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException("data must not be null");
				}
				this.recordData = value;
			}
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0004D250 File Offset: 0x0004B450
		public override object Clone()
		{
			DrawingRecord drawingRecord = new DrawingRecord();
			drawingRecord.recordData = (byte[])this.recordData.Clone();
			if (this.contd != null)
			{
				drawingRecord.contd = (byte[])this.contd.Clone();
			}
			return drawingRecord;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0004D298 File Offset: 0x0004B498
		public override string ToString()
		{
			return "DrawingRecord[" + this.recordData.Length + "]";
		}

		// Token: 0x04000BCD RID: 3021
		public const short sid = 236;

		// Token: 0x04000BCE RID: 3022
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];

		// Token: 0x04000BCF RID: 3023
		private byte[] recordData;

		// Token: 0x04000BD0 RID: 3024
		private byte[] contd;
	}
}
