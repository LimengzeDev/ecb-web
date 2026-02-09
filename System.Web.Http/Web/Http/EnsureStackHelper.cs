using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Web.Http
{
	// Token: 0x02000003 RID: 3
	internal class EnsureStackHelper
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000023FC File Offset: 0x000005FC
		internal static void EnsureStack()
		{
			if (EnsureStackHelper._ensureStackAction != null)
			{
				EnsureStackHelper._ensureStackAction();
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002410 File Offset: 0x00000610
		[SecuritySafeCritical]
		private static Action InitializeEnsureStackDelegate()
		{
			Action result;
			try
			{
				Action action = (Action)Delegate.CreateDelegate(typeof(Action), typeof(RuntimeHelpers), "EnsureSufficientExecutionStack");
				action();
				result = action;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		private static readonly Action _ensureStackAction = EnsureStackHelper.InitializeEnsureStackDelegate();
	}
}
