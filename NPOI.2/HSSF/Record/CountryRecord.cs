using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000113 RID: 275
	public class CountryRecord : Record
	{
		// Token: 0x0600098A RID: 2442 RVA: 0x000164A4 File Offset: 0x000146A4
		public CountryRecord()
		{
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000164AC File Offset: 0x000146AC
		public CountryRecord(RecordInputStream in1)
		{
			this.field_1_default_country = in1.ReadShort();
			this.field_2_current_country = in1.ReadShort();
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x000164CC File Offset: 0x000146CC
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x000164D4 File Offset: 0x000146D4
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

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x000164DD File Offset: 0x000146DD
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x000164E5 File Offset: 0x000146E5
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

		// Token: 0x06000990 RID: 2448 RVA: 0x000164F0 File Offset: 0x000146F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[COUNTRY]\n");
			stringBuilder.Append("    .defaultcountry  = ").Append(StringUtil.ToHexString(this.DefaultCountry)).Append("\n");
			stringBuilder.Append("    .currentcountry  = ").Append(StringUtil.ToHexString(this.CurrentCountry)).Append("\n");
			stringBuilder.Append("[/COUNTRY]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0001656D File Offset: 0x0001476D
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 140);
			LittleEndian.PutShort(data, 2 + offset, 4);
			LittleEndian.PutShort(data, 4 + offset, this.DefaultCountry);
			LittleEndian.PutShort(data, 6 + offset, this.CurrentCountry);
			return this.RecordSize;
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x000165A9 File Offset: 0x000147A9
		public override int RecordSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x000165AC File Offset: 0x000147AC
		public override short Sid
		{
			get
			{
				return 140;
			}
		}

		// Token: 0x040003DA RID: 986
		public const short sid = 140;

		// Token: 0x040003DB RID: 987
		private short field_1_default_country;

		// Token: 0x040003DC RID: 988
		private short field_2_current_country;
	}
}
