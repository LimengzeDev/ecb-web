using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008B RID: 139
	public sealed class ArrayOfObjectSerializer134 : XmlSerializer1
	{
		// Token: 0x06000316 RID: 790 RVA: 0x00016874 File Offset: 0x00014A74
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("msgidInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00016886 File Offset: 0x00014A86
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write72_msgidInHeaders((object[])objectToSerialize);
		}
	}
}
