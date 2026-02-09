using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A1 RID: 161
	public sealed class ArrayOfObjectSerializer156 : XmlSerializer1
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00016C10 File Offset: 0x00014E10
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UnRegister", "http://tempuri.org/");
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00016C22 File Offset: 0x00014E22
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write83_UnRegister((object[])objectToSerialize);
		}
	}
}
