using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200059A RID: 1434
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class PropertyDescriptor : MemberDescriptor
	{
		// Token: 0x06003525 RID: 13605 RVA: 0x000E7168 File Offset: 0x000E5368
		protected PropertyDescriptor(string name, Attribute[] attrs) : base(name, attrs)
		{
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x000E7172 File Offset: 0x000E5372
		protected PropertyDescriptor(MemberDescriptor descr) : base(descr)
		{
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000E717B File Offset: 0x000E537B
		protected PropertyDescriptor(MemberDescriptor descr, Attribute[] attrs) : base(descr, attrs)
		{
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003528 RID: 13608
		public abstract Type ComponentType { get; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x000E7188 File Offset: 0x000E5388
		public virtual TypeConverter Converter
		{
			get
			{
				AttributeCollection attributes = this.Attributes;
				if (this.converter == null)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)attributes[typeof(TypeConverterAttribute)];
					if (typeConverterAttribute.ConverterTypeName != null && typeConverterAttribute.ConverterTypeName.Length > 0)
					{
						Type typeFromName = this.GetTypeFromName(typeConverterAttribute.ConverterTypeName);
						if (typeFromName != null && typeof(TypeConverter).IsAssignableFrom(typeFromName))
						{
							this.converter = (TypeConverter)this.CreateInstance(typeFromName);
						}
					}
					if (this.converter == null)
					{
						this.converter = TypeDescriptor.GetConverter(this.PropertyType);
					}
				}
				return this.converter;
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x000E7229 File Offset: 0x000E5429
		public virtual bool IsLocalizable
		{
			get
			{
				return LocalizableAttribute.Yes.Equals(this.Attributes[typeof(LocalizableAttribute)]);
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x0600352B RID: 13611
		public abstract bool IsReadOnly { get; }

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x000E724C File Offset: 0x000E544C
		public DesignerSerializationVisibility SerializationVisibility
		{
			get
			{
				DesignerSerializationVisibilityAttribute designerSerializationVisibilityAttribute = (DesignerSerializationVisibilityAttribute)this.Attributes[typeof(DesignerSerializationVisibilityAttribute)];
				return designerSerializationVisibilityAttribute.Visibility;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x0600352D RID: 13613
		public abstract Type PropertyType { get; }

		// Token: 0x0600352E RID: 13614 RVA: 0x000E727C File Offset: 0x000E547C
		public virtual void AddValueChanged(object component, EventHandler handler)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (this.valueChangedHandlers == null)
			{
				this.valueChangedHandlers = new Hashtable();
			}
			EventHandler a = (EventHandler)this.valueChangedHandlers[component];
			this.valueChangedHandlers[component] = Delegate.Combine(a, handler);
		}

		// Token: 0x0600352F RID: 13615
		public abstract bool CanResetValue(object component);

		// Token: 0x06003530 RID: 13616 RVA: 0x000E72E0 File Offset: 0x000E54E0
		public override bool Equals(object obj)
		{
			try
			{
				if (obj == this)
				{
					return true;
				}
				if (obj == null)
				{
					return false;
				}
				PropertyDescriptor propertyDescriptor = obj as PropertyDescriptor;
				if (propertyDescriptor != null && propertyDescriptor.NameHashCode == this.NameHashCode && propertyDescriptor.PropertyType == this.PropertyType && propertyDescriptor.Name.Equals(this.Name))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000E7358 File Offset: 0x000E5558
		protected object CreateInstance(Type type)
		{
			Type[] array = new Type[]
			{
				typeof(Type)
			};
			ConstructorInfo constructor = type.GetConstructor(array);
			if (constructor != null)
			{
				return TypeDescriptor.CreateInstance(null, type, array, new object[]
				{
					this.PropertyType
				});
			}
			return TypeDescriptor.CreateInstance(null, type, null, null);
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000E73AB File Offset: 0x000E55AB
		protected override void FillAttributes(IList attributeList)
		{
			this.converter = null;
			this.editors = null;
			this.editorTypes = null;
			this.editorCount = 0;
			base.FillAttributes(attributeList);
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000E73D0 File Offset: 0x000E55D0
		public PropertyDescriptorCollection GetChildProperties()
		{
			return this.GetChildProperties(null, null);
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x000E73DA File Offset: 0x000E55DA
		public PropertyDescriptorCollection GetChildProperties(Attribute[] filter)
		{
			return this.GetChildProperties(null, filter);
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x000E73E4 File Offset: 0x000E55E4
		public PropertyDescriptorCollection GetChildProperties(object instance)
		{
			return this.GetChildProperties(instance, null);
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x000E73EE File Offset: 0x000E55EE
		public virtual PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
		{
			if (instance == null)
			{
				return TypeDescriptor.GetProperties(this.PropertyType, filter);
			}
			return TypeDescriptor.GetProperties(instance, filter);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x000E7408 File Offset: 0x000E5608
		public virtual object GetEditor(Type editorBaseType)
		{
			object obj = null;
			AttributeCollection attributes = this.Attributes;
			if (this.editorTypes != null)
			{
				for (int i = 0; i < this.editorCount; i++)
				{
					if (this.editorTypes[i] == editorBaseType)
					{
						return this.editors[i];
					}
				}
			}
			if (obj == null)
			{
				for (int j = 0; j < attributes.Count; j++)
				{
					EditorAttribute editorAttribute = attributes[j] as EditorAttribute;
					if (editorAttribute != null)
					{
						Type typeFromName = this.GetTypeFromName(editorAttribute.EditorBaseTypeName);
						if (editorBaseType == typeFromName)
						{
							Type typeFromName2 = this.GetTypeFromName(editorAttribute.EditorTypeName);
							if (typeFromName2 != null)
							{
								obj = this.CreateInstance(typeFromName2);
								break;
							}
						}
					}
				}
				if (obj == null)
				{
					obj = TypeDescriptor.GetEditor(this.PropertyType, editorBaseType);
				}
				if (this.editorTypes == null)
				{
					this.editorTypes = new Type[5];
					this.editors = new object[5];
				}
				if (this.editorCount >= this.editorTypes.Length)
				{
					Type[] destinationArray = new Type[this.editorTypes.Length * 2];
					object[] destinationArray2 = new object[this.editors.Length * 2];
					Array.Copy(this.editorTypes, destinationArray, this.editorTypes.Length);
					Array.Copy(this.editors, destinationArray2, this.editors.Length);
					this.editorTypes = destinationArray;
					this.editors = destinationArray2;
				}
				this.editorTypes[this.editorCount] = editorBaseType;
				object[] array = this.editors;
				int num = this.editorCount;
				this.editorCount = num + 1;
				array[num] = obj;
			}
			return obj;
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x000E757D File Offset: 0x000E577D
		public override int GetHashCode()
		{
			return this.NameHashCode ^ this.PropertyType.GetHashCode();
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000E7594 File Offset: 0x000E5794
		protected override object GetInvocationTarget(Type type, object instance)
		{
			object obj = base.GetInvocationTarget(type, instance);
			ICustomTypeDescriptor customTypeDescriptor = obj as ICustomTypeDescriptor;
			if (customTypeDescriptor != null)
			{
				obj = customTypeDescriptor.GetPropertyOwner(this);
			}
			return obj;
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000E75C0 File Offset: 0x000E57C0
		protected Type GetTypeFromName(string typeName)
		{
			if (typeName == null || typeName.Length == 0)
			{
				return null;
			}
			Type type = Type.GetType(typeName);
			Type type2 = null;
			if (this.ComponentType != null && (type == null || this.ComponentType.Assembly.FullName.Equals(type.Assembly.FullName)))
			{
				int num = typeName.IndexOf(',');
				if (num != -1)
				{
					typeName = typeName.Substring(0, num);
				}
				type2 = this.ComponentType.Assembly.GetType(typeName);
			}
			return type2 ?? type;
		}

		// Token: 0x0600353B RID: 13627
		public abstract object GetValue(object component);

		// Token: 0x0600353C RID: 13628 RVA: 0x000E764C File Offset: 0x000E584C
		protected virtual void OnValueChanged(object component, EventArgs e)
		{
			if (component != null && this.valueChangedHandlers != null)
			{
				EventHandler eventHandler = (EventHandler)this.valueChangedHandlers[component];
				if (eventHandler != null)
				{
					eventHandler(component, e);
				}
			}
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000E7684 File Offset: 0x000E5884
		public virtual void RemoveValueChanged(object component, EventHandler handler)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (this.valueChangedHandlers != null)
			{
				EventHandler eventHandler = (EventHandler)this.valueChangedHandlers[component];
				eventHandler = (EventHandler)Delegate.Remove(eventHandler, handler);
				if (eventHandler != null)
				{
					this.valueChangedHandlers[component] = eventHandler;
					return;
				}
				this.valueChangedHandlers.Remove(component);
			}
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x000E76F1 File Offset: 0x000E58F1
		protected internal EventHandler GetValueChangedHandler(object component)
		{
			if (component != null && this.valueChangedHandlers != null)
			{
				return (EventHandler)this.valueChangedHandlers[component];
			}
			return null;
		}

		// Token: 0x0600353F RID: 13631
		public abstract void ResetValue(object component);

		// Token: 0x06003540 RID: 13632
		public abstract void SetValue(object component, object value);

		// Token: 0x06003541 RID: 13633
		public abstract bool ShouldSerializeValue(object component);

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x000E7711 File Offset: 0x000E5911
		public virtual bool SupportsChangeEvents
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04002A20 RID: 10784
		private TypeConverter converter;

		// Token: 0x04002A21 RID: 10785
		private Hashtable valueChangedHandlers;

		// Token: 0x04002A22 RID: 10786
		private object[] editors;

		// Token: 0x04002A23 RID: 10787
		private Type[] editorTypes;

		// Token: 0x04002A24 RID: 10788
		private int editorCount;
	}
}
