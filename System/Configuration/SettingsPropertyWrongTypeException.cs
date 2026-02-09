using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020000AF RID: 175
	[Serializable]
	public class SettingsPropertyWrongTypeException : Exception
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x00023C62 File Offset: 0x00021E62
		public SettingsPropertyWrongTypeException(string message) : base(message)
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00023C6B File Offset: 0x00021E6B
		public SettingsPropertyWrongTypeException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00023C75 File Offset: 0x00021E75
		protected SettingsPropertyWrongTypeException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00023C7F File Offset: 0x00021E7F
		public SettingsPropertyWrongTypeException()
		{
		}
	}
}
