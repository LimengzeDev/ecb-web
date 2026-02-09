using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000043 RID: 67
	public sealed class ArrayOfObjectSerializer62 : XmlSerializer1
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00015CA4 File Offset: 0x00013EA4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetFlagInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00015CB6 File Offset: 0x00013EB6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write36_GetFlagInHeaders((object[])objectToSerialize);
		}
	}
}
