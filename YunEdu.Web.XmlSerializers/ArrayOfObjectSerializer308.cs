using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000139 RID: 313
	public sealed class ArrayOfObjectSerializer308 : XmlSerializer1
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x00018500 File Offset: 0x00016700
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00018512 File Offset: 0x00016712
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write159_GetAgeCount((object[])objectToSerialize);
		}
	}
}
