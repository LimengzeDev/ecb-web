using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	// Token: 0x0200058E RID: 1422
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class MemberDescriptor
	{
		// Token: 0x060034D1 RID: 13521 RVA: 0x000E6374 File Offset: 0x000E4574
		protected MemberDescriptor(string name) : this(name, null)
		{
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000E6380 File Offset: 0x000E4580
		protected MemberDescriptor(string name, Attribute[] attributes)
		{
			this.lockCookie = new object();
			base..ctor();
			try
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidMemberName"));
				}
				this.name = name;
				this.displayName = name;
				this.nameHash = name.GetHashCode();
				if (attributes != null)
				{
					this.attributes = attributes;
					this.attributesFiltered = false;
				}
				this.originalAttributes = this.attributes;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000E6408 File Offset: 0x000E4608
		protected MemberDescriptor(MemberDescriptor descr)
		{
			this.lockCookie = new object();
			base..ctor();
			this.name = descr.Name;
			this.displayName = this.name;
			this.nameHash = this.name.GetHashCode();
			this.attributes = new Attribute[descr.Attributes.Count];
			descr.Attributes.CopyTo(this.attributes, 0);
			this.attributesFiltered = true;
			this.originalAttributes = this.attributes;
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000E648C File Offset: 0x000E468C
		protected MemberDescriptor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes)
		{
			this.lockCookie = new object();
			base..ctor();
			this.name = oldMemberDescriptor.Name;
			this.displayName = oldMemberDescriptor.DisplayName;
			this.nameHash = this.name.GetHashCode();
			ArrayList arrayList = new ArrayList();
			if (oldMemberDescriptor.Attributes.Count != 0)
			{
				foreach (object value in oldMemberDescriptor.Attributes)
				{
					arrayList.Add(value);
				}
			}
			if (newAttributes != null)
			{
				foreach (Attribute value2 in newAttributes)
				{
					arrayList.Add(value2);
				}
			}
			this.attributes = new Attribute[arrayList.Count];
			arrayList.CopyTo(this.attributes, 0);
			this.attributesFiltered = false;
			this.originalAttributes = this.attributes;
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x060034D5 RID: 13525 RVA: 0x000E6588 File Offset: 0x000E4788
		// (set) Token: 0x060034D6 RID: 13526 RVA: 0x000E659C File Offset: 0x000E479C
		protected virtual Attribute[] AttributeArray
		{
			get
			{
				this.CheckAttributesValid();
				this.FilterAttributesIfNeeded();
				return this.attributes;
			}
			set
			{
				object obj = this.lockCookie;
				lock (obj)
				{
					this.attributes = value;
					this.originalAttributes = value;
					this.attributesFiltered = false;
					this.attributeCollection = null;
				}
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x060034D7 RID: 13527 RVA: 0x000E65F4 File Offset: 0x000E47F4
		public virtual AttributeCollection Attributes
		{
			get
			{
				this.CheckAttributesValid();
				AttributeCollection attributeCollection = this.attributeCollection;
				if (attributeCollection == null)
				{
					object obj = this.lockCookie;
					lock (obj)
					{
						attributeCollection = this.CreateAttributeCollection();
						this.attributeCollection = attributeCollection;
					}
				}
				return attributeCollection;
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x060034D8 RID: 13528 RVA: 0x000E6650 File Offset: 0x000E4850
		public virtual string Category
		{
			get
			{
				if (this.category == null)
				{
					this.category = ((CategoryAttribute)this.Attributes[typeof(CategoryAttribute)]).Category;
				}
				return this.category;
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x060034D9 RID: 13529 RVA: 0x000E6685 File Offset: 0x000E4885
		public virtual string Description
		{
			get
			{
				if (this.description == null)
				{
					this.description = ((DescriptionAttribute)this.Attributes[typeof(DescriptionAttribute)]).Description;
				}
				return this.description;
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x060034DA RID: 13530 RVA: 0x000E66BA File Offset: 0x000E48BA
		public virtual bool IsBrowsable
		{
			get
			{
				return ((BrowsableAttribute)this.Attributes[typeof(BrowsableAttribute)]).Browsable;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x060034DB RID: 13531 RVA: 0x000E66DB File Offset: 0x000E48DB
		public virtual string Name
		{
			get
			{
				if (this.name == null)
				{
					return "";
				}
				return this.name;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x000E66F1 File Offset: 0x000E48F1
		protected virtual int NameHashCode
		{
			get
			{
				return this.nameHash;
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x000E66F9 File Offset: 0x000E48F9
		public virtual bool DesignTimeOnly
		{
			get
			{
				return DesignOnlyAttribute.Yes.Equals(this.Attributes[typeof(DesignOnlyAttribute)]);
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x000E671C File Offset: 0x000E491C
		public virtual string DisplayName
		{
			get
			{
				DisplayNameAttribute displayNameAttribute = this.Attributes[typeof(DisplayNameAttribute)] as DisplayNameAttribute;
				if (displayNameAttribute == null || displayNameAttribute.IsDefaultAttribute())
				{
					return this.displayName;
				}
				return displayNameAttribute.DisplayName;
			}
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x000E675C File Offset: 0x000E495C
		private void CheckAttributesValid()
		{
			if (this.attributesFiltered && this.metadataVersion != TypeDescriptor.MetadataVersion)
			{
				this.attributesFilled = false;
				this.attributesFiltered = false;
				this.attributeCollection = null;
			}
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x000E6788 File Offset: 0x000E4988
		protected virtual AttributeCollection CreateAttributeCollection()
		{
			return new AttributeCollection(this.AttributeArray);
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x000E6798 File Offset: 0x000E4998
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (obj.GetType() != base.GetType())
			{
				return false;
			}
			MemberDescriptor memberDescriptor = (MemberDescriptor)obj;
			this.FilterAttributesIfNeeded();
			memberDescriptor.FilterAttributesIfNeeded();
			if (memberDescriptor.nameHash != this.nameHash)
			{
				return false;
			}
			if (memberDescriptor.category == null != (this.category == null) || (this.category != null && !memberDescriptor.category.Equals(this.category)))
			{
				return false;
			}
			if (!LocalAppContextSwitches.MemberDescriptorEqualsReturnsFalseIfEquivalent)
			{
				if (memberDescriptor.description == null != (this.description == null) || (this.description != null && !memberDescriptor.description.Equals(this.description)))
				{
					return false;
				}
			}
			else if (memberDescriptor.description == null != (this.description == null) || (this.description != null && !memberDescriptor.category.Equals(this.description)))
			{
				return false;
			}
			if (memberDescriptor.attributes == null != (this.attributes == null))
			{
				return false;
			}
			bool result = true;
			if (this.attributes != null)
			{
				if (this.attributes.Length != memberDescriptor.attributes.Length)
				{
					return false;
				}
				for (int i = 0; i < this.attributes.Length; i++)
				{
					if (!this.attributes[i].Equals(memberDescriptor.attributes[i]))
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x000E68E8 File Offset: 0x000E4AE8
		protected virtual void FillAttributes(IList attributeList)
		{
			if (this.originalAttributes != null)
			{
				foreach (Attribute value in this.originalAttributes)
				{
					attributeList.Add(value);
				}
			}
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x000E6920 File Offset: 0x000E4B20
		private void FilterAttributesIfNeeded()
		{
			if (!this.attributesFiltered)
			{
				IList list;
				if (!this.attributesFilled)
				{
					list = new ArrayList();
					try
					{
						this.FillAttributes(list);
						goto IL_34;
					}
					catch (ThreadAbortException)
					{
						throw;
					}
					catch (Exception ex)
					{
						goto IL_34;
					}
				}
				list = new ArrayList(this.attributes);
				IL_34:
				Hashtable hashtable = new Hashtable(list.Count);
				foreach (object obj in list)
				{
					Attribute attribute = (Attribute)obj;
					hashtable[attribute.TypeId] = attribute;
				}
				Attribute[] array = new Attribute[hashtable.Values.Count];
				hashtable.Values.CopyTo(array, 0);
				object obj2 = this.lockCookie;
				lock (obj2)
				{
					this.attributes = array;
					this.attributesFiltered = true;
					this.attributesFilled = true;
					this.metadataVersion = TypeDescriptor.MetadataVersion;
				}
			}
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x000E6A48 File Offset: 0x000E4C48
		protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType)
		{
			return MemberDescriptor.FindMethod(componentClass, name, args, returnType, true);
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x000E6A54 File Offset: 0x000E4C54
		protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly)
		{
			MethodInfo methodInfo;
			if (publicOnly)
			{
				methodInfo = componentClass.GetMethod(name, args);
			}
			else
			{
				methodInfo = componentClass.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, args, null);
			}
			if (methodInfo != null && !methodInfo.ReturnType.IsEquivalentTo(returnType))
			{
				methodInfo = null;
			}
			return methodInfo;
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x000E6A99 File Offset: 0x000E4C99
		public override int GetHashCode()
		{
			return this.nameHash;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x000E6AA1 File Offset: 0x000E4CA1
		protected virtual object GetInvocationTarget(Type type, object instance)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return TypeDescriptor.GetAssociation(type, instance);
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x000E6ACC File Offset: 0x000E4CCC
		protected static ISite GetSite(object component)
		{
			if (!(component is IComponent))
			{
				return null;
			}
			return ((IComponent)component).Site;
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x000E6AE3 File Offset: 0x000E4CE3
		[Obsolete("This method has been deprecated. Use GetInvocationTarget instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		protected static object GetInvokee(Type componentClass, object component)
		{
			if (componentClass == null)
			{
				throw new ArgumentNullException("componentClass");
			}
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return TypeDescriptor.GetAssociation(componentClass, component);
		}

		// Token: 0x04002A04 RID: 10756
		private string name;

		// Token: 0x04002A05 RID: 10757
		private string displayName;

		// Token: 0x04002A06 RID: 10758
		private int nameHash;

		// Token: 0x04002A07 RID: 10759
		private AttributeCollection attributeCollection;

		// Token: 0x04002A08 RID: 10760
		private Attribute[] attributes;

		// Token: 0x04002A09 RID: 10761
		private Attribute[] originalAttributes;

		// Token: 0x04002A0A RID: 10762
		private bool attributesFiltered;

		// Token: 0x04002A0B RID: 10763
		private bool attributesFilled;

		// Token: 0x04002A0C RID: 10764
		private int metadataVersion;

		// Token: 0x04002A0D RID: 10765
		private string category;

		// Token: 0x04002A0E RID: 10766
		private string description;

		// Token: 0x04002A0F RID: 10767
		private object lockCookie;
	}
}
