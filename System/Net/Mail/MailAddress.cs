using System;
using System.Globalization;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x0200026A RID: 618
	public class MailAddress
	{
		// Token: 0x06001726 RID: 5926 RVA: 0x000764B1 File Offset: 0x000746B1
		internal MailAddress(string displayName, string userName, string domain)
		{
			this.host = domain;
			this.userName = userName;
			this.displayName = displayName;
			this.displayNameEncoding = Encoding.GetEncoding("utf-8");
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000764DE File Offset: 0x000746DE
		public MailAddress(string address) : this(address, null, null)
		{
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x000764E9 File Offset: 0x000746E9
		public MailAddress(string address, string displayName) : this(address, displayName, null)
		{
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x000764F4 File Offset: 0x000746F4
		public MailAddress(string address, string displayName, Encoding displayNameEncoding)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (address == string.Empty)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"address"
				}), "address");
			}
			this.displayNameEncoding = (displayNameEncoding ?? Encoding.GetEncoding("utf-8"));
			this.displayName = (displayName ?? string.Empty);
			if (!string.IsNullOrEmpty(this.displayName))
			{
				this.displayName = MailAddressParser.NormalizeOrThrow(this.displayName);
				if (this.displayName.Length >= 2 && this.displayName[0] == '"' && this.displayName[this.displayName.Length - 1] == '"')
				{
					this.displayName = this.displayName.Substring(1, this.displayName.Length - 2);
				}
			}
			MailAddress mailAddress = MailAddressParser.ParseAddress(address);
			this.host = mailAddress.host;
			this.userName = mailAddress.userName;
			if (string.IsNullOrEmpty(this.displayName))
			{
				this.displayName = mailAddress.displayName;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600172A RID: 5930 RVA: 0x00076619 File Offset: 0x00074819
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00076621 File Offset: 0x00074821
		public string User
		{
			get
			{
				return this.userName;
			}
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00076629 File Offset: 0x00074829
		private string GetUser(bool allowUnicode)
		{
			if (!allowUnicode && !MimeBasePart.IsAscii(this.userName, true))
			{
				throw new SmtpException(SR.GetString("SmtpNonAsciiUserNotSupported", new object[]
				{
					this.Address
				}));
			}
			return this.userName;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x00076661 File Offset: 0x00074861
		public string Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0007666C File Offset: 0x0007486C
		private string GetHost(bool allowUnicode)
		{
			string ascii = this.host;
			if (!allowUnicode && !MimeBasePart.IsAscii(ascii, true))
			{
				IdnMapping idnMapping = new IdnMapping();
				try
				{
					ascii = idnMapping.GetAscii(ascii);
				}
				catch (ArgumentException innerException)
				{
					throw new SmtpException(SR.GetString("SmtpInvalidHostName", new object[]
					{
						this.Address
					}), innerException);
				}
			}
			return ascii;
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x000766D0 File Offset: 0x000748D0
		public string Address
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[]
				{
					this.userName,
					this.host
				});
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000766F9 File Offset: 0x000748F9
		private string GetAddress(bool allowUnicode)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[]
			{
				this.GetUser(allowUnicode),
				this.GetHost(allowUnicode)
			});
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00076724 File Offset: 0x00074924
		private string SmtpAddress
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[]
				{
					this.Address
				});
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00076744 File Offset: 0x00074944
		internal string GetSmtpAddress(bool allowUnicode)
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[]
			{
				this.GetAddress(allowUnicode)
			});
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00076765 File Offset: 0x00074965
		public override string ToString()
		{
			if (string.IsNullOrEmpty(this.DisplayName))
			{
				return this.Address;
			}
			return string.Format("\"{0}\" {1}", this.DisplayName, this.SmtpAddress);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00076791 File Offset: 0x00074991
		public override bool Equals(object value)
		{
			return value != null && this.ToString().Equals(value.ToString(), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000767AA File Offset: 0x000749AA
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000767B8 File Offset: 0x000749B8
		internal string Encode(int charsConsumed, bool allowUnicode)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.displayName))
			{
				if (MimeBasePart.IsAscii(this.displayName, false) || allowUnicode)
				{
					text = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[]
					{
						this.displayName
					});
				}
				else
				{
					IEncodableStream encoderForHeader = MailAddress.encoderFactory.GetEncoderForHeader(this.displayNameEncoding, false, charsConsumed);
					byte[] bytes = this.displayNameEncoding.GetBytes(this.displayName);
					encoderForHeader.EncodeBytes(bytes, 0, bytes.Length);
					text = encoderForHeader.GetEncodedString();
				}
				text = text + " " + this.GetSmtpAddress(allowUnicode);
			}
			else
			{
				text = this.GetAddress(allowUnicode);
			}
			return text;
		}

		// Token: 0x0400178E RID: 6030
		private readonly Encoding displayNameEncoding;

		// Token: 0x0400178F RID: 6031
		private readonly string displayName;

		// Token: 0x04001790 RID: 6032
		private readonly string userName;

		// Token: 0x04001791 RID: 6033
		private readonly string host;

		// Token: 0x04001792 RID: 6034
		private static EncodedStreamFactory encoderFactory = new EncodedStreamFactory();
	}
}
