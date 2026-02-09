using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000059 RID: 89
	internal interface IXmlDocument : IXmlNode
	{
		// Token: 0x0600037E RID: 894
		IXmlNode CreateComment(string text);

		// Token: 0x0600037F RID: 895
		IXmlNode CreateTextNode(string text);

		// Token: 0x06000380 RID: 896
		IXmlNode CreateCDataSection(string data);

		// Token: 0x06000381 RID: 897
		IXmlNode CreateWhitespace(string text);

		// Token: 0x06000382 RID: 898
		IXmlNode CreateSignificantWhitespace(string text);

		// Token: 0x06000383 RID: 899
		IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

		// Token: 0x06000384 RID: 900
		IXmlNode CreateProcessingInstruction(string target, string data);

		// Token: 0x06000385 RID: 901
		IXmlElement CreateElement(string elementName);

		// Token: 0x06000386 RID: 902
		IXmlElement CreateElement(string qualifiedName, string namespaceUri);

		// Token: 0x06000387 RID: 903
		IXmlNode CreateAttribute(string name, string value);

		// Token: 0x06000388 RID: 904
		IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000389 RID: 905
		IXmlElement DocumentElement { get; }
	}
}
