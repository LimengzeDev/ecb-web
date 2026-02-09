using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Net.Mail;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x0200023F RID: 575
	public class ContentDisposition
	{
		// Token: 0x060015BC RID: 5564 RVA: 0x000708E0 File Offset: 0x0006EAE0
		static ContentDisposition()
		{
			ContentDisposition.validators.Add("creation-date", ContentDisposition.dateParser);
			ContentDisposition.validators.Add("modification-date", ContentDisposition.dateParser);
			ContentDisposition.validators.Add("read-date", ContentDisposition.dateParser);
			ContentDisposition.validators.Add("size", ContentDisposition.longParser);
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00070971 File Offset: 0x0006EB71
		public ContentDisposition()
		{
			this.isChanged = true;
			this.dispositionType = "attachment";
			this.disposition = this.dispositionType;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00070997 File Offset: 0x0006EB97
		public ContentDisposition(string disposition)
		{
			if (disposition == null)
			{
				throw new ArgumentNullException("disposition");
			}
			this.isChanged = true;
			this.disposition = disposition;
			this.ParseValue();
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x000709C4 File Offset: 0x0006EBC4
		internal DateTime GetDateParameter(string parameterName)
		{
			SmtpDateTime smtpDateTime = ((TrackingValidationObjectDictionary)this.Parameters).InternalGet(parameterName) as SmtpDateTime;
			if (smtpDateTime == null)
			{
				return DateTime.MinValue;
			}
			return smtpDateTime.Date;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x000709F7 File Offset: 0x0006EBF7
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x000709FF File Offset: 0x0006EBFF
		public string DispositionType
		{
			get
			{
				return this.dispositionType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == string.Empty)
				{
					throw new ArgumentException(SR.GetString("net_emptystringset"), "value");
				}
				this.isChanged = true;
				this.dispositionType = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x00070A3F File Offset: 0x0006EC3F
		public StringDictionary Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					this.parameters = new TrackingValidationObjectDictionary(ContentDisposition.validators);
				}
				return this.parameters;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x00070A5F File Offset: 0x0006EC5F
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x00070A71 File Offset: 0x0006EC71
		public string FileName
		{
			get
			{
				return this.Parameters["filename"];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.Parameters.Remove("filename");
					return;
				}
				this.Parameters["filename"] = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x00070A9D File Offset: 0x0006EC9D
		// (set) Token: 0x060015C6 RID: 5574 RVA: 0x00070AAC File Offset: 0x0006ECAC
		public DateTime CreationDate
		{
			get
			{
				return this.GetDateParameter("creation-date");
			}
			set
			{
				SmtpDateTime value2 = new SmtpDateTime(value);
				((TrackingValidationObjectDictionary)this.Parameters).InternalSet("creation-date", value2);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x00070AD6 File Offset: 0x0006ECD6
		// (set) Token: 0x060015C8 RID: 5576 RVA: 0x00070AE4 File Offset: 0x0006ECE4
		public DateTime ModificationDate
		{
			get
			{
				return this.GetDateParameter("modification-date");
			}
			set
			{
				SmtpDateTime value2 = new SmtpDateTime(value);
				((TrackingValidationObjectDictionary)this.Parameters).InternalSet("modification-date", value2);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00070B0E File Offset: 0x0006ED0E
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x00070B20 File Offset: 0x0006ED20
		public bool Inline
		{
			get
			{
				return this.dispositionType == "inline";
			}
			set
			{
				this.isChanged = true;
				if (value)
				{
					this.dispositionType = "inline";
					return;
				}
				this.dispositionType = "attachment";
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x00070B43 File Offset: 0x0006ED43
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x00070B50 File Offset: 0x0006ED50
		public DateTime ReadDate
		{
			get
			{
				return this.GetDateParameter("read-date");
			}
			set
			{
				SmtpDateTime value2 = new SmtpDateTime(value);
				((TrackingValidationObjectDictionary)this.Parameters).InternalSet("read-date", value2);
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x00070B7C File Offset: 0x0006ED7C
		// (set) Token: 0x060015CE RID: 5582 RVA: 0x00070BAB File Offset: 0x0006EDAB
		public long Size
		{
			get
			{
				object obj = ((TrackingValidationObjectDictionary)this.Parameters).InternalGet("size");
				if (obj == null)
				{
					return -1L;
				}
				return (long)obj;
			}
			set
			{
				((TrackingValidationObjectDictionary)this.Parameters).InternalSet("size", value);
			}
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x00070BC8 File Offset: 0x0006EDC8
		internal void Set(string contentDisposition, HeaderCollection headers)
		{
			this.disposition = contentDisposition;
			this.ParseValue();
			headers.InternalSet(MailHeaderInfo.GetString(MailHeaderID.ContentDisposition), this.ToString());
			this.isPersisted = true;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x00070BF0 File Offset: 0x0006EDF0
		internal void PersistIfNeeded(HeaderCollection headers, bool forcePersist)
		{
			if (this.IsChanged || !this.isPersisted || forcePersist)
			{
				headers.InternalSet(MailHeaderInfo.GetString(MailHeaderID.ContentDisposition), this.ToString());
				this.isPersisted = true;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x00070C23 File Offset: 0x0006EE23
		internal bool IsChanged
		{
			get
			{
				return this.isChanged || (this.parameters != null && this.parameters.IsChanged);
			}
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00070C44 File Offset: 0x0006EE44
		public override string ToString()
		{
			if (this.disposition == null || this.isChanged || (this.parameters != null && this.parameters.IsChanged))
			{
				this.disposition = this.Encode(false);
				this.isChanged = false;
				this.parameters.IsChanged = false;
				this.isPersisted = false;
			}
			return this.disposition;
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00070CA4 File Offset: 0x0006EEA4
		internal string Encode(bool allowUnicode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.dispositionType);
			foreach (object obj in this.Parameters.Keys)
			{
				string text = (string)obj;
				stringBuilder.Append("; ");
				ContentDisposition.EncodeToBuffer(text, stringBuilder, allowUnicode);
				stringBuilder.Append('=');
				ContentDisposition.EncodeToBuffer(this.parameters[text], stringBuilder, allowUnicode);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x00070D44 File Offset: 0x0006EF44
		private static void EncodeToBuffer(string value, StringBuilder builder, bool allowUnicode)
		{
			Encoding encoding = MimeBasePart.DecodeEncoding(value);
			if (encoding != null)
			{
				builder.Append("\"" + value + "\"");
				return;
			}
			if ((allowUnicode && !MailBnfHelper.HasCROrLF(value)) || MimeBasePart.IsAscii(value, false))
			{
				MailBnfHelper.GetTokenOrQuotedString(value, builder, allowUnicode);
				return;
			}
			encoding = Encoding.GetEncoding("utf-8");
			builder.Append("\"" + MimeBasePart.EncodeHeaderValue(value, encoding, MimeBasePart.ShouldUseBase64Encoding(encoding)) + "\"");
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x00070DBE File Offset: 0x0006EFBE
		public override bool Equals(object rparam)
		{
			return rparam != null && string.Compare(this.ToString(), rparam.ToString(), StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x00070DDA File Offset: 0x0006EFDA
		public override int GetHashCode()
		{
			return this.ToString().ToLowerInvariant().GetHashCode();
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x00070DEC File Offset: 0x0006EFEC
		private void ParseValue()
		{
			int num = 0;
			try
			{
				this.dispositionType = MailBnfHelper.ReadToken(this.disposition, ref num, null);
				if (string.IsNullOrEmpty(this.dispositionType))
				{
					throw new FormatException(SR.GetString("MailHeaderFieldMalformedHeader"));
				}
				if (this.parameters == null)
				{
					this.parameters = new TrackingValidationObjectDictionary(ContentDisposition.validators);
				}
				else
				{
					this.parameters.Clear();
				}
				while (MailBnfHelper.SkipCFWS(this.disposition, ref num))
				{
					if (this.disposition[num++] != ';')
					{
						throw new FormatException(SR.GetString("MailHeaderFieldInvalidCharacter", new object[]
						{
							this.disposition[num - 1]
						}));
					}
					if (!MailBnfHelper.SkipCFWS(this.disposition, ref num))
					{
						break;
					}
					string text = MailBnfHelper.ReadParameterAttribute(this.disposition, ref num, null);
					if (this.disposition[num++] != '=')
					{
						throw new FormatException(SR.GetString("MailHeaderFieldMalformedHeader"));
					}
					if (!MailBnfHelper.SkipCFWS(this.disposition, ref num))
					{
						throw new FormatException(SR.GetString("ContentDispositionInvalid"));
					}
					string value;
					if (this.disposition[num] == '"')
					{
						value = MailBnfHelper.ReadQuotedString(this.disposition, ref num, null);
					}
					else
					{
						value = MailBnfHelper.ReadToken(this.disposition, ref num, null);
					}
					if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(value))
					{
						throw new FormatException(SR.GetString("ContentDispositionInvalid"));
					}
					this.Parameters.Add(text, value);
				}
			}
			catch (FormatException innerException)
			{
				throw new FormatException(SR.GetString("ContentDispositionInvalid"), innerException);
			}
			this.parameters.IsChanged = false;
		}

		// Token: 0x040016CF RID: 5839
		private string dispositionType;

		// Token: 0x040016D0 RID: 5840
		private TrackingValidationObjectDictionary parameters;

		// Token: 0x040016D1 RID: 5841
		private bool isChanged;

		// Token: 0x040016D2 RID: 5842
		private bool isPersisted;

		// Token: 0x040016D3 RID: 5843
		private string disposition;

		// Token: 0x040016D4 RID: 5844
		private const string creationDate = "creation-date";

		// Token: 0x040016D5 RID: 5845
		private const string readDate = "read-date";

		// Token: 0x040016D6 RID: 5846
		private const string modificationDate = "modification-date";

		// Token: 0x040016D7 RID: 5847
		private const string size = "size";

		// Token: 0x040016D8 RID: 5848
		private const string fileName = "filename";

		// Token: 0x040016D9 RID: 5849
		private static readonly TrackingValidationObjectDictionary.ValidateAndParseValue dateParser = (object value) => new SmtpDateTime(value.ToString());

		// Token: 0x040016DA RID: 5850
		private static readonly TrackingValidationObjectDictionary.ValidateAndParseValue longParser = delegate(object value)
		{
			long num;
			if (!long.TryParse(value.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out num))
			{
				throw new FormatException(SR.GetString("ContentDispositionInvalid"));
			}
			return num;
		};

		// Token: 0x040016DB RID: 5851
		private static readonly IDictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators = new Dictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue>();
	}
}
