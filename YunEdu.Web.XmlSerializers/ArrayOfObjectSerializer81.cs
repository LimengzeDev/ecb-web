using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000056 RID: 86
	public sealed class ArrayOfObjectSerializer81 : XmlSerializer1
	{
		// Token: 0x06000277 RID: 631 RVA: 0x00015FC5 File Offset: 0x000141C5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SetGaoDuanResponse", "http://tempuri.org/");
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00015FD7 File Offset: 0x000141D7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read45_SetGaoDuanResponse();
		}
	}
}
