using System;
using System.IO;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000247 RID: 583
	public class EmbeddedObjectRefSubRecord : SubRecord
	{
		// Token: 0x06001570 RID: 5488 RVA: 0x00039C3D File Offset: 0x00037E3D
		public EmbeddedObjectRefSubRecord()
		{
			this.field_2_unknownFormulaData = new byte[]
			{
				2,
				108,
				106,
				22,
				1
			};
			this.field_6_unknown = EmbeddedObjectRefSubRecord.EMPTY_BYTE_ARRAY;
			this.field_4_ole_classname = null;
			this.field_4_unknownByte = null;
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00039C7C File Offset: 0x00037E7C
		public EmbeddedObjectRefSubRecord(LittleEndianInput in1, int size)
		{
			int num = (int)in1.ReadShort();
			int num2 = size - 2;
			int num3 = num2 - num;
			int num4 = in1.ReadUShort();
			num2 -= 2;
			this.field_1_unknown_int = in1.ReadInt();
			num2 -= 4;
			byte[] formulaRawBytes = EmbeddedObjectRefSubRecord.ReadRawData(in1, num4);
			num2 -= num4;
			this.field_2_refPtg = EmbeddedObjectRefSubRecord.ReadRefPtg(formulaRawBytes);
			if (this.field_2_refPtg == null)
			{
				this.field_2_unknownFormulaData = formulaRawBytes;
			}
			else
			{
				this.field_2_unknownFormulaData = null;
			}
			int num6;
			if (num2 >= num3 + 3)
			{
				int num5 = in1.ReadByte();
				num6 = 1;
				if (num5 != 3)
				{
					throw new RecordFormatException("Expected byte 0x03 here");
				}
				int num7 = in1.ReadUShort();
				num6 += 2;
				if (num7 > 0)
				{
					this.field_3_unicode_flag = ((in1.ReadByte() & 1) != 0);
					num6++;
					if (this.field_3_unicode_flag)
					{
						this.field_4_ole_classname = StringUtil.ReadUnicodeLE(in1, num7);
						num6 += num7 * 2;
					}
					else
					{
						this.field_4_ole_classname = StringUtil.ReadCompressedUnicode(in1, num7);
						num6 += num7;
					}
				}
				else
				{
					this.field_4_ole_classname = "";
				}
			}
			else
			{
				this.field_4_ole_classname = null;
				num6 = 0;
			}
			num2 -= num6;
			if ((num6 + num4) % 2 != 0)
			{
				int num8 = in1.ReadByte();
				num2--;
				if (this.field_2_refPtg != null && this.field_4_ole_classname == null)
				{
					this.field_4_unknownByte = new byte?((byte)num8);
				}
			}
			int num9 = num2 - num3;
			if (num9 > 0)
			{
				Console.WriteLine("Discarding " + num9 + " unexpected padding bytes ");
				EmbeddedObjectRefSubRecord.ReadRawData(in1, num9);
				num2 -= num9;
			}
			if (num3 >= 4)
			{
				this.field_5_stream_id = new int?(in1.ReadInt());
				num2 -= 4;
			}
			else
			{
				this.field_5_stream_id = null;
			}
			this.field_6_unknown = EmbeddedObjectRefSubRecord.ReadRawData(in1, num2);
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00039E2A File Offset: 0x0003802A
		public override short Sid
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00039E30 File Offset: 0x00038030
		private static Ptg ReadRefPtg(byte[] formulaRawBytes)
		{
			LittleEndianInput littleEndianInput = new LittleEndianInputStream(new MemoryStream(formulaRawBytes));
			byte b = (byte)littleEndianInput.ReadByte();
			byte b2 = b;
			switch (b2)
			{
			case 36:
				return new RefPtg(littleEndianInput);
			case 37:
				return new AreaPtg(littleEndianInput);
			default:
				switch (b2)
				{
				case 58:
					return new Ref3DPtg(littleEndianInput);
				case 59:
					return new Area3DPtg(littleEndianInput);
				default:
					return null;
				}
				break;
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00039E94 File Offset: 0x00038094
		private static byte[] ReadRawData(LittleEndianInput in1, int size)
		{
			if (size < 0)
			{
				throw new ArgumentException("Negative size (" + size + ")");
			}
			if (size == 0)
			{
				return EmbeddedObjectRefSubRecord.EMPTY_BYTE_ARRAY;
			}
			byte[] array = new byte[size];
			in1.ReadFully(array);
			return array;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00039ED8 File Offset: 0x000380D8
		private int GetStreamIDOffset(int formulaSize)
		{
			int num = 6;
			num += formulaSize;
			if (this.field_4_ole_classname != null)
			{
				num += 4;
				int length = this.field_4_ole_classname.Length;
				if (length > 0)
				{
					num++;
					if (this.field_3_unicode_flag)
					{
						num += length * 2;
					}
					else
					{
						num += length;
					}
				}
			}
			if (num % 2 != 0)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00039F30 File Offset: 0x00038130
		private int GetDataSize(int idOffset)
		{
			int num = 2 + idOffset;
			if (this.field_5_stream_id != null)
			{
				num += 4;
			}
			return num + this.field_6_unknown.Length;
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x00039F5C File Offset: 0x0003815C
		public override int DataSize
		{
			get
			{
				int formulaSize = (this.field_2_refPtg == null) ? this.field_2_unknownFormulaData.Length : this.field_2_refPtg.Size;
				int streamIDOffset = this.GetStreamIDOffset(formulaSize);
				return this.GetDataSize(streamIDOffset);
			}
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x00039F98 File Offset: 0x00038198
		public override void Serialize(LittleEndianOutput out1)
		{
			int num = (this.field_2_refPtg == null) ? this.field_2_unknownFormulaData.Length : this.field_2_refPtg.Size;
			int streamIDOffset = this.GetStreamIDOffset(num);
			int dataSize = this.GetDataSize(streamIDOffset);
			out1.WriteShort(9);
			out1.WriteShort(dataSize);
			out1.WriteShort(streamIDOffset);
			out1.WriteShort(num);
			out1.WriteInt(this.field_1_unknown_int);
			int num2 = 12;
			if (this.field_2_refPtg == null)
			{
				out1.Write(this.field_2_unknownFormulaData);
			}
			else
			{
				this.field_2_refPtg.Write(out1);
			}
			num2 += num;
			if (this.field_4_ole_classname != null)
			{
				out1.WriteByte(3);
				num2++;
				int length = this.field_4_ole_classname.Length;
				out1.WriteShort(length);
				num2 += 2;
				if (length > 0)
				{
					out1.WriteByte(this.field_3_unicode_flag ? 1 : 0);
					num2++;
					if (this.field_3_unicode_flag)
					{
						StringUtil.PutUnicodeLE(this.field_4_ole_classname, out1);
						num2 += length * 2;
					}
					else
					{
						StringUtil.PutCompressedUnicode(this.field_4_ole_classname, out1);
						num2 += length;
					}
				}
			}
			switch (streamIDOffset - (num2 - 6))
			{
			case 0:
				break;
			case 1:
			{
				byte? b = this.field_4_unknownByte;
				int? num3 = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
				out1.WriteByte((int)((num3 == null) ? 0 : Convert.ToByte(this.field_4_unknownByte)));
				num2++;
				break;
			}
			default:
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Bad padding calculation (",
					streamIDOffset,
					", ",
					num2,
					")"
				}));
			}
			if (this.field_5_stream_id != null)
			{
				out1.WriteInt(Convert.ToInt32(this.field_5_stream_id));
				num2 += 4;
			}
			out1.Write(this.field_6_unknown);
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0003A181 File Offset: 0x00038381
		public int StreamId
		{
			get
			{
				return Convert.ToInt32(this.field_5_stream_id);
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0003A193 File Offset: 0x00038393
		public string OLEClassName
		{
			get
			{
				return this.field_4_ole_classname;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0003A19B File Offset: 0x0003839B
		public byte[] ObjectData
		{
			get
			{
				return this.field_6_unknown;
			}
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0003A1A4 File Offset: 0x000383A4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ftPictFmla]\n");
			stringBuilder.Append("    .f2unknown     = ").Append(HexDump.IntToHex(this.field_1_unknown_int)).Append("\n");
			if (this.field_2_refPtg == null)
			{
				stringBuilder.Append("    .f3unknown     = ").Append(HexDump.ToHex(this.field_2_unknownFormulaData)).Append("\n");
			}
			else
			{
				stringBuilder.Append("    .formula       = ").Append(this.field_2_refPtg.ToString()).Append("\n");
			}
			if (this.field_4_ole_classname != null)
			{
				stringBuilder.Append("    .unicodeFlag   = ").Append(this.field_3_unicode_flag).Append("\n");
				stringBuilder.Append("    .oleClassname  = ").Append(this.field_4_ole_classname).Append("\n");
			}
			byte? b = this.field_4_unknownByte;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			if (num != null)
			{
				stringBuilder.Append("    .f4unknown   = ").Append(HexDump.ByteToHex((int)Convert.ToByte(this.field_4_unknownByte))).Append("\n");
			}
			if (this.field_5_stream_id != null)
			{
				stringBuilder.Append("    .streamId      = ").Append(HexDump.IntToHex(Convert.ToInt32(this.field_5_stream_id))).Append("\n");
			}
			if (this.field_6_unknown.Length > 0)
			{
				stringBuilder.Append("    .f7unknown     = ").Append(HexDump.ToHex(this.field_6_unknown)).Append("\n");
			}
			stringBuilder.Append("[/ftPictFmla]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0003A36A File Offset: 0x0003856A
		public override object Clone()
		{
			return this;
		}

		// Token: 0x0400097B RID: 2427
		public const short sid = 9;

		// Token: 0x0400097C RID: 2428
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];

		// Token: 0x0400097D RID: 2429
		private int field_1_unknown_int;

		// Token: 0x0400097E RID: 2430
		private Ptg field_2_refPtg;

		// Token: 0x0400097F RID: 2431
		private byte[] field_2_unknownFormulaData;

		// Token: 0x04000980 RID: 2432
		public bool field_3_unicode_flag;

		// Token: 0x04000981 RID: 2433
		private string field_4_ole_classname;

		// Token: 0x04000982 RID: 2434
		private byte? field_4_unknownByte;

		// Token: 0x04000983 RID: 2435
		private int? field_5_stream_id;

		// Token: 0x04000984 RID: 2436
		private byte[] field_6_unknown;
	}
}
