using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000083 RID: 131
	public sealed class ArrayOfObjectSerializer126 : XmlSerializer1
	{
		// Token: 0x060002FE RID: 766 RVA: 0x00016724 File Offset: 0x00014924
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2InHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00016736 File Offset: 0x00014936
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write68_report2InHeaders((object[])objectToSerialize);
		}
	}
}
