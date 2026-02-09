using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003FD RID: 1021
	public class DrawingRecord : Record
	{
		// Token: 0x060024AE RID: 9390 RVA: 0x0006EF06 File Offset: 0x0006D106
		public DrawingRecord()
		{
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x0006EF0E File Offset: 0x0006D10E
		public DrawingRecord(RecordInputStream in1)
		{
			this.recordData = in1.ReadRemainder();
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x0006EF22 File Offset: 0x0006D122
		public void ProcessContinueRecord(byte[] record)
		{
			this.contd = record;
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x0006EF2C File Offset: 0x0006D12C
		public override int Serialize(int offset, byte[] data)
		{
			if (this.recordData == null)
			{
				this.recordData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, 236);
			LittleEndian.PutShort(data, 2 + offset, (short)this.recordData.Length);
			if (this.recordData.Length > 0)
			{
				Array.Copy(this.recordData, 0, data, 4 + offset, this.recordData.Length);
			}
			return this.RecordSize;
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x0006EF94 File Offset: 0x0006D194
		public override int RecordSize
		{
			get
			{
				int num = 4;
				if (this.recordData != null)
				{
					num += this.recordData.Length;
				}
				return num;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060024B3 RID: 9395 RVA: 0x0006EFB7 File Offset: 0x0006D1B7
		public override short Sid
		{
			get
			{
				return 236;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x0006EFC0 File Offset: 0x0006D1C0
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x0006F027 File Offset: 0x0006D227
		public byte[] Data
		{
			get
			{
				if (this.contd != null)
				{
					byte[] array = new byte[this.recordData.Length + this.contd.Length];
					Array.Copy(this.recordData, 0, array, 0, this.recordData.Length);
					Array.Copy(this.contd, 0, array, this.recordData.Length, this.contd.Length);
					return array;
				}
				return this.recordData;
			}
			set
			{
				this.recordData = value;
			}
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x0006F030 File Offset: 0x0006D230
		public override object Clone()
		{
			DrawingRecord drawingRecord = new DrawingRecord();
			if (this.recordData != null)
			{
				drawingRecord.recordData = new byte[this.recordData.Length];
				Array.Copy(this.recordData, 0, drawingRecord.recordData, 0, this.recordData.Length);
			}
			if (this.contd != null)
			{
				Array.Copy(this.contd, 0, drawingRecord.contd, 0, this.contd.Length);
				drawingRecord.contd = new byte[this.contd.Length];
			}
			return drawingRecord;
		}

		// Token: 0x04001230 RID: 4656
		public const short sid = 236;

		// Token: 0x04001231 RID: 4657
		private byte[] recordData;

		// Token: 0x04001232 RID: 4658
		private byte[] contd;
	}
}
