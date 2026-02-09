using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200008C RID: 140
	internal static class ValidationUtils
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x0001B520 File Offset: 0x00019720
		public static void ArgumentNotNullOrEmpty(string value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			if (value.Length == 0)
			{
				throw new ArgumentException("'{0}' cannot be empty.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					parameterName
				}), parameterName);
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001B570 File Offset: 0x00019770
		public static void ArgumentNotNullOrEmptyOrWhitespace(string value, string parameterName)
		{
			ValidationUtils.ArgumentNotNullOrEmpty(value, parameterName);
			if (StringUtils.IsWhiteSpace(value))
			{
				throw new ArgumentException("'{0}' cannot only be whitespace.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					parameterName
				}), parameterName);
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001B5BC File Offset: 0x000197BC
		public static void ArgumentTypeIsEnum(Type enumType, string parameterName)
		{
			ValidationUtils.ArgumentNotNull(enumType, "enumType");
			if (!enumType.IsEnum)
			{
				throw new ArgumentException("Type {0} is not an Enum.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					enumType
				}), parameterName);
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001B60C File Offset: 0x0001980C
		public static void ArgumentNotNullOrEmpty<T>(ICollection<T> collection, string parameterName)
		{
			ValidationUtils.ArgumentNotNullOrEmpty<T>(collection, parameterName, "Collection '{0}' cannot be empty.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				parameterName
			}));
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001B644 File Offset: 0x00019844
		public static void ArgumentNotNullOrEmpty<T>(ICollection<T> collection, string parameterName, string message)
		{
			if (collection == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			if (collection.Count == 0)
			{
				throw new ArgumentException(message, parameterName);
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001B668 File Offset: 0x00019868
		public static void ArgumentNotNullOrEmpty(ICollection collection, string parameterName)
		{
			ValidationUtils.ArgumentNotNullOrEmpty(collection, parameterName, "Collection '{0}' cannot be empty.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				parameterName
			}));
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001B6A0 File Offset: 0x000198A0
		public static void ArgumentNotNullOrEmpty(ICollection collection, string parameterName, string message)
		{
			if (collection == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			if (collection.Count == 0)
			{
				throw new ArgumentException(message, parameterName);
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001B6C4 File Offset: 0x000198C4
		public static void ArgumentNotNull(object value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001B6D4 File Offset: 0x000198D4
		public static void ArgumentNotNegative(int value, string parameterName)
		{
			if (value <= 0)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, "Argument cannot be negative.");
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001B6F0 File Offset: 0x000198F0
		public static void ArgumentNotNegative(int value, string parameterName, string message)
		{
			if (value <= 0)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, message);
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001B708 File Offset: 0x00019908
		public static void ArgumentNotZero(int value, string parameterName)
		{
			if (value == 0)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, "Argument cannot be zero.");
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001B724 File Offset: 0x00019924
		public static void ArgumentNotZero(int value, string parameterName, string message)
		{
			if (value == 0)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, message);
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001B73C File Offset: 0x0001993C
		public static void ArgumentIsPositive<T>(T value, string parameterName) where T : struct, IComparable<T>
		{
			if (value.CompareTo(default(T)) != 1)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, "Positive number required.");
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001B77C File Offset: 0x0001997C
		public static void ArgumentIsPositive(int value, string parameterName, string message)
		{
			if (value > 0)
			{
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException(parameterName, value, message);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001B794 File Offset: 0x00019994
		public static void ObjectNotDisposed(bool disposed, Type objectType)
		{
			if (disposed)
			{
				throw new ObjectDisposedException(objectType.Name);
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001B7A8 File Offset: 0x000199A8
		public static void ArgumentConditionTrue(bool condition, string parameterName, string message)
		{
			if (!condition)
			{
				throw new ArgumentException(message, parameterName);
			}
		}

		// Token: 0x04000206 RID: 518
		public const string EmailAddressRegex = "^([a-zA-Z0-9_'+*$%\\^&!\\.\\-])+\\@(([a-zA-Z0-9\\-])+\\.)+([a-zA-Z0-9:]{2,4})+$";

		// Token: 0x04000207 RID: 519
		public const string CurrencyRegex = "(^\\$?(?!0,?\\d)\\d{1,3}(,?\\d{3})*(\\.\\d\\d)?)$";

		// Token: 0x04000208 RID: 520
		public const string DateRegex = "^(((0?[1-9]|[12]\\d|3[01])[\\.\\-\\/](0?[13578]|1[02])[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|((0?[1-9]|[12]\\d|30)[\\.\\-\\/](0?[13456789]|1[012])[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|((0?[1-9]|1\\d|2[0-8])[\\.\\-\\/]0?2[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|(29[\\.\\-\\/]0?2[\\.\\-\\/]((1[6-9]|[2-9]\\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00|[048])))$";

		// Token: 0x04000209 RID: 521
		public const string NumericRegex = "\\d*";
	}
}
