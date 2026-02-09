using System;
using System.Configuration.Internal;
using System.IO;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000087 RID: 135
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ConfigXmlDocument : XmlDocument, IConfigErrorInfo
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00021574 File Offset: 0x0001F774
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				if (this._reader == null)
				{
					return 0;
				}
				if (this._lineOffset > 0)
				{
					return this._reader.LineNumber + this._lineOffset - 1;
				}
				return this._reader.LineNumber;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x000215A9 File Offset: 0x0001F7A9
		public int LineNumber
		{
			get
			{
				return ((IConfigErrorInfo)this).LineNumber;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000215B1 File Offset: 0x0001F7B1
		public string Filename
		{
			get
			{
				return ConfigurationException.SafeFilename(this._filename);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x000215BE File Offset: 0x0001F7BE
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000215C8 File Offset: 0x0001F7C8
		public override void Load(string filename)
		{
			this._filename = filename;
			try
			{
				this._reader = new XmlTextReader(filename);
				this._reader.XmlResolver = null;
				base.Load(this._reader);
			}
			finally
			{
				if (this._reader != null)
				{
					this._reader.Close();
					this._reader = null;
				}
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00021630 File Offset: 0x0001F830
		public void LoadSingleElement(string filename, XmlTextReader sourceReader)
		{
			this._filename = filename;
			this._lineOffset = sourceReader.LineNumber;
			string s = sourceReader.ReadOuterXml();
			try
			{
				this._reader = new XmlTextReader(new StringReader(s), sourceReader.NameTable);
				base.Load(this._reader);
			}
			finally
			{
				if (this._reader != null)
				{
					this._reader.Close();
					this._reader = null;
				}
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000216A8 File Offset: 0x0001F8A8
		public override XmlAttribute CreateAttribute(string prefix, string localName, string namespaceUri)
		{
			return new ConfigXmlAttribute(this._filename, this.LineNumber, prefix, localName, namespaceUri, this);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000216BF File Offset: 0x0001F8BF
		public override XmlElement CreateElement(string prefix, string localName, string namespaceUri)
		{
			return new ConfigXmlElement(this._filename, this.LineNumber, prefix, localName, namespaceUri, this);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000216D6 File Offset: 0x0001F8D6
		public override XmlText CreateTextNode(string text)
		{
			return new ConfigXmlText(this._filename, this.LineNumber, text, this);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000216EB File Offset: 0x0001F8EB
		public override XmlCDataSection CreateCDataSection(string data)
		{
			return new ConfigXmlCDataSection(this._filename, this.LineNumber, data, this);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00021700 File Offset: 0x0001F900
		public override XmlComment CreateComment(string data)
		{
			return new ConfigXmlComment(this._filename, this.LineNumber, data, this);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00021715 File Offset: 0x0001F915
		public override XmlSignificantWhitespace CreateSignificantWhitespace(string data)
		{
			return new ConfigXmlSignificantWhitespace(this._filename, this.LineNumber, data, this);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002172A File Offset: 0x0001F92A
		public override XmlWhitespace CreateWhitespace(string data)
		{
			return new ConfigXmlWhitespace(this._filename, this.LineNumber, data, this);
		}

		// Token: 0x04000C1F RID: 3103
		private XmlTextReader _reader;

		// Token: 0x04000C20 RID: 3104
		private int _lineOffset;

		// Token: 0x04000C21 RID: 3105
		private string _filename;
	}
}
