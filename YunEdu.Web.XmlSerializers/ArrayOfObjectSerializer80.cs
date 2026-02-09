using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000055 RID: 85
	public sealed class ArrayOfObjectSerializer80 : XmlSerializer1
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00015F98 File Offset: 0x00014198
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SetGaoDuan", "http://tempuri.org/");
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00015FAA File Offset: 0x000141AA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write45_SetGaoDuan((object[])objectToSerialize);
		}
	}
}
