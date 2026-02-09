using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200023E RID: 574
	public class CountryRecord : StandardRecord
	{
		// Token: 0x060014A2 RID: 5282 RVA: 0x0004BBC8 File Offset: 0x00049DC8
		public CountryRecord()
		{
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0004BBD0 File Offset: 0x00049DD0
		public CountryRecord(RecordInputStream in1)
		{
			this.field_1_default_country = in1.ReadShort();
			this.field_2_current_country = in1.ReadShort();
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x0004BBF0 File Offset: 0x00049DF0
		// (set) Token: 0x060014A5 RID: 5285 RVA: 0x0004BBF8 File Offset: 0x00049DF8
		public short DefaultCountry
		{
			get
			{
				return this.field_1_default_country;
			}
			set
			{
				this.field_1_default_country = value;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x0004BC01 File Offset: 0x00049E01
		// (set) Token: 0x060014A7 RID: 5287 RVA: 0x0004BC09 File Offset: 0x00049E09
		public short CurrentCountry
		{
			get
			{
				return this.field_2_current_country;
			}
			set
			{
				this.field_2_current_country = value;
			}
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0004BC14 File Offset: 0x00049E14
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[COUNTRY]\n");
			stringBuilder.Append("    .defaultcountry  = ").Append(StringUtil.ToHexString(this.DefaultCountry)).Append("\n");
			stringBuilder.Append("    .currentcountry  = ").Append(StringUtil.ToHexString(this.CurrentCountry)).Append("\n");
			stringBuilder.Append("[/COUNTRY]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0004BC91 File Offset: 0x00049E91
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.DefaultCountry);
			out1.WriteShort((int)this.CurrentCountry);
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0004BCAB File Offset: 0x00049EAB
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0004BCAE File Offset: 0x00049EAE
		public override short Sid
		{
			get
			{
				return 140;
			}
		}

		// Token: 0x04000B97 RID: 2967
		public const short sid = 140;

		// Token: 0x04000B98 RID: 2968
		private short field_1_default_country;

		// Token: 0x04000B99 RID: 2969
		private short field_2_current_country;
	}
}
