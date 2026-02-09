using System;
using System.Text;
using NPOI.HSSF.Record.Constant;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A6 RID: 678
	public class ExternalNameRecord : StandardRecord
	{
		// Token: 0x06001839 RID: 6201 RVA: 0x00043D90 File Offset: 0x00041F90
		public ExternalNameRecord(RecordInputStream in1)
		{
			this.field_1_option_flag = in1.ReadShort();
			this.field_2_index = in1.ReadShort();
			this.field_3_not_used = in1.ReadShort();
			int requestedLength = in1.ReadUByte();
			if (in1.ReadUByte() == 0)
			{
				this.field_4_name = in1.ReadCompressedUnicode(requestedLength);
			}
			else
			{
				this.field_4_name = in1.ReadUnicodeLEString(requestedLength);
			}
			if (!this.HasFormula)
			{
				if (!this.IsStdDocumentNameIdentifier && !this.IsOLELink && this.IsAutomaticLink)
				{
					int num = in1.ReadUByte() + 1;
					int num2 = (int)(in1.ReadShort() + 1);
					int nValues = num2 * num;
					this._ddeValues = ConstantValueParser.Parse(in1, nValues);
					this._nColumns = num;
					this._nRows = num2;
				}
				if (in1.Remaining > 0)
				{
					throw this.ReadFail("Some Unread data (is formula present?)");
				}
				this.field_5_name_definition = null;
				return;
			}
			else
			{
				int num3 = in1.Available();
				if (in1.Remaining <= 0)
				{
					throw this.ReadFail("Ran out of record data trying to read formula.");
				}
				short encodedTokenLen = in1.ReadShort();
				num3 -= 2;
				this.field_5_name_definition = Formula.Read((int)encodedTokenLen, in1, num3);
				return;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x00043E9F File Offset: 0x0004209F
		public bool IsBuiltInName
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_BUILTIN_NAME) != 0;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x00043EB3 File Offset: 0x000420B3
		public bool IsAutomaticLink
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_AUTOMATIC_LINK) != 0;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x00043EC7 File Offset: 0x000420C7
		public bool IsPicureLink
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_PICTURE_LINK) != 0;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x00043EDB File Offset: 0x000420DB
		public bool IsStdDocumentNameIdentifier
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_STD_DOCUMENT_NAME) != 0;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x00043EEF File Offset: 0x000420EF
		public bool IsOLELink
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_OLE_LINK) != 0;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x00043F03 File Offset: 0x00042103
		public bool IsIconifiedPictureLink
		{
			get
			{
				return ((int)this.field_1_option_flag & ExternalNameRecord.OPT_ICONIFIED_PICTURE_LINK) != 0;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x00043F17 File Offset: 0x00042117
		public string Text
		{
			get
			{
				return this.field_4_name;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x00043F20 File Offset: 0x00042120
		protected override int DataSize
		{
			get
			{
				int num = 8 + this.field_4_name.Length;
				if (this.HasFormula)
				{
					num += this.field_5_name_definition.EncodedSize;
				}
				else if (this._ddeValues != null)
				{
					num += 3;
					num += ConstantValueParser.GetEncodedSize(this._ddeValues);
				}
				return num;
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x00043F70 File Offset: 0x00042170
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_option_flag);
			out1.WriteShort((int)this.field_2_index);
			out1.WriteShort((int)this.field_3_not_used);
			int length = this.field_4_name.Length;
			out1.WriteShort(length);
			StringUtil.PutCompressedUnicode(this.field_4_name, out1);
			if (this.HasFormula)
			{
				this.field_5_name_definition.Serialize(out1);
				return;
			}
			if (this._ddeValues != null)
			{
				out1.WriteByte(this._nColumns - 1);
				out1.WriteShort(this._nRows - 1);
				ConstantValueParser.Encode(out1, this._ddeValues);
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x00044005 File Offset: 0x00042205
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00044010 File Offset: 0x00042210
		private Exception ReadFail(string msg)
		{
			string message = string.Concat(new object[]
			{
				msg,
				" fields: (option=",
				this.field_1_option_flag,
				" index=",
				this.field_2_index,
				" not_used=",
				this.field_3_not_used,
				" name='",
				this.field_4_name,
				"')"
			});
			return new Exception(message);
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x00044092 File Offset: 0x00042292
		private bool HasFormula
		{
			get
			{
				return !this.IsAutomaticLink;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x0004409F File Offset: 0x0004229F
		public override short Sid
		{
			get
			{
				return ExternalNameRecord.sid;
			}
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000440A8 File Offset: 0x000422A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [EXTERNALNAME ");
			stringBuilder.Append(" ").Append(this.field_4_name);
			stringBuilder.Append(" ix=").Append(this.field_2_index);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000B89 RID: 2953
		public static short sid = 35;

		// Token: 0x04000B8A RID: 2954
		private static int OPT_BUILTIN_NAME = 1;

		// Token: 0x04000B8B RID: 2955
		private static int OPT_AUTOMATIC_LINK = 2;

		// Token: 0x04000B8C RID: 2956
		private static int OPT_PICTURE_LINK = 4;

		// Token: 0x04000B8D RID: 2957
		private static int OPT_STD_DOCUMENT_NAME = 8;

		// Token: 0x04000B8E RID: 2958
		private static int OPT_OLE_LINK = 16;

		// Token: 0x04000B8F RID: 2959
		private static int OPT_ICONIFIED_PICTURE_LINK = 32768;

		// Token: 0x04000B90 RID: 2960
		private short field_1_option_flag;

		// Token: 0x04000B91 RID: 2961
		private short field_2_index;

		// Token: 0x04000B92 RID: 2962
		private short field_3_not_used;

		// Token: 0x04000B93 RID: 2963
		private string field_4_name;

		// Token: 0x04000B94 RID: 2964
		private Formula field_5_name_definition;

		// Token: 0x04000B95 RID: 2965
		private object[] _ddeValues;

		// Token: 0x04000B96 RID: 2966
		private int _nColumns;

		// Token: 0x04000B97 RID: 2967
		private int _nRows;
	}
}
