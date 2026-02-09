using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000071 RID: 113
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public static class TransactionInterop
	{
		// Token: 0x06000354 RID: 852 RVA: 0x00011164 File Offset: 0x00010564
		internal static OletxTransaction ConvertToOletxTransaction(Transaction transaction)
		{
			if (null == transaction)
			{
				throw new ArgumentNullException("transaction");
			}
			if (transaction.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (transaction.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), transaction.DistributedTxId);
			}
			return transaction.Promote();
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000111C0 File Offset: 0x000105C0
		public static byte[] GetExportCookie(Transaction transaction, byte[] whereabouts)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			byte[] array = null;
			if (null == transaction)
			{
				throw new ArgumentNullException("transaction");
			}
			if (whereabouts == null)
			{
				throw new ArgumentNullException("whereabouts");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetExportCookie");
			}
			byte[] array2 = new byte[whereabouts.Length];
			Array.Copy(whereabouts, array2, whereabouts.Length);
			whereabouts = array2;
			int num = 0;
			uint num2 = 0U;
			CoTaskMemHandle coTaskMemHandle = null;
			OletxTransaction oletxTransaction = TransactionInterop.ConvertToOletxTransaction(transaction);
			try
			{
				oletxTransaction.realOletxTransaction.TransactionShim.Export(Convert.ToUInt32(whereabouts.Length), whereabouts, out num, out num2, out coTaskMemHandle);
				array = new byte[num2];
				Marshal.Copy(coTaskMemHandle.DangerousGetHandle(), array, 0, Convert.ToInt32(num2));
			}
			catch (COMException ex)
			{
				OletxTransactionManager.ProxyException(ex);
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), ex);
			}
			finally
			{
				if (coTaskMemHandle != null)
				{
					coTaskMemHandle.Close();
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetExportCookie");
			}
			return array;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000112F4 File Offset: 0x000106F4
		public static Transaction GetTransactionFromExportCookie(byte[] cookie)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (cookie == null)
			{
				throw new ArgumentNullException("cookie");
			}
			if (cookie.Length < 32)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "cookie");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromExportCookie");
			}
			byte[] array = new byte[cookie.Length];
			Array.Copy(cookie, array, cookie.Length);
			cookie = array;
			ITransactionShim transactionShim = null;
			Guid empty = Guid.Empty;
			OletxTransactionIsolationLevel oletxIsoLevel = OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE;
			OutcomeEnlistment outcomeEnlistment = null;
			byte[] array2 = new byte[16];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = cookie[i + 16];
			}
			Guid transactionIdentifier = new Guid(array2);
			Transaction transaction = TransactionManager.FindPromotedTransaction(transactionIdentifier);
			if (null != transaction)
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromExportCookie");
				}
				return transaction;
			}
			OletxTransactionManager distributedTransactionManager = TransactionManager.DistributedTransactionManager;
			distributedTransactionManager.dtcTransactionManagerLock.AcquireReaderLock(-1);
			try
			{
				outcomeEnlistment = new OutcomeEnlistment();
				IntPtr intPtr = IntPtr.Zero;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					intPtr = HandleTable.AllocHandle(outcomeEnlistment);
					distributedTransactionManager.DtcTransactionManager.ProxyShimFactory.Import(Convert.ToUInt32(cookie.Length), cookie, intPtr, out empty, out oletxIsoLevel, out transactionShim);
				}
				finally
				{
					if (transactionShim == null && intPtr != IntPtr.Zero)
					{
						HandleTable.FreeHandle(intPtr);
					}
				}
			}
			catch (COMException ex)
			{
				OletxTransactionManager.ProxyException(ex);
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), ex);
			}
			finally
			{
				distributedTransactionManager.dtcTransactionManagerLock.ReleaseReaderLock();
			}
			RealOletxTransaction realOletxTransaction = new RealOletxTransaction(distributedTransactionManager, transactionShim, outcomeEnlistment, empty, oletxIsoLevel, false);
			OletxTransaction oletx = new OletxTransaction(realOletxTransaction);
			transaction = TransactionManager.FindOrCreatePromotedTransaction(transactionIdentifier, oletx);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromExportCookie");
			}
			return transaction;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00011500 File Offset: 0x00010900
		public static byte[] GetTransmitterPropagationToken(Transaction transaction)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (null == transaction)
			{
				throw new ArgumentNullException("transaction");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransmitterPropagationToken");
			}
			OletxTransaction oletxTx = TransactionInterop.ConvertToOletxTransaction(transaction);
			byte[] transmitterPropagationToken = TransactionInterop.GetTransmitterPropagationToken(oletxTx);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransmitterPropagationToken");
			}
			return transmitterPropagationToken;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00011574 File Offset: 0x00010974
		internal static byte[] GetTransmitterPropagationToken(OletxTransaction oletxTx)
		{
			byte[] array = null;
			CoTaskMemHandle coTaskMemHandle = null;
			uint num = 0U;
			try
			{
				oletxTx.realOletxTransaction.TransactionShim.GetPropagationToken(out num, out coTaskMemHandle);
				array = new byte[num];
				Marshal.Copy(coTaskMemHandle.DangerousGetHandle(), array, 0, Convert.ToInt32(num));
			}
			catch (COMException comException)
			{
				OletxTransactionManager.ProxyException(comException);
				throw;
			}
			finally
			{
				if (coTaskMemHandle != null)
				{
					coTaskMemHandle.Close();
				}
			}
			return array;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00011604 File Offset: 0x00010A04
		public static Transaction GetTransactionFromTransmitterPropagationToken(byte[] propagationToken)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (propagationToken == null)
			{
				throw new ArgumentNullException("propagationToken");
			}
			if (propagationToken.Length < 24)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "propagationToken");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromTransmitterPropagationToken");
			}
			byte[] array = new byte[16];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = propagationToken[i + 8];
			}
			Guid transactionIdentifier = new Guid(array);
			Transaction transaction = TransactionManager.FindPromotedTransaction(transactionIdentifier);
			if (null != transaction)
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromTransmitterPropagationToken");
				}
				return transaction;
			}
			OletxTransaction oletxTransactionFromTransmitterPropigationToken = TransactionInterop.GetOletxTransactionFromTransmitterPropigationToken(propagationToken);
			Transaction result = TransactionManager.FindOrCreatePromotedTransaction(transactionIdentifier, oletxTransactionFromTransmitterPropigationToken);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromTransmitterPropagationToken");
			}
			return result;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000116E8 File Offset: 0x00010AE8
		internal static OletxTransaction GetOletxTransactionFromTransmitterPropigationToken(byte[] propagationToken)
		{
			ITransactionShim transactionShim = null;
			if (propagationToken == null)
			{
				throw new ArgumentNullException("propagationToken");
			}
			if (propagationToken.Length < 24)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "propagationToken");
			}
			byte[] array = new byte[propagationToken.Length];
			Array.Copy(propagationToken, array, propagationToken.Length);
			propagationToken = array;
			OletxTransactionManager distributedTransactionManager = TransactionManager.DistributedTransactionManager;
			distributedTransactionManager.dtcTransactionManagerLock.AcquireReaderLock(-1);
			OutcomeEnlistment outcomeEnlistment;
			Guid identifier;
			OletxTransactionIsolationLevel oletxIsoLevel;
			try
			{
				outcomeEnlistment = new OutcomeEnlistment();
				IntPtr intPtr = IntPtr.Zero;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					intPtr = HandleTable.AllocHandle(outcomeEnlistment);
					distributedTransactionManager.DtcTransactionManager.ProxyShimFactory.ReceiveTransaction(Convert.ToUInt32(propagationToken.Length), propagationToken, intPtr, out identifier, out oletxIsoLevel, out transactionShim);
				}
				finally
				{
					if (transactionShim == null && intPtr != IntPtr.Zero)
					{
						HandleTable.FreeHandle(intPtr);
					}
				}
			}
			catch (COMException ex)
			{
				OletxTransactionManager.ProxyException(ex);
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), ex);
			}
			finally
			{
				distributedTransactionManager.dtcTransactionManagerLock.ReleaseReaderLock();
			}
			RealOletxTransaction realOletxTransaction = new RealOletxTransaction(distributedTransactionManager, transactionShim, outcomeEnlistment, identifier, oletxIsoLevel, false);
			return new OletxTransaction(realOletxTransaction);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00011830 File Offset: 0x00010C30
		public static IDtcTransaction GetDtcTransaction(Transaction transaction)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (null == transaction)
			{
				throw new ArgumentNullException("transaction");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetDtcTransaction");
			}
			IDtcTransaction result = null;
			OletxTransaction oletxTransaction = TransactionInterop.ConvertToOletxTransaction(transaction);
			try
			{
				oletxTransaction.realOletxTransaction.TransactionShim.GetITransactionNative(out result);
			}
			catch (COMException comException)
			{
				OletxTransactionManager.ProxyException(comException);
				throw;
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetDtcTransaction");
			}
			return result;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000118D8 File Offset: 0x00010CD8
		public static Transaction GetTransactionFromDtcTransaction(IDtcTransaction transactionNative)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			bool flag = false;
			ITransactionShim transactionShim = null;
			Guid empty = Guid.Empty;
			OletxTransactionIsolationLevel oletxIsoLevel = OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE;
			OutcomeEnlistment outcomeEnlistment = null;
			if (transactionNative == null)
			{
				throw new ArgumentNullException("transactionNative");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromDtc");
			}
			ITransactionNativeInternal transactionNativeInternal = transactionNative as ITransactionNativeInternal;
			if (transactionNativeInternal == null)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "transactionNative");
			}
			OletxXactTransInfo oletxXactTransInfo;
			try
			{
				transactionNativeInternal.GetTransactionInfo(out oletxXactTransInfo);
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_NOTRANSACTION != ex.ErrorCode)
				{
					throw;
				}
				flag = true;
				oletxXactTransInfo.uow = Guid.Empty;
			}
			OletxTransactionManager distributedTransactionManager = TransactionManager.DistributedTransactionManager;
			Transaction transaction;
			if (!flag)
			{
				transaction = TransactionManager.FindPromotedTransaction(oletxXactTransInfo.uow);
				if (null != transaction)
				{
					if (DiagnosticTrace.Verbose)
					{
						MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromDtcTransaction");
					}
					return transaction;
				}
				distributedTransactionManager.dtcTransactionManagerLock.AcquireReaderLock(-1);
				try
				{
					outcomeEnlistment = new OutcomeEnlistment();
					IntPtr intPtr = IntPtr.Zero;
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						intPtr = HandleTable.AllocHandle(outcomeEnlistment);
						distributedTransactionManager.DtcTransactionManager.ProxyShimFactory.CreateTransactionShim(transactionNative, intPtr, out empty, out oletxIsoLevel, out transactionShim);
					}
					finally
					{
						if (transactionShim == null && intPtr != IntPtr.Zero)
						{
							HandleTable.FreeHandle(intPtr);
						}
					}
				}
				catch (COMException comException)
				{
					OletxTransactionManager.ProxyException(comException);
					throw;
				}
				finally
				{
					distributedTransactionManager.dtcTransactionManagerLock.ReleaseReaderLock();
				}
				RealOletxTransaction realOletxTransaction = new RealOletxTransaction(distributedTransactionManager, transactionShim, outcomeEnlistment, empty, oletxIsoLevel, false);
				OletxTransaction oletxTransaction = new OletxTransaction(realOletxTransaction);
				transaction = TransactionManager.FindOrCreatePromotedTransaction(oletxXactTransInfo.uow, oletxTransaction);
			}
			else
			{
				RealOletxTransaction realOletxTransaction = new RealOletxTransaction(distributedTransactionManager, null, null, empty, OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE, false);
				OletxTransaction oletxTransaction = new OletxTransaction(realOletxTransaction);
				transaction = new Transaction(oletxTransaction);
				TransactionManager.FireDistributedTransactionStarted(transaction);
				oletxTransaction.savedLtmPromotedTransaction = transaction;
				InternalTransaction.DistributedTransactionOutcome(transaction.internalTransaction, TransactionStatus.InDoubt);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetTransactionFromDtc");
			}
			return transaction;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00011B24 File Offset: 0x00010F24
		public static byte[] GetWhereabouts()
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			byte[] result = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetWhereabouts");
			}
			OletxTransactionManager distributedTransactionManager = TransactionManager.DistributedTransactionManager;
			if (distributedTransactionManager == null)
			{
				throw new ArgumentException(SR.GetString("ArgumentWrongType"), "transactionManager");
			}
			distributedTransactionManager.dtcTransactionManagerLock.AcquireReaderLock(-1);
			try
			{
				result = distributedTransactionManager.DtcTransactionManager.Whereabouts;
			}
			finally
			{
				distributedTransactionManager.dtcTransactionManagerLock.ReleaseReaderLock();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "TransactionInterop.GetWhereabouts");
			}
			return result;
		}

		// Token: 0x040000C8 RID: 200
		public static readonly Guid PromoterTypeDtc = new Guid("14229753-FFE1-428D-82B7-DF73045CB8DA");
	}
}
