using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000137 RID: 311
	public sealed class ArrayOfObjectSerializer306 : XmlSerializer1
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x000184AC File Offset: 0x000166AC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000184BE File Offset: 0x000166BE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write158_GetSexCountInHeaders((object[])objectToSerialize);
		}
	}
}
