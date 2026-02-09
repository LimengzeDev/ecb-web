using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200008A RID: 138
	internal sealed class ConfigXmlText : XmlText, IConfigErrorInfo
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x00021810 File Offset: 0x0001FA10
		public ConfigXmlText(string filename, int line, string strData, XmlDocument doc) : base(strData, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00021829 File Offset: 0x0001FA29
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00021831 File Offset: 0x0001FA31
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002183C File Offset: 0x0001FA3C
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlText configXmlText = xmlNode as ConfigXmlText;
			if (configXmlText != null)
			{
				configXmlText._line = this._line;
				configXmlText._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000C26 RID: 3110
		private int _line;

		// Token: 0x04000C27 RID: 3111
		private string _filename;
	}
}
