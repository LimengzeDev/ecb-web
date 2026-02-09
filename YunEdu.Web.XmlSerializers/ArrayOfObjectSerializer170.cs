using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AF RID: 175
	public sealed class ArrayOfObjectSerializer170 : XmlSerializer1
	{
		// Token: 0x06000382 RID: 898 RVA: 0x00016E5C File Offset: 0x0001505C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatusInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00016E6E File Offset: 0x0001506E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write90_GetStatusInHeaders((object[])objectToSerialize);
		}
	}
}
