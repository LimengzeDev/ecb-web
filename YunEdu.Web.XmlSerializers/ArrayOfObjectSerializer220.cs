using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E1 RID: 225
	public sealed class ArrayOfObjectSerializer220 : XmlSerializer1
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x00017690 File Offset: 0x00015890
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000176A2 File Offset: 0x000158A2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write115_GetAgeCount((object[])objectToSerialize);
		}
	}
}
