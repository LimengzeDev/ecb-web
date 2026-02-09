using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000138 RID: 312
	public sealed class ArrayOfObjectSerializer307 : XmlSerializer1
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x000184D9 File Offset: 0x000166D9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000184EB File Offset: 0x000166EB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read158_GetSexCountResponseOutHeaders();
		}
	}
}
