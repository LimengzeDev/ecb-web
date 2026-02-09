using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000114 RID: 276
	public class LinkedDataRecord : StandardRecord
	{
		// Token: 0x06000994 RID: 2452 RVA: 0x000165B3 File Offset: 0x000147B3
		public LinkedDataRecord()
		{
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000165C8 File Offset: 0x000147C8
		public LinkedDataRecord(RecordInputStream in1)
		{
			this.field_1_linkType = (byte)in1.ReadByte();
			this.field_2_referenceType = (byte)in1.ReadByte();
			this.field_3_options = in1.ReadShort();
			this.field_4_indexNumberFmtRecord = in1.ReadShort();
			int encodedTokenLen = in1.ReadUShort();
			this.field_5_formulaOfLink = Formula.Read(encodedTokenLen, in1);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00016630 File Offset: 0x00014830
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

		// Token: 0x06000997 RID: 2455 RVA: 0x00016784 File Offset: 0x00014984
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteByte((int)this.field_1_linkType);
			out1.WriteByte((int)this.field_2_referenceType);
			out1.WriteShort((int)this.field_3_options);
			out1.WriteShort((int)this.field_4_indexNumberFmtRecord);
			this.field_5_formulaOfLink.Serialize(out1);
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x000167C2 File Offset: 0x000149C2
		protected override int DataSize
		{
			get
			{
				return 6 + this.field_5_formulaOfLink.EncodedSize;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x000167D1 File Offset: 0x000149D1
		public override short Sid
		{
			get
			{
				return 4177;
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000167D8 File Offset: 0x000149D8
		public override object Clone()
		{
			return new LinkedDataRecord
			{
				field_1_linkType = this.field_1_linkType,
				field_2_referenceType = this.field_2_referenceType,
				field_3_options = this.field_3_options,
				field_4_indexNumberFmtRecord = this.field_4_indexNumberFmtRecord,
				field_5_formulaOfLink = this.field_5_formulaOfLink.Copy()
			};
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0001682D File Offset: 0x00014A2D
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x00016835 File Offset: 0x00014A35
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

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0001683E File Offset: 0x00014A3E
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x00016846 File Offset: 0x00014A46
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

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0001684F File Offset: 0x00014A4F
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x00016857 File Offset: 0x00014A57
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

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00016860 File Offset: 0x00014A60
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x00016868 File Offset: 0x00014A68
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

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00016871 File Offset: 0x00014A71
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0001687E File Offset: 0x00014A7E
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0001688C File Offset: 0x00014A8C
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0001689F File Offset: 0x00014A9F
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

		// Token: 0x040003DD RID: 989
		public const short sid = 4177;

		// Token: 0x040003DE RID: 990
		public const byte LINK_TYPE_TITLE_OR_TEXT = 0;

		// Token: 0x040003DF RID: 991
		public const byte LINK_TYPE_VALUES = 1;

		// Token: 0x040003E0 RID: 992
		public const byte LINK_TYPE_CATEGORIES = 2;

		// Token: 0x040003E1 RID: 993
		public const byte LINK_TYPE_BUBBLESIZE_VALUE = 3;

		// Token: 0x040003E2 RID: 994
		public const byte REFERENCE_TYPE_DEFAULT_CATEGORIES = 0;

		// Token: 0x040003E3 RID: 995
		public const byte REFERENCE_TYPE_DIRECT = 1;

		// Token: 0x040003E4 RID: 996
		public const byte REFERENCE_TYPE_WORKSHEET = 2;

		// Token: 0x040003E5 RID: 997
		public const byte REFERENCE_TYPE_NOT_USED = 3;

		// Token: 0x040003E6 RID: 998
		public const byte REFERENCE_TYPE_ERROR_REPORTED = 4;

		// Token: 0x040003E7 RID: 999
		private BitField customNumberFormat = BitFieldFactory.GetInstance(1);

		// Token: 0x040003E8 RID: 1000
		private byte field_1_linkType;

		// Token: 0x040003E9 RID: 1001
		private byte field_2_referenceType;

		// Token: 0x040003EA RID: 1002
		private short field_3_options;

		// Token: 0x040003EB RID: 1003
		private short field_4_indexNumberFmtRecord;

		// Token: 0x040003EC RID: 1004
		private Formula field_5_formulaOfLink;
	}
}
