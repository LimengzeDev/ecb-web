using System;
using System.Runtime.Serialization;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000114 RID: 276
	[Serializable]
	public class ConversionNotSupportedException : ApplicationException
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00020456 File Offset: 0x0001F456
		public ConversionNotSupportedException()
		{
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00020461 File Offset: 0x0001F461
		public ConversionNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0002046D File Offset: 0x0001F46D
		public ConversionNotSupportedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002047A File Offset: 0x0001F47A
		protected ConversionNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00020488 File Offset: 0x0001F488
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue)
		{
			return ConversionNotSupportedException.Create(destinationType, sourceValue, null);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000204A4 File Offset: 0x0001F4A4
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue, Exception innerException)
		{
			ConversionNotSupportedException result;
			if (sourceValue == null)
			{
				result = new ConversionNotSupportedException("Cannot convert value [null] to type [" + destinationType + "]", innerException);
			}
			else
			{
				result = new ConversionNotSupportedException(string.Concat(new object[]
				{
					"Cannot convert from type [",
					sourceValue.GetType(),
					"] value [",
					sourceValue,
					"] to type [",
					destinationType,
					"]"
				}), innerException);
			}
			return result;
		}
	}
}
