using System;
using System.IO;

namespace log4net.Util
{
	// Token: 0x02000108 RID: 264
	public class ProtectCloseTextWriter : TextWriterAdapter
	{
		// Token: 0x060007E9 RID: 2025 RVA: 0x0001F0F4 File Offset: 0x0001E0F4
		public ProtectCloseTextWriter(TextWriter writer) : base(writer)
		{
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0001F100 File Offset: 0x0001E100
		public void Attach(TextWriter writer)
		{
			base.Writer = writer;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001F10B File Offset: 0x0001E10B
		public override void Close()
		{
		}
	}
}
