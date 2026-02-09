using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public sealed class HttpParseException : HttpException
	{
		// Token: 0x060009F8 RID: 2552 RVA: 0x00016DA8 File Offset: 0x00014FA8
		public HttpParseException()
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public HttpParseException(string message) : base(message)
		{
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00016DF3 File Offset: 0x00014FF3
		public HttpParseException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00016FC0 File Offset: 0x000151C0
		public HttpParseException(string message, Exception innerException, string virtualPath, string sourceCode, int line) : this(message, innerException, System.Web.VirtualPath.CreateAllowNull(virtualPath), sourceCode, line)
		{
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00016FD4 File Offset: 0x000151D4
		internal HttpParseException(string message, Exception innerException, VirtualPath virtualPath, string sourceCode, int line) : base(message, innerException)
		{
			this._virtualPath = virtualPath;
			this._line = line;
			string message2;
			if (innerException != null)
			{
				message2 = innerException.Message;
			}
			else
			{
				message2 = message;
			}
			base.SetFormatter(new ParseErrorFormatter(this, System.Web.VirtualPath.GetVirtualPathString(virtualPath), sourceCode, line, message2));
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00017020 File Offset: 0x00015220
		private HttpParseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._virtualPath = (VirtualPath)info.GetValue("_virtualPath", typeof(VirtualPath));
			this._line = info.GetInt32("_line");
			this._parserErrors = (ParserErrorCollection)info.GetValue("_parserErrors", typeof(ParserErrorCollection));
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00017086 File Offset: 0x00015286
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("_virtualPath", this._virtualPath);
			info.AddValue("_line", this._line);
			info.AddValue("_parserErrors", this._parserErrors);
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x000170C4 File Offset: 0x000152C4
		public string FileName
		{
			get
			{
				string text = this._virtualPath.MapPathInternal();
				if (text == null)
				{
					return null;
				}
				InternalSecurityPermissions.PathDiscovery(text).Demand();
				return text;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x000170EE File Offset: 0x000152EE
		public string VirtualPath
		{
			get
			{
				return System.Web.VirtualPath.GetVirtualPathString(this._virtualPath);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x000170FB File Offset: 0x000152FB
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00017103 File Offset: 0x00015303
		public int Line
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0001710C File Offset: 0x0001530C
		public ParserErrorCollection ParserErrors
		{
			get
			{
				if (this._parserErrors == null)
				{
					this._parserErrors = new ParserErrorCollection();
					ParserError value = new ParserError(this.Message, this._virtualPath, this._line);
					this._parserErrors.Add(value);
				}
				return this._parserErrors;
			}
		}

		// Token: 0x040003AC RID: 940
		private VirtualPath _virtualPath;

		// Token: 0x040003AD RID: 941
		private int _line;

		// Token: 0x040003AE RID: 942
		private ParserErrorCollection _parserErrors;
	}
}
