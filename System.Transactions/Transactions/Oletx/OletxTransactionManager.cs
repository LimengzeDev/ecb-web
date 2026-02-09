using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D2 RID: 210
	internal class OletxTransactionManager
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001D970 File Offset: 0x0001CD70
		internal static EventWaitHandle ShimWaitHandle
		{
			get
			{
				if (OletxTransactionManager.shimWaitHandle == null)
				{
					object obj = OletxTransactionManager.ClassSyncObject;
					lock (obj)
					{
						if (OletxTransactionManager.shimWaitHandle == null)
						{
							OletxTransactionManager.shimWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset);
						}
					}
				}
				return OletxTransactionManager.shimWaitHandle;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001D9DC File Offset: 0x0001CDDC
		internal static void ShimNotificationCallback(object state, bool timeout)
		{
			IntPtr zero = IntPtr.Zero;
			ShimNotificationType shimNotificationType = ShimNotificationType.None;
			bool singlePhase = false;
			bool flag = false;
			uint num = 0U;
			CoTaskMemHandle coTaskMemHandle = null;
			bool flag2 = false;
			bool flag3 = false;
			IDtcProxyShimFactory dtcProxyShimFactory = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransactionManager.ShimNotificationCallback");
			}
			Thread.BeginCriticalRegion();
			try
			{
				do
				{
					dtcProxyShimFactory = OletxTransactionManager.proxyShimFactory;
					try
					{
						Thread.BeginThreadAffinity();
						RuntimeHelpers.PrepareConstrainedRegions();
						try
						{
							dtcProxyShimFactory.GetNotification(out zero, out shimNotificationType, out singlePhase, out flag, out flag2, out num, out coTaskMemHandle);
						}
						finally
						{
							if (flag2)
							{
								if (HandleTable.FindHandle(zero) is OletxInternalResourceManager)
								{
									OletxTransactionManager.processingTmDown = true;
									Monitor.Enter(OletxTransactionManager.proxyShimFactory);
								}
								else
								{
									flag2 = false;
								}
								dtcProxyShimFactory.ReleaseNotificationLock();
							}
							Thread.EndThreadAffinity();
						}
						if (OletxTransactionManager.processingTmDown)
						{
							IDtcProxyShimFactory obj = OletxTransactionManager.proxyShimFactory;
							lock (obj)
							{
							}
						}
						if (shimNotificationType != ShimNotificationType.None)
						{
							object obj2 = HandleTable.FindHandle(zero);
							switch (shimNotificationType)
							{
							case ShimNotificationType.Phase0RequestNotify:
								try
								{
									OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = obj2 as OletxPhase0VolatileEnlistmentContainer;
									if (oletxPhase0VolatileEnlistmentContainer != null)
									{
										DiagnosticTrace.SetActivityId(oletxPhase0VolatileEnlistmentContainer.TransactionIdentifier);
										oletxPhase0VolatileEnlistmentContainer.Phase0Request(flag);
										goto IL_464;
									}
									OletxEnlistment oletxEnlistment = obj2 as OletxEnlistment;
									if (oletxEnlistment != null)
									{
										DiagnosticTrace.SetActivityId(oletxEnlistment.TransactionIdentifier);
										oletxEnlistment.Phase0Request(flag);
										goto IL_464;
									}
									Environment.FailFast(SR.GetString("InternalError"));
									goto IL_464;
								}
								finally
								{
									HandleTable.FreeHandle(zero);
								}
								break;
							case ShimNotificationType.VoteRequestNotify:
								break;
							case ShimNotificationType.PrepareRequestNotify:
								goto IL_2C2;
							case ShimNotificationType.CommitRequestNotify:
								goto IL_32E;
							case ShimNotificationType.AbortRequestNotify:
								goto IL_36F;
							case ShimNotificationType.CommittedNotify:
								try
								{
									OutcomeEnlistment outcomeEnlistment = obj2 as OutcomeEnlistment;
									if (outcomeEnlistment != null)
									{
										DiagnosticTrace.SetActivityId(outcomeEnlistment.TransactionIdentifier);
										outcomeEnlistment.Committed();
										goto IL_464;
									}
									OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer = obj2 as OletxPhase1VolatileEnlistmentContainer;
									if (oletxPhase1VolatileEnlistmentContainer != null)
									{
										DiagnosticTrace.SetActivityId(oletxPhase1VolatileEnlistmentContainer.TransactionIdentifier);
										oletxPhase1VolatileEnlistmentContainer.Committed();
										goto IL_464;
									}
									Environment.FailFast(SR.GetString("InternalError"));
									goto IL_464;
								}
								finally
								{
									HandleTable.FreeHandle(zero);
								}
								goto IL_20C;
							case ShimNotificationType.AbortedNotify:
								goto IL_20C;
							case ShimNotificationType.InDoubtNotify:
								goto IL_25D;
							case ShimNotificationType.EnlistmentTmDownNotify:
								goto IL_3B0;
							case ShimNotificationType.ResourceManagerTmDownNotify:
								goto IL_3ED;
							default:
								goto IL_430;
							}
							OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer2 = obj2 as OletxPhase1VolatileEnlistmentContainer;
							if (oletxPhase1VolatileEnlistmentContainer2 != null)
							{
								DiagnosticTrace.SetActivityId(oletxPhase1VolatileEnlistmentContainer2.TransactionIdentifier);
								oletxPhase1VolatileEnlistmentContainer2.VoteRequest();
								goto IL_464;
							}
							Environment.FailFast(SR.GetString("InternalError"));
							goto IL_464;
							IL_20C:
							try
							{
								OutcomeEnlistment outcomeEnlistment2 = obj2 as OutcomeEnlistment;
								if (outcomeEnlistment2 != null)
								{
									DiagnosticTrace.SetActivityId(outcomeEnlistment2.TransactionIdentifier);
									outcomeEnlistment2.Aborted();
									goto IL_464;
								}
								OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer3 = obj2 as OletxPhase1VolatileEnlistmentContainer;
								if (oletxPhase1VolatileEnlistmentContainer3 != null)
								{
									DiagnosticTrace.SetActivityId(oletxPhase1VolatileEnlistmentContainer3.TransactionIdentifier);
									oletxPhase1VolatileEnlistmentContainer3.Aborted();
								}
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_25D:
							try
							{
								OutcomeEnlistment outcomeEnlistment3 = obj2 as OutcomeEnlistment;
								if (outcomeEnlistment3 != null)
								{
									DiagnosticTrace.SetActivityId(outcomeEnlistment3.TransactionIdentifier);
									outcomeEnlistment3.InDoubt();
									goto IL_464;
								}
								OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer4 = obj2 as OletxPhase1VolatileEnlistmentContainer;
								if (oletxPhase1VolatileEnlistmentContainer4 != null)
								{
									DiagnosticTrace.SetActivityId(oletxPhase1VolatileEnlistmentContainer4.TransactionIdentifier);
									oletxPhase1VolatileEnlistmentContainer4.InDoubt();
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_2C2:
							byte[] array = new byte[num];
							Marshal.Copy(coTaskMemHandle.DangerousGetHandle(), array, 0, Convert.ToInt32(num));
							bool flag5 = true;
							try
							{
								OletxEnlistment oletxEnlistment2 = obj2 as OletxEnlistment;
								if (oletxEnlistment2 != null)
								{
									DiagnosticTrace.SetActivityId(oletxEnlistment2.TransactionIdentifier);
									flag5 = oletxEnlistment2.PrepareRequest(singlePhase, array);
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								if (flag5)
								{
									HandleTable.FreeHandle(zero);
								}
							}
							IL_32E:
							try
							{
								OletxEnlistment oletxEnlistment3 = obj2 as OletxEnlistment;
								if (oletxEnlistment3 != null)
								{
									DiagnosticTrace.SetActivityId(oletxEnlistment3.TransactionIdentifier);
									oletxEnlistment3.CommitRequest();
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_36F:
							try
							{
								OletxEnlistment oletxEnlistment4 = obj2 as OletxEnlistment;
								if (oletxEnlistment4 != null)
								{
									DiagnosticTrace.SetActivityId(oletxEnlistment4.TransactionIdentifier);
									oletxEnlistment4.AbortRequest();
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_3B0:
							try
							{
								OletxEnlistment oletxEnlistment5 = obj2 as OletxEnlistment;
								if (oletxEnlistment5 != null)
								{
									DiagnosticTrace.SetActivityId(oletxEnlistment5.TransactionIdentifier);
									oletxEnlistment5.TMDown();
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_3ED:
							OletxResourceManager oletxResourceManager = obj2 as OletxResourceManager;
							try
							{
								if (oletxResourceManager != null)
								{
									oletxResourceManager.TMDown();
									goto IL_464;
								}
								OletxInternalResourceManager oletxInternalResourceManager = obj2 as OletxInternalResourceManager;
								if (oletxInternalResourceManager != null)
								{
									oletxInternalResourceManager.TMDown();
									goto IL_464;
								}
								Environment.FailFast(SR.GetString("InternalError"));
								goto IL_464;
							}
							finally
							{
								HandleTable.FreeHandle(zero);
							}
							IL_430:
							Environment.FailFast(SR.GetString("InternalError"));
						}
					}
					finally
					{
						if (coTaskMemHandle != null)
						{
							coTaskMemHandle.Close();
						}
						if (flag2)
						{
							flag2 = false;
							OletxTransactionManager.processingTmDown = false;
							Monitor.Exit(OletxTransactionManager.proxyShimFactory);
						}
					}
					IL_464:;
				}
				while (shimNotificationType != ShimNotificationType.None);
				flag3 = true;
			}
			finally
			{
				if (flag2)
				{
					flag2 = false;
					OletxTransactionManager.processingTmDown = false;
					Monitor.Exit(OletxTransactionManager.proxyShimFactory);
				}
				if (!flag3 && zero != IntPtr.Zero)
				{
					HandleTable.FreeHandle(zero);
				}
				Thread.EndCriticalRegion();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransactionManager.ShimNotificationCallback");
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001DFE8 File Offset: 0x0001D3E8
		internal OletxTransactionManager(string nodeName)
		{
			object obj = OletxTransactionManager.ClassSyncObject;
			lock (obj)
			{
				if (OletxTransactionManager.proxyShimFactory == null)
				{
					int notificationFactory = NativeMethods.GetNotificationFactory(OletxTransactionManager.ShimWaitHandle.SafeWaitHandle, out OletxTransactionManager.proxyShimFactory);
					if (notificationFactory != 0)
					{
						throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("UnableToGetNotificationShimFactory"), null);
					}
					ThreadPool.UnsafeRegisterWaitForSingleObject(OletxTransactionManager.ShimWaitHandle, new WaitOrTimerCallback(OletxTransactionManager.ShimNotificationCallback), null, -1, false);
				}
			}
			this.dtcTransactionManagerLock = new ReaderWriterLock();
			this.nodeNameField = nodeName;
			if (this.nodeNameField != null && this.nodeNameField.Length == 0)
			{
				this.nodeNameField = null;
			}
			if (DiagnosticTrace.Verbose)
			{
				DistributedTransactionManagerCreatedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.GetType(), this.nodeNameField);
			}
			this.configuredTransactionOptions.IsolationLevel = (this.isolationLevelProperty = TransactionManager.DefaultIsolationLevel);
			this.configuredTransactionOptions.Timeout = (this.timeoutProperty = TransactionManager.DefaultTimeout);
			this.internalResourceManager = new OletxInternalResourceManager(this);
			this.dtcTransactionManagerLock.AcquireWriterLock(-1);
			try
			{
				this.dtcTransactionManager = new DtcTransactionManager(this.nodeNameField, this);
			}
			finally
			{
				this.dtcTransactionManagerLock.ReleaseWriterLock();
			}
			if (OletxTransactionManager.resourceManagerHashTable == null)
			{
				OletxTransactionManager.resourceManagerHashTable = new Hashtable(2);
				OletxTransactionManager.resourceManagerHashTableLock = new ReaderWriterLock();
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001E178 File Offset: 0x0001D578
		internal OletxCommittableTransaction CreateTransaction(TransactionOptions properties)
		{
			OletxCommittableTransaction oletxCommittableTransaction = null;
			ITransactionShim transactionShim = null;
			Guid empty = Guid.Empty;
			OutcomeEnlistment outcomeEnlistment = null;
			DistributedTransactionPermission distributedTransactionPermission = new DistributedTransactionPermission(PermissionState.Unrestricted);
			distributedTransactionPermission.Demand();
			TransactionManager.ValidateIsolationLevel(properties.IsolationLevel);
			if (IsolationLevel.Unspecified == properties.IsolationLevel)
			{
				properties.IsolationLevel = this.configuredTransactionOptions.IsolationLevel;
			}
			properties.Timeout = TransactionManager.ValidateTimeout(properties.Timeout);
			this.dtcTransactionManagerLock.AcquireReaderLock(-1);
			try
			{
				OletxTransactionIsolationLevel oletxTransactionIsolationLevel = OletxTransactionManager.ConvertIsolationLevel(properties.IsolationLevel);
				uint timeout = DtcTransactionManager.AdjustTimeout(properties.Timeout);
				outcomeEnlistment = new OutcomeEnlistment();
				IntPtr intPtr = IntPtr.Zero;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					intPtr = HandleTable.AllocHandle(outcomeEnlistment);
					this.dtcTransactionManager.ProxyShimFactory.BeginTransaction(timeout, oletxTransactionIsolationLevel, intPtr, out empty, out transactionShim);
				}
				catch (COMException comException)
				{
					OletxTransactionManager.ProxyException(comException);
					throw;
				}
				finally
				{
					if (transactionShim == null && intPtr != IntPtr.Zero)
					{
						HandleTable.FreeHandle(intPtr);
					}
				}
				RealOletxTransaction realOletxTransaction = new RealOletxTransaction(this, transactionShim, outcomeEnlistment, empty, oletxTransactionIsolationLevel, true);
				oletxCommittableTransaction = new OletxCommittableTransaction(realOletxTransaction);
				if (DiagnosticTrace.Information)
				{
					TransactionCreatedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), oletxCommittableTransaction.TransactionTraceId);
				}
			}
			finally
			{
				this.dtcTransactionManagerLock.ReleaseReaderLock();
			}
			return oletxCommittableTransaction;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001E2F0 File Offset: 0x0001D6F0
		internal OletxEnlistment ReenlistTransaction(Guid resourceManagerIdentifier, byte[] recoveryInformation, IEnlistmentNotificationInternal enlistmentNotification)
		{
			if (recoveryInformation == null)
			{
				throw new ArgumentNullException("recoveryInformation");
			}
			if (enlistmentNotification == null)
			{
				throw new ArgumentNullException("enlistmentNotification");
			}
			OletxResourceManager oletxResourceManager = this.RegisterResourceManager(resourceManagerIdentifier);
			if (oletxResourceManager == null)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "resourceManagerIdentifier");
			}
			if (oletxResourceManager.RecoveryCompleteCalledByApplication)
			{
				throw new InvalidOperationException(SR.GetString("ReenlistAfterRecoveryComplete"));
			}
			return oletxResourceManager.Reenlist(recoveryInformation.Length, recoveryInformation, enlistmentNotification);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001E360 File Offset: 0x0001D760
		internal void ResourceManagerRecoveryComplete(Guid resourceManagerIdentifier)
		{
			OletxResourceManager oletxResourceManager = this.RegisterResourceManager(resourceManagerIdentifier);
			if (oletxResourceManager.RecoveryCompleteCalledByApplication)
			{
				throw new InvalidOperationException(SR.GetString("DuplicateRecoveryComplete"));
			}
			oletxResourceManager.RecoveryComplete();
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001E394 File Offset: 0x0001D794
		internal OletxResourceManager RegisterResourceManager(Guid resourceManagerIdentifier)
		{
			OletxResourceManager oletxResourceManager = null;
			OletxTransactionManager.resourceManagerHashTableLock.AcquireWriterLock(-1);
			try
			{
				oletxResourceManager = (OletxTransactionManager.resourceManagerHashTable[resourceManagerIdentifier] as OletxResourceManager);
				if (oletxResourceManager != null)
				{
					return oletxResourceManager;
				}
				oletxResourceManager = new OletxResourceManager(this, resourceManagerIdentifier);
				OletxTransactionManager.resourceManagerHashTable.Add(resourceManagerIdentifier, oletxResourceManager);
			}
			finally
			{
				OletxTransactionManager.resourceManagerHashTableLock.ReleaseWriterLock();
			}
			return oletxResourceManager;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001E410 File Offset: 0x0001D810
		internal string CreationNodeName
		{
			get
			{
				return this.nodeNameField;
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001E424 File Offset: 0x0001D824
		internal OletxResourceManager FindOrRegisterResourceManager(Guid resourceManagerIdentifier)
		{
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			OletxResourceManager oletxResourceManager = null;
			OletxTransactionManager.resourceManagerHashTableLock.AcquireReaderLock(-1);
			try
			{
				oletxResourceManager = (OletxTransactionManager.resourceManagerHashTable[resourceManagerIdentifier] as OletxResourceManager);
			}
			finally
			{
				OletxTransactionManager.resourceManagerHashTableLock.ReleaseReaderLock();
			}
			if (oletxResourceManager == null)
			{
				return this.RegisterResourceManager(resourceManagerIdentifier);
			}
			return oletxResourceManager;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001E4AC File Offset: 0x0001D8AC
		internal DtcTransactionManager DtcTransactionManager
		{
			get
			{
				if (!this.dtcTransactionManagerLock.IsReaderLockHeld && !this.dtcTransactionManagerLock.IsWriterLockHeld)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("InternalError"), null);
				}
				if (this.dtcTransactionManager == null)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("DtcTransactionManagerUnavailable"), null);
				}
				return this.dtcTransactionManager;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001E518 File Offset: 0x0001D918
		internal string NodeName
		{
			get
			{
				return this.nodeNameField;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001E52C File Offset: 0x0001D92C
		internal static void ProxyException(COMException comException)
		{
			if (NativeMethods.XACT_E_CONNECTION_DOWN == comException.ErrorCode || NativeMethods.XACT_E_TMNOTAVAILABLE == comException.ErrorCode)
			{
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionManagerCommunicationException"), comException);
			}
			if (NativeMethods.XACT_E_NETWORK_TX_DISABLED == comException.ErrorCode)
			{
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("NetworkTransactionsDisabled"), comException);
			}
			if (NativeMethods.XACT_E_FIRST > comException.ErrorCode || NativeMethods.XACT_E_LAST < comException.ErrorCode)
			{
				return;
			}
			if (NativeMethods.XACT_E_NOTRANSACTION == comException.ErrorCode)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), comException);
			}
			throw TransactionException.Create(SR.GetString("TraceSourceOletx"), comException.Message, comException);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001E5F0 File Offset: 0x0001D9F0
		internal void ReinitializeProxy()
		{
			this.dtcTransactionManagerLock.AcquireWriterLock(-1);
			try
			{
				if (this.dtcTransactionManager != null)
				{
					this.dtcTransactionManager.ReleaseProxy();
				}
			}
			finally
			{
				this.dtcTransactionManagerLock.ReleaseWriterLock();
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001E648 File Offset: 0x0001DA48
		internal static OletxTransactionIsolationLevel ConvertIsolationLevel(IsolationLevel isolationLevel)
		{
			switch (isolationLevel)
			{
			case IsolationLevel.Serializable:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE;
			case IsolationLevel.RepeatableRead:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_REPEATABLEREAD;
			case IsolationLevel.ReadCommitted:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_CURSORSTABILITY;
			case IsolationLevel.ReadUncommitted:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_READUNCOMMITTED;
			case IsolationLevel.Chaos:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_CHAOS;
			case IsolationLevel.Unspecified:
				return OletxTransactionIsolationLevel.ISOLATIONLEVEL_UNSPECIFIED;
			}
			return OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001E6AC File Offset: 0x0001DAAC
		internal static IsolationLevel ConvertIsolationLevelFromProxyValue(OletxTransactionIsolationLevel proxyIsolationLevel)
		{
			if (proxyIsolationLevel <= OletxTransactionIsolationLevel.ISOLATIONLEVEL_READUNCOMMITTED)
			{
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_UNSPECIFIED)
				{
					return IsolationLevel.Unspecified;
				}
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_CHAOS)
				{
					return IsolationLevel.Chaos;
				}
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_READUNCOMMITTED)
				{
					return IsolationLevel.ReadUncommitted;
				}
			}
			else
			{
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_CURSORSTABILITY)
				{
					return IsolationLevel.ReadCommitted;
				}
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_REPEATABLEREAD)
				{
					return IsolationLevel.RepeatableRead;
				}
				if (proxyIsolationLevel == OletxTransactionIsolationLevel.ISOLATIONLEVEL_SERIALIZABLE)
				{
					return IsolationLevel.Serializable;
				}
			}
			return IsolationLevel.Serializable;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001E708 File Offset: 0x0001DB08
		internal static object ClassSyncObject
		{
			get
			{
				if (OletxTransactionManager.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref OletxTransactionManager.classSyncObject, value, null);
				}
				return OletxTransactionManager.classSyncObject;
			}
		}

		// Token: 0x040002FC RID: 764
		private IsolationLevel isolationLevelProperty;

		// Token: 0x040002FD RID: 765
		private TimeSpan timeoutProperty;

		// Token: 0x040002FE RID: 766
		private TransactionOptions configuredTransactionOptions;

		// Token: 0x040002FF RID: 767
		private static object classSyncObject;

		// Token: 0x04000300 RID: 768
		internal static Hashtable resourceManagerHashTable;

		// Token: 0x04000301 RID: 769
		internal static ReaderWriterLock resourceManagerHashTableLock;

		// Token: 0x04000302 RID: 770
		internal static volatile bool processingTmDown;

		// Token: 0x04000303 RID: 771
		internal ReaderWriterLock dtcTransactionManagerLock;

		// Token: 0x04000304 RID: 772
		private DtcTransactionManager dtcTransactionManager;

		// Token: 0x04000305 RID: 773
		internal OletxInternalResourceManager internalResourceManager;

		// Token: 0x04000306 RID: 774
		internal static IDtcProxyShimFactory proxyShimFactory;

		// Token: 0x04000307 RID: 775
		internal static volatile EventWaitHandle shimWaitHandle;

		// Token: 0x04000308 RID: 776
		private string nodeNameField;
	}
}
