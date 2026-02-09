using System;

namespace NPOI.DDF
{
	// Token: 0x02000009 RID: 9
	public class EscherTertiaryOptRecord : AbstractEscherOptRecord
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002FA9 File Offset: 0x000011A9
		public override string RecordName
		{
			get
			{
				return "TertiaryOpt";
			}
		}

		// Token: 0x04000025 RID: 37
		public const short RECORD_ID = -3806;
	}
}
