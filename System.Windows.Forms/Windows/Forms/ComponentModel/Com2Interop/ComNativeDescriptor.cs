using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004C2 RID: 1218
	internal class ComNativeDescriptor : TypeDescriptionProvider
	{
		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600514F RID: 20815 RVA: 0x0015192C File Offset: 0x0014FB2C
		internal static ComNativeDescriptor Instance
		{
			get
			{
				if (ComNativeDescriptor.handler == null)
				{
					ComNativeDescriptor.handler = new ComNativeDescriptor();
				}
				return ComNativeDescriptor.handler;
			}
		}

		// Token: 0x06005150 RID: 20816 RVA: 0x00151944 File Offset: 0x0014FB44
		public static object GetNativePropertyValue(object component, string propertyName, ref bool succeeded)
		{
			return ComNativeDescriptor.Instance.GetPropertyValue(component, propertyName, ref succeeded);
		}

		// Token: 0x06005151 RID: 20817 RVA: 0x00151953 File Offset: 0x0014FB53
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return new ComNativeDescriptor.ComTypeDescriptor(this, instance);
		}

		// Token: 0x06005152 RID: 20818 RVA: 0x0015195C File Offset: 0x0014FB5C
		internal string GetClassName(object component)
		{
			string text = null;
			if (component is NativeMethods.IVsPerPropertyBrowsing)
			{
				int className = ((NativeMethods.IVsPerPropertyBrowsing)component).GetClassName(ref text);
				if (NativeMethods.Succeeded(className) && text != null)
				{
					return text;
				}
			}
			UnsafeNativeMethods.ITypeInfo typeInfo = Com2TypeInfoProcessor.FindTypeInfo(component, true);
			if (typeInfo == null)
			{
				return "";
			}
			if (typeInfo != null)
			{
				string text2 = null;
				try
				{
					typeInfo.GetDocumentation(-1, ref text, ref text2, null, null);
					while (text != null && text.Length > 0 && text[0] == '_')
					{
						text = text.Substring(1);
					}
					return text;
				}
				catch
				{
				}
			}
			return "";
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x001519F4 File Offset: 0x0014FBF4
		internal TypeConverter GetConverter(object component)
		{
			return TypeDescriptor.GetConverter(typeof(IComponent));
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x00151A05 File Offset: 0x0014FC05
		internal object GetEditor(object component, Type baseEditorType)
		{
			return TypeDescriptor.GetEditor(component.GetType(), baseEditorType);
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x00151A14 File Offset: 0x0014FC14
		internal string GetName(object component)
		{
			if (!(component is UnsafeNativeMethods.IDispatch))
			{
				return "";
			}
			int nameDispId = Com2TypeInfoProcessor.GetNameDispId((UnsafeNativeMethods.IDispatch)component);
			if (nameDispId != -1)
			{
				bool flag = false;
				object propertyValue = this.GetPropertyValue(component, nameDispId, ref flag);
				if (flag && propertyValue != null)
				{
					return propertyValue.ToString();
				}
			}
			return "";
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x00151A60 File Offset: 0x0014FC60
		internal object GetPropertyValue(object component, string propertyName, ref bool succeeded)
		{
			if (!(component is UnsafeNativeMethods.IDispatch))
			{
				return null;
			}
			UnsafeNativeMethods.IDispatch dispatch = (UnsafeNativeMethods.IDispatch)component;
			string[] rgszNames = new string[]
			{
				propertyName
			};
			int[] array = new int[]
			{
				-1
			};
			Guid empty = Guid.Empty;
			try
			{
				int idsOfNames = dispatch.GetIDsOfNames(ref empty, rgszNames, 1, SafeNativeMethods.GetThreadLCID(), array);
				if (array[0] == -1 || NativeMethods.Failed(idsOfNames))
				{
					return null;
				}
			}
			catch
			{
				return null;
			}
			return this.GetPropertyValue(component, array[0], ref succeeded);
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x00151AE8 File Offset: 0x0014FCE8
		internal object GetPropertyValue(object component, int dispid, ref bool succeeded)
		{
			if (!(component is UnsafeNativeMethods.IDispatch))
			{
				return null;
			}
			object[] array = new object[1];
			if (this.GetPropertyValue(component, dispid, array) == 0)
			{
				succeeded = true;
				return array[0];
			}
			succeeded = false;
			return null;
		}

		// Token: 0x06005158 RID: 20824 RVA: 0x00151B1C File Offset: 0x0014FD1C
		internal int GetPropertyValue(object component, int dispid, object[] retval)
		{
			if (!(component is UnsafeNativeMethods.IDispatch))
			{
				return -2147467262;
			}
			UnsafeNativeMethods.IDispatch dispatch = (UnsafeNativeMethods.IDispatch)component;
			try
			{
				Guid empty = Guid.Empty;
				NativeMethods.tagEXCEPINFO tagEXCEPINFO = new NativeMethods.tagEXCEPINFO();
				int num;
				try
				{
					num = dispatch.Invoke(dispid, ref empty, SafeNativeMethods.GetThreadLCID(), 2, new NativeMethods.tagDISPPARAMS(), retval, tagEXCEPINFO, null);
					if (num == -2147352567)
					{
						num = tagEXCEPINFO.scode;
					}
				}
				catch (ExternalException ex)
				{
					num = ex.ErrorCode;
				}
				return num;
			}
			catch
			{
			}
			return -2147467259;
		}

		// Token: 0x06005159 RID: 20825 RVA: 0x00151BAC File Offset: 0x0014FDAC
		internal bool IsNameDispId(object obj, int dispid)
		{
			return obj != null && obj.GetType().IsCOMObject && dispid == Com2TypeInfoProcessor.GetNameDispId((UnsafeNativeMethods.IDispatch)obj);
		}

		// Token: 0x0600515A RID: 20826 RVA: 0x00151BD0 File Offset: 0x0014FDD0
		private void CheckClear(object component)
		{
			int num = this.clearCount + 1;
			this.clearCount = num;
			if (num % 25 == 0)
			{
				WeakHashtable obj = this.nativeProps;
				lock (obj)
				{
					this.clearCount = 0;
					List<object> list = null;
					foreach (object obj2 in this.nativeProps)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
						Com2Properties com2Properties = dictionaryEntry.Value as Com2Properties;
						if (com2Properties != null && com2Properties.TooOld)
						{
							if (list == null)
							{
								list = new List<object>(3);
							}
							list.Add(dictionaryEntry.Key);
						}
					}
					if (list != null)
					{
						for (int i = list.Count - 1; i >= 0; i--)
						{
							object key = list[i];
							Com2Properties com2Properties = this.nativeProps[key] as Com2Properties;
							if (com2Properties != null)
							{
								com2Properties.Disposed -= this.OnPropsInfoDisposed;
								com2Properties.Dispose();
								this.nativeProps.Remove(key);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600515B RID: 20827 RVA: 0x00151D0C File Offset: 0x0014FF0C
		private Com2Properties GetPropsInfo(object component)
		{
			this.CheckClear(component);
			Com2Properties com2Properties = (Com2Properties)this.nativeProps[component];
			if (com2Properties == null || !com2Properties.CheckValid())
			{
				com2Properties = Com2TypeInfoProcessor.GetProperties(component);
				if (com2Properties != null)
				{
					com2Properties.Disposed += this.OnPropsInfoDisposed;
					this.nativeProps.SetWeak(component, com2Properties);
					com2Properties.AddExtendedBrowsingHandlers(this.extendedBrowsingHandlers);
				}
			}
			return com2Properties;
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x00151D74 File Offset: 0x0014FF74
		internal AttributeCollection GetAttributes(object component)
		{
			ArrayList arrayList = new ArrayList();
			if (component is NativeMethods.IManagedPerPropertyBrowsing)
			{
				object[] componentAttributes = Com2IManagedPerPropertyBrowsingHandler.GetComponentAttributes((NativeMethods.IManagedPerPropertyBrowsing)component, -1);
				for (int i = 0; i < componentAttributes.Length; i++)
				{
					arrayList.Add(componentAttributes[i]);
				}
			}
			if (Com2ComponentEditor.NeedsComponentEditor(component))
			{
				EditorAttribute value = new EditorAttribute(typeof(Com2ComponentEditor), typeof(ComponentEditor));
				arrayList.Add(value);
			}
			if (arrayList == null || arrayList.Count == 0)
			{
				return this.staticAttrs;
			}
			Attribute[] array = new Attribute[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return new AttributeCollection(array);
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x00151E10 File Offset: 0x00150010
		internal PropertyDescriptor GetDefaultProperty(object component)
		{
			this.CheckClear(component);
			Com2Properties propsInfo = this.GetPropsInfo(component);
			if (propsInfo != null)
			{
				return propsInfo.DefaultProperty;
			}
			return null;
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x00151E37 File Offset: 0x00150037
		internal EventDescriptorCollection GetEvents(object component)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600515F RID: 20831 RVA: 0x00151E37 File Offset: 0x00150037
		internal EventDescriptorCollection GetEvents(object component, Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06005160 RID: 20832 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal EventDescriptor GetDefaultEvent(object component)
		{
			return null;
		}

		// Token: 0x06005161 RID: 20833 RVA: 0x00151E40 File Offset: 0x00150040
		internal PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes)
		{
			Com2Properties propsInfo = this.GetPropsInfo(component);
			if (propsInfo == null)
			{
				return PropertyDescriptorCollection.Empty;
			}
			PropertyDescriptorCollection result;
			try
			{
				propsInfo.AlwaysValid = true;
				PropertyDescriptor[] properties = propsInfo.Properties;
				result = new PropertyDescriptorCollection(properties);
			}
			finally
			{
				propsInfo.AlwaysValid = false;
			}
			return result;
		}

		// Token: 0x06005162 RID: 20834 RVA: 0x00151E90 File Offset: 0x00150090
		private void OnPropsInfoDisposed(object sender, EventArgs e)
		{
			Com2Properties com2Properties = sender as Com2Properties;
			if (com2Properties != null)
			{
				com2Properties.Disposed -= this.OnPropsInfoDisposed;
				WeakHashtable obj = this.nativeProps;
				lock (obj)
				{
					object obj2 = com2Properties.TargetObject;
					if (obj2 == null && this.nativeProps.ContainsValue(com2Properties))
					{
						foreach (object obj3 in this.nativeProps)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj3;
							if (dictionaryEntry.Value == com2Properties)
							{
								obj2 = dictionaryEntry.Key;
								break;
							}
						}
						if (obj2 == null)
						{
							return;
						}
					}
					this.nativeProps.Remove(obj2);
				}
			}
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x00151F70 File Offset: 0x00150170
		internal static void ResolveVariantTypeConverterAndTypeEditor(object propertyValue, ref TypeConverter currentConverter, Type editorType, ref object currentEditor)
		{
			if (propertyValue != null && propertyValue != null && !Convert.IsDBNull(propertyValue))
			{
				Type type = propertyValue.GetType();
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				if (converter != null && converter.GetType() != typeof(TypeConverter))
				{
					currentConverter = converter;
				}
				object editor = TypeDescriptor.GetEditor(type, editorType);
				if (editor != null)
				{
					currentEditor = editor;
				}
			}
		}

		// Token: 0x0400346B RID: 13419
		private static ComNativeDescriptor handler;

		// Token: 0x0400346C RID: 13420
		private AttributeCollection staticAttrs = new AttributeCollection(new Attribute[]
		{
			BrowsableAttribute.Yes,
			DesignTimeVisibleAttribute.No
		});

		// Token: 0x0400346D RID: 13421
		private WeakHashtable nativeProps = new WeakHashtable();

		// Token: 0x0400346E RID: 13422
		private Hashtable extendedBrowsingHandlers = new Hashtable();

		// Token: 0x0400346F RID: 13423
		private int clearCount;

		// Token: 0x04003470 RID: 13424
		private const int CLEAR_INTERVAL = 25;

		// Token: 0x02000845 RID: 2117
		private sealed class ComTypeDescriptor : ICustomTypeDescriptor
		{
			// Token: 0x06006F95 RID: 28565 RVA: 0x00199554 File Offset: 0x00197754
			internal ComTypeDescriptor(ComNativeDescriptor handler, object instance)
			{
				this._handler = handler;
				this._instance = instance;
			}

			// Token: 0x06006F96 RID: 28566 RVA: 0x0019956A File Offset: 0x0019776A
			AttributeCollection ICustomTypeDescriptor.GetAttributes()
			{
				return this._handler.GetAttributes(this._instance);
			}

			// Token: 0x06006F97 RID: 28567 RVA: 0x0019957D File Offset: 0x0019777D
			string ICustomTypeDescriptor.GetClassName()
			{
				return this._handler.GetClassName(this._instance);
			}

			// Token: 0x06006F98 RID: 28568 RVA: 0x00199590 File Offset: 0x00197790
			string ICustomTypeDescriptor.GetComponentName()
			{
				return this._handler.GetName(this._instance);
			}

			// Token: 0x06006F99 RID: 28569 RVA: 0x001995A3 File Offset: 0x001977A3
			TypeConverter ICustomTypeDescriptor.GetConverter()
			{
				return this._handler.GetConverter(this._instance);
			}

			// Token: 0x06006F9A RID: 28570 RVA: 0x001995B6 File Offset: 0x001977B6
			EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
			{
				return this._handler.GetDefaultEvent(this._instance);
			}

			// Token: 0x06006F9B RID: 28571 RVA: 0x001995C9 File Offset: 0x001977C9
			PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
			{
				return this._handler.GetDefaultProperty(this._instance);
			}

			// Token: 0x06006F9C RID: 28572 RVA: 0x001995DC File Offset: 0x001977DC
			object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
			{
				return this._handler.GetEditor(this._instance, editorBaseType);
			}

			// Token: 0x06006F9D RID: 28573 RVA: 0x001995F0 File Offset: 0x001977F0
			EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
			{
				return this._handler.GetEvents(this._instance);
			}

			// Token: 0x06006F9E RID: 28574 RVA: 0x00199603 File Offset: 0x00197803
			EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
			{
				return this._handler.GetEvents(this._instance, attributes);
			}

			// Token: 0x06006F9F RID: 28575 RVA: 0x00199617 File Offset: 0x00197817
			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
			{
				return this._handler.GetProperties(this._instance, null);
			}

			// Token: 0x06006FA0 RID: 28576 RVA: 0x0019962B File Offset: 0x0019782B
			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
			{
				return this._handler.GetProperties(this._instance, attributes);
			}

			// Token: 0x06006FA1 RID: 28577 RVA: 0x0019963F File Offset: 0x0019783F
			object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
			{
				return this._instance;
			}

			// Token: 0x040042E3 RID: 17123
			private ComNativeDescriptor _handler;

			// Token: 0x040042E4 RID: 17124
			private object _instance;
		}
	}
}
