using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000051 RID: 81
	public sealed class ArrayOfObjectSerializer76 : XmlSerializer1
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00015EF0 File Offset: 0x000140F0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfo2", "http://tempuri.org/");
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00015F02 File Offset: 0x00014102
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write43_GetAllInfo2((object[])objectToSerialize);
		}
	}
}
