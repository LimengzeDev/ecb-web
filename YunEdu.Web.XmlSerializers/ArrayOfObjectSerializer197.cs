using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CA RID: 202
	public sealed class ArrayOfObjectSerializer197 : XmlSerializer1
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x000172CD File Offset: 0x000154CD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMS_UTF8Response", "http://tempuri.org/");
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000172DF File Offset: 0x000154DF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read103_RECSMS_UTF8Response();
		}
	}
}
