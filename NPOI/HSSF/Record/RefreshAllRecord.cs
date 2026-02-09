using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A7 RID: 679
	public class RefreshAllRecord : StandardRecord
	{
		// Token: 0x0600197A RID: 6522 RVA: 0x0005A6FD File Offset: 0x000588FD
		public RefreshAllRecord(int options)
		{
			this._options = options;
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0005A70C File Offset: 0x0005890C
		public RefreshAllRecord(RecordInputStream in1) : this(in1.ReadUShort())
		{
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0005A71A File Offset: 0x0005891A
		public RefreshAllRecord(bool refreshAll) : this(0)
		{
			this.RefreshAll = refreshAll;
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x0005A72A File Offset: 0x0005892A
		// (set) Token: 0x0600197E RID: 6526 RVA: 0x0005A73C File Offset: 0x0005893C
		public bool RefreshAll
		{
			get
			{
				return RefreshAllRecord.refreshFlag.IsSet(this._options);
			}
			set
			{
				this._options = RefreshAllRecord.refreshFlag.SetBoolean(this._options, value);
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0005A758 File Offset: 0x00058958
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[REFRESHALL]\n");
			stringBuilder.Append("    .refreshall      = ").Append(this.RefreshAll).Append("\n");
			stringBuilder.Append("[/REFRESHALL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0005A7AA File Offset: 0x000589AA
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x0005A7B8 File Offset: 0x000589B8
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x0005A7BB File Offset: 0x000589BB
		public override short Sid
		{
			get
			{
				return 439;
			}
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0005A7C2 File Offset: 0x000589C2
		public override object Clone()
		{
			return new RefreshAllRecord(this._options);
		}

		// Token: 0x04000ECC RID: 3788
		public const short sid = 439;

		// Token: 0x04000ECD RID: 3789
		private static BitField refreshFlag = BitFieldFactory.GetInstance(1);

		// Token: 0x04000ECE RID: 3790
		private int _options;
	}
}
