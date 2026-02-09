using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.Http.Properties;

namespace System.Web.Http
{
	// Token: 0x02000003 RID: 3
	internal static class Error
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000023FC File Offset: 0x000005FC
		internal static string Format(string format, params object[] args)
		{
			return string.Format(CultureInfo.CurrentCulture, format, args);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000240A File Offset: 0x0000060A
		internal static ArgumentException Argument(string messageFormat, params object[] messageArgs)
		{
			return new ArgumentException(Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002418 File Offset: 0x00000618
		internal static ArgumentException Argument(string parameterName, string messageFormat, params object[] messageArgs)
		{
			return new ArgumentException(Error.Format(messageFormat, messageArgs), parameterName);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002428 File Offset: 0x00000628
		internal static ArgumentException ArgumentUriNotHttpOrHttpsScheme(string parameterName, Uri actualValue)
		{
			return new ArgumentException(Error.Format(CommonWebApiResources.ArgumentInvalidHttpUriScheme, new object[]
			{
				actualValue,
				Uri.UriSchemeHttp,
				Uri.UriSchemeHttps
			}), parameterName);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002464 File Offset: 0x00000664
		internal static ArgumentException ArgumentUriNotAbsolute(string parameterName, Uri actualValue)
		{
			return new ArgumentException(Error.Format(CommonWebApiResources.ArgumentInvalidAbsoluteUri, new object[]
			{
				actualValue
			}), parameterName);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002490 File Offset: 0x00000690
		internal static ArgumentException ArgumentUriHasQueryOrFragment(string parameterName, Uri actualValue)
		{
			return new ArgumentException(Error.Format(CommonWebApiResources.ArgumentUriHasQueryOrFragment, new object[]
			{
				actualValue
			}), parameterName);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000024B9 File Offset: 0x000006B9
		internal static ArgumentNullException PropertyNull()
		{
			return new ArgumentNullException("value");
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000024C5 File Offset: 0x000006C5
		internal static ArgumentNullException ArgumentNull(string parameterName)
		{
			return new ArgumentNullException(parameterName);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000024CD File Offset: 0x000006CD
		internal static ArgumentNullException ArgumentNull(string parameterName, string messageFormat, params object[] messageArgs)
		{
			return new ArgumentNullException(parameterName, Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000024DC File Offset: 0x000006DC
		internal static ArgumentException ArgumentNullOrEmpty(string parameterName)
		{
			return Error.Argument(parameterName, CommonWebApiResources.ArgumentNullOrEmpty, new object[]
			{
				parameterName
			});
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002500 File Offset: 0x00000700
		internal static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName, object actualValue, string messageFormat, params object[] messageArgs)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002510 File Offset: 0x00000710
		internal static ArgumentOutOfRangeException ArgumentMustBeGreaterThanOrEqualTo(string parameterName, object actualValue, object minValue)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, Error.Format(CommonWebApiResources.ArgumentMustBeGreaterThanOrEqualTo, new object[]
			{
				minValue
			}));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000253C File Offset: 0x0000073C
		internal static ArgumentOutOfRangeException ArgumentMustBeLessThanOrEqualTo(string parameterName, object actualValue, object maxValue)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, Error.Format(CommonWebApiResources.ArgumentMustBeLessThanOrEqualTo, new object[]
			{
				maxValue
			}));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002566 File Offset: 0x00000766
		internal static KeyNotFoundException KeyNotFound()
		{
			return new KeyNotFoundException();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000256D File Offset: 0x0000076D
		internal static KeyNotFoundException KeyNotFound(string messageFormat, params object[] messageArgs)
		{
			return new KeyNotFoundException(Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000257B File Offset: 0x0000077B
		internal static ObjectDisposedException ObjectDisposed(string messageFormat, params object[] messageArgs)
		{
			return new ObjectDisposedException(null, Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000258A File Offset: 0x0000078A
		internal static OperationCanceledException OperationCanceled()
		{
			return new OperationCanceledException();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002591 File Offset: 0x00000791
		internal static OperationCanceledException OperationCanceled(string messageFormat, params object[] messageArgs)
		{
			return new OperationCanceledException(Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000259F File Offset: 0x0000079F
		internal static InvalidEnumArgumentException InvalidEnumArgument(string parameterName, int invalidValue, Type enumClass)
		{
			return new InvalidEnumArgumentException(parameterName, invalidValue, enumClass);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000025A9 File Offset: 0x000007A9
		internal static InvalidOperationException InvalidOperation(string messageFormat, params object[] messageArgs)
		{
			return new InvalidOperationException(Error.Format(messageFormat, messageArgs));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000025B7 File Offset: 0x000007B7
		internal static InvalidOperationException InvalidOperation(Exception innerException, string messageFormat, params object[] messageArgs)
		{
			return new InvalidOperationException(Error.Format(messageFormat, messageArgs), innerException);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000025C6 File Offset: 0x000007C6
		internal static NotSupportedException NotSupported(string messageFormat, params object[] messageArgs)
		{
			return new NotSupportedException(Error.Format(messageFormat, messageArgs));
		}
	}
}
