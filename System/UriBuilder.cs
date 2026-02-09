using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace System
{
	// Token: 0x0200003E RID: 62
	[__DynamicallyInvokable]
	public class UriBuilder
	{
		// Token: 0x0600039C RID: 924 RVA: 0x00019F50 File Offset: 0x00018150
		[__DynamicallyInvokable]
		public UriBuilder()
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00019FCC File Offset: 0x000181CC
		[__DynamicallyInvokable]
		public UriBuilder(string uri)
		{
			Uri uri2 = new Uri(uri, UriKind.RelativeOrAbsolute);
			if (uri2.IsAbsoluteUri)
			{
				this.Init(uri2);
				return;
			}
			uri = Uri.UriSchemeHttp + Uri.SchemeDelimiter + uri;
			this.Init(new Uri(uri));
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001A07C File Offset: 0x0001827C
		[__DynamicallyInvokable]
		public UriBuilder(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.Init(uri);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001A10C File Offset: 0x0001830C
		private void Init(Uri uri)
		{
			this.m_fragment = uri.Fragment;
			this.m_query = uri.Query;
			this.m_host = uri.Host;
			this.m_path = uri.AbsolutePath;
			this.m_port = uri.Port;
			this.m_scheme = uri.Scheme;
			this.m_schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (!string.IsNullOrEmpty(userInfo))
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this.m_password = userInfo.Substring(num + 1);
					this.m_username = userInfo.Substring(0, num);
				}
				else
				{
					this.m_username = userInfo;
				}
			}
			this.SetFieldsFromUri(uri);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001A1C4 File Offset: 0x000183C4
		[__DynamicallyInvokable]
		public UriBuilder(string schemeName, string hostName)
		{
			this.Scheme = schemeName;
			this.Host = hostName;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001A24B File Offset: 0x0001844B
		[__DynamicallyInvokable]
		public UriBuilder(string scheme, string host, int portNumber) : this(scheme, host)
		{
			this.Port = portNumber;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001A25C File Offset: 0x0001845C
		[__DynamicallyInvokable]
		public UriBuilder(string scheme, string host, int port, string pathValue) : this(scheme, host, port)
		{
			this.Path = pathValue;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001A270 File Offset: 0x00018470
		[__DynamicallyInvokable]
		public UriBuilder(string scheme, string host, int port, string path, string extraValue) : this(scheme, host, port, path)
		{
			try
			{
				this.Extra = extraValue;
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException("extraValue");
			}
		}

		// Token: 0x17000077 RID: 119
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0001A2C8 File Offset: 0x000184C8
		private string Extra
		{
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length <= 0)
				{
					this.Fragment = string.Empty;
					this.Query = string.Empty;
					return;
				}
				if (value[0] == '#')
				{
					this.Fragment = value.Substring(1);
					return;
				}
				if (value[0] == '?')
				{
					int num = value.IndexOf('#');
					if (num == -1)
					{
						num = value.Length;
					}
					else
					{
						this.Fragment = value.Substring(num + 1);
					}
					this.Query = value.Substring(1, num - 1);
					return;
				}
				throw new ArgumentException("value");
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001A363 File Offset: 0x00018563
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0001A36B File Offset: 0x0001856B
		[__DynamicallyInvokable]
		public string Fragment
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_fragment;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0)
				{
					value = "#" + value;
				}
				this.m_fragment = value;
				this.m_changed = true;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0001A39B File Offset: 0x0001859B
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x0001A3A4 File Offset: 0x000185A4
		[__DynamicallyInvokable]
		public string Host
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_host;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_host = value;
				if (this.m_host.IndexOf(':') >= 0 && this.m_host[0] != '[')
				{
					this.m_host = "[" + this.m_host + "]";
				}
				this.m_changed = true;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001A404 File Offset: 0x00018604
		// (set) Token: 0x060003AA RID: 938 RVA: 0x0001A40C File Offset: 0x0001860C
		[__DynamicallyInvokable]
		public string Password
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_password;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_password = value;
				this.m_changed = true;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001A426 File Offset: 0x00018626
		// (set) Token: 0x060003AC RID: 940 RVA: 0x0001A42E File Offset: 0x0001862E
		[__DynamicallyInvokable]
		public string Path
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_path;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null || value.Length == 0)
				{
					value = "/";
				}
				this.m_path = Uri.InternalEscapeString(this.ConvertSlashes(value));
				this.m_changed = true;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0001A45B File Offset: 0x0001865B
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0001A463 File Offset: 0x00018663
		[__DynamicallyInvokable]
		public int Port
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_port;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value < -1 || value > 65535)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_port = value;
				this.m_changed = true;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0001A48A File Offset: 0x0001868A
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0001A492 File Offset: 0x00018692
		[__DynamicallyInvokable]
		public string Query
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_query;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0)
				{
					value = "?" + value;
				}
				this.m_query = value;
				this.m_changed = true;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001A4C2 File Offset: 0x000186C2
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0001A4CC File Offset: 0x000186CC
		[__DynamicallyInvokable]
		public string Scheme
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_scheme;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				int num = value.IndexOf(':');
				if (num != -1)
				{
					value = value.Substring(0, num);
				}
				if (value.Length != 0)
				{
					if (!Uri.CheckSchemeName(value))
					{
						throw new ArgumentException("value");
					}
					value = value.ToLower(CultureInfo.InvariantCulture);
				}
				this.m_scheme = value;
				this.m_changed = true;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0001A530 File Offset: 0x00018730
		[__DynamicallyInvokable]
		public Uri Uri
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_changed)
				{
					this.m_uri = new Uri(this.ToString());
					this.SetFieldsFromUri(this.m_uri);
					this.m_changed = false;
				}
				return this.m_uri;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0001A564 File Offset: 0x00018764
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0001A56C File Offset: 0x0001876C
		[__DynamicallyInvokable]
		public string UserName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_username;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_username = value;
				this.m_changed = true;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001A588 File Offset: 0x00018788
		private string ConvertSlashes(string path)
		{
			StringBuilder stringBuilder = new StringBuilder(path.Length);
			foreach (char c in path)
			{
				if (c == '\\')
				{
					c = '/';
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001A5D0 File Offset: 0x000187D0
		[__DynamicallyInvokable]
		public override bool Equals(object rparam)
		{
			return rparam != null && this.Uri.Equals(rparam.ToString());
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001A5E8 File Offset: 0x000187E8
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.Uri.GetHashCode();
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001A5F8 File Offset: 0x000187F8
		private void SetFieldsFromUri(Uri uri)
		{
			this.m_fragment = uri.Fragment;
			this.m_query = uri.Query;
			this.m_host = uri.Host;
			this.m_path = uri.AbsolutePath;
			this.m_port = uri.Port;
			this.m_scheme = uri.Scheme;
			this.m_schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (userInfo.Length > 0)
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this.m_password = userInfo.Substring(num + 1);
					this.m_username = userInfo.Substring(0, num);
					return;
				}
				this.m_username = userInfo;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001A6AC File Offset: 0x000188AC
		[__DynamicallyInvokable]
		public override string ToString()
		{
			if (this.m_username.Length == 0 && this.m_password.Length > 0)
			{
				throw new UriFormatException(SR.GetString("net_uri_BadUserPassword"));
			}
			if (this.m_scheme.Length != 0)
			{
				UriParser syntax = UriParser.GetSyntax(this.m_scheme);
				if (syntax != null)
				{
					this.m_schemeDelimiter = ((syntax.InFact(UriSyntaxFlags.MustHaveAuthority) || (this.m_host.Length != 0 && syntax.NotAny(UriSyntaxFlags.MailToLikeUri) && syntax.InFact(UriSyntaxFlags.OptionalAuthority))) ? Uri.SchemeDelimiter : ":");
				}
				else
				{
					this.m_schemeDelimiter = ((this.m_host.Length != 0) ? Uri.SchemeDelimiter : ":");
				}
			}
			string text = (this.m_scheme.Length != 0) ? (this.m_scheme + this.m_schemeDelimiter) : string.Empty;
			return string.Concat(new string[]
			{
				text,
				this.m_username,
				(this.m_password.Length > 0) ? (":" + this.m_password) : string.Empty,
				(this.m_username.Length > 0) ? "@" : string.Empty,
				this.m_host,
				(this.m_port != -1 && this.m_host.Length > 0) ? (":" + this.m_port) : string.Empty,
				(this.m_host.Length > 0 && this.m_path.Length != 0 && this.m_path[0] != '/') ? "/" : string.Empty,
				this.m_path,
				this.m_query,
				this.m_fragment
			});
		}

		// Token: 0x04000432 RID: 1074
		private bool m_changed = true;

		// Token: 0x04000433 RID: 1075
		private string m_fragment = string.Empty;

		// Token: 0x04000434 RID: 1076
		private string m_host = "localhost";

		// Token: 0x04000435 RID: 1077
		private string m_password = string.Empty;

		// Token: 0x04000436 RID: 1078
		private string m_path = "/";

		// Token: 0x04000437 RID: 1079
		private int m_port = -1;

		// Token: 0x04000438 RID: 1080
		private string m_query = string.Empty;

		// Token: 0x04000439 RID: 1081
		private string m_scheme = "http";

		// Token: 0x0400043A RID: 1082
		private string m_schemeDelimiter = Uri.SchemeDelimiter;

		// Token: 0x0400043B RID: 1083
		private Uri m_uri;

		// Token: 0x0400043C RID: 1084
		private string m_username = string.Empty;
	}
}
