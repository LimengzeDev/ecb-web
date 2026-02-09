using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000530 RID: 1328
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class CustomTypeDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x06003230 RID: 12848 RVA: 0x000E0CE1 File Offset: 0x000DEEE1
		protected CustomTypeDescriptor()
		{
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x000E0CE9 File Offset: 0x000DEEE9
		protected CustomTypeDescriptor(ICustomTypeDescriptor parent)
		{
			this._parent = parent;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x000E0CF8 File Offset: 0x000DEEF8
		public virtual AttributeCollection GetAttributes()
		{
			if (this._parent != null)
			{
				return this._parent.GetAttributes();
			}
			return AttributeCollection.Empty;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000E0D13 File Offset: 0x000DEF13
		public virtual string GetClassName()
		{
			if (this._parent != null)
			{
				return this._parent.GetClassName();
			}
			return null;
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x000E0D2A File Offset: 0x000DEF2A
		public virtual string GetComponentName()
		{
			if (this._parent != null)
			{
				return this._parent.GetComponentName();
			}
			return null;
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x000E0D41 File Offset: 0x000DEF41
		public virtual TypeConverter GetConverter()
		{
			if (this._parent != null)
			{
				return this._parent.GetConverter();
			}
			return new TypeConverter();
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x000E0D5C File Offset: 0x000DEF5C
		public virtual EventDescriptor GetDefaultEvent()
		{
			if (this._parent != null)
			{
				return this._parent.GetDefaultEvent();
			}
			return null;
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x000E0D73 File Offset: 0x000DEF73
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			if (this._parent != null)
			{
				return this._parent.GetDefaultProperty();
			}
			return null;
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x000E0D8A File Offset: 0x000DEF8A
		public virtual object GetEditor(Type editorBaseType)
		{
			if (this._parent != null)
			{
				return this._parent.GetEditor(editorBaseType);
			}
			return null;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000E0DA2 File Offset: 0x000DEFA2
		public virtual EventDescriptorCollection GetEvents()
		{
			if (this._parent != null)
			{
				return this._parent.GetEvents();
			}
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000E0DBD File Offset: 0x000DEFBD
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			if (this._parent != null)
			{
				return this._parent.GetEvents(attributes);
			}
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x000E0DD9 File Offset: 0x000DEFD9
		public virtual PropertyDescriptorCollection GetProperties()
		{
			if (this._parent != null)
			{
				return this._parent.GetProperties();
			}
			return PropertyDescriptorCollection.Empty;
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x000E0DF4 File Offset: 0x000DEFF4
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			if (this._parent != null)
			{
				return this._parent.GetProperties(attributes);
			}
			return PropertyDescriptorCollection.Empty;
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x000E0E10 File Offset: 0x000DF010
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			if (this._parent != null)
			{
				return this._parent.GetPropertyOwner(pd);
			}
			return null;
		}

		// Token: 0x04002949 RID: 10569
		private ICustomTypeDescriptor _parent;
	}
}
