using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200060B RID: 1547
	public interface IDesignerSerializationService
	{
		// Token: 0x060038B8 RID: 14520
		ICollection Deserialize(object serializationData);

		// Token: 0x060038B9 RID: 14521
		object Serialize(ICollection objects);
	}
}
