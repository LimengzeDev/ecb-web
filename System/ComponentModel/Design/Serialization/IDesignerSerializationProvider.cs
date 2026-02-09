using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200060A RID: 1546
	public interface IDesignerSerializationProvider
	{
		// Token: 0x060038B7 RID: 14519
		object GetSerializer(IDesignerSerializationManager manager, object currentSerializer, Type objectType, Type serializerType);
	}
}
