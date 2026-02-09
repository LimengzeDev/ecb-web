using System;
using System.Collections;
using System.Collections.Generic;
using System.Design;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Microsoft.Internal.Performance;

namespace System.ComponentModel.Design
{
	// Token: 0x020001CB RID: 459
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class EventBindingService : IEventBindingService
	{
		// Token: 0x06001116 RID: 4374 RVA: 0x0005ED13 File Offset: 0x0005CF13
		protected EventBindingService(IServiceProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			this._provider = provider;
		}

		// Token: 0x06001117 RID: 4375
		protected abstract string CreateUniqueMethodName(IComponent component, EventDescriptor e);

		// Token: 0x06001118 RID: 4376 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void FreeMethod(IComponent component, EventDescriptor e, string methodName)
		{
		}

		// Token: 0x06001119 RID: 4377
		protected abstract ICollection GetCompatibleMethods(EventDescriptor e);

		// Token: 0x0600111A RID: 4378 RVA: 0x0005ED30 File Offset: 0x0005CF30
		protected object GetService(Type serviceType)
		{
			if (this._provider != null)
			{
				return this._provider.GetService(serviceType);
			}
			return null;
		}

		// Token: 0x0600111B RID: 4379
		protected abstract bool ShowCode();

		// Token: 0x0600111C RID: 4380
		protected abstract bool ShowCode(int lineNumber);

		// Token: 0x0600111D RID: 4381
		protected abstract bool ShowCode(IComponent component, EventDescriptor e, string methodName);

		// Token: 0x0600111E RID: 4382 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void UseMethod(IComponent component, EventDescriptor e, string methodName)
		{
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void ValidateMethodName(string methodName)
		{
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0005ED48 File Offset: 0x0005CF48
		string IEventBindingService.CreateUniqueMethodName(IComponent component, EventDescriptor e)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			return this.CreateUniqueMethodName(component, e);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0005ED6E File Offset: 0x0005CF6E
		ICollection IEventBindingService.GetCompatibleMethods(EventDescriptor e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			return this.GetCompatibleMethods(e);
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0005ED85 File Offset: 0x0005CF85
		EventDescriptor IEventBindingService.GetEvent(PropertyDescriptor property)
		{
			if (property is EventBindingService.EventPropertyDescriptor)
			{
				return ((EventBindingService.EventPropertyDescriptor)property).Event;
			}
			return null;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0005ED9C File Offset: 0x0005CF9C
		private bool HasGenericArgument(EventDescriptor ed)
		{
			if (ed == null || ed.ComponentType == null)
			{
				return false;
			}
			EventInfo @event = ed.ComponentType.GetEvent(ed.Name);
			if (@event == null || !@event.EventHandlerType.IsGenericType)
			{
				return false;
			}
			Type[] genericArguments = @event.EventHandlerType.GetGenericArguments();
			if (genericArguments != null && genericArguments.Length != 0)
			{
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (genericArguments[i].IsGenericType)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0005EE14 File Offset: 0x0005D014
		PropertyDescriptorCollection IEventBindingService.GetEventProperties(EventDescriptorCollection events)
		{
			if (events == null)
			{
				throw new ArgumentNullException("events");
			}
			List<PropertyDescriptor> list = new List<PropertyDescriptor>(events.Count);
			for (int i = 0; i < events.Count; i++)
			{
				if (!this.HasGenericArgument(events[i]))
				{
					PropertyDescriptor item = new EventBindingService.EventPropertyDescriptor(events[i], this);
					list.Add(item);
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0005EE7C File Offset: 0x0005D07C
		PropertyDescriptor IEventBindingService.GetEventProperty(EventDescriptor e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			return new EventBindingService.EventPropertyDescriptor(e, this);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0005EEA0 File Offset: 0x0005D0A0
		bool IEventBindingService.ShowCode()
		{
			return this.ShowCode();
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0005EEA8 File Offset: 0x0005D0A8
		bool IEventBindingService.ShowCode(int lineNumber)
		{
			return this.ShowCode(lineNumber);
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0005EEB4 File Offset: 0x0005D0B4
		bool IEventBindingService.ShowCode(IComponent component, EventDescriptor e)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			PropertyDescriptor eventProperty = ((IEventBindingService)this).GetEventProperty(e);
			string text = (string)eventProperty.GetValue(component);
			if (text == null)
			{
				return false;
			}
			this.showCodeComponent = component;
			this.showCodeEventDescriptor = e;
			this.showCodeMethodName = text;
			Application.Idle += this.ShowCodeIdle;
			return true;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0005EF20 File Offset: 0x0005D120
		private void ShowCodeIdle(object sender, EventArgs e)
		{
			Application.Idle -= this.ShowCodeIdle;
			try
			{
				this.ShowCode(this.showCodeComponent, this.showCodeEventDescriptor, this.showCodeMethodName);
			}
			finally
			{
				this.showCodeComponent = null;
				this.showCodeEventDescriptor = null;
				this.showCodeMethodName = null;
				EventBindingService.codemarkers.CodeMarker(7505);
			}
		}

		// Token: 0x040009AB RID: 2475
		private IServiceProvider _provider;

		// Token: 0x040009AC RID: 2476
		private IComponent showCodeComponent;

		// Token: 0x040009AD RID: 2477
		private EventDescriptor showCodeEventDescriptor;

		// Token: 0x040009AE RID: 2478
		private string showCodeMethodName;

		// Token: 0x040009AF RID: 2479
		private static CodeMarkers codemarkers = CodeMarkers.Instance;

		// Token: 0x0200049E RID: 1182
		private class EventPropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06002B7C RID: 11132 RVA: 0x00103AB7 File Offset: 0x00101CB7
			internal EventPropertyDescriptor(EventDescriptor eventDesc, EventBindingService eventSvc) : base(eventDesc, null)
			{
				this._eventDesc = eventDesc;
				this._eventSvc = eventSvc;
			}

			// Token: 0x06002B7D RID: 11133 RVA: 0x00103ACF File Offset: 0x00101CCF
			public override bool CanResetValue(object component)
			{
				return this.GetValue(component) != null;
			}

			// Token: 0x1700092A RID: 2346
			// (get) Token: 0x06002B7E RID: 11134 RVA: 0x00103ADB File Offset: 0x00101CDB
			public override Type ComponentType
			{
				get
				{
					return this._eventDesc.ComponentType;
				}
			}

			// Token: 0x1700092B RID: 2347
			// (get) Token: 0x06002B7F RID: 11135 RVA: 0x00103AE8 File Offset: 0x00101CE8
			public override TypeConverter Converter
			{
				get
				{
					if (this._converter == null)
					{
						this._converter = new EventBindingService.EventPropertyDescriptor.EventConverter(this._eventDesc);
					}
					return this._converter;
				}
			}

			// Token: 0x1700092C RID: 2348
			// (get) Token: 0x06002B80 RID: 11136 RVA: 0x00103B09 File Offset: 0x00101D09
			internal EventDescriptor Event
			{
				get
				{
					return this._eventDesc;
				}
			}

			// Token: 0x1700092D RID: 2349
			// (get) Token: 0x06002B81 RID: 11137 RVA: 0x00103B11 File Offset: 0x00101D11
			public override bool IsReadOnly
			{
				get
				{
					return this.Attributes[typeof(ReadOnlyAttribute)].Equals(ReadOnlyAttribute.Yes);
				}
			}

			// Token: 0x1700092E RID: 2350
			// (get) Token: 0x06002B82 RID: 11138 RVA: 0x00103B32 File Offset: 0x00101D32
			public override Type PropertyType
			{
				get
				{
					return this._eventDesc.EventType;
				}
			}

			// Token: 0x06002B83 RID: 11139 RVA: 0x00103B40 File Offset: 0x00101D40
			public override object GetValue(object component)
			{
				if (component == null)
				{
					throw new ArgumentNullException("component");
				}
				ISite site = null;
				if (component is IComponent)
				{
					site = ((IComponent)component).Site;
				}
				if (site == null)
				{
					IReferenceService referenceService = this._eventSvc._provider.GetService(typeof(IReferenceService)) as IReferenceService;
					if (referenceService != null)
					{
						IComponent component2 = referenceService.GetComponent(component);
						if (component2 != null)
						{
							site = component2.Site;
						}
					}
				}
				if (site == null)
				{
					return null;
				}
				IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
				if (dictionaryService == null)
				{
					return null;
				}
				return (string)dictionaryService.GetValue(new EventBindingService.EventPropertyDescriptor.ReferenceEventClosure(component, this));
			}

			// Token: 0x06002B84 RID: 11140 RVA: 0x00103BDB File Offset: 0x00101DDB
			public override void ResetValue(object component)
			{
				this.SetValue(component, null);
			}

			// Token: 0x06002B85 RID: 11141 RVA: 0x00103BE8 File Offset: 0x00101DE8
			public override void SetValue(object component, object value)
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(SR.GetString("EventBindingServiceEventReadOnly", new object[]
					{
						this.Name
					}))
					{
						HelpLink = "EventBindingServiceEventReadOnly"
					};
				}
				if (value != null && !(value is string))
				{
					throw new ArgumentException(SR.GetString("EventBindingServiceBadArgType", new object[]
					{
						this.Name,
						typeof(string).Name
					}))
					{
						HelpLink = "EventBindingServiceBadArgType"
					};
				}
				string text = (string)value;
				if (text != null && text.Length == 0)
				{
					text = null;
				}
				ISite site = null;
				if (component is IComponent)
				{
					site = ((IComponent)component).Site;
				}
				if (site == null)
				{
					IReferenceService referenceService = this._eventSvc._provider.GetService(typeof(IReferenceService)) as IReferenceService;
					if (referenceService != null)
					{
						IComponent component2 = referenceService.GetComponent(component);
						if (component2 != null)
						{
							site = component2.Site;
						}
					}
				}
				if (site == null)
				{
					throw new InvalidOperationException(SR.GetString("EventBindingServiceNoSite"))
					{
						HelpLink = "EventBindingServiceNoSite"
					};
				}
				IDictionaryService dictionaryService = site.GetService(typeof(IDictionaryService)) as IDictionaryService;
				if (dictionaryService == null)
				{
					throw new InvalidOperationException(SR.GetString("EventBindingServiceMissingService", new object[]
					{
						typeof(IDictionaryService).Name
					}))
					{
						HelpLink = "EventBindingServiceMissingService"
					};
				}
				EventBindingService.EventPropertyDescriptor.ReferenceEventClosure key = new EventBindingService.EventPropertyDescriptor.ReferenceEventClosure(component, this);
				string text2 = (string)dictionaryService.GetValue(key);
				if (text2 == text)
				{
					return;
				}
				if (text2 != null && text != null && text2.Equals(text))
				{
					return;
				}
				if (text != null)
				{
					this._eventSvc.ValidateMethodName(text);
				}
				IDesignerHost designerHost = site.GetService(typeof(IDesignerHost)) as IDesignerHost;
				DesignerTransaction designerTransaction = null;
				if (designerHost != null)
				{
					designerTransaction = designerHost.CreateTransaction(SR.GetString("EventBindingServiceSetValue", new object[]
					{
						site.Name,
						text
					}));
				}
				try
				{
					IComponentChangeService componentChangeService = site.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
					if (componentChangeService != null)
					{
						try
						{
							componentChangeService.OnComponentChanging(component, this);
							componentChangeService.OnComponentChanging(component, this.Event);
						}
						catch (CheckoutException ex)
						{
							if (ex == CheckoutException.Canceled)
							{
								return;
							}
							throw;
						}
					}
					if (text != null)
					{
						this._eventSvc.UseMethod((IComponent)component, this._eventDesc, text);
					}
					if (text2 != null)
					{
						this._eventSvc.FreeMethod((IComponent)component, this._eventDesc, text2);
					}
					dictionaryService.SetValue(key, text);
					if (componentChangeService != null)
					{
						componentChangeService.OnComponentChanged(component, this.Event, null, null);
						componentChangeService.OnComponentChanged(component, this, text2, text);
					}
					this.OnValueChanged(component, EventArgs.Empty);
					if (designerTransaction != null)
					{
						designerTransaction.Commit();
					}
				}
				finally
				{
					if (designerTransaction != null)
					{
						((IDisposable)designerTransaction).Dispose();
					}
				}
			}

			// Token: 0x06002B86 RID: 11142 RVA: 0x00103EC0 File Offset: 0x001020C0
			public override bool ShouldSerializeValue(object component)
			{
				return this.CanResetValue(component);
			}

			// Token: 0x04001E2A RID: 7722
			private EventDescriptor _eventDesc;

			// Token: 0x04001E2B RID: 7723
			private EventBindingService _eventSvc;

			// Token: 0x04001E2C RID: 7724
			private TypeConverter _converter;

			// Token: 0x020005D9 RID: 1497
			private class EventConverter : TypeConverter
			{
				// Token: 0x06003463 RID: 13411 RVA: 0x0011CEA6 File Offset: 0x0011B0A6
				internal EventConverter(EventDescriptor evt)
				{
					this._evt = evt;
				}

				// Token: 0x06003464 RID: 13412 RVA: 0x0001060D File Offset: 0x0000E80D
				public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
				{
					return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
				}

				// Token: 0x06003465 RID: 13413 RVA: 0x00010640 File Offset: 0x0000E840
				public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
				{
					return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
				}

				// Token: 0x06003466 RID: 13414 RVA: 0x0011CEB5 File Offset: 0x0011B0B5
				public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
				{
					if (value == null)
					{
						return value;
					}
					if (!(value is string))
					{
						return base.ConvertFrom(context, culture, value);
					}
					if (((string)value).Length == 0)
					{
						return null;
					}
					return value;
				}

				// Token: 0x06003467 RID: 13415 RVA: 0x0011CEDE File Offset: 0x0011B0DE
				public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
				{
					if (!(destinationType == typeof(string)))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					if (value != null)
					{
						return value;
					}
					return string.Empty;
				}

				// Token: 0x06003468 RID: 13416 RVA: 0x0011CF0C File Offset: 0x0011B10C
				public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
				{
					string[] array = null;
					if (context != null)
					{
						IEventBindingService eventBindingService = (IEventBindingService)context.GetService(typeof(IEventBindingService));
						if (eventBindingService != null)
						{
							ICollection compatibleMethods = eventBindingService.GetCompatibleMethods(this._evt);
							array = new string[compatibleMethods.Count];
							int num = 0;
							foreach (object obj in compatibleMethods)
							{
								string text = (string)obj;
								array[num++] = text;
							}
						}
					}
					return new TypeConverter.StandardValuesCollection(array);
				}

				// Token: 0x06003469 RID: 13417 RVA: 0x00004443 File Offset: 0x00002643
				public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
				{
					return false;
				}

				// Token: 0x0600346A RID: 13418 RVA: 0x00003B0F File Offset: 0x00001D0F
				public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
				{
					return true;
				}

				// Token: 0x04002308 RID: 8968
				private EventDescriptor _evt;
			}

			// Token: 0x020005DA RID: 1498
			private class ReferenceEventClosure
			{
				// Token: 0x0600346B RID: 13419 RVA: 0x0011CFAC File Offset: 0x0011B1AC
				public ReferenceEventClosure(object reference, EventBindingService.EventPropertyDescriptor prop)
				{
					this.reference = reference;
					this.propertyDescriptor = prop;
				}

				// Token: 0x0600346C RID: 13420 RVA: 0x0011CFC2 File Offset: 0x0011B1C2
				public override int GetHashCode()
				{
					return this.reference.GetHashCode() * this.propertyDescriptor.GetHashCode();
				}

				// Token: 0x0600346D RID: 13421 RVA: 0x0011CFDC File Offset: 0x0011B1DC
				public override bool Equals(object otherClosure)
				{
					if (otherClosure is EventBindingService.EventPropertyDescriptor.ReferenceEventClosure)
					{
						EventBindingService.EventPropertyDescriptor.ReferenceEventClosure referenceEventClosure = (EventBindingService.EventPropertyDescriptor.ReferenceEventClosure)otherClosure;
						return referenceEventClosure.reference == this.reference && referenceEventClosure.propertyDescriptor.Equals(this.propertyDescriptor);
					}
					return false;
				}

				// Token: 0x04002309 RID: 8969
				private object reference;

				// Token: 0x0400230A RID: 8970
				private EventBindingService.EventPropertyDescriptor propertyDescriptor;
			}
		}
	}
}
