using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CD RID: 205
	internal sealed class OletxResourceManager
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x0001AFE8 File Offset: 0x0001A3E8
		internal OletxResourceManager(OletxTransactionManager transactionManager, Guid resourceManagerIdentifier)
		{
			this.resourceManagerShim = null;
			this.oletxTransactionManager = transactionManager;
			this.resourceManagerIdentifier = resourceManagerIdentifier;
			this.enlistmentHashtable = new Hashtable();
			this.reenlistList = new ArrayList();
			this.reenlistPendingList = new ArrayList();
			this.reenlistThreadTimer = null;
			this.reenlistThread = null;
			this.recoveryCompleteCalledByApplication = false;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001B048 File Offset: 0x0001A448
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0001B218 File Offset: 0x0001A618
		internal IResourceManagerShim ResourceManagerShim
		{
			get
			{
				IResourceManagerShim resourceManagerShim = null;
				if (this.resourceManagerShim == null)
				{
					lock (this)
					{
						if (this.resourceManagerShim == null)
						{
							this.oletxTransactionManager.dtcTransactionManagerLock.AcquireReaderLock(-1);
							try
							{
								Guid guid = this.resourceManagerIdentifier;
								IntPtr intPtr = IntPtr.Zero;
								RuntimeHelpers.PrepareConstrainedRegions();
								try
								{
									intPtr = HandleTable.AllocHandle(this);
									this.oletxTransactionManager.DtcTransactionManager.ProxyShimFactory.CreateResourceManager(guid, intPtr, out resourceManagerShim);
								}
								finally
								{
									if (resourceManagerShim == null && intPtr != IntPtr.Zero)
									{
										HandleTable.FreeHandle(intPtr);
									}
								}
							}
							catch (COMException ex)
							{
								if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
								{
									throw;
								}
								resourceManagerShim = null;
								if (DiagnosticTrace.Verbose)
								{
									ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
								}
							}
							catch (TransactionException ex2)
							{
								COMException ex3 = ex2.InnerException as COMException;
								if (ex3 == null)
								{
									throw;
								}
								if (NativeMethods.XACT_E_CONNECTION_DOWN != ex3.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex3.ErrorCode)
								{
									throw;
								}
								resourceManagerShim = null;
								if (DiagnosticTrace.Verbose)
								{
									ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex2);
								}
							}
							finally
							{
								this.oletxTransactionManager.dtcTransactionManagerLock.ReleaseReaderLock();
							}
							Thread.MemoryBarrier();
							this.resourceManagerShim = resourceManagerShim;
						}
					}
				}
				return this.resourceManagerShim;
			}
			set
			{
				this.resourceManagerShim = value;
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001B22C File Offset: 0x0001A62C
		internal bool CallProxyReenlistComplete()
		{
			bool result = false;
			if (this.RecoveryCompleteCalledByApplication)
			{
				try
				{
					IResourceManagerShim resourceManagerShim = this.ResourceManagerShim;
					if (resourceManagerShim != null)
					{
						resourceManagerShim.ReenlistComplete();
						result = true;
					}
					return result;
				}
				catch (COMException ex)
				{
					if (NativeMethods.XACT_E_CONNECTION_DOWN == ex.ErrorCode || NativeMethods.XACT_E_TMNOTAVAILABLE == ex.ErrorCode)
					{
						result = false;
						if (DiagnosticTrace.Verbose)
						{
							ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
						}
					}
					else
					{
						if (NativeMethods.XACT_E_RECOVERYALREADYDONE != ex.ErrorCode)
						{
							OletxTransactionManager.ProxyException(ex);
							throw;
						}
						result = true;
					}
					return result;
				}
				finally
				{
				}
			}
			result = true;
			return result;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0001B2E4 File Offset: 0x0001A6E4
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x0001B2F8 File Offset: 0x0001A6F8
		internal bool RecoveryCompleteCalledByApplication
		{
			get
			{
				return this.recoveryCompleteCalledByApplication;
			}
			set
			{
				this.recoveryCompleteCalledByApplication = value;
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001B30C File Offset: 0x0001A70C
		internal void TMDownFromInternalRM(OletxTransactionManager oletxTM)
		{
			Hashtable hashtable = null;
			this.ResourceManagerShim = null;
			object syncRoot = this.enlistmentHashtable.SyncRoot;
			lock (syncRoot)
			{
				hashtable = (Hashtable)this.enlistmentHashtable.Clone();
			}
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				OletxEnlistment oletxEnlistment = enumerator.Value as OletxEnlistment;
				if (oletxEnlistment != null)
				{
					oletxEnlistment.TMDownFromInternalRM(oletxTM);
				}
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001B3A0 File Offset: 0x0001A7A0
		public void TMDown()
		{
			this.StartReenlistThread();
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001B3B4 File Offset: 0x0001A7B4
		internal OletxEnlistment EnlistDurable(OletxTransaction oletxTransaction, bool canDoSinglePhase, IEnlistmentNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions)
		{
			IResourceManagerShim resourceManagerShim = null;
			IEnlistmentShim enlistmentShim = null;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			Guid empty = Guid.Empty;
			IntPtr intPtr = IntPtr.Zero;
			bool flag = false;
			bool flag2 = false;
			OletxEnlistment oletxEnlistment = new OletxEnlistment(canDoSinglePhase, enlistmentNotification, oletxTransaction.RealTransaction.TxGuid, enlistmentOptions, this, oletxTransaction);
			bool flag3 = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
				{
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
					}
					finally
					{
						oletxTransaction.RealTransaction.IncrementUndecidedEnlistments();
						flag2 = true;
					}
				}
				OletxEnlistment obj = oletxEnlistment;
				lock (obj)
				{
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						resourceManagerShim = this.ResourceManagerShim;
						if (resourceManagerShim == null)
						{
							throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), null);
						}
						if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
						{
							intPtr = HandleTable.AllocHandle(oletxEnlistment);
							RuntimeHelpers.PrepareConstrainedRegions();
							try
							{
							}
							finally
							{
								oletxTransaction.RealTransaction.TransactionShim.Phase0Enlist(intPtr, out phase0EnlistmentShim);
								flag = true;
							}
							oletxEnlistment.Phase0EnlistmentShim = phase0EnlistmentShim;
						}
						oletxEnlistment.phase1Handle = HandleTable.AllocHandle(oletxEnlistment);
						resourceManagerShim.Enlist(oletxTransaction.RealTransaction.TransactionShim, oletxEnlistment.phase1Handle, out enlistmentShim);
						oletxEnlistment.EnlistmentShim = enlistmentShim;
					}
					catch (COMException ex)
					{
						if (NativeMethods.XACT_E_TOOMANY_ENLISTMENTS == ex.ErrorCode)
						{
							throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("OletxTooManyEnlistments"), ex, (oletxEnlistment == null) ? Guid.Empty : oletxEnlistment.DistributedTxId);
						}
						OletxTransactionManager.ProxyException(ex);
						throw;
					}
					finally
					{
						if (oletxEnlistment.EnlistmentShim == null)
						{
							if (intPtr != IntPtr.Zero && !flag)
							{
								HandleTable.FreeHandle(intPtr);
							}
							if (oletxEnlistment.phase1Handle != IntPtr.Zero)
							{
								HandleTable.FreeHandle(oletxEnlistment.phase1Handle);
							}
						}
					}
				}
				flag3 = true;
			}
			finally
			{
				if (!flag3 && (enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) > EnlistmentOptions.None && flag2)
				{
					oletxTransaction.RealTransaction.DecrementUndecidedEnlistments();
				}
			}
			return oletxEnlistment;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001B5F8 File Offset: 0x0001A9F8
		internal OletxEnlistment Reenlist(int prepareInfoLength, byte[] prepareInfo, IEnlistmentNotificationInternal enlistmentNotification)
		{
			OletxTransactionOutcome oletxTransactionOutcome = OletxTransactionOutcome.NotKnownYet;
			OletxTransactionStatus xactStatus = OletxTransactionStatus.OLETX_TRANSACTION_STATUS_NONE;
			MemoryStream serializationStream = new MemoryStream(prepareInfo);
			IFormatter formatter = new BinaryFormatter();
			OletxRecoveryInformation oletxRecoveryInformation;
			try
			{
				oletxRecoveryInformation = (formatter.Deserialize(serializationStream) as OletxRecoveryInformation);
			}
			catch (SerializationException innerException)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "prepareInfo", innerException);
			}
			if (oletxRecoveryInformation == null)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "prepareInfo");
			}
			byte[] array = new byte[16];
			for (int i = 0; i < 16; i++)
			{
				array[i] = oletxRecoveryInformation.proxyRecoveryInformation[i + 16];
			}
			Guid a = new Guid(array);
			if (a != this.resourceManagerIdentifier)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("ResourceManagerIdDoesNotMatchRecoveryInformation"), null);
			}
			try
			{
				IResourceManagerShim resourceManagerShim = this.ResourceManagerShim;
				if (resourceManagerShim == null)
				{
					throw new COMException(SR.GetString("DtcTransactionManagerUnavailable"), NativeMethods.XACT_E_CONNECTION_DOWN);
				}
				resourceManagerShim.Reenlist(Convert.ToUInt32(oletxRecoveryInformation.proxyRecoveryInformation.Length, CultureInfo.InvariantCulture), oletxRecoveryInformation.proxyRecoveryInformation, out oletxTransactionOutcome);
				if (OletxTransactionOutcome.Committed == oletxTransactionOutcome)
				{
					xactStatus = OletxTransactionStatus.OLETX_TRANSACTION_STATUS_COMMITTED;
				}
				else if (OletxTransactionOutcome.Aborted == oletxTransactionOutcome)
				{
					xactStatus = OletxTransactionStatus.OLETX_TRANSACTION_STATUS_ABORTED;
				}
				else
				{
					xactStatus = OletxTransactionStatus.OLETX_TRANSACTION_STATUS_PREPARED;
					this.StartReenlistThread();
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode)
				{
					throw;
				}
				xactStatus = OletxTransactionStatus.OLETX_TRANSACTION_STATUS_PREPARED;
				this.ResourceManagerShim = null;
				this.StartReenlistThread();
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			finally
			{
			}
			return new OletxEnlistment(enlistmentNotification, xactStatus, oletxRecoveryInformation.proxyRecoveryInformation, this);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001B7C0 File Offset: 0x0001ABC0
		internal void RecoveryComplete()
		{
			Timer timer = null;
			this.RecoveryCompleteCalledByApplication = true;
			try
			{
				ArrayList obj = this.reenlistList;
				lock (obj)
				{
					lock (this)
					{
						if (this.reenlistList.Count == 0 && this.reenlistPendingList.Count == 0)
						{
							if (this.reenlistThreadTimer != null)
							{
								timer = this.reenlistThreadTimer;
								this.reenlistThreadTimer = null;
							}
							if (!this.CallProxyReenlistComplete())
							{
								this.StartReenlistThread();
							}
						}
						else
						{
							this.StartReenlistThread();
						}
					}
				}
			}
			finally
			{
				if (timer != null)
				{
					timer.Dispose();
				}
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001B8B0 File Offset: 0x0001ACB0
		internal void StartReenlistThread()
		{
			lock (this)
			{
				if (this.reenlistThreadTimer == null && this.reenlistThread == null)
				{
					this.reenlistThreadTimer = new Timer(new TimerCallback(this.ReenlistThread), this, 10, -1);
				}
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001B91C File Offset: 0x0001AD1C
		internal void RemoveFromReenlistPending(OletxEnlistment enlistment)
		{
			ArrayList obj = this.reenlistList;
			lock (obj)
			{
				this.reenlistPendingList.Remove(enlistment);
				lock (this)
				{
					if (this.reenlistThreadTimer != null && this.reenlistList.Count == 0 && this.reenlistPendingList.Count == 0 && !this.reenlistThreadTimer.Change(0, -1))
					{
						throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedTimerFailure"), null);
					}
				}
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001B9EC File Offset: 0x0001ADEC
		internal void ReenlistThread(object state)
		{
			int num = 0;
			bool flag = false;
			OletxEnlistment oletxEnlistment = null;
			IResourceManagerShim resourceManagerShim = null;
			Timer timer = null;
			bool flag2 = false;
			OletxResourceManager oletxResourceManager = (OletxResourceManager)state;
			try
			{
				if (DiagnosticTrace.Information)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxResourceManager.ReenlistThread");
				}
				OletxResourceManager obj = oletxResourceManager;
				lock (obj)
				{
					resourceManagerShim = oletxResourceManager.ResourceManagerShim;
					timer = oletxResourceManager.reenlistThreadTimer;
					oletxResourceManager.reenlistThreadTimer = null;
					oletxResourceManager.reenlistThread = Thread.CurrentThread;
				}
				if (resourceManagerShim != null)
				{
					ArrayList obj2 = oletxResourceManager.reenlistList;
					lock (obj2)
					{
						num = oletxResourceManager.reenlistList.Count;
					}
					flag = false;
					while (!flag && num > 0 && resourceManagerShim != null)
					{
						ArrayList obj3 = oletxResourceManager.reenlistList;
						lock (obj3)
						{
							oletxEnlistment = null;
							num--;
							if (oletxResourceManager.reenlistList.Count == 0)
							{
								flag = true;
							}
							else
							{
								oletxEnlistment = (oletxResourceManager.reenlistList[0] as OletxEnlistment);
								if (oletxEnlistment == null)
								{
									if (DiagnosticTrace.Critical)
									{
										InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
									}
									throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("InternalError"), null);
								}
								oletxResourceManager.reenlistList.RemoveAt(0);
								object obj4 = oletxEnlistment;
								object obj5 = obj4;
								lock (obj5)
								{
									if (OletxEnlistment.OletxEnlistmentState.Done == oletxEnlistment.State)
									{
										oletxEnlistment = null;
									}
									else if (OletxEnlistment.OletxEnlistmentState.Prepared != oletxEnlistment.State)
									{
										oletxResourceManager.reenlistList.Add(oletxEnlistment);
										oletxEnlistment = null;
									}
								}
							}
						}
						if (oletxEnlistment != null)
						{
							OletxTransactionOutcome oletxTransactionOutcome = OletxTransactionOutcome.NotKnownYet;
							try
							{
								if (oletxEnlistment.ProxyPrepareInfoByteArray == null)
								{
									if (DiagnosticTrace.Critical)
									{
										InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
									}
									throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("InternalError"), null);
								}
								resourceManagerShim.Reenlist((uint)oletxEnlistment.ProxyPrepareInfoByteArray.Length, oletxEnlistment.ProxyPrepareInfoByteArray, out oletxTransactionOutcome);
								if (oletxTransactionOutcome == OletxTransactionOutcome.NotKnownYet)
								{
									object obj6 = oletxEnlistment;
									object obj7 = obj6;
									lock (obj7)
									{
										if (OletxEnlistment.OletxEnlistmentState.Done == oletxEnlistment.State)
										{
											oletxEnlistment = null;
										}
										else
										{
											ArrayList obj8 = oletxResourceManager.reenlistList;
											lock (obj8)
											{
												oletxResourceManager.reenlistList.Add(oletxEnlistment);
												oletxEnlistment = null;
											}
										}
									}
								}
							}
							catch (COMException ex)
							{
								if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode)
								{
									throw;
								}
								if (DiagnosticTrace.Verbose)
								{
									ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
								}
								if (NativeMethods.XACT_E_CONNECTION_DOWN == ex.ErrorCode)
								{
									oletxResourceManager.ResourceManagerShim = null;
									resourceManagerShim = oletxResourceManager.ResourceManagerShim;
								}
							}
							if (oletxEnlistment != null)
							{
								object obj9 = oletxEnlistment;
								object obj10 = obj9;
								lock (obj10)
								{
									if (OletxEnlistment.OletxEnlistmentState.Done == oletxEnlistment.State)
									{
										oletxEnlistment = null;
									}
									else
									{
										ArrayList obj11 = oletxResourceManager.reenlistList;
										lock (obj11)
										{
											oletxResourceManager.reenlistPendingList.Add(oletxEnlistment);
										}
										if (OletxTransactionOutcome.Committed == oletxTransactionOutcome)
										{
											oletxEnlistment.State = OletxEnlistment.OletxEnlistmentState.Committing;
											if (DiagnosticTrace.Verbose)
											{
												EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), oletxEnlistment.EnlistmentTraceId, NotificationCall.Commit);
											}
											oletxEnlistment.EnlistmentNotification.Commit(oletxEnlistment);
										}
										else
										{
											if (OletxTransactionOutcome.Aborted != oletxTransactionOutcome)
											{
												if (DiagnosticTrace.Critical)
												{
													InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
												}
												throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("InternalError"), null);
											}
											oletxEnlistment.State = OletxEnlistment.OletxEnlistmentState.Aborting;
											if (DiagnosticTrace.Verbose)
											{
												EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), oletxEnlistment.EnlistmentTraceId, NotificationCall.Rollback);
											}
											oletxEnlistment.EnlistmentNotification.Rollback(oletxEnlistment);
										}
									}
								}
							}
						}
					}
				}
				resourceManagerShim = null;
				ArrayList obj12 = oletxResourceManager.reenlistList;
				lock (obj12)
				{
					OletxResourceManager obj13 = oletxResourceManager;
					lock (obj13)
					{
						num = oletxResourceManager.reenlistList.Count;
						if (0 >= num && 0 >= oletxResourceManager.reenlistPendingList.Count)
						{
							bool flag13 = oletxResourceManager.CallProxyReenlistComplete();
							if (flag13)
							{
								flag2 = true;
							}
							else
							{
								oletxResourceManager.reenlistThreadTimer = timer;
								if (!timer.Change(10000, -1))
								{
									throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedTimerFailure"), null);
								}
							}
						}
						else
						{
							oletxResourceManager.reenlistThreadTimer = timer;
							if (!timer.Change(10000, -1))
							{
								throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedTimerFailure"), null);
							}
						}
						oletxResourceManager.reenlistThread = null;
					}
					if (DiagnosticTrace.Information)
					{
						MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxResourceManager.ReenlistThread");
					}
				}
			}
			finally
			{
				resourceManagerShim = null;
				if (flag2 && timer != null)
				{
					timer.Dispose();
				}
			}
		}

		// Token: 0x040002CD RID: 717
		internal Guid resourceManagerIdentifier;

		// Token: 0x040002CE RID: 718
		internal IResourceManagerShim resourceManagerShim;

		// Token: 0x040002CF RID: 719
		internal Hashtable enlistmentHashtable;

		// Token: 0x040002D0 RID: 720
		internal static Hashtable volatileEnlistmentHashtable = new Hashtable();

		// Token: 0x040002D1 RID: 721
		internal OletxTransactionManager oletxTransactionManager;

		// Token: 0x040002D2 RID: 722
		internal ArrayList reenlistList;

		// Token: 0x040002D3 RID: 723
		internal ArrayList reenlistPendingList;

		// Token: 0x040002D4 RID: 724
		internal Timer reenlistThreadTimer;

		// Token: 0x040002D5 RID: 725
		internal Thread reenlistThread;

		// Token: 0x040002D6 RID: 726
		private bool recoveryCompleteCalledByApplication;
	}
}
