using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000177 RID: 375
	public sealed class ArrayOfObjectSerializer370 : XmlSerializer1
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x00018F2C File Offset: 0x0001712C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00018F3E File Offset: 0x0001713E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write190_GetUserColumnToStrInHeaders((object[])objectToSerialize);
		}
	}
}
