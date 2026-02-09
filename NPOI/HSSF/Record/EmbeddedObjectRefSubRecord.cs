using System;
using System.Globalization;
using System.IO;
using System.Text;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B7 RID: 695
	public class EmbeddedObjectRefSubRecord : SubRecord
	{
		// Token: 0x06001A4E RID: 6734 RVA: 0x0005C7A5 File Offset: 0x0005A9A5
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

		// Token: 0x06001A4F RID: 6735 RVA: 0x0005C7E4 File Offset: 0x0005A9E4
		public EmbeddedObjectRefSubRecord(ILittleEndianInput in1, int size)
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
				EmbeddedObjectRefSubRecord.logger.Log(7, "Discarding " + num9 + " unexpected padding bytes ");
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

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x0005C998 File Offset: 0x0005AB98
		public override short Sid
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0005C99C File Offset: 0x0005AB9C
		private static Ptg ReadRefPtg(byte[] formulaRawBytes)
		{
			Ptg result;
			using (MemoryStream memoryStream = new MemoryStream(formulaRawBytes))
			{
				ILittleEndianInput littleEndianInput = new LittleEndianInputStream(memoryStream);
				byte b = (byte)littleEndianInput.ReadByte();
				byte b2 = b;
				switch (b2)
				{
				case 36:
					result = new RefPtg(littleEndianInput);
					break;
				case 37:
					result = new AreaPtg(littleEndianInput);
					break;
				default:
					switch (b2)
					{
					case 58:
						result = new Ref3DPtg(littleEndianInput);
						break;
					case 59:
						result = new Area3DPtg(littleEndianInput);
						break;
					default:
						result = null;
						break;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0005CA2C File Offset: 0x0005AC2C
		private static byte[] ReadRawData(ILittleEndianInput in1, int size)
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

		// Token: 0x06001A53 RID: 6739 RVA: 0x0005CA70 File Offset: 0x0005AC70
		private int GetStreamIDOffset(int formulaSize)
		{
			int num = 6;
			num += formulaSize;
			if (this.field_4_ole_classname != null)
			{
				num += 3;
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

		// Token: 0x06001A54 RID: 6740 RVA: 0x0005CAC8 File Offset: 0x0005ACC8
		private int GetDataSize(int idOffset)
		{
			int num = 2 + idOffset;
			if (this.field_5_stream_id != null)
			{
				num += 4;
			}
			return num + this.field_6_unknown.Length;
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x0005CAF4 File Offset: 0x0005ACF4
		public override int DataSize
		{
			get
			{
				int formulaSize = (this.field_2_refPtg == null) ? this.field_2_unknownFormulaData.Length : this.field_2_refPtg.Size;
				int streamIDOffset = this.GetStreamIDOffset(formulaSize);
				return this.GetDataSize(streamIDOffset);
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0005CB30 File Offset: 0x0005AD30
		public override void Serialize(ILittleEndianOutput out1)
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
				out1.WriteByte((int)((num3 == null) ? 0 : Convert.ToByte(this.field_4_unknownByte, CultureInfo.InvariantCulture)));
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
				out1.WriteInt(Convert.ToInt32(this.field_5_stream_id, CultureInfo.InvariantCulture));
				num2 += 4;
			}
			out1.Write(this.field_6_unknown);
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x0005CD23 File Offset: 0x0005AF23
		public int? StreamId
		{
			get
			{
				return this.field_5_stream_id;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x0005CD2B File Offset: 0x0005AF2B
		// (set) Token: 0x06001A59 RID: 6745 RVA: 0x0005CD33 File Offset: 0x0005AF33
		public string OLEClassName
		{
			get
			{
				return this.field_4_ole_classname;
			}
			set
			{
				this.field_4_ole_classname = value;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x0005CD3C File Offset: 0x0005AF3C
		// (set) Token: 0x06001A5B RID: 6747 RVA: 0x0005CD44 File Offset: 0x0005AF44
		public byte[] ObjectData
		{
			get
			{
				return this.field_6_unknown;
			}
			set
			{
				this.field_6_unknown = value;
			}
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0005CD50 File Offset: 0x0005AF50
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
				stringBuilder.Append("    .f4unknown   = ").Append(HexDump.ByteToHex((int)Convert.ToByte(this.field_4_unknownByte, CultureInfo.InvariantCulture))).Append("\n");
			}
			if (this.field_5_stream_id != null)
			{
				stringBuilder.Append("    .streamId      = ").Append(HexDump.IntToHex(Convert.ToInt32(this.field_5_stream_id, CultureInfo.InvariantCulture))).Append("\n");
			}
			if (this.field_6_unknown.Length > 0)
			{
				stringBuilder.Append("    .f7unknown     = ").Append(HexDump.ToHex(this.field_6_unknown)).Append("\n");
			}
			stringBuilder.Append("[/ftPictFmla]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x0005CF20 File Offset: 0x0005B120
		public override object Clone()
		{
			return this;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0005CF23 File Offset: 0x0005B123
		public void SetUnknownFormulaData(byte[] formularData)
		{
			this.field_2_unknownFormulaData = formularData;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x0005CF2C File Offset: 0x0005B12C
		public void SetStorageId(int storageId)
		{
			this.field_5_stream_id = new int?(storageId);
		}

		// Token: 0x04000F44 RID: 3908
		public const short sid = 9;

		// Token: 0x04000F45 RID: 3909
		private static POILogger logger = POILogFactory.GetLogger(typeof(EmbeddedObjectRefSubRecord));

		// Token: 0x04000F46 RID: 3910
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];

		// Token: 0x04000F47 RID: 3911
		private int field_1_unknown_int;

		// Token: 0x04000F48 RID: 3912
		private Ptg field_2_refPtg;

		// Token: 0x04000F49 RID: 3913
		private byte[] field_2_unknownFormulaData;

		// Token: 0x04000F4A RID: 3914
		public bool field_3_unicode_flag;

		// Token: 0x04000F4B RID: 3915
		private string field_4_ole_classname;

		// Token: 0x04000F4C RID: 3916
		private byte? field_4_unknownByte;

		// Token: 0x04000F4D RID: 3917
		private int? field_5_stream_id;

		// Token: 0x04000F4E RID: 3918
		private byte[] field_6_unknown;
	}
}
