using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F5 RID: 245
	public sealed class ArrayOfObjectSerializer240 : XmlSerializer1
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x000179D8 File Offset: 0x00015BD8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatistics", "http://www.jxteacher.com/");
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000179EA File Offset: 0x00015BEA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write125_GetStatistics((object[])objectToSerialize);
		}
	}
}
