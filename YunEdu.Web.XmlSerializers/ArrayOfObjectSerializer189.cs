using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C2 RID: 194
	public sealed class ArrayOfObjectSerializer189 : XmlSerializer1
	{
		// Token: 0x060003BB RID: 955 RVA: 0x0001717D File Offset: 0x0001537D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSResponse", "http://tempuri.org/");
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001718F File Offset: 0x0001538F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read99_RECSMSResponse();
		}
	}
}
