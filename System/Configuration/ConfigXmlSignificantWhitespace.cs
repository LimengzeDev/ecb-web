using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000089 RID: 137
	internal sealed class ConfigXmlSignificantWhitespace : XmlSignificantWhitespace, IConfigErrorInfo
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x000217AC File Offset: 0x0001F9AC
		public ConfigXmlSignificantWhitespace(string filename, int line, string strData, XmlDocument doc) : base(strData, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x000217C5 File Offset: 0x0001F9C5
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000217CD File Offset: 0x0001F9CD
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000217D8 File Offset: 0x0001F9D8
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlSignificantWhitespace configXmlSignificantWhitespace = xmlNode as ConfigXmlSignificantWhitespace;
			if (configXmlSignificantWhitespace != null)
			{
				configXmlSignificantWhitespace._line = this._line;
				configXmlSignificantWhitespace._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000C24 RID: 3108
		private int _line;

		// Token: 0x04000C25 RID: 3109
		private string _filename;
	}
}
