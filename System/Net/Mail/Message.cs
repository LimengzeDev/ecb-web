using System;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000273 RID: 627
	internal class Message
	{
		// Token: 0x0600177E RID: 6014 RVA: 0x00077C40 File Offset: 0x00075E40
		internal Message()
		{
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x00077C50 File Offset: 0x00075E50
		internal Message(string from, string to) : this()
		{
			if (from == null)
			{
				throw new ArgumentNullException("from");
			}
			if (to == null)
			{
				throw new ArgumentNullException("to");
			}
			if (from == string.Empty)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"from"
				}), "from");
			}
			if (to == string.Empty)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"to"
				}), "to");
			}
			this.from = new MailAddress(from);
			this.to = new MailAddressCollection
			{
				to
			};
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x00077CFF File Offset: 0x00075EFF
		internal Message(MailAddress from, MailAddress to) : this()
		{
			this.from = from;
			this.To.Add(to);
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x00077D1A File Offset: 0x00075F1A
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x00077D2D File Offset: 0x00075F2D
		public MailPriority Priority
		{
			get
			{
				if (this.priority != (MailPriority)(-1))
				{
					return this.priority;
				}
				return MailPriority.Normal;
			}
			set
			{
				this.priority = value;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x00077D36 File Offset: 0x00075F36
		// (set) Token: 0x06001784 RID: 6020 RVA: 0x00077D3E File Offset: 0x00075F3E
		internal MailAddress From
		{
			get
			{
				return this.from;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.from = value;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x00077D55 File Offset: 0x00075F55
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x00077D5D File Offset: 0x00075F5D
		internal MailAddress Sender
		{
			get
			{
				return this.sender;
			}
			set
			{
				this.sender = value;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x00077D66 File Offset: 0x00075F66
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x00077D6E File Offset: 0x00075F6E
		internal MailAddress ReplyTo
		{
			get
			{
				return this.replyTo;
			}
			set
			{
				this.replyTo = value;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x00077D77 File Offset: 0x00075F77
		internal MailAddressCollection ReplyToList
		{
			get
			{
				if (this.replyToList == null)
				{
					this.replyToList = new MailAddressCollection();
				}
				return this.replyToList;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600178A RID: 6026 RVA: 0x00077D92 File Offset: 0x00075F92
		internal MailAddressCollection To
		{
			get
			{
				if (this.to == null)
				{
					this.to = new MailAddressCollection();
				}
				return this.to;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x00077DAD File Offset: 0x00075FAD
		internal MailAddressCollection Bcc
		{
			get
			{
				if (this.bcc == null)
				{
					this.bcc = new MailAddressCollection();
				}
				return this.bcc;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x00077DC8 File Offset: 0x00075FC8
		internal MailAddressCollection CC
		{
			get
			{
				if (this.cc == null)
				{
					this.cc = new MailAddressCollection();
				}
				return this.cc;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x00077DE3 File Offset: 0x00075FE3
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x00077DEC File Offset: 0x00075FEC
		internal string Subject
		{
			get
			{
				return this.subject;
			}
			set
			{
				Encoding encoding = null;
				try
				{
					encoding = MimeBasePart.DecodeEncoding(value);
				}
				catch (ArgumentException)
				{
				}
				if (encoding != null && value != null)
				{
					try
					{
						value = MimeBasePart.DecodeHeaderValue(value);
						this.subjectEncoding = (this.subjectEncoding ?? encoding);
					}
					catch (FormatException)
					{
					}
				}
				if (value != null && MailBnfHelper.HasCROrLF(value))
				{
					throw new ArgumentException(SR.GetString("MailSubjectInvalidFormat"));
				}
				this.subject = value;
				if (this.subject != null)
				{
					this.subject = this.subject.Normalize(NormalizationForm.FormC);
					if (this.subjectEncoding == null && !MimeBasePart.IsAscii(this.subject, false))
					{
						this.subjectEncoding = Encoding.GetEncoding("utf-8");
					}
				}
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00077EAC File Offset: 0x000760AC
		// (set) Token: 0x06001790 RID: 6032 RVA: 0x00077EB4 File Offset: 0x000760B4
		internal Encoding SubjectEncoding
		{
			get
			{
				return this.subjectEncoding;
			}
			set
			{
				this.subjectEncoding = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00077EBD File Offset: 0x000760BD
		internal HeaderCollection Headers
		{
			get
			{
				if (this.headers == null)
				{
					this.headers = new HeaderCollection();
					if (Logging.On)
					{
						Logging.Associate(Logging.Web, this, this.headers);
					}
				}
				return this.headers;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x00077EF0 File Offset: 0x000760F0
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x00077EF8 File Offset: 0x000760F8
		internal Encoding HeadersEncoding
		{
			get
			{
				return this.headersEncoding;
			}
			set
			{
				this.headersEncoding = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x00077F01 File Offset: 0x00076101
		internal HeaderCollection EnvelopeHeaders
		{
			get
			{
				if (this.envelopeHeaders == null)
				{
					this.envelopeHeaders = new HeaderCollection();
					if (Logging.On)
					{
						Logging.Associate(Logging.Web, this, this.envelopeHeaders);
					}
				}
				return this.envelopeHeaders;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x00077F34 File Offset: 0x00076134
		// (set) Token: 0x06001796 RID: 6038 RVA: 0x00077F3C File Offset: 0x0007613C
		internal virtual MimeBasePart Content
		{
			get
			{
				return this.content;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.content = value;
			}
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00077F54 File Offset: 0x00076154
		internal void EmptySendCallback(IAsyncResult result)
		{
			Exception result2 = null;
			if (result.CompletedSynchronously)
			{
				return;
			}
			Message.EmptySendContext emptySendContext = (Message.EmptySendContext)result.AsyncState;
			try
			{
				emptySendContext.writer.EndGetContentStream(result).Close();
			}
			catch (Exception ex)
			{
				result2 = ex;
			}
			emptySendContext.result.InvokeCallback(result2);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x00077FAC File Offset: 0x000761AC
		internal virtual IAsyncResult BeginSend(BaseWriter writer, bool sendEnvelope, bool allowUnicode, AsyncCallback callback, object state)
		{
			this.PrepareHeaders(sendEnvelope, allowUnicode);
			writer.WriteHeaders(this.Headers, allowUnicode);
			if (this.Content != null)
			{
				return this.Content.BeginSend(writer, callback, allowUnicode, state);
			}
			LazyAsyncResult result = new LazyAsyncResult(this, state, callback);
			IAsyncResult asyncResult = writer.BeginGetContentStream(new AsyncCallback(this.EmptySendCallback), new Message.EmptySendContext(writer, result));
			if (asyncResult.CompletedSynchronously)
			{
				writer.EndGetContentStream(asyncResult).Close();
			}
			return result;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00078024 File Offset: 0x00076224
		internal virtual void EndSend(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (this.Content != null)
			{
				this.Content.EndSend(asyncResult);
				return;
			}
			LazyAsyncResult lazyAsyncResult = asyncResult as LazyAsyncResult;
			if (lazyAsyncResult == null || lazyAsyncResult.AsyncObject != this)
			{
				throw new ArgumentException(SR.GetString("net_io_invalidasyncresult"));
			}
			if (lazyAsyncResult.EndCalled)
			{
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[]
				{
					"EndSend"
				}));
			}
			lazyAsyncResult.InternalWaitForCompletion();
			lazyAsyncResult.EndCalled = true;
			if (lazyAsyncResult.Result is Exception)
			{
				throw (Exception)lazyAsyncResult.Result;
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000780C4 File Offset: 0x000762C4
		internal virtual void Send(BaseWriter writer, bool sendEnvelope, bool allowUnicode)
		{
			if (sendEnvelope)
			{
				this.PrepareEnvelopeHeaders(sendEnvelope, allowUnicode);
				writer.WriteHeaders(this.EnvelopeHeaders, allowUnicode);
			}
			this.PrepareHeaders(sendEnvelope, allowUnicode);
			writer.WriteHeaders(this.Headers, allowUnicode);
			if (this.Content != null)
			{
				this.Content.Send(writer, allowUnicode);
				return;
			}
			writer.GetContentStream().Close();
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00078120 File Offset: 0x00076320
		internal void PrepareEnvelopeHeaders(bool sendEnvelope, bool allowUnicode)
		{
			if (this.headersEncoding == null)
			{
				this.headersEncoding = Encoding.GetEncoding("utf-8");
			}
			this.EncodeHeaders(this.EnvelopeHeaders, allowUnicode);
			string @string = MailHeaderInfo.GetString(MailHeaderID.XSender);
			if (!this.IsHeaderSet(@string))
			{
				MailAddress mailAddress = this.Sender ?? this.From;
				this.EnvelopeHeaders.InternalSet(@string, mailAddress.Encode(@string.Length, allowUnicode));
			}
			string string2 = MailHeaderInfo.GetString(MailHeaderID.XReceiver);
			this.EnvelopeHeaders.Remove(string2);
			foreach (MailAddress mailAddress2 in this.To)
			{
				this.EnvelopeHeaders.InternalAdd(string2, mailAddress2.Encode(string2.Length, allowUnicode));
			}
			foreach (MailAddress mailAddress3 in this.CC)
			{
				this.EnvelopeHeaders.InternalAdd(string2, mailAddress3.Encode(string2.Length, allowUnicode));
			}
			foreach (MailAddress mailAddress4 in this.Bcc)
			{
				this.EnvelopeHeaders.InternalAdd(string2, mailAddress4.Encode(string2.Length, allowUnicode));
			}
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x000782A0 File Offset: 0x000764A0
		internal void PrepareHeaders(bool sendEnvelope, bool allowUnicode)
		{
			if (this.headersEncoding == null)
			{
				this.headersEncoding = Encoding.GetEncoding("utf-8");
			}
			this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.ContentType));
			this.Headers[MailHeaderInfo.GetString(MailHeaderID.MimeVersion)] = "1.0";
			string @string = MailHeaderInfo.GetString(MailHeaderID.Sender);
			if (this.Sender != null)
			{
				this.Headers.InternalAdd(@string, this.Sender.Encode(@string.Length, allowUnicode));
			}
			else
			{
				this.Headers.Remove(@string);
			}
			@string = MailHeaderInfo.GetString(MailHeaderID.From);
			this.Headers.InternalAdd(@string, this.From.Encode(@string.Length, allowUnicode));
			@string = MailHeaderInfo.GetString(MailHeaderID.To);
			if (this.To.Count > 0)
			{
				this.Headers.InternalAdd(@string, this.To.Encode(@string.Length, allowUnicode));
			}
			else
			{
				this.Headers.Remove(@string);
			}
			@string = MailHeaderInfo.GetString(MailHeaderID.Cc);
			if (this.CC.Count > 0)
			{
				this.Headers.InternalAdd(@string, this.CC.Encode(@string.Length, allowUnicode));
			}
			else
			{
				this.Headers.Remove(@string);
			}
			@string = MailHeaderInfo.GetString(MailHeaderID.ReplyTo);
			if (this.ReplyTo != null)
			{
				this.Headers.InternalAdd(@string, this.ReplyTo.Encode(@string.Length, allowUnicode));
			}
			else if (this.ReplyToList.Count > 0)
			{
				this.Headers.InternalAdd(@string, this.ReplyToList.Encode(@string.Length, allowUnicode));
			}
			else
			{
				this.Headers.Remove(@string);
			}
			this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.Bcc));
			if (this.priority == MailPriority.High)
			{
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.XPriority)] = "1";
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.Priority)] = "urgent";
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.Importance)] = "high";
			}
			else if (this.priority == MailPriority.Low)
			{
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.XPriority)] = "5";
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.Priority)] = "non-urgent";
				this.Headers[MailHeaderInfo.GetString(MailHeaderID.Importance)] = "low";
			}
			else if (this.priority != (MailPriority)(-1))
			{
				this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.XPriority));
				this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.Priority));
				this.Headers.Remove(MailHeaderInfo.GetString(MailHeaderID.Importance));
			}
			this.Headers.InternalAdd(MailHeaderInfo.GetString(MailHeaderID.Date), MailBnfHelper.GetDateTimeString(DateTime.Now, null));
			@string = MailHeaderInfo.GetString(MailHeaderID.Subject);
			if (!string.IsNullOrEmpty(this.subject))
			{
				if (allowUnicode)
				{
					this.Headers.InternalAdd(@string, this.subject);
				}
				else
				{
					this.Headers.InternalAdd(@string, MimeBasePart.EncodeHeaderValue(this.subject, this.subjectEncoding, MimeBasePart.ShouldUseBase64Encoding(this.subjectEncoding), @string.Length));
				}
			}
			else
			{
				this.Headers.Remove(@string);
			}
			this.EncodeHeaders(this.headers, allowUnicode);
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x000785C4 File Offset: 0x000767C4
		internal void EncodeHeaders(HeaderCollection headers, bool allowUnicode)
		{
			if (this.headersEncoding == null)
			{
				this.headersEncoding = Encoding.GetEncoding("utf-8");
			}
			for (int i = 0; i < headers.Count; i++)
			{
				string key = headers.GetKey(i);
				if (MailHeaderInfo.IsUserSettable(key))
				{
					string[] values = headers.GetValues(key);
					string value = string.Empty;
					for (int j = 0; j < values.Length; j++)
					{
						if (MimeBasePart.IsAscii(values[j], false) || (allowUnicode && MailHeaderInfo.AllowsUnicode(key) && !MailBnfHelper.HasCROrLF(values[j])))
						{
							value = values[j];
						}
						else
						{
							value = MimeBasePart.EncodeHeaderValue(values[j], this.headersEncoding, MimeBasePart.ShouldUseBase64Encoding(this.headersEncoding), key.Length);
						}
						if (j == 0)
						{
							headers.Set(key, value);
						}
						else
						{
							headers.Add(key, value);
						}
					}
				}
			}
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00078694 File Offset: 0x00076894
		private bool IsHeaderSet(string headerName)
		{
			for (int i = 0; i < this.Headers.Count; i++)
			{
				if (string.Compare(this.Headers.GetKey(i), headerName, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040017CD RID: 6093
		private MailAddress from;

		// Token: 0x040017CE RID: 6094
		private MailAddress sender;

		// Token: 0x040017CF RID: 6095
		private MailAddressCollection replyToList;

		// Token: 0x040017D0 RID: 6096
		private MailAddress replyTo;

		// Token: 0x040017D1 RID: 6097
		private MailAddressCollection to;

		// Token: 0x040017D2 RID: 6098
		private MailAddressCollection cc;

		// Token: 0x040017D3 RID: 6099
		private MailAddressCollection bcc;

		// Token: 0x040017D4 RID: 6100
		private MimeBasePart content;

		// Token: 0x040017D5 RID: 6101
		private HeaderCollection headers;

		// Token: 0x040017D6 RID: 6102
		private HeaderCollection envelopeHeaders;

		// Token: 0x040017D7 RID: 6103
		private string subject;

		// Token: 0x040017D8 RID: 6104
		private Encoding subjectEncoding;

		// Token: 0x040017D9 RID: 6105
		private Encoding headersEncoding;

		// Token: 0x040017DA RID: 6106
		private MailPriority priority = (MailPriority)(-1);

		// Token: 0x0200079C RID: 1948
		internal class EmptySendContext
		{
			// Token: 0x060042D2 RID: 17106 RVA: 0x00117483 File Offset: 0x00115683
			internal EmptySendContext(BaseWriter writer, LazyAsyncResult result)
			{
				this.writer = writer;
				this.result = result;
			}

			// Token: 0x0400338D RID: 13197
			internal LazyAsyncResult result;

			// Token: 0x0400338E RID: 13198
			internal BaseWriter writer;
		}
	}
}
