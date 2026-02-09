using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020002AE RID: 686
	public class EscherClientAnchorRecord : EscherRecord
	{
		// Token: 0x06001900 RID: 6400 RVA: 0x000461EC File Offset: 0x000443EC
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			if (num != 4)
			{
				this.field_1_flag = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_2_col1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_3_dx1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				this.field_4_row1 = LittleEndian.GetShort(data, num2 + num3);
				num3 += 2;
				if (num >= 18)
				{
					this.field_5_dy1 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_6_col2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_7_dx2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_8_row2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.field_9_dy2 = LittleEndian.GetShort(data, num2 + num3);
					num3 += 2;
					this.shortRecord = false;
				}
				else
				{
					this.shortRecord = true;
				}
			}
			num -= num3;
			this.remainingData = new byte[num];
			Array.Copy(data, num2 + num3, this.remainingData, 0, num);
			return 8 + num3 + num;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000462F8 File Offset: 0x000444F8
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = this.remainingData.Length + (this.shortRecord ? 8 : 18);
			LittleEndian.PutInt(data, offset + 4, value);
			LittleEndian.PutShort(data, offset + 8, this.field_1_flag);
			LittleEndian.PutShort(data, offset + 10, this.field_2_col1);
			LittleEndian.PutShort(data, offset + 12, this.field_3_dx1);
			LittleEndian.PutShort(data, offset + 14, this.field_4_row1);
			if (!this.shortRecord)
			{
				LittleEndian.PutShort(data, offset + 16, this.field_5_dy1);
				LittleEndian.PutShort(data, offset + 18, this.field_6_col2);
				LittleEndian.PutShort(data, offset + 20, this.field_7_dx2);
				LittleEndian.PutShort(data, offset + 22, this.field_8_row2);
				LittleEndian.PutShort(data, offset + 24, this.field_9_dy2);
			}
			Array.Copy(this.remainingData, 0, data, offset + (this.shortRecord ? 16 : 26), this.remainingData.Length);
			int num = offset + 8 + (this.shortRecord ? 8 : 18) + this.remainingData.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0004644F File Offset: 0x0004464F
		public override int RecordSize
		{
			get
			{
				return 8 + (this.shortRecord ? 8 : 18) + ((this.remainingData == null) ? 0 : this.remainingData.Length);
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x00046474 File Offset: 0x00044674
		public override short RecordId
		{
			get
			{
				return -4080;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0004647B File Offset: 0x0004467B
		public override string RecordName
		{
			get
			{
				return "ClientAnchor";
			}
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x00046484 File Offset: 0x00044684
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
				memoryStream.ToString();
			}
			catch (Exception)
			{
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4080),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  Flag: ",
				this.field_1_flag,
				newLine,
				"  Col1: ",
				this.field_2_col1,
				newLine,
				"  DX1: ",
				this.field_3_dx1,
				newLine,
				"  Row1: ",
				this.field_4_row1,
				newLine,
				"  DY1: ",
				this.field_5_dy1,
				newLine,
				"  Col2: ",
				this.field_6_col2,
				newLine,
				"  DX2: ",
				this.field_7_dx2,
				newLine,
				"  Row2: ",
				this.field_8_row2,
				newLine,
				"  DY2: ",
				this.field_9_dy2,
				newLine
			});
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x00046628 File Offset: 0x00044828
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x00046630 File Offset: 0x00044830
		public short Flag
		{
			get
			{
				return this.field_1_flag;
			}
			set
			{
				this.field_1_flag = value;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x00046639 File Offset: 0x00044839
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x00046641 File Offset: 0x00044841
		public short Col1
		{
			get
			{
				return this.field_2_col1;
			}
			set
			{
				this.field_2_col1 = value;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x0004664A File Offset: 0x0004484A
		// (set) Token: 0x0600190B RID: 6411 RVA: 0x00046652 File Offset: 0x00044852
		public short Dx1
		{
			get
			{
				return this.field_3_dx1;
			}
			set
			{
				this.field_3_dx1 = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x0004665B File Offset: 0x0004485B
		// (set) Token: 0x0600190D RID: 6413 RVA: 0x00046663 File Offset: 0x00044863
		public short Row1
		{
			get
			{
				return this.field_4_row1;
			}
			set
			{
				this.field_4_row1 = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x0004666C File Offset: 0x0004486C
		// (set) Token: 0x0600190F RID: 6415 RVA: 0x00046674 File Offset: 0x00044874
		public short Dy1
		{
			get
			{
				return this.field_5_dy1;
			}
			set
			{
				this.shortRecord = false;
				this.field_5_dy1 = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x00046684 File Offset: 0x00044884
		// (set) Token: 0x06001911 RID: 6417 RVA: 0x0004668C File Offset: 0x0004488C
		public short Col2
		{
			get
			{
				return this.field_6_col2;
			}
			set
			{
				this.shortRecord = false;
				this.field_6_col2 = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x0004669C File Offset: 0x0004489C
		// (set) Token: 0x06001913 RID: 6419 RVA: 0x000466A4 File Offset: 0x000448A4
		public short Dx2
		{
			get
			{
				return this.field_7_dx2;
			}
			set
			{
				this.shortRecord = false;
				this.field_7_dx2 = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x000466B4 File Offset: 0x000448B4
		// (set) Token: 0x06001915 RID: 6421 RVA: 0x000466BC File Offset: 0x000448BC
		public short Row2
		{
			get
			{
				return this.field_8_row2;
			}
			set
			{
				this.shortRecord = false;
				this.field_8_row2 = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x000466CC File Offset: 0x000448CC
		// (set) Token: 0x06001917 RID: 6423 RVA: 0x000466D4 File Offset: 0x000448D4
		public short Dy2
		{
			get
			{
				return this.field_9_dy2;
			}
			set
			{
				this.field_9_dy2 = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x000466DD File Offset: 0x000448DD
		// (set) Token: 0x06001919 RID: 6425 RVA: 0x000466E5 File Offset: 0x000448E5
		public byte[] RemainingData
		{
			get
			{
				return this.remainingData;
			}
			set
			{
				this.remainingData = value;
			}
		}

		// Token: 0x04000BDF RID: 3039
		public const short RECORD_ID = -4080;

		// Token: 0x04000BE0 RID: 3040
		public const string RECORD_DESCRIPTION = "MsofbtClientAnchor";

		// Token: 0x04000BE1 RID: 3041
		private short field_1_flag;

		// Token: 0x04000BE2 RID: 3042
		private short field_2_col1;

		// Token: 0x04000BE3 RID: 3043
		private short field_3_dx1;

		// Token: 0x04000BE4 RID: 3044
		private short field_4_row1;

		// Token: 0x04000BE5 RID: 3045
		private short field_5_dy1;

		// Token: 0x04000BE6 RID: 3046
		private short field_6_col2;

		// Token: 0x04000BE7 RID: 3047
		private short field_7_dx2;

		// Token: 0x04000BE8 RID: 3048
		private short field_8_row2;

		// Token: 0x04000BE9 RID: 3049
		private short field_9_dy2;

		// Token: 0x04000BEA RID: 3050
		private byte[] remainingData;

		// Token: 0x04000BEB RID: 3051
		private bool shortRecord;
	}
}
