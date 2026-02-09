using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C1 RID: 193
	public sealed class ArrayOfObjectSerializer188 : XmlSerializer1
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x00017150 File Offset: 0x00015350
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMS", "http://tempuri.org/");
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00017162 File Offset: 0x00015362
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write99_RECSMS((object[])objectToSerialize);
		}
	}
}
