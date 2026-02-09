using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A3 RID: 163
	public sealed class ArrayOfObjectSerializer158 : XmlSerializer1
	{
		// Token: 0x0600035E RID: 862 RVA: 0x00016C64 File Offset: 0x00014E64
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UnRegisterInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00016C76 File Offset: 0x00014E76
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write84_UnRegisterInHeaders((object[])objectToSerialize);
		}
	}
}
