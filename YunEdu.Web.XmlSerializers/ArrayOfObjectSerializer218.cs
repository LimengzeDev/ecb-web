using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DF RID: 223
	public sealed class ArrayOfObjectSerializer218 : XmlSerializer1
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x0001763C File Offset: 0x0001583C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001764E File Offset: 0x0001584E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write114_GetSexCountInHeaders((object[])objectToSerialize);
		}
	}
}
