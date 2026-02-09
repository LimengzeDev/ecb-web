using System;

namespace System.Web.Util
{
	// Token: 0x020001F8 RID: 504
	internal static class ExceptionUtil
	{
		// Token: 0x060018F1 RID: 6385 RVA: 0x0004CC8A File Offset: 0x0004AE8A
		internal static ArgumentException ParameterInvalid(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_Invalid", new object[]
			{
				parameter
			}), parameter);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x0004CCA6 File Offset: 0x0004AEA6
		internal static ArgumentException ParameterNullOrEmpty(string parameter)
		{
			return new ArgumentException(SR.GetString("Parameter_NullOrEmpty", new object[]
			{
				parameter
			}), parameter);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x0004CCC2 File Offset: 0x0004AEC2
		internal static ArgumentException PropertyInvalid(string property)
		{
			return new ArgumentException(SR.GetString("Property_Invalid", new object[]
			{
				property
			}), property);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x0004CCDE File Offset: 0x0004AEDE
		internal static ArgumentException PropertyNullOrEmpty(string property)
		{
			return new ArgumentException(SR.GetString("Property_NullOrEmpty", new object[]
			{
				property
			}), property);
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x0004CCFA File Offset: 0x0004AEFA
		internal static InvalidOperationException UnexpectedError(string methodName)
		{
			return new InvalidOperationException(SR.GetString("Unexpected_Error", new object[]
			{
				methodName
			}));
		}
	}
}
