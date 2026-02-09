using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010F RID: 271
	public sealed class ArrayOfObjectSerializer266 : XmlSerializer1
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x00017E1C File Offset: 0x0001601C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00017E2E File Offset: 0x0001602E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write138_GetCountryCountyInHeaders((object[])objectToSerialize);
		}
	}
}
