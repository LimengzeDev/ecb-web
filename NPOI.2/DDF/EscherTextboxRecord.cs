using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200011D RID: 285
	public class EscherTextboxRecord : EscherRecord
	{
		// Token: 0x060009EC RID: 2540 RVA: 0x00017550 File Offset: 0x00015750
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			this.thedata = new byte[num];
			Array.Copy(data, offset + 8, this.thedata, 0, num);
			return num + 8;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00017588 File Offset: 0x00015788
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = this.thedata.Length;
			LittleEndian.PutInt(data, offset + 4, value);
			Array.Copy(this.thedata, 0, data, offset + 8, this.thedata.Length);
			int num = offset + 8 + this.thedata.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			int num2 = num - offset;
			if (num2 != this.RecordSize)
			{
				throw new RecordFormatException(num2 + " bytes written but RecordSize reports " + this.RecordSize);
			}
			return num2;
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00017637 File Offset: 0x00015837
		public byte[] Data
		{
			get
			{
				return this.thedata;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0001763F File Offset: 0x0001583F
		public void SetData(byte[] b, int start, int Length)
		{
			this.thedata = new byte[Length];
			Array.Copy(b, start, this.thedata, 0, Length);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0001765C File Offset: 0x0001585C
		public void SetData(byte[] b)
		{
			this.SetData(b, 0, b.Length);
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00017669 File Offset: 0x00015869
		public override int RecordSize
		{
			get
			{
				return 8 + this.thedata.Length;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00017675 File Offset: 0x00015875
		public override string RecordName
		{
			get
			{
				return "ClientTextbox";
			}
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0001767C File Offset: 0x0001587C
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string text = "";
			try
			{
				if (this.thedata.Length != 0)
				{
					text = "  Extra Data:" + newLine;
					text += HexDump.Dump(this.thedata, 0L, 0);
				}
			}
			catch (Exception)
			{
				text = "Error!!";
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  isContainer: ",
				base.IsContainerRecord,
				newLine,
				"  options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  recordId: 0x",
				HexDump.ToHex(this.RecordId),
				newLine,
				"  numchildren: ",
				this.ChildRecords.Count,
				newLine,
				text
			});
		}

		// Token: 0x040003FF RID: 1023
		public static short RECORD_ID = -4083;

		// Token: 0x04000400 RID: 1024
		public static string RECORD_DESCRIPTION = "msofbtClientTextbox";

		// Token: 0x04000401 RID: 1025
		private static byte[] NO_BYTES = new byte[0];

		// Token: 0x04000402 RID: 1026
		private byte[] thedata = EscherTextboxRecord.NO_BYTES;
	}
}
