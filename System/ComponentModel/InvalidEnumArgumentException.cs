using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000571 RID: 1393
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		// Token: 0x060033CA RID: 13258 RVA: 0x000E3776 File Offset: 0x000E1976
		public InvalidEnumArgumentException() : this(null)
		{
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000E377F File Offset: 0x000E197F
		public InvalidEnumArgumentException(string message) : base(message)
		{
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x000E3788 File Offset: 0x000E1988
		public InvalidEnumArgumentException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x000E3792 File Offset: 0x000E1992
		public InvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass) : base(SR.GetString("InvalidEnumArgument", new object[]
		{
			argumentName,
			invalidValue.ToString(CultureInfo.CurrentCulture),
			enumClass.Name
		}), argumentName)
		{
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x000E37C7 File Offset: 0x000E19C7
		protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
