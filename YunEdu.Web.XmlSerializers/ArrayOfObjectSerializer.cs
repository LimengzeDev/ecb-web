using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000005 RID: 5
	public sealed class ArrayOfObjectSerializer : XmlSerializer1
	{
		// Token: 0x06000184 RID: 388 RVA: 0x00015278 File Offset: 0x00013478
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("gxmt", "http://tempuri.org/");
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001528A File Offset: 0x0001348A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write5_gxmt((object[])objectToSerialize);
		}
	}
}
