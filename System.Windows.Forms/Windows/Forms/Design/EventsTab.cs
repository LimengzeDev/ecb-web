using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000498 RID: 1176
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class EventsTab : PropertyTab
	{
		// Token: 0x06005006 RID: 20486 RVA: 0x0014C54C File Offset: 0x0014A74C
		public EventsTab(IServiceProvider sp)
		{
			this.sp = sp;
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06005007 RID: 20487 RVA: 0x0014C55B File Offset: 0x0014A75B
		public override string TabName
		{
			get
			{
				return SR.GetString("PBRSToolTipEvents");
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06005008 RID: 20488 RVA: 0x0014C567 File Offset: 0x0014A767
		public override string HelpKeyword
		{
			get
			{
				return "Events";
			}
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x0014C56E File Offset: 0x0014A76E
		public override bool CanExtend(object extendee)
		{
			return !Marshal.IsComObject(extendee);
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x0014C579 File Offset: 0x0014A779
		private void OnActiveDesignerChanged(object sender, ActiveDesignerEventArgs adevent)
		{
			this.currentHost = adevent.NewDesigner;
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x0014C588 File Offset: 0x0014A788
		public override PropertyDescriptor GetDefaultProperty(object obj)
		{
			IEventBindingService eventPropertyService = this.GetEventPropertyService(obj, null);
			if (eventPropertyService == null)
			{
				return null;
			}
			EventDescriptor defaultEvent = TypeDescriptor.GetDefaultEvent(obj);
			if (defaultEvent != null)
			{
				return eventPropertyService.GetEventProperty(defaultEvent);
			}
			return null;
		}

		// Token: 0x0600500C RID: 20492 RVA: 0x0014C5B8 File Offset: 0x0014A7B8
		private IEventBindingService GetEventPropertyService(object obj, ITypeDescriptorContext context)
		{
			IEventBindingService eventBindingService = null;
			if (!this.sunkEvent)
			{
				IDesignerEventService designerEventService = (IDesignerEventService)this.sp.GetService(typeof(IDesignerEventService));
				if (designerEventService != null)
				{
					designerEventService.ActiveDesignerChanged += this.OnActiveDesignerChanged;
				}
				this.sunkEvent = true;
			}
			if (eventBindingService == null && this.currentHost != null)
			{
				eventBindingService = (IEventBindingService)this.currentHost.GetService(typeof(IEventBindingService));
			}
			if (eventBindingService == null && obj is IComponent)
			{
				ISite site = ((IComponent)obj).Site;
				if (site != null)
				{
					eventBindingService = (IEventBindingService)site.GetService(typeof(IEventBindingService));
				}
			}
			if (eventBindingService == null && context != null)
			{
				eventBindingService = (IEventBindingService)context.GetService(typeof(IEventBindingService));
			}
			return eventBindingService;
		}

		// Token: 0x0600500D RID: 20493 RVA: 0x00142B8B File Offset: 0x00140D8B
		public override PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes)
		{
			return this.GetProperties(null, component, attributes);
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x0014C67C File Offset: 0x0014A87C
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object component, Attribute[] attributes)
		{
			IEventBindingService eventPropertyService = this.GetEventPropertyService(component, context);
			if (eventPropertyService == null)
			{
				return new PropertyDescriptorCollection(null);
			}
			EventDescriptorCollection events = TypeDescriptor.GetEvents(component, attributes);
			PropertyDescriptorCollection propertyDescriptorCollection = eventPropertyService.GetEventProperties(events);
			Attribute[] array = new Attribute[attributes.Length + 1];
			Array.Copy(attributes, 0, array, 0, attributes.Length);
			array[attributes.Length] = DesignerSerializationVisibilityAttribute.Content;
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(component, array);
			if (properties.Count > 0)
			{
				ArrayList arrayList = null;
				for (int i = 0; i < properties.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = properties[i];
					TypeConverter converter = propertyDescriptor.Converter;
					if (converter.GetPropertiesSupported())
					{
						object value = propertyDescriptor.GetValue(component);
						EventDescriptorCollection events2 = TypeDescriptor.GetEvents(value, attributes);
						if (events2.Count > 0)
						{
							if (arrayList == null)
							{
								arrayList = new ArrayList();
							}
							propertyDescriptor = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[]
							{
								MergablePropertyAttribute.No
							});
							arrayList.Add(propertyDescriptor);
						}
					}
				}
				if (arrayList != null)
				{
					PropertyDescriptor[] array2 = new PropertyDescriptor[arrayList.Count];
					arrayList.CopyTo(array2, 0);
					PropertyDescriptor[] array3 = new PropertyDescriptor[propertyDescriptorCollection.Count + array2.Length];
					propertyDescriptorCollection.CopyTo(array3, 0);
					Array.Copy(array2, 0, array3, propertyDescriptorCollection.Count, array2.Length);
					propertyDescriptorCollection = new PropertyDescriptorCollection(array3);
				}
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x040033FB RID: 13307
		private IServiceProvider sp;

		// Token: 0x040033FC RID: 13308
		private IDesignerHost currentHost;

		// Token: 0x040033FD RID: 13309
		private bool sunkEvent;
	}
}
