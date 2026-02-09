using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Microsoft.CSharp.RuntimeBinder
{
	// Token: 0x02000002 RID: 2
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class Binder
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static CallSiteBinder BinaryOperation(CSharpBinderFlags flags, ExpressionType operation, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002051 File Offset: 0x00000251
		public static CallSiteBinder Convert(CSharpBinderFlags flags, Type type, Type context)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002052 File Offset: 0x00000252
		public static CallSiteBinder GetIndex(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002053 File Offset: 0x00000253
		public static CallSiteBinder GetMember(CSharpBinderFlags flags, string name, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002054 File Offset: 0x00000254
		public static CallSiteBinder Invoke(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002055 File Offset: 0x00000255
		public static CallSiteBinder InvokeMember(CSharpBinderFlags flags, string name, IEnumerable<Type> typeArguments, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002056 File Offset: 0x00000256
		public static CallSiteBinder InvokeConstructor(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002057 File Offset: 0x00000257
		public static CallSiteBinder IsEvent(CSharpBinderFlags flags, string name, Type context)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002058 File Offset: 0x00000258
		public static CallSiteBinder SetIndex(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002059 File Offset: 0x00000259
		public static CallSiteBinder SetMember(CSharpBinderFlags flags, string name, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000205A File Offset: 0x0000025A
		public static CallSiteBinder UnaryOperation(CSharpBinderFlags flags, ExpressionType operation, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
		}
	}
}
