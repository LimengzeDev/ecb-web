using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000024 RID: 36
	public sealed class ArrayOfObjectSerializer31 : XmlSerializer1
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x00015791 File Offset: 0x00013991
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdAudioSendResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000157A3 File Offset: 0x000139A3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read20_mdAudioSendResponseOutHeaders();
		}
	}
}
