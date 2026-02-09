using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000276 RID: 630
	public class IterationRecord : StandardRecord
	{
		// Token: 0x0600178A RID: 6026 RVA: 0x00053BDF File Offset: 0x00051DDF
		public IterationRecord(bool iterateOn)
		{
			this._flags = IterationRecord.iterationOn.SetBoolean(0, iterateOn);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00053BF9 File Offset: 0x00051DF9
		public IterationRecord(RecordInputStream in1)
		{
			this._flags = (int)in1.ReadShort();
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x00053C0D File Offset: 0x00051E0D
		// (set) Token: 0x0600178D RID: 6029 RVA: 0x00053C1F File Offset: 0x00051E1F
		public bool Iteration
		{
			get
			{
				return IterationRecord.iterationOn.IsSet(this._flags);
			}
			set
			{
				this._flags = IterationRecord.iterationOn.SetBoolean(this._flags, value);
			}
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x00053C38 File Offset: 0x00051E38
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ITERATION]\n");
			stringBuilder.Append("    .flags      = ").Append(HexDump.ShortToHex(this._flags)).Append("\n");
			stringBuilder.Append("[/ITERATION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x00053C8F File Offset: 0x00051E8F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._flags);
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x00053C9D File Offset: 0x00051E9D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00053CA0 File Offset: 0x00051EA0
		public override short Sid
		{
			get
			{
				return 17;
			}
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00053CA4 File Offset: 0x00051EA4
		public override object Clone()
		{
			return new IterationRecord(this.Iteration);
		}

		// Token: 0x04000DC9 RID: 3529
		public const short sid = 17;

		// Token: 0x04000DCA RID: 3530
		private static BitField iterationOn = BitFieldFactory.GetInstance(1);

		// Token: 0x04000DCB RID: 3531
		private int _flags;
	}
}
