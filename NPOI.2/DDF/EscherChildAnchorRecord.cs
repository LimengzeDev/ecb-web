using System;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000158 RID: 344
	public class EscherChildAnchorRecord : EscherRecord
	{
		// Token: 0x06000CDF RID: 3295 RVA: 0x000203FC File Offset: 0x0001E5FC
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			base.ReadHeader(data, offset);
			int num = offset + 8;
			int num2 = 0;
			this.field_1_dx1 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_2_dy1 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_3_dx2 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_4_dy2 = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			return 8 + num2;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00020468 File Offset: 0x0001E668
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			LittleEndian.PutInt(data, num, this.RecordSize - 8);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_1_dx1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_2_dy1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_dx2);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_dy2);
			num += 4;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00020512 File Offset: 0x0001E712
		public override int RecordSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00020516 File Offset: 0x0001E716
		public override short RecordId
		{
			get
			{
				return -4081;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0002051D File Offset: 0x0001E71D
		public override string RecordName
		{
			get
			{
				return "ChildAnchor";
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00020524 File Offset: 0x0001E724
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4081),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  X1: ",
				this.field_1_dx1,
				newLine,
				"  Y1: ",
				this.field_2_dy1,
				newLine,
				"  X2: ",
				this.field_3_dx2,
				newLine,
				"  Y2: ",
				this.field_4_dy2,
				newLine
			});
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00020606 File Offset: 0x0001E806
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x0002060E File Offset: 0x0001E80E
		public int Dx1
		{
			get
			{
				return this.field_1_dx1;
			}
			set
			{
				this.field_1_dx1 = value;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00020617 File Offset: 0x0001E817
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0002061F File Offset: 0x0001E81F
		public int Dy1
		{
			get
			{
				return this.field_2_dy1;
			}
			set
			{
				this.field_2_dy1 = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00020628 File Offset: 0x0001E828
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x00020630 File Offset: 0x0001E830
		public int Dx2
		{
			get
			{
				return this.field_3_dx2;
			}
			set
			{
				this.field_3_dx2 = value;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00020639 File Offset: 0x0001E839
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x00020641 File Offset: 0x0001E841
		public int Dy2
		{
			get
			{
				return this.field_4_dy2;
			}
			set
			{
				this.field_4_dy2 = value;
			}
		}

		// Token: 0x040004CF RID: 1231
		public const short RECORD_ID = -4081;

		// Token: 0x040004D0 RID: 1232
		public const string RECORD_DESCRIPTION = "MsofbtChildAnchor";

		// Token: 0x040004D1 RID: 1233
		private int field_1_dx1;

		// Token: 0x040004D2 RID: 1234
		private int field_2_dy1;

		// Token: 0x040004D3 RID: 1235
		private int field_3_dx2;

		// Token: 0x040004D4 RID: 1236
		private int field_4_dy2;
	}
}
