using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029C RID: 668
	public class RecalcIdRecord : StandardRecord
	{
		// Token: 0x0600191A RID: 6426 RVA: 0x0005863E File Offset: 0x0005683E
		public RecalcIdRecord()
		{
			this._reserved0 = 0;
			this._engineId = 0;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x00058654 File Offset: 0x00056854
		public RecalcIdRecord(RecordInputStream in1)
		{
			in1.ReadUShort();
			this._reserved0 = in1.ReadUShort();
			this._engineId = in1.ReadInt();
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x0005867B File Offset: 0x0005687B
		public bool IsNeeded
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x00058680 File Offset: 0x00056880
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[RECALCID]\n");
			stringBuilder.Append("    .reserved = ").Append(HexDump.ShortToHex(this._reserved0)).Append("\n");
			stringBuilder.Append("    .engineId = ").Append(HexDump.IntToHex(this._engineId)).Append("\n");
			stringBuilder.Append("[/RECALCID]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000586FD File Offset: 0x000568FD
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(449);
			out1.WriteShort(this._reserved0);
			out1.WriteInt(this._engineId);
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x0005872B File Offset: 0x0005692B
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x00058722 File Offset: 0x00056922
		public int EngineId
		{
			get
			{
				return this._engineId;
			}
			set
			{
				this._engineId = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x00058733 File Offset: 0x00056933
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x00058736 File Offset: 0x00056936
		public override short Sid
		{
			get
			{
				return 449;
			}
		}

		// Token: 0x04000EA7 RID: 3751
		public const short sid = 449;

		// Token: 0x04000EA8 RID: 3752
		private int _reserved0;

		// Token: 0x04000EA9 RID: 3753
		private int _engineId;
	}
}
