using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Threading;
using System.Transactions.Configuration;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000074 RID: 116
	public static class TransactionManager
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000367 RID: 871 RVA: 0x00011BF4 File Offset: 0x00010FF4
		// (remove) Token: 0x06000368 RID: 872 RVA: 0x00011C64 File Offset: 0x00011064
		public static event TransactionStartedEventHandler DistributedTransactionStarted
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			add
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				object obj = TransactionManager.ClassSyncObject;
				lock (obj)
				{
					TransactionManager.distributedTransactionStartedDelegate = (TransactionStartedEventHandler)Delegate.Combine(TransactionManager.distributedTransactionStartedDelegate, value);
					if (value != null)
					{
						TransactionManager.ProcessExistingTransactions(value);
					}
				}
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			remove
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				object obj = TransactionManager.ClassSyncObject;
				lock (obj)
				{
					TransactionManager.distributedTransactionStartedDelegate = (TransactionStartedEventHandler)Delegate.Remove(TransactionManager.distributedTransactionStartedDelegate, value);
				}
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00011CCC File Offset: 0x000110CC
		internal static void ProcessExistingTransactions(TransactionStartedEventHandler eventHandler)
		{
			Hashtable obj = TransactionManager.PromotedTransactionTable;
			lock (obj)
			{
				foreach (object obj2 in TransactionManager.PromotedTransactionTable)
				{
					WeakReference weakReference = (WeakReference)((DictionaryEntry)obj2).Value;
					Transaction transaction = (Transaction)weakReference.Target;
					if (transaction != null)
					{
						TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
						transactionEventArgs.transaction = transaction.InternalClone();
						eventHandler(transactionEventArgs.transaction, transactionEventArgs);
					}
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00011DA8 File Offset: 0x000111A8
		internal static void FireDistributedTransactionStarted(Transaction transaction)
		{
			TransactionStartedEventHandler transactionStartedEventHandler = null;
			object obj = TransactionManager.ClassSyncObject;
			lock (obj)
			{
				transactionStartedEventHandler = TransactionManager.distributedTransactionStartedDelegate;
			}
			if (transactionStartedEventHandler != null)
			{
				TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
				transactionEventArgs.transaction = transaction.InternalClone();
				transactionStartedEventHandler(transactionEventArgs.transaction, transactionEventArgs);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00011E18 File Offset: 0x00011218
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00011E38 File Offset: 0x00011238
		public static HostCurrentTransactionCallback HostCurrentCallback
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			get
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				return TransactionManager.currentDelegate;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				object obj = TransactionManager.ClassSyncObject;
				lock (obj)
				{
					if (TransactionManager.currentDelegateSet)
					{
						throw new InvalidOperationException(SR.GetString("CurrentDelegateSet"));
					}
					TransactionManager.currentDelegateSet = true;
				}
				TransactionManager.currentDelegate = value;
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00011EBC File Offset: 0x000112BC
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public static Enlistment Reenlist(Guid resourceManagerIdentifier, byte[] recoveryInformation, IEnlistmentNotification enlistmentNotification)
		{
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			if (recoveryInformation == null)
			{
				throw new ArgumentNullException("recoveryInformation");
			}
			if (enlistmentNotification == null)
			{
				throw new ArgumentNullException("enlistmentNotification");
			}
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.Reenlist");
			}
			if (DiagnosticTrace.Information)
			{
				ReenlistTraceRecord.Trace(SR.GetString("TraceSourceBase"), resourceManagerIdentifier);
			}
			MemoryStream memoryStream = new MemoryStream(recoveryInformation);
			string nodeName = null;
			byte[] recoveryInformation2 = null;
			try
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				int num = binaryReader.ReadInt32();
				if (num != 1)
				{
					if (DiagnosticTrace.Error)
					{
						TransactionExceptionTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("UnrecognizedRecoveryInformation"));
					}
					throw new ArgumentException(SR.GetString("UnrecognizedRecoveryInformation"), "recoveryInformation");
				}
				nodeName = binaryReader.ReadString();
				recoveryInformation2 = binaryReader.ReadBytes(recoveryInformation.Length - checked((int)memoryStream.Position));
			}
			catch (EndOfStreamException innerException)
			{
				if (DiagnosticTrace.Error)
				{
					TransactionExceptionTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("UnrecognizedRecoveryInformation"));
				}
				throw new ArgumentException(SR.GetString("UnrecognizedRecoveryInformation"), "recoveryInformation", innerException);
			}
			catch (FormatException innerException2)
			{
				if (DiagnosticTrace.Error)
				{
					TransactionExceptionTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("UnrecognizedRecoveryInformation"));
				}
				throw new ArgumentException(SR.GetString("UnrecognizedRecoveryInformation"), "recoveryInformation", innerException2);
			}
			finally
			{
				memoryStream.Close();
			}
			OletxTransactionManager oletxTransactionManager = TransactionManager.CheckTransactionManager(nodeName);
			object syncRoot = new object();
			Enlistment enlistment = new Enlistment(enlistmentNotification, syncRoot);
			EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment.InternalEnlistment);
			enlistment.InternalEnlistment.PromotedEnlistment = oletxTransactionManager.ReenlistTransaction(resourceManagerIdentifier, recoveryInformation2, (RecoveringInternalEnlistment)enlistment.InternalEnlistment);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.Reenlist");
			}
			return enlistment;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000120F0 File Offset: 0x000114F0
		private static OletxTransactionManager CheckTransactionManager(string nodeName)
		{
			OletxTransactionManager oletxTransactionManager = TransactionManager.DistributedTransactionManager;
			if ((oletxTransactionManager.NodeName != null || (nodeName != null && nodeName.Length != 0)) && (oletxTransactionManager.NodeName == null || !oletxTransactionManager.NodeName.Equals(nodeName)))
			{
				throw new ArgumentException(SR.GetString("InvalidRecoveryInformation"), "recoveryInformation");
			}
			return oletxTransactionManager;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00012144 File Offset: 0x00011544
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public static void RecoveryComplete(Guid resourceManagerIdentifier)
		{
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.RecoveryComplete");
			}
			if (DiagnosticTrace.Information)
			{
				RecoveryCompleteTraceRecord.Trace(SR.GetString("TraceSourceBase"), resourceManagerIdentifier);
			}
			TransactionManager.DistributedTransactionManager.ResourceManagerRecoveryComplete(resourceManagerIdentifier);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.RecoveryComplete");
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000121CC File Offset: 0x000115CC
		private static object ClassSyncObject
		{
			get
			{
				if (TransactionManager.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref TransactionManager.classSyncObject, value, null);
				}
				return TransactionManager.classSyncObject;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000121F8 File Offset: 0x000115F8
		internal static IsolationLevel DefaultIsolationLevel
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultIsolationLevel");
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultIsolationLevel");
				}
				return IsolationLevel.Serializable;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00012238 File Offset: 0x00011638
		private static DefaultSettingsSection DefaultSettings
		{
			get
			{
				if (TransactionManager.defaultSettings == null)
				{
					TransactionManager.defaultSettings = DefaultSettingsSection.GetSection();
				}
				return TransactionManager.defaultSettings;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0001225C File Offset: 0x0001165C
		private static MachineSettingsSection MachineSettings
		{
			get
			{
				if (TransactionManager.machineSettings == null)
				{
					TransactionManager.machineSettings = MachineSettingsSection.GetSection();
				}
				return TransactionManager.machineSettings;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00012280 File Offset: 0x00011680
		public static TimeSpan DefaultTimeout
		{
			get
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultTimeout");
				}
				if (!TransactionManager._defaultTimeoutValidated)
				{
					TransactionManager._defaultTimeout = TransactionManager.ValidateTimeout(TransactionManager.DefaultSettings.Timeout);
					if (TransactionManager._defaultTimeout != TransactionManager.DefaultSettings.Timeout && DiagnosticTrace.Warning)
					{
						ConfiguredDefaultTimeoutAdjustedTraceRecord.Trace(SR.GetString("TraceSourceBase"));
					}
					TransactionManager._defaultTimeoutValidated = true;
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultTimeout");
				}
				return TransactionManager._defaultTimeout;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00012324 File Offset: 0x00011724
		public static TimeSpan MaximumTimeout
		{
			get
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultMaximumTimeout");
				}
				if (!TransactionManager._cachedMaxTimeout)
				{
					object obj = TransactionManager.ClassSyncObject;
					lock (obj)
					{
						if (!TransactionManager._cachedMaxTimeout)
						{
							TimeSpan maxTimeout = TransactionManager.MachineSettings.MaxTimeout;
							TransactionManager._maximumTimeout = maxTimeout;
							TransactionManager._cachedMaxTimeout = true;
						}
					}
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.get_DefaultMaximumTimeout");
				}
				return TransactionManager._maximumTimeout;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000123DC File Offset: 0x000117DC
		internal static byte[] GetRecoveryInformation(string startupInfo, byte[] resourceManagerRecoveryInformation)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.GetRecoveryInformation");
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] result = null;
			try
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(1);
				if (startupInfo != null)
				{
					binaryWriter.Write(startupInfo);
				}
				else
				{
					binaryWriter.Write("");
				}
				binaryWriter.Write(resourceManagerRecoveryInformation);
				binaryWriter.Flush();
				result = memoryStream.ToArray();
			}
			finally
			{
				memoryStream.Close();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionManager.GetRecoveryInformation");
			}
			return result;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00012488 File Offset: 0x00011888
		internal static byte[] ConvertToByteArray(object thingToConvert)
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = null;
			try
			{
				IFormatter formatter = new BinaryFormatter();
				formatter.Serialize(memoryStream, thingToConvert);
				array = new byte[memoryStream.Length];
				memoryStream.Position = 0L;
				memoryStream.Read(array, 0, Convert.ToInt32(memoryStream.Length, CultureInfo.InvariantCulture));
			}
			finally
			{
				memoryStream.Close();
			}
			return array;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00012504 File Offset: 0x00011904
		internal static void ValidateIsolationLevel(IsolationLevel transactionIsolationLevel)
		{
			if (transactionIsolationLevel > IsolationLevel.Unspecified)
			{
				throw new ArgumentOutOfRangeException("transactionIsolationLevel");
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00012520 File Offset: 0x00011920
		internal static TimeSpan ValidateTimeout(TimeSpan transactionTimeout)
		{
			if (transactionTimeout < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("transactionTimeout");
			}
			if (TransactionManager.MaximumTimeout != TimeSpan.Zero && (transactionTimeout > TransactionManager.MaximumTimeout || transactionTimeout == TimeSpan.Zero))
			{
				return TransactionManager.MaximumTimeout;
			}
			return transactionTimeout;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00012578 File Offset: 0x00011978
		internal static Transaction FindPromotedTransaction(Guid transactionIdentifier)
		{
			Hashtable hashtable = TransactionManager.PromotedTransactionTable;
			WeakReference weakReference = (WeakReference)hashtable[transactionIdentifier];
			if (weakReference != null)
			{
				Transaction transaction = weakReference.Target as Transaction;
				if (null != transaction)
				{
					return transaction.InternalClone();
				}
				Hashtable obj = hashtable;
				lock (obj)
				{
					hashtable.Remove(transactionIdentifier);
				}
			}
			return null;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00012600 File Offset: 0x00011A00
		internal static Transaction FindOrCreatePromotedTransaction(Guid transactionIdentifier, OletxTransaction oletx)
		{
			Transaction transaction = null;
			Hashtable hashtable = TransactionManager.PromotedTransactionTable;
			Hashtable obj = hashtable;
			lock (obj)
			{
				WeakReference weakReference = (WeakReference)hashtable[transactionIdentifier];
				if (weakReference != null)
				{
					transaction = (weakReference.Target as Transaction);
					if (null != transaction)
					{
						oletx.Dispose();
						return transaction.InternalClone();
					}
					Hashtable obj2 = hashtable;
					lock (obj2)
					{
						hashtable.Remove(transactionIdentifier);
					}
				}
				transaction = new Transaction(oletx);
				transaction.internalTransaction.finalizedObject = new FinalizedObject(transaction.internalTransaction, oletx.Identifier);
				weakReference = new WeakReference(transaction, false);
				hashtable[oletx.Identifier] = weakReference;
			}
			oletx.savedLtmPromotedTransaction = transaction;
			TransactionManager.FireDistributedTransactionStarted(transaction);
			return transaction;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00012718 File Offset: 0x00011B18
		internal static Hashtable PromotedTransactionTable
		{
			get
			{
				if (TransactionManager.promotedTransactionTable == null)
				{
					object obj = TransactionManager.ClassSyncObject;
					lock (obj)
					{
						if (TransactionManager.promotedTransactionTable == null)
						{
							Hashtable hashtable = new Hashtable(100);
							TransactionManager.promotedTransactionTable = hashtable;
						}
					}
				}
				return TransactionManager.promotedTransactionTable;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00012788 File Offset: 0x00011B88
		internal static TransactionTable TransactionTable
		{
			get
			{
				if (TransactionManager.transactionTable == null)
				{
					object obj = TransactionManager.ClassSyncObject;
					lock (obj)
					{
						if (TransactionManager.transactionTable == null)
						{
							TransactionTable transactionTable = new TransactionTable();
							TransactionManager.transactionTable = transactionTable;
						}
					}
				}
				return TransactionManager.transactionTable;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000127F4 File Offset: 0x00011BF4
		internal static OletxTransactionManager DistributedTransactionManager
		{
			get
			{
				if (TransactionManager.distributedTransactionManager == null)
				{
					object obj = TransactionManager.ClassSyncObject;
					lock (obj)
					{
						if (TransactionManager.distributedTransactionManager == null)
						{
							OletxTransactionManager oletxTransactionManager = new OletxTransactionManager(TransactionManager.DefaultSettings.DistributedTransactionManagerName);
							TransactionManager.distributedTransactionManager = oletxTransactionManager;
						}
					}
				}
				return TransactionManager.distributedTransactionManager;
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0001286C File Offset: 0x00011C6C
		internal static void ValidatePlatform()
		{
			if (PlatformID.Win32NT != Environment.OSVersion.Platform)
			{
				throw new PlatformNotSupportedException(SR.GetString("OnlySupportedOnWinNT"));
			}
			TransactionManager._platformValidated = true;
		}

		// Token: 0x040000C9 RID: 201
		private const int recoveryInformationVersion1 = 1;

		// Token: 0x040000CA RID: 202
		private const int currentRecoveryVersion = 1;

		// Token: 0x040000CB RID: 203
		internal static bool _platformValidated;

		// Token: 0x040000CC RID: 204
		private static volatile Hashtable promotedTransactionTable;

		// Token: 0x040000CD RID: 205
		private static volatile TransactionTable transactionTable;

		// Token: 0x040000CE RID: 206
		private static TransactionStartedEventHandler distributedTransactionStartedDelegate;

		// Token: 0x040000CF RID: 207
		internal static HostCurrentTransactionCallback currentDelegate;

		// Token: 0x040000D0 RID: 208
		internal static bool currentDelegateSet;

		// Token: 0x040000D1 RID: 209
		private static object classSyncObject;

		// Token: 0x040000D2 RID: 210
		private static DefaultSettingsSection defaultSettings;

		// Token: 0x040000D3 RID: 211
		private static MachineSettingsSection machineSettings;

		// Token: 0x040000D4 RID: 212
		private static bool _defaultTimeoutValidated;

		// Token: 0x040000D5 RID: 213
		private static TimeSpan _defaultTimeout;

		// Token: 0x040000D6 RID: 214
		private static volatile bool _cachedMaxTimeout;

		// Token: 0x040000D7 RID: 215
		private static TimeSpan _maximumTimeout;

		// Token: 0x040000D8 RID: 216
		internal static volatile OletxTransactionManager distributedTransactionManager;
	}
}
