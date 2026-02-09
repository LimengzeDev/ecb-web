using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A2 RID: 162
	public sealed class ArrayOfObjectSerializer157 : XmlSerializer1
	{
		// Token: 0x0600035B RID: 859 RVA: 0x00016C3D File Offset: 0x00014E3D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UnRegisterResponse", "http://tempuri.org/");
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00016C4F File Offset: 0x00014E4F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read83_UnRegisterResponse();
		}
	}
}
