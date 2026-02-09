using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Constant;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025A RID: 602
	public class ExternalNameRecord : StandardRecord
	{
		// Token: 0x0600161C RID: 5660 RVA: 0x0004FC93 File Offset: 0x0004DE93
		public ExternalNameRecord()
		{
			this.field_2_ixals = 0;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0004FCA4 File Offset: 0x0004DEA4
		public ExternalNameRecord(RecordInputStream in1)
		{
			this.field_1_option_flag = in1.ReadShort();
			this.field_2_ixals = in1.ReadShort();
			this.field_3_not_used = in1.ReadShort();
			int nChars = in1.ReadUByte();
			this.field_4_name = StringUtil.ReadUnicodeString(in1, nChars);
			if (!this.IsOLELink && !this.IsStdDocumentNameIdentifier)
			{
				if (this.IsAutomaticLink)
				{
					if (in1.Available() > 0)
					{
						int num = in1.ReadUByte() + 1;
						int num2 = (int)(in1.ReadShort() + 1);
						int nValues = num2 * num;
						this._ddeValues = ConstantValueParser.Parse(in1, nValues);
						this._nColumns = num;
						this._nRows = num2;
						return;
					}
				}
				else
				{
					int encodedTokenLen = in1.ReadUShort();
					this.field_5_name_definition = Formula.Read(encodedTokenLen, in1);
				}
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x0004FD58 File Offset: 0x0004DF58
		public bool IsBuiltInName
		{
			get
			{
				return (this.field_1_option_flag & 1) != 0;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x0004FD68 File Offset: 0x0004DF68
		public bool IsAutomaticLink
		{
			get
			{
				return (this.field_1_option_flag & 2) != 0;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x0004FD78 File Offset: 0x0004DF78
		public bool IsPicureLink
		{
			get
			{
				return (this.field_1_option_flag & 4) != 0;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x0004FD88 File Offset: 0x0004DF88
		public bool IsStdDocumentNameIdentifier
		{
			get
			{
				return (this.field_1_option_flag & 8) != 0;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x0004FD98 File Offset: 0x0004DF98
		public bool IsOLELink
		{
			get
			{
				return (this.field_1_option_flag & 16) != 0;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x0004FDA9 File Offset: 0x0004DFA9
		public bool IsIconifiedPictureLink
		{
			get
			{
				return ((int)this.field_1_option_flag & 32768) != 0;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x0004FDBD File Offset: 0x0004DFBD
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x0004FDC5 File Offset: 0x0004DFC5
		public short Ix
		{
			get
			{
				return this.field_2_ixals;
			}
			set
			{
				this.field_2_ixals = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x0004FDCE File Offset: 0x0004DFCE
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x0004FDD6 File Offset: 0x0004DFD6
		public string Text
		{
			get
			{
				return this.field_4_name;
			}
			set
			{
				this.field_4_name = value;
			}
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x0004FDDF File Offset: 0x0004DFDF
		public Ptg[] GetParsedExpression()
		{
			return Formula.GetTokens(this.field_5_name_definition);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x0004FDEC File Offset: 0x0004DFEC
		public void SetParsedExpression(Ptg[] ptgs)
		{
			this.field_5_name_definition = Formula.Create(ptgs);
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x0004FDFC File Offset: 0x0004DFFC
		protected override int DataSize
		{
			get
			{
				int num = 6;
				num += StringUtil.GetEncodedSize(this.field_4_name) - 1;
				if (!this.IsOLELink && !this.IsStdDocumentNameIdentifier)
				{
					if (this.IsAutomaticLink)
					{
						if (this._ddeValues != null)
						{
							num += 3;
							num += ConstantValueParser.GetEncodedSize(this._ddeValues);
						}
					}
					else
					{
						num += this.field_5_name_definition.EncodedSize;
					}
				}
				return num;
			}
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x0004FE60 File Offset: 0x0004E060
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_option_flag);
			out1.WriteShort((int)this.field_2_ixals);
			out1.WriteShort((int)this.field_3_not_used);
			out1.WriteByte(this.field_4_name.Length);
			StringUtil.WriteUnicodeStringFlagAndData(out1, this.field_4_name);
			if (!this.IsOLELink && !this.IsStdDocumentNameIdentifier)
			{
				if (this.IsAutomaticLink)
				{
					if (this._ddeValues != null)
					{
						out1.WriteByte(this._nColumns - 1);
						out1.WriteShort(this._nRows - 1);
						ConstantValueParser.Encode(out1, this._ddeValues);
						return;
					}
				}
				else
				{
					this.field_5_name_definition.Serialize(out1);
				}
			}
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0004FF04 File Offset: 0x0004E104
		private Exception ReadFail(string msg)
		{
			string message = string.Concat(new object[]
			{
				msg,
				" fields: (option=",
				this.field_1_option_flag,
				" index=",
				this.field_2_ixals,
				" not_used=",
				this.field_3_not_used,
				" name='",
				this.field_4_name,
				"')"
			});
			return new Exception(message);
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x0004FF86 File Offset: 0x0004E186
		private bool HasFormula
		{
			get
			{
				return !this.IsAutomaticLink;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x0004FF93 File Offset: 0x0004E193
		public override short Sid
		{
			get
			{
				return 35;
			}
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x0004FF98 File Offset: 0x0004E198
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[EXTERNALNAME]\n");
			stringBuilder.Append("    .options      = ").Append(this.field_1_option_flag).Append("\n");
			stringBuilder.Append("    .ix      = ").Append(this.field_2_ixals).Append("\n");
			stringBuilder.Append("    .name    = ").Append(this.field_4_name).Append("\n");
			if (this.field_5_name_definition != null)
			{
				foreach (Ptg ptg in this.field_5_name_definition.Tokens)
				{
					stringBuilder.Append(ptg.ToString()).Append(ptg.RVAType).Append("\n");
				}
			}
			stringBuilder.Append("[/EXTERNALNAME]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000D2A RID: 3370
		public const short sid = 35;

		// Token: 0x04000D2B RID: 3371
		private const int OPT_BUILTIN_NAME = 1;

		// Token: 0x04000D2C RID: 3372
		private const int OPT_AUTOMATIC_LINK = 2;

		// Token: 0x04000D2D RID: 3373
		private const int OPT_PICTURE_LINK = 4;

		// Token: 0x04000D2E RID: 3374
		private const int OPT_STD_DOCUMENT_NAME = 8;

		// Token: 0x04000D2F RID: 3375
		private const int OPT_OLE_LINK = 16;

		// Token: 0x04000D30 RID: 3376
		private const int OPT_ICONIFIED_PICTURE_LINK = 32768;

		// Token: 0x04000D31 RID: 3377
		private short field_1_option_flag;

		// Token: 0x04000D32 RID: 3378
		private short field_2_ixals;

		// Token: 0x04000D33 RID: 3379
		private short field_3_not_used;

		// Token: 0x04000D34 RID: 3380
		private string field_4_name;

		// Token: 0x04000D35 RID: 3381
		private Formula field_5_name_definition;

		// Token: 0x04000D36 RID: 3382
		private object[] _ddeValues;

		// Token: 0x04000D37 RID: 3383
		private int _nColumns;

		// Token: 0x04000D38 RID: 3384
		private int _nRows;
	}
}
