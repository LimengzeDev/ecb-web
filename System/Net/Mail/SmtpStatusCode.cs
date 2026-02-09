using System;

namespace System.Net.Mail
{
	// Token: 0x02000295 RID: 661
	public enum SmtpStatusCode
	{
		// Token: 0x04001852 RID: 6226
		SystemStatus = 211,
		// Token: 0x04001853 RID: 6227
		HelpMessage = 214,
		// Token: 0x04001854 RID: 6228
		ServiceReady = 220,
		// Token: 0x04001855 RID: 6229
		ServiceClosingTransmissionChannel,
		// Token: 0x04001856 RID: 6230
		Ok = 250,
		// Token: 0x04001857 RID: 6231
		UserNotLocalWillForward,
		// Token: 0x04001858 RID: 6232
		CannotVerifyUserWillAttemptDelivery,
		// Token: 0x04001859 RID: 6233
		StartMailInput = 354,
		// Token: 0x0400185A RID: 6234
		ServiceNotAvailable = 421,
		// Token: 0x0400185B RID: 6235
		MailboxBusy = 450,
		// Token: 0x0400185C RID: 6236
		LocalErrorInProcessing,
		// Token: 0x0400185D RID: 6237
		InsufficientStorage,
		// Token: 0x0400185E RID: 6238
		ClientNotPermitted = 454,
		// Token: 0x0400185F RID: 6239
		CommandUnrecognized = 500,
		// Token: 0x04001860 RID: 6240
		SyntaxError,
		// Token: 0x04001861 RID: 6241
		CommandNotImplemented,
		// Token: 0x04001862 RID: 6242
		BadCommandSequence,
		// Token: 0x04001863 RID: 6243
		MustIssueStartTlsFirst = 530,
		// Token: 0x04001864 RID: 6244
		CommandParameterNotImplemented = 504,
		// Token: 0x04001865 RID: 6245
		MailboxUnavailable = 550,
		// Token: 0x04001866 RID: 6246
		UserNotLocalTryAlternatePath,
		// Token: 0x04001867 RID: 6247
		ExceededStorageAllocation,
		// Token: 0x04001868 RID: 6248
		MailboxNameNotAllowed,
		// Token: 0x04001869 RID: 6249
		TransactionFailed,
		// Token: 0x0400186A RID: 6250
		GeneralFailure = -1
	}
}
