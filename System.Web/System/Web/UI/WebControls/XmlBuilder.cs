using System;
using System.Collections;
using System.IO;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200051F RID: 1311
	public class XmlBuilder : ControlBuilder
	{
		// Token: 0x06004255 RID: 16981 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void AppendLiteralString(string s)
		{
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			return null;
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool NeedsTagInnerText()
		{
			return true;
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x000D88C8 File Offset: 0x000D6AC8
		public override void SetTagInnerText(string text)
		{
			if (!Util.IsWhiteSpaceString(text))
			{
				int num = Util.FirstNonWhiteSpaceIndex(text);
				string s = text.Substring(num);
				base.Line += Util.LineCount(text, 0, num);
				XmlDocument xmlDocument = new XmlDocument();
				XmlReaderSettings xmlReaderSettings = XmlUtils.CreateXmlReaderSettings();
				xmlReaderSettings.LineNumberOffset = base.Line - 1;
				xmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
				xmlReaderSettings.CheckCharacters = false;
				XmlReader reader = XmlUtils.CreateXmlReader(new StringReader(s), string.Empty, xmlReaderSettings);
				try
				{
					xmlDocument.Load(reader);
				}
				catch (XmlException ex)
				{
					if (ex.LineNumber >= 0)
					{
						base.Line = ex.LineNumber;
					}
					throw;
				}
				base.AppendLiteralString(text);
			}
		}
	}
}
