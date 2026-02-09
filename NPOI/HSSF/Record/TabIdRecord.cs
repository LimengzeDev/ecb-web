using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C0 RID: 704
	public class TabIdRecord : StandardRecord
	{
		// Token: 0x06001ABF RID: 6847 RVA: 0x0005E38F File Offset: 0x0005C58F
		public TabIdRecord()
		{
			this._tabids = TabIdRecord.EMPTY_SHORT_ARRAY;
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x0005E3A4 File Offset: 0x0005C5A4
		public TabIdRecord(RecordInputStream in1)
		{
			this._tabids = new short[in1.Remaining / 2];
			for (int i = 0; i < this._tabids.Length; i++)
			{
				this._tabids[i] = in1.ReadShort();
			}
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x0005E3EB File Offset: 0x0005C5EB
		public void SetTabIdArray(short[] array)
		{
			this._tabids = array;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x0005E3F4 File Offset: 0x0005C5F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TABID]\n");
			stringBuilder.Append("    .elements        = ").Append(this._tabids.Length).Append("\n");
			for (int i = 0; i < this._tabids.Length; i++)
			{
				stringBuilder.Append("    .element_" + i + "       = ").Append(this._tabids[i]).Append("\n");
			}
			stringBuilder.Append("[/TABID]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0005E490 File Offset: 0x0005C690
		public override void Serialize(ILittleEndianOutput out1)
		{
			short[] tabids = this._tabids;
			for (int i = 0; i < tabids.Length; i++)
			{
				out1.WriteShort((int)tabids[i]);
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x0005E4BB File Offset: 0x0005C6BB
		protected override int DataSize
		{
			get
			{
				return this._tabids.Length * 2;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x0005E4C7 File Offset: 0x0005C6C7
		public override short Sid
		{
			get
			{
				return 317;
			}
		}

		// Token: 0x04000F8C RID: 3980
		public const short sid = 317;

		// Token: 0x04000F8D RID: 3981
		private static short[] EMPTY_SHORT_ARRAY = new short[0];

		// Token: 0x04000F8E RID: 3982
		public short[] _tabids;
	}
}
