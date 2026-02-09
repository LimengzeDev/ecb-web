using System;
using System.EnterpriseServices;

namespace System.Web.Util
{
	// Token: 0x02000227 RID: 551
	public class Transactions
	{
		// Token: 0x06001A47 RID: 6727 RVA: 0x00052458 File Offset: 0x00050658
		public static void InvokeTransacted(TransactedCallback callback, TransactionOption mode)
		{
			bool flag = false;
			Transactions.InvokeTransacted(callback, mode, ref flag);
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00052470 File Offset: 0x00050670
		public static void InvokeTransacted(TransactedCallback callback, TransactionOption mode, ref bool transactionAborted)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "Transaction_not_supported_in_low_trust");
			bool flag = false;
			if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major <= 4)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			if (mode == TransactionOption.Disabled)
			{
				flag = true;
			}
			if (flag)
			{
				callback();
				transactionAborted = false;
				return;
			}
			Transactions.TransactedInvocation transactedInvocation = new Transactions.TransactedInvocation(callback);
			TransactedExecCallback callback2 = new TransactedExecCallback(transactedInvocation.ExecuteTransactedCode);
			PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_PENDING);
			int num;
			try
			{
				num = UnsafeNativeMethods.TransactManagedCallback(callback2, (int)mode);
			}
			finally
			{
				PerfCounters.DecrementCounter(AppPerfCounter.TRANSACTIONS_PENDING);
			}
			if (transactedInvocation.Error != null)
			{
				throw new HttpException(null, transactedInvocation.Error);
			}
			PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_TOTAL);
			if (num == 1)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_COMMITTED);
				transactionAborted = false;
				return;
			}
			if (num == 0)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_ABORTED);
				transactionAborted = true;
				return;
			}
			throw new HttpException(SR.GetString("Cannot_execute_transacted_code"));
		}

		// Token: 0x02000950 RID: 2384
		internal class Utils
		{
			// Token: 0x060069A1 RID: 27041 RVA: 0x000031C1 File Offset: 0x000013C1
			private Utils()
			{
			}

			// Token: 0x17001D23 RID: 7459
			// (get) Token: 0x060069A2 RID: 27042 RVA: 0x001776B0 File Offset: 0x001758B0
			internal static bool IsInTransaction
			{
				get
				{
					bool result = false;
					try
					{
						result = ContextUtil.IsInTransaction;
					}
					catch
					{
					}
					return result;
				}
			}

			// Token: 0x17001D24 RID: 7460
			// (get) Token: 0x060069A3 RID: 27043 RVA: 0x001776DC File Offset: 0x001758DC
			internal static bool AbortPending
			{
				get
				{
					bool result = false;
					try
					{
						if (ContextUtil.MyTransactionVote == TransactionVote.Abort)
						{
							result = true;
						}
					}
					catch
					{
					}
					return result;
				}
			}
		}

		// Token: 0x02000951 RID: 2385
		internal class TransactedInvocation
		{
			// Token: 0x060069A4 RID: 27044 RVA: 0x0017770C File Offset: 0x0017590C
			internal TransactedInvocation(TransactedCallback callback)
			{
				this._callback = callback;
			}

			// Token: 0x060069A5 RID: 27045 RVA: 0x0017771C File Offset: 0x0017591C
			internal int ExecuteTransactedCode()
			{
				TransactedExecState result = TransactedExecState.CommitPending;
				try
				{
					this._callback();
					if (Transactions.Utils.AbortPending)
					{
						result = TransactedExecState.AbortPending;
					}
				}
				catch (Exception error)
				{
					this._error = error;
					result = TransactedExecState.Error;
				}
				return (int)result;
			}

			// Token: 0x17001D25 RID: 7461
			// (get) Token: 0x060069A6 RID: 27046 RVA: 0x00177760 File Offset: 0x00175960
			internal Exception Error
			{
				get
				{
					return this._error;
				}
			}

			// Token: 0x040037D5 RID: 14293
			private TransactedCallback _callback;

			// Token: 0x040037D6 RID: 14294
			private Exception _error;
		}
	}
}
