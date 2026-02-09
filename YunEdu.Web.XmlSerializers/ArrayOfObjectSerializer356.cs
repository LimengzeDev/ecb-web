using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000169 RID: 361
	public sealed class ArrayOfObjectSerializer356 : XmlSerializer1
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x00018CE0 File Offset: 0x00016EE0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetData", "http://www.jxteacher.com/");
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00018CF2 File Offset: 0x00016EF2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write183_GetData((object[])objectToSerialize);
		}
	}
}
