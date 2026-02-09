using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000609 RID: 1545
	public interface IDesignerSerializationManager : IServiceProvider
	{
		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x060038A8 RID: 14504
		ContextStack Context { get; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x060038A9 RID: 14505
		PropertyDescriptorCollection Properties { get; }

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x060038AA RID: 14506
		// (remove) Token: 0x060038AB RID: 14507
		event ResolveNameEventHandler ResolveName;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x060038AC RID: 14508
		// (remove) Token: 0x060038AD RID: 14509
		event EventHandler SerializationComplete;

		// Token: 0x060038AE RID: 14510
		void AddSerializationProvider(IDesignerSerializationProvider provider);

		// Token: 0x060038AF RID: 14511
		object CreateInstance(Type type, ICollection arguments, string name, bool addToContainer);

		// Token: 0x060038B0 RID: 14512
		object GetInstance(string name);

		// Token: 0x060038B1 RID: 14513
		string GetName(object value);

		// Token: 0x060038B2 RID: 14514
		object GetSerializer(Type objectType, Type serializerType);

		// Token: 0x060038B3 RID: 14515
		Type GetType(string typeName);

		// Token: 0x060038B4 RID: 14516
		void RemoveSerializationProvider(IDesignerSerializationProvider provider);

		// Token: 0x060038B5 RID: 14517
		void ReportError(object errorInformation);

		// Token: 0x060038B6 RID: 14518
		void SetName(object instance, string name);
	}
}
