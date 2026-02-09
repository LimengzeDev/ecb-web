using System;
using System.Diagnostics;

namespace HtmlAgilityPack
{
	// Token: 0x02000024 RID: 36
	internal class HtmlConsoleListener : TraceListener
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00011C8E File Offset: 0x0000FE8E
		public override void Write(string Message)
		{
			this.Write(Message, "");
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00011C9C File Offset: 0x0000FE9C
		public override void Write(string Message, string Category)
		{
			Console.Write("T:" + Category + ": " + Message);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00011CB4 File Offset: 0x0000FEB4
		public override void WriteLine(string Message)
		{
			this.Write(Message + "\n");
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00011CC7 File Offset: 0x0000FEC7
		public override void WriteLine(string Message, string Category)
		{
			this.Write(Message + "\n", Category);
		}
	}
}
