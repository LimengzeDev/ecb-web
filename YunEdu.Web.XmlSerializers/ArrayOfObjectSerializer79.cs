using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000054 RID: 84
	public sealed class ArrayOfObjectSerializer79 : XmlSerializer1
	{
		// Token: 0x06000271 RID: 625 RVA: 0x00015F71 File Offset: 0x00014171
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfo2ResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00015F83 File Offset: 0x00014183
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read44_GetAllInfo2ResponseOutHeaders();
		}
	}
}
