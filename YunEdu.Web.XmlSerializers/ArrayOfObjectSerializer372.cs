using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000179 RID: 377
	public sealed class ArrayOfObjectSerializer372 : XmlSerializer1
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x00018F80 File Offset: 0x00017180
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00018F92 File Offset: 0x00017192
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write191_GetSchoolCount((object[])objectToSerialize);
		}
	}
}
