using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020000AB RID: 171
	[Serializable]
	public class SettingsPropertyIsReadOnlyException : Exception
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x000232E7 File Offset: 0x000214E7
		public SettingsPropertyIsReadOnlyException(string message) : base(message)
		{
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x000232F0 File Offset: 0x000214F0
		public SettingsPropertyIsReadOnlyException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000232FA File Offset: 0x000214FA
		protected SettingsPropertyIsReadOnlyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00023304 File Offset: 0x00021504
		public SettingsPropertyIsReadOnlyException()
		{
		}
	}
}
