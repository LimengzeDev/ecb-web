using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200008B RID: 139
	internal sealed class ConfigXmlWhitespace : XmlWhitespace, IConfigErrorInfo
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x00021874 File Offset: 0x0001FA74
		public ConfigXmlWhitespace(string filename, int line, string comment, XmlDocument doc) : base(comment, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0002188D File Offset: 0x0001FA8D
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00021895 File Offset: 0x0001FA95
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000218A0 File Offset: 0x0001FAA0
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlWhitespace configXmlWhitespace = xmlNode as ConfigXmlWhitespace;
			if (configXmlWhitespace != null)
			{
				configXmlWhitespace._line = this._line;
				configXmlWhitespace._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000C28 RID: 3112
		private int _line;

		// Token: 0x04000C29 RID: 3113
		private string _filename;
	}
}
