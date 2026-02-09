using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;

namespace CKFinder.Connector
{
	// Token: 0x0200001F RID: 31
	internal class Lang
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000674C File Offset: 0x0000574C
		public static string getErrorMessage(int number)
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = request.QueryString["langCode"];
			if (text == null || !Regex.IsMatch(text, "^[a-z\\-]+$"))
			{
				text = "en";
			}
			if (!File.Exists(HttpContext.Current.Server.MapPath(Path.Combine("lang", text + ".xml"))))
			{
				text = "en";
			}
			string xml = Util.ReadTextFile(HttpContext.Current.Server.MapPath(Path.Combine("lang", text + ".xml")));
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			string nodeValue;
			try
			{
				nodeValue = XmlUtil.GetNodeValue(xmlDocument, "messages/errors/error[@number='" + number.ToString() + "']", "");
			}
			catch (Exception)
			{
				nodeValue = XmlUtil.GetNodeValue(xmlDocument, "messages/errorUnknown", "");
			}
			return nodeValue;
		}

		// Token: 0x0400006F RID: 111
		internal const string LANG_PATH = "lang";
	}
}
