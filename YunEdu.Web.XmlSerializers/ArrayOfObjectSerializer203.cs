using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D0 RID: 208
	public sealed class ArrayOfObjectSerializer203 : XmlSerializer1
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x000173C9 File Offset: 0x000155C9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSEx_UTF8ResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000173DB File Offset: 0x000155DB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read106_Item();
		}
	}
}
