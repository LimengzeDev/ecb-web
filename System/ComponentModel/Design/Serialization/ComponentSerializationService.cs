using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000601 RID: 1537
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class ComponentSerializationService
	{
		// Token: 0x0600387E RID: 14462
		public abstract SerializationStore CreateStore();

		// Token: 0x0600387F RID: 14463
		public abstract SerializationStore LoadStore(Stream stream);

		// Token: 0x06003880 RID: 14464
		public abstract void Serialize(SerializationStore store, object value);

		// Token: 0x06003881 RID: 14465
		public abstract void SerializeAbsolute(SerializationStore store, object value);

		// Token: 0x06003882 RID: 14466
		public abstract void SerializeMember(SerializationStore store, object owningObject, MemberDescriptor member);

		// Token: 0x06003883 RID: 14467
		public abstract void SerializeMemberAbsolute(SerializationStore store, object owningObject, MemberDescriptor member);

		// Token: 0x06003884 RID: 14468
		public abstract ICollection Deserialize(SerializationStore store);

		// Token: 0x06003885 RID: 14469
		public abstract ICollection Deserialize(SerializationStore store, IContainer container);

		// Token: 0x06003886 RID: 14470
		public abstract void DeserializeTo(SerializationStore store, IContainer container, bool validateRecycledTypes, bool applyDefaults);

		// Token: 0x06003887 RID: 14471 RVA: 0x000F0E49 File Offset: 0x000EF049
		public void DeserializeTo(SerializationStore store, IContainer container)
		{
			this.DeserializeTo(store, container, true, true);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000F0E55 File Offset: 0x000EF055
		public void DeserializeTo(SerializationStore store, IContainer container, bool validateRecycledTypes)
		{
			this.DeserializeTo(store, container, validateRecycledTypes, true);
		}
	}
}
