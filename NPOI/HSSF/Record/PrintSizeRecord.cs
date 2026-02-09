using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000299 RID: 665
	public class PrintSizeRecord : StandardRecord
	{
		// Token: 0x060018FD RID: 6397 RVA: 0x00058428 File Offset: 0x00056628
		public PrintSizeRecord()
		{
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00058430 File Offset: 0x00056630
		public PrintSizeRecord(RecordInputStream in1)
		{
			this.printSize = in1.ReadShort();
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x00058444 File Offset: 0x00056644
		// (set) Token: 0x06001900 RID: 6400 RVA: 0x0005844C File Offset: 0x0005664C
		public short PrintSize
		{
			get
			{
				return this.printSize;
			}
			set
			{
				this.printSize = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x00058455 File Offset: 0x00056655
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x00058458 File Offset: 0x00056658
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.printSize);
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x00058466 File Offset: 0x00056666
		public override short Sid
		{
			get
			{
				return 51;
			}
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x0005846C File Offset: 0x0005666C
		public override object Clone()
		{
			return new PrintSizeRecord
			{
				printSize = this.printSize
			};
		}

		// Token: 0x04000E9F RID: 3743
		public const short sid = 51;

		// Token: 0x04000EA0 RID: 3744
		private short printSize;
	}
}
