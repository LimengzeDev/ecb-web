using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200004D RID: 77
	public class BRAIRecord : StandardRecord
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00008BAF File Offset: 0x00006DAF
		public BRAIRecord()
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00008BC4 File Offset: 0x00006DC4
		public BRAIRecord(RecordInputStream in1)
		{
			this.field_1_linkType = (byte)in1.ReadByte();
			this.field_2_referenceType = (byte)in1.ReadByte();
			this.field_3_options = in1.ReadShort();
			this.field_4_indexNumberFmtRecord = in1.ReadShort();
			int encodedTokenLen = in1.ReadUShort();
			this.field_5_formulaOfLink = Formula.Read(encodedTokenLen, in1);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00008C2C File Offset: 0x00006E2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AI]\n");
			stringBuilder.Append("    .linkType             = ").Append(HexDump.ByteToHex((int)this.LinkType)).Append('\n');
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .referenceType        = ").Append(HexDump.ByteToHex((int)this.ReferenceType)).Append('\n');
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append(HexDump.ShortToHex((int)this.Options)).Append('\n');
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .customNumberFormat       = ").Append(this.IsCustomNumberFormat).Append('\n');
			stringBuilder.Append("    .indexNumberFmtRecord = ").Append(HexDump.ShortToHex((int)this.IndexNumberFmtRecord)).Append('\n');
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .formulaOfLink        = ");
			foreach (Ptg ptg in this.field_5_formulaOfLink.Tokens)
			{
				stringBuilder.Append(ptg.ToString()).Append(ptg.RVAType).Append('\n');
			}
			stringBuilder.Append("[/AI]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00008D80 File Offset: 0x00006F80
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.field_1_linkType);
			out1.WriteByte((int)this.field_2_referenceType);
			out1.WriteShort((int)this.field_3_options);
			out1.WriteShort((int)this.field_4_indexNumberFmtRecord);
			this.field_5_formulaOfLink.Serialize(out1);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00008DBE File Offset: 0x00006FBE
		protected override int DataSize
		{
			get
			{
				return 6 + this.field_5_formulaOfLink.EncodedSize;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00008DCD File Offset: 0x00006FCD
		public override short Sid
		{
			get
			{
				return 4177;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00008DD4 File Offset: 0x00006FD4
		public override object Clone()
		{
			return new BRAIRecord
			{
				field_1_linkType = this.field_1_linkType,
				field_2_referenceType = this.field_2_referenceType,
				field_3_options = this.field_3_options,
				field_4_indexNumberFmtRecord = this.field_4_indexNumberFmtRecord,
				field_5_formulaOfLink = this.field_5_formulaOfLink.Copy()
			};
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00008E29 File Offset: 0x00007029
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00008E31 File Offset: 0x00007031
		public byte LinkType
		{
			get
			{
				return this.field_1_linkType;
			}
			set
			{
				this.field_1_linkType = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008E3A File Offset: 0x0000703A
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00008E42 File Offset: 0x00007042
		public byte ReferenceType
		{
			get
			{
				return this.field_2_referenceType;
			}
			set
			{
				this.field_2_referenceType = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00008E4B File Offset: 0x0000704B
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00008E53 File Offset: 0x00007053
		public short Options
		{
			get
			{
				return this.field_3_options;
			}
			set
			{
				this.field_3_options = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00008E5C File Offset: 0x0000705C
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00008E64 File Offset: 0x00007064
		public short IndexNumberFmtRecord
		{
			get
			{
				return this.field_4_indexNumberFmtRecord;
			}
			set
			{
				this.field_4_indexNumberFmtRecord = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00008E6D File Offset: 0x0000706D
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00008E7A File Offset: 0x0000707A
		public Ptg[] FormulaOfLink
		{
			get
			{
				return this.field_5_formulaOfLink.Tokens;
			}
			set
			{
				this.field_5_formulaOfLink = Formula.Create(value);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00008E88 File Offset: 0x00007088
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00008E9B File Offset: 0x0000709B
		public bool IsCustomNumberFormat
		{
			get
			{
				return this.customNumberFormat.IsSet((int)this.field_3_options);
			}
			set
			{
				this.field_3_options = this.customNumberFormat.SetShortBoolean(this.field_3_options, value);
			}
		}

		// Token: 0x0400014F RID: 335
		public const short sid = 4177;

		// Token: 0x04000150 RID: 336
		public const byte LINK_TYPE_TITLE_OR_TEXT = 0;

		// Token: 0x04000151 RID: 337
		public const byte LINK_TYPE_VALUES = 1;

		// Token: 0x04000152 RID: 338
		public const byte LINK_TYPE_CATEGORIES = 2;

		// Token: 0x04000153 RID: 339
		public const byte LINK_TYPE_BUBBLESIZE_VALUE = 3;

		// Token: 0x04000154 RID: 340
		public const byte REFERENCE_TYPE_DEFAULT_CATEGORIES = 0;

		// Token: 0x04000155 RID: 341
		public const byte REFERENCE_TYPE_DIRECT = 1;

		// Token: 0x04000156 RID: 342
		public const byte REFERENCE_TYPE_WORKSHEET = 2;

		// Token: 0x04000157 RID: 343
		public const byte REFERENCE_TYPE_NOT_USED = 3;

		// Token: 0x04000158 RID: 344
		public const byte REFERENCE_TYPE_ERROR_REPORTED = 4;

		// Token: 0x04000159 RID: 345
		private BitField customNumberFormat = BitFieldFactory.GetInstance(1);

		// Token: 0x0400015A RID: 346
		private byte field_1_linkType;

		// Token: 0x0400015B RID: 347
		private byte field_2_referenceType;

		// Token: 0x0400015C RID: 348
		private short field_3_options;

		// Token: 0x0400015D RID: 349
		private short field_4_indexNumberFmtRecord;

		// Token: 0x0400015E RID: 350
		private Formula field_5_formulaOfLink;
	}
}
