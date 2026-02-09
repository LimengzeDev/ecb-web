using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Mime;

namespace System.Net.Mail
{
	// Token: 0x02000299 RID: 665
	internal class SendMailAsyncResult : LazyAsyncResult
	{
		// Token: 0x060018AB RID: 6315 RVA: 0x0007D269 File Offset: 0x0007B469
		internal SendMailAsyncResult(SmtpConnection connection, MailAddress from, MailAddressCollection toCollection, bool allowUnicode, string deliveryNotify, AsyncCallback callback, object state) : base(null, state, callback)
		{
			this.toCollection = toCollection;
			this.connection = connection;
			this.from = from;
			this.deliveryNotify = deliveryNotify;
			this.allowUnicode = allowUnicode;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x0007D2A6 File Offset: 0x0007B4A6
		internal void Send()
		{
			this.SendMailFrom();
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x0007D2B0 File Offset: 0x0007B4B0
		internal static MailWriter End(IAsyncResult result)
		{
			SendMailAsyncResult sendMailAsyncResult = (SendMailAsyncResult)result;
			object obj = sendMailAsyncResult.InternalWaitForCompletion();
			if (obj is Exception && (!(obj is SmtpFailedRecipientException) || ((SmtpFailedRecipientException)obj).fatal))
			{
				throw (Exception)obj;
			}
			return new MailWriter(sendMailAsyncResult.stream);
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x0007D2FC File Offset: 0x0007B4FC
		private void SendMailFrom()
		{
			IAsyncResult asyncResult = MailCommand.BeginSend(this.connection, SmtpCommands.Mail, this.from, this.allowUnicode, SendMailAsyncResult.sendMailFromCompleted, this);
			if (!asyncResult.CompletedSynchronously)
			{
				return;
			}
			MailCommand.EndSend(asyncResult);
			this.SendToCollection();
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x0007D344 File Offset: 0x0007B544
		private static void SendMailFromCompleted(IAsyncResult result)
		{
			if (!result.CompletedSynchronously)
			{
				SendMailAsyncResult sendMailAsyncResult = (SendMailAsyncResult)result.AsyncState;
				try
				{
					MailCommand.EndSend(result);
					sendMailAsyncResult.SendToCollection();
				}
				catch (Exception result2)
				{
					sendMailAsyncResult.InvokeCallback(result2);
				}
			}
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0007D390 File Offset: 0x0007B590
		private void SendToCollection()
		{
			while (this.toIndex < this.toCollection.Count)
			{
				SmtpConnection conn = this.connection;
				Collection<MailAddress> collection = this.toCollection;
				int num = this.toIndex;
				this.toIndex = num + 1;
				MultiAsyncResult multiAsyncResult = (MultiAsyncResult)RecipientCommand.BeginSend(conn, collection[num].GetSmtpAddress(this.allowUnicode) + this.deliveryNotify, SendMailAsyncResult.sendToCollectionCompleted, this);
				if (!multiAsyncResult.CompletedSynchronously)
				{
					return;
				}
				string serverResponse;
				if (!RecipientCommand.EndSend(multiAsyncResult, out serverResponse))
				{
					this.failedRecipientExceptions.Add(new SmtpFailedRecipientException(this.connection.Reader.StatusCode, this.toCollection[this.toIndex - 1].GetSmtpAddress(this.allowUnicode), serverResponse));
				}
			}
			this.SendData();
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0007D45C File Offset: 0x0007B65C
		private static void SendToCollectionCompleted(IAsyncResult result)
		{
			if (!result.CompletedSynchronously)
			{
				SendMailAsyncResult sendMailAsyncResult = (SendMailAsyncResult)result.AsyncState;
				try
				{
					string serverResponse;
					if (!RecipientCommand.EndSend(result, out serverResponse))
					{
						sendMailAsyncResult.failedRecipientExceptions.Add(new SmtpFailedRecipientException(sendMailAsyncResult.connection.Reader.StatusCode, sendMailAsyncResult.toCollection[sendMailAsyncResult.toIndex - 1].GetSmtpAddress(sendMailAsyncResult.allowUnicode), serverResponse));
						if (sendMailAsyncResult.failedRecipientExceptions.Count == sendMailAsyncResult.toCollection.Count)
						{
							SmtpFailedRecipientException ex;
							if (sendMailAsyncResult.toCollection.Count == 1)
							{
								ex = (SmtpFailedRecipientException)sendMailAsyncResult.failedRecipientExceptions[0];
							}
							else
							{
								ex = new SmtpFailedRecipientsException(sendMailAsyncResult.failedRecipientExceptions, true);
							}
							ex.fatal = true;
							sendMailAsyncResult.InvokeCallback(ex);
							return;
						}
					}
					sendMailAsyncResult.SendToCollection();
				}
				catch (Exception result2)
				{
					sendMailAsyncResult.InvokeCallback(result2);
				}
			}
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0007D548 File Offset: 0x0007B748
		private void SendData()
		{
			IAsyncResult asyncResult = DataCommand.BeginSend(this.connection, SendMailAsyncResult.sendDataCompleted, this);
			if (!asyncResult.CompletedSynchronously)
			{
				return;
			}
			DataCommand.EndSend(asyncResult);
			this.stream = this.connection.GetClosableStream();
			if (this.failedRecipientExceptions.Count > 1)
			{
				base.InvokeCallback(new SmtpFailedRecipientsException(this.failedRecipientExceptions, this.failedRecipientExceptions.Count == this.toCollection.Count));
				return;
			}
			if (this.failedRecipientExceptions.Count == 1)
			{
				base.InvokeCallback(this.failedRecipientExceptions[0]);
				return;
			}
			base.InvokeCallback();
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0007D5E8 File Offset: 0x0007B7E8
		private static void SendDataCompleted(IAsyncResult result)
		{
			if (!result.CompletedSynchronously)
			{
				SendMailAsyncResult sendMailAsyncResult = (SendMailAsyncResult)result.AsyncState;
				try
				{
					DataCommand.EndSend(result);
					sendMailAsyncResult.stream = sendMailAsyncResult.connection.GetClosableStream();
					if (sendMailAsyncResult.failedRecipientExceptions.Count > 1)
					{
						sendMailAsyncResult.InvokeCallback(new SmtpFailedRecipientsException(sendMailAsyncResult.failedRecipientExceptions, sendMailAsyncResult.failedRecipientExceptions.Count == sendMailAsyncResult.toCollection.Count));
					}
					else if (sendMailAsyncResult.failedRecipientExceptions.Count == 1)
					{
						sendMailAsyncResult.InvokeCallback(sendMailAsyncResult.failedRecipientExceptions[0]);
					}
					else
					{
						sendMailAsyncResult.InvokeCallback();
					}
				}
				catch (Exception result2)
				{
					sendMailAsyncResult.InvokeCallback(result2);
				}
			}
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0007D6A0 File Offset: 0x0007B8A0
		internal SmtpFailedRecipientException GetFailedRecipientException()
		{
			if (this.failedRecipientExceptions.Count == 1)
			{
				return (SmtpFailedRecipientException)this.failedRecipientExceptions[0];
			}
			if (this.failedRecipientExceptions.Count > 1)
			{
				return new SmtpFailedRecipientsException(this.failedRecipientExceptions, false);
			}
			return null;
		}

		// Token: 0x04001881 RID: 6273
		private SmtpConnection connection;

		// Token: 0x04001882 RID: 6274
		private MailAddress from;

		// Token: 0x04001883 RID: 6275
		private string deliveryNotify;

		// Token: 0x04001884 RID: 6276
		private static AsyncCallback sendMailFromCompleted = new AsyncCallback(SendMailAsyncResult.SendMailFromCompleted);

		// Token: 0x04001885 RID: 6277
		private static AsyncCallback sendToCollectionCompleted = new AsyncCallback(SendMailAsyncResult.SendToCollectionCompleted);

		// Token: 0x04001886 RID: 6278
		private static AsyncCallback sendDataCompleted = new AsyncCallback(SendMailAsyncResult.SendDataCompleted);

		// Token: 0x04001887 RID: 6279
		private ArrayList failedRecipientExceptions = new ArrayList();

		// Token: 0x04001888 RID: 6280
		private Stream stream;

		// Token: 0x04001889 RID: 6281
		private MailAddressCollection toCollection;

		// Token: 0x0400188A RID: 6282
		private int toIndex;

		// Token: 0x0400188B RID: 6283
		private bool allowUnicode;
	}
}
