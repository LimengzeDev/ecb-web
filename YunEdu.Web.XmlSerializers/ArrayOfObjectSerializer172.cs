using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B1 RID: 177
	public sealed class ArrayOfObjectSerializer172 : XmlSerializer1
	{
		// Token: 0x06000388 RID: 904 RVA: 0x00016EB0 File Offset: 0x000150B0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCode", "http://tempuri.org/");
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00016EC2 File Offset: 0x000150C2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write91_GetCode((object[])objectToSerialize);
		}
	}
}
