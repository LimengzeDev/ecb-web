using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000250 RID: 592
	public class DSFRecord : StandardRecord
	{
		// Token: 0x06001549 RID: 5449 RVA: 0x0004D35D File Offset: 0x0004B55D
		private DSFRecord(int options)
		{
			this._options = options;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0004D36C File Offset: 0x0004B56C
		public DSFRecord(bool isBiff5BookStreamPresent) : this(0)
		{
			this._options = DSFRecord.biff5BookStreamFlag.SetBoolean(0, isBiff5BookStreamPresent);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0004D387 File Offset: 0x0004B587
		public DSFRecord(RecordInputStream in1) : this((int)in1.ReadShort())
		{
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x0004D395 File Offset: 0x0004B595
		public bool IsBiff5BookStreamPresent
		{
			get
			{
				return DSFRecord.biff5BookStreamFlag.IsSet(this._options);
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DSF]\n");
			stringBuilder.Append("    .IsDSF           = ").Append(StringUtil.ToHexString(this._options)).Append("\n");
			stringBuilder.Append("[/DSF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0004D3FF File Offset: 0x0004B5FF
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0004D40D File Offset: 0x0004B60D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x0004D410 File Offset: 0x0004B610
		public override short Sid
		{
			get
			{
				return 353;
			}
		}

		// Token: 0x04000BD3 RID: 3027
		public const short sid = 353;

		// Token: 0x04000BD4 RID: 3028
		private int _options;

		// Token: 0x04000BD5 RID: 3029
		private static BitField biff5BookStreamFlag = BitFieldFactory.GetInstance(1);
	}
}
