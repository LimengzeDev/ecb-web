using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000084 RID: 132
	internal sealed class SR
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x00014D44 File Offset: 0x00014144
		internal SR()
		{
			this.resources = new ResourceManager("Resources", base.GetType().Assembly);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00014D74 File Offset: 0x00014174
		private static SR GetLoader()
		{
			if (SR.loader == null)
			{
				SR value = new SR();
				Interlocked.CompareExchange<SR>(ref SR.loader, value, null);
			}
			return SR.loader;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00014DA0 File Offset: 0x000141A0
		private static CultureInfo Culture
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00014DB0 File Offset: 0x000141B0
		public static ResourceManager Resources
		{
			get
			{
				return SR.GetLoader().resources;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00014DC8 File Offset: 0x000141C8
		public static string GetString(string name, params object[] args)
		{
			SR sr = SR.GetLoader();
			if (sr == null)
			{
				return null;
			}
			string @string = sr.resources.GetString(name, SR.Culture);
			if (args != null && args.Length != 0)
			{
				for (int i = 0; i < args.Length; i++)
				{
					string text = args[i] as string;
					if (text != null && text.Length > 1024)
					{
						args[i] = text.Substring(0, 1021) + "...";
					}
				}
				return string.Format(CultureInfo.CurrentCulture, @string, args);
			}
			return @string;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00014E48 File Offset: 0x00014248
		public static string GetString(string name)
		{
			SR sr = SR.GetLoader();
			if (sr == null)
			{
				return null;
			}
			return sr.resources.GetString(name, SR.Culture);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00014E74 File Offset: 0x00014274
		public static string GetString(string name, out bool usedFallback)
		{
			usedFallback = false;
			return SR.GetString(name);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00014E8C File Offset: 0x0001428C
		public static object GetObject(string name)
		{
			SR sr = SR.GetLoader();
			if (sr == null)
			{
				return null;
			}
			return sr.resources.GetObject(name, SR.Culture);
		}

		// Token: 0x0400011A RID: 282
		internal const string ArgumentWrongType = "ArgumentWrongType";

		// Token: 0x0400011B RID: 283
		internal const string AsyncFlowAndESInteropNotSupported = "AsyncFlowAndESInteropNotSupported";

		// Token: 0x0400011C RID: 284
		internal const string BadAsyncResult = "BadAsyncResult";

		// Token: 0x0400011D RID: 285
		internal const string BadResourceManagerId = "BadResourceManagerId";

		// Token: 0x0400011E RID: 286
		internal const string CannotGetPrepareInfo = "CannotGetPrepareInfo";

		// Token: 0x0400011F RID: 287
		internal const string CannotGetTransactionIdentifier = "CannotGetTransactionIdentifier";

		// Token: 0x04000120 RID: 288
		internal const string CannotPromoteSnapshot = "CannotPromoteSnapshot";

		// Token: 0x04000121 RID: 289
		internal const string CannotSetCurrent = "CannotSetCurrent";

		// Token: 0x04000122 RID: 290
		internal const string CannotSupportNodeNameSpecification = "CannotSupportNodeNameSpecification";

		// Token: 0x04000123 RID: 291
		internal const string ConfigInvalidConfigurationValue = "ConfigInvalidConfigurationValue";

		// Token: 0x04000124 RID: 292
		internal const string ConfigNull = "ConfigNull";

		// Token: 0x04000125 RID: 293
		internal const string ConfigDistributedTransactionManagerName = "ConfigDistributedTransactionManagerName";

		// Token: 0x04000126 RID: 294
		internal const string ConfigInvalidTimeSpanValue = "ConfigInvalidTimeSpanValue";

		// Token: 0x04000127 RID: 295
		internal const string ConfigurationSectionNotFound = "ConfigurationSectionNotFound";

		// Token: 0x04000128 RID: 296
		internal const string CurrentDelegateSet = "CurrentDelegateSet";

		// Token: 0x04000129 RID: 297
		internal const string DistributedTransactionManager = "DistributedTransactionManager";

		// Token: 0x0400012A RID: 298
		internal const string DisposeScope = "DisposeScope";

		// Token: 0x0400012B RID: 299
		internal const string DtcTransactionManagerUnavailable = "DtcTransactionManagerUnavailable";

		// Token: 0x0400012C RID: 300
		internal const string DuplicateRecoveryComplete = "DuplicateRecoveryComplete";

		// Token: 0x0400012D RID: 301
		internal const string EnlistmentStateException = "EnlistmentStateException";

		// Token: 0x0400012E RID: 302
		internal const string EsNotSupported = "EsNotSupported";

		// Token: 0x0400012F RID: 303
		internal const string FailedToCreateTraceSource = "FailedToCreateTraceSource";

		// Token: 0x04000130 RID: 304
		internal const string FailedToInitializeTraceSource = "FailedToInitializeTraceSource";

		// Token: 0x04000131 RID: 305
		internal const string FailedToTraceEvent = "FailedToTraceEvent";

		// Token: 0x04000132 RID: 306
		internal const string InternalError = "InternalError";

		// Token: 0x04000133 RID: 307
		internal const string InvalidArgument = "InvalidArgument";

		// Token: 0x04000134 RID: 308
		internal const string InvalidIPromotableSinglePhaseNotificationSpecified = "InvalidIPromotableSinglePhaseNotificationSpecified";

		// Token: 0x04000135 RID: 309
		internal const string InvalidRecoveryInformation = "InvalidRecoveryInformation";

		// Token: 0x04000136 RID: 310
		internal const string InvalidScopeThread = "InvalidScopeThread";

		// Token: 0x04000137 RID: 311
		internal const string NetworkTransactionsDisabled = "NetworkTransactionsDisabled";

		// Token: 0x04000138 RID: 312
		internal const string OletxEnlistmentUnexpectedTransactionStatus = "OletxEnlistmentUnexpectedTransactionStatus";

		// Token: 0x04000139 RID: 313
		internal const string OletxTooManyEnlistments = "OletxTooManyEnlistments";

		// Token: 0x0400013A RID: 314
		internal const string OnlySupportedOnWinNT = "OnlySupportedOnWinNT";

		// Token: 0x0400013B RID: 315
		internal const string PrepareInfo = "PrepareInfo";

		// Token: 0x0400013C RID: 316
		internal const string PromotionFailed = "PromotionFailed";

		// Token: 0x0400013D RID: 317
		internal const string PromoterTypeUnrecognized = "PromoterTypeUnrecognized";

		// Token: 0x0400013E RID: 318
		internal const string PromoterTypeInvalid = "PromoterTypeInvalid";

		// Token: 0x0400013F RID: 319
		internal const string PromotedReturnedInvalidValue = "PromotedReturnedInvalidValue";

		// Token: 0x04000140 RID: 320
		internal const string PromotedTransactionExists = "PromotedTransactionExists";

		// Token: 0x04000141 RID: 321
		internal const string ProxyCannotSupportMultipleNodeNames = "ProxyCannotSupportMultipleNodeNames";

		// Token: 0x04000142 RID: 322
		internal const string ReenlistAfterRecoveryComplete = "ReenlistAfterRecoveryComplete";

		// Token: 0x04000143 RID: 323
		internal const string ResourceManagerIdDoesNotMatchRecoveryInformation = "ResourceManagerIdDoesNotMatchRecoveryInformation";

		// Token: 0x04000144 RID: 324
		internal const string TooLate = "TooLate";

		// Token: 0x04000145 RID: 325
		internal const string TraceActivityIdSet = "TraceActivityIdSet";

		// Token: 0x04000146 RID: 326
		internal const string TraceCloneCreated = "TraceCloneCreated";

		// Token: 0x04000147 RID: 327
		internal const string TraceConfiguredDefaultTimeoutAdjusted = "TraceConfiguredDefaultTimeoutAdjusted";

		// Token: 0x04000148 RID: 328
		internal const string TraceDependentCloneComplete = "TraceDependentCloneComplete";

		// Token: 0x04000149 RID: 329
		internal const string TraceDependentCloneCreated = "TraceDependentCloneCreated";

		// Token: 0x0400014A RID: 330
		internal const string TraceEnlistment = "TraceEnlistment";

		// Token: 0x0400014B RID: 331
		internal const string TraceEnlistmentCallbackNegative = "TraceEnlistmentCallbackNegative";

		// Token: 0x0400014C RID: 332
		internal const string TraceEnlistmentCallbackPositive = "TraceEnlistmentCallbackPositive";

		// Token: 0x0400014D RID: 333
		internal const string TraceEnlistmentNotificationCall = "TraceEnlistmentNotificationCall";

		// Token: 0x0400014E RID: 334
		internal const string TraceExceptionConsumed = "TraceExceptionConsumed";

		// Token: 0x0400014F RID: 335
		internal const string TraceInternalError = "TraceInternalError";

		// Token: 0x04000150 RID: 336
		internal const string TraceInvalidOperationException = "TraceInvalidOperationException";

		// Token: 0x04000151 RID: 337
		internal const string TraceMethodEntered = "TraceMethodEntered";

		// Token: 0x04000152 RID: 338
		internal const string TraceMethodExited = "TraceMethodExited";

		// Token: 0x04000153 RID: 339
		internal const string TraceNewActivityIdIssued = "TraceNewActivityIdIssued";

		// Token: 0x04000154 RID: 340
		internal const string TraceRecoveryComplete = "TraceRecoveryComplete";

		// Token: 0x04000155 RID: 341
		internal const string TraceReenlist = "TraceReenlist";

		// Token: 0x04000156 RID: 342
		internal const string TraceSourceBase = "TraceSourceBase";

		// Token: 0x04000157 RID: 343
		internal const string TraceSourceLtm = "TraceSourceLtm";

		// Token: 0x04000158 RID: 344
		internal const string TraceSourceOletx = "TraceSourceOletx";

		// Token: 0x04000159 RID: 345
		internal const string TraceTransactionAborted = "TraceTransactionAborted";

		// Token: 0x0400015A RID: 346
		internal const string TraceTransactionCommitCalled = "TraceTransactionCommitCalled";

		// Token: 0x0400015B RID: 347
		internal const string TraceTransactionCommitted = "TraceTransactionCommitted";

		// Token: 0x0400015C RID: 348
		internal const string TraceTransactionCreated = "TraceTransactionCreated";

		// Token: 0x0400015D RID: 349
		internal const string TraceTransactionDeserialized = "TraceTransactionDeserialized";

		// Token: 0x0400015E RID: 350
		internal const string TraceTransactionException = "TraceTransactionException";

		// Token: 0x0400015F RID: 351
		internal const string TraceTransactionInDoubt = "TraceTransactionInDoubt";

		// Token: 0x04000160 RID: 352
		internal const string TraceTransactionManagerCreated = "TraceTransactionManagerCreated";

		// Token: 0x04000161 RID: 353
		internal const string TraceTransactionPromoted = "TraceTransactionPromoted";

		// Token: 0x04000162 RID: 354
		internal const string TraceTransactionRollbackCalled = "TraceTransactionRollbackCalled";

		// Token: 0x04000163 RID: 355
		internal const string TraceTransactionScopeCreated = "TraceTransactionScopeCreated";

		// Token: 0x04000164 RID: 356
		internal const string TraceTransactionScopeCurrentTransactionChanged = "TraceTransactionScopeCurrentTransactionChanged";

		// Token: 0x04000165 RID: 357
		internal const string TraceTransactionScopeDisposed = "TraceTransactionScopeDisposed";

		// Token: 0x04000166 RID: 358
		internal const string TraceTransactionScopeIncomplete = "TraceTransactionScopeIncomplete";

		// Token: 0x04000167 RID: 359
		internal const string TraceTransactionScopeNestedIncorrectly = "TraceTransactionScopeNestedIncorrectly";

		// Token: 0x04000168 RID: 360
		internal const string TraceTransactionScopeTimeout = "TraceTransactionScopeTimeout";

		// Token: 0x04000169 RID: 361
		internal const string TraceTransactionSerialized = "TraceTransactionSerialized";

		// Token: 0x0400016A RID: 362
		internal const string TraceTransactionTimeout = "TraceTransactionTimeout";

		// Token: 0x0400016B RID: 363
		internal const string TraceUnhandledException = "TraceUnhandledException";

		// Token: 0x0400016C RID: 364
		internal const string TransactionAborted = "TransactionAborted";

		// Token: 0x0400016D RID: 365
		internal const string TransactionAlreadyCompleted = "TransactionAlreadyCompleted";

		// Token: 0x0400016E RID: 366
		internal const string TransactionAlreadyOver = "TransactionAlreadyOver";

		// Token: 0x0400016F RID: 367
		internal const string TransactionIndoubt = "TransactionIndoubt";

		// Token: 0x04000170 RID: 368
		internal const string TransactionManagerCommunicationException = "TransactionManagerCommunicationException";

		// Token: 0x04000171 RID: 369
		internal const string TransactionScopeComplete = "TransactionScopeComplete";

		// Token: 0x04000172 RID: 370
		internal const string TransactionScopeIncorrectCurrent = "TransactionScopeIncorrectCurrent";

		// Token: 0x04000173 RID: 371
		internal const string TransactionScopeInvalidNesting = "TransactionScopeInvalidNesting";

		// Token: 0x04000174 RID: 372
		internal const string TransactionScopeIsolationLevelDifferentFromTransaction = "TransactionScopeIsolationLevelDifferentFromTransaction";

		// Token: 0x04000175 RID: 373
		internal const string TransactionScopeTimerObjectInvalid = "TransactionScopeTimerObjectInvalid";

		// Token: 0x04000176 RID: 374
		internal const string TransactionStateException = "TransactionStateException";

		// Token: 0x04000177 RID: 375
		internal const string UnableToDeserializeTransaction = "UnableToDeserializeTransaction";

		// Token: 0x04000178 RID: 376
		internal const string UnableToDeserializeTransactionInternalError = "UnableToDeserializeTransactionInternalError";

		// Token: 0x04000179 RID: 377
		internal const string UnableToGetNotificationShimFactory = "UnableToGetNotificationShimFactory";

		// Token: 0x0400017A RID: 378
		internal const string UnexpectedTransactionManagerConfigurationValue = "UnexpectedTransactionManagerConfigurationValue";

		// Token: 0x0400017B RID: 379
		internal const string UnexpectedFailureOfThreadPool = "UnexpectedFailureOfThreadPool";

		// Token: 0x0400017C RID: 380
		internal const string UnexpectedTimerFailure = "UnexpectedTimerFailure";

		// Token: 0x0400017D RID: 381
		internal const string UnrecognizedRecoveryInformation = "UnrecognizedRecoveryInformation";

		// Token: 0x0400017E RID: 382
		internal const string VolEnlistNoRecoveryInfo = "VolEnlistNoRecoveryInfo";

		// Token: 0x0400017F RID: 383
		internal const string DistributedTxIDInTransactionException = "DistributedTxIDInTransactionException";

		// Token: 0x04000180 RID: 384
		internal const string CannotAddToClosedDocument = "CannotAddToClosedDocument";

		// Token: 0x04000181 RID: 385
		internal const string DocumentAlreadyClosed = "DocumentAlreadyClosed";

		// Token: 0x04000182 RID: 386
		internal const string EventLogValue = "EventLogValue";

		// Token: 0x04000183 RID: 387
		internal const string EventLogEventIdValue = "EventLogEventIdValue";

		// Token: 0x04000184 RID: 388
		internal const string EventLogExceptionValue = "EventLogExceptionValue";

		// Token: 0x04000185 RID: 389
		internal const string EventLogSourceValue = "EventLogSourceValue";

		// Token: 0x04000186 RID: 390
		internal const string EventLogTraceValue = "EventLogTraceValue";

		// Token: 0x04000187 RID: 391
		internal const string NamedActivity = "NamedActivity";

		// Token: 0x04000188 RID: 392
		internal const string OperationInvalidOnAnEmptyDocument = "OperationInvalidOnAnEmptyDocument";

		// Token: 0x04000189 RID: 393
		internal const string TextNodeAlreadyPopulated = "TextNodeAlreadyPopulated";

		// Token: 0x0400018A RID: 394
		internal const string ThrowingException = "ThrowingException";

		// Token: 0x0400018B RID: 395
		internal const string TracingException = "TracingException";

		// Token: 0x0400018C RID: 396
		internal const string TraceCodeAppDomainUnloading = "TraceCodeAppDomainUnloading";

		// Token: 0x0400018D RID: 397
		internal const string TraceFailure = "TraceFailure";

		// Token: 0x0400018E RID: 398
		internal const string UnhandledException = "UnhandledException";

		// Token: 0x0400018F RID: 399
		private static SR loader;

		// Token: 0x04000190 RID: 400
		private ResourceManager resources;
	}
}
