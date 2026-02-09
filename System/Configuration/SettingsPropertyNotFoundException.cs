using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020000AC RID: 172
	[Serializable]
	public class SettingsPropertyNotFoundException : Exception
	{
		// Token: 0x060005E4 RID: 1508 RVA: 0x0002330C File Offset: 0x0002150C
		public SettingsPropertyNotFoundException(string message) : base(message)
		{
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00023315 File Offset: 0x00021515
		public SettingsPropertyNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0002331F File Offset: 0x0002151F
		protected SettingsPropertyNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00023329 File Offset: 0x00021529
		public SettingsPropertyNotFoundException()
		{
		}
	}
}
