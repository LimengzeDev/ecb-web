using System;
using System.Diagnostics;

namespace System.IO.Compression
{
	// Token: 0x02000419 RID: 1049
	internal class CompressionTracingSwitch : Switch
	{
		// Token: 0x06002756 RID: 10070 RVA: 0x000B5447 File Offset: 0x000B3647
		internal CompressionTracingSwitch(string displayName, string description) : base(displayName, description)
		{
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x000B5451 File Offset: 0x000B3651
		public static bool Verbose
		{
			get
			{
				return CompressionTracingSwitch.tracingSwitch.SwitchSetting >= 2;
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x000B5463 File Offset: 0x000B3663
		public static bool Informational
		{
			get
			{
				return CompressionTracingSwitch.tracingSwitch.SwitchSetting >= 1;
			}
		}

		// Token: 0x0400214A RID: 8522
		internal static readonly CompressionTracingSwitch tracingSwitch = new CompressionTracingSwitch("CompressionSwitch", "Compression Library Tracing Switch");
	}
}
