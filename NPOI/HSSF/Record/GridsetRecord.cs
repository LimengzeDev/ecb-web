using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000269 RID: 617
	public class GridsetRecord : StandardRecord
	{
		// Token: 0x060016F9 RID: 5881 RVA: 0x0005214C File Offset: 0x0005034C
		public GridsetRecord()
		{
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x00052154 File Offset: 0x00050354
		public GridsetRecord(RecordInputStream in1)
		{
			this.field_1_gridset_flag = in1.ReadShort();
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x00052168 File Offset: 0x00050368
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x00052173 File Offset: 0x00050373
		public bool Gridset
		{
			get
			{
				return this.field_1_gridset_flag == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_gridset_flag = 1;
					return;
				}
				this.field_1_gridset_flag = 0;
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00052188 File Offset: 0x00050388
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[GRIDSET]\n");
			stringBuilder.Append("    .gridset        = ").Append(this.Gridset).Append("\n");
			stringBuilder.Append("[/GRIDSET]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000521DA File Offset: 0x000503DA
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_gridset_flag);
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x000521E8 File Offset: 0x000503E8
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x000521EB File Offset: 0x000503EB
		public override short Sid
		{
			get
			{
				return 130;
			}
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000521F4 File Offset: 0x000503F4
		public override object Clone()
		{
			return new GridsetRecord
			{
				field_1_gridset_flag = this.field_1_gridset_flag
			};
		}

		// Token: 0x04000D89 RID: 3465
		public const short sid = 130;

		// Token: 0x04000D8A RID: 3466
		public short field_1_gridset_flag;
	}
}
