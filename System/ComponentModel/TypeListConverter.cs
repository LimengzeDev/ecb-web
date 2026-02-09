using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B5 RID: 1461
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class TypeListConverter : TypeConverter
	{
		// Token: 0x060036D8 RID: 14040 RVA: 0x000EE9EB File Offset: 0x000ECBEB
		protected TypeListConverter(Type[] types)
		{
			this.types = types;
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000EE9FA File Offset: 0x000ECBFA
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x000EEA18 File Offset: 0x000ECC18
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x000EEA38 File Offset: 0x000ECC38
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				foreach (Type type in this.types)
				{
					if (value.Equals(type.FullName))
					{
						return type;
					}
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000EEA80 File Offset: 0x000ECC80
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				if (destinationType == typeof(InstanceDescriptor) && value is Type)
				{
					MethodInfo method = typeof(Type).GetMethod("GetType", new Type[]
					{
						typeof(string)
					});
					if (method != null)
					{
						return new InstanceDescriptor(method, new object[]
						{
							((Type)value).AssemblyQualifiedName
						});
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (value == null)
			{
				return SR.GetString("toStringNone");
			}
			return ((Type)value).FullName;
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000EEB44 File Offset: 0x000ECD44
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				object[] destinationArray;
				if (this.types != null)
				{
					destinationArray = new object[this.types.Length];
					Array.Copy(this.types, destinationArray, this.types.Length);
				}
				else
				{
					destinationArray = null;
				}
				this.values = new TypeConverter.StandardValuesCollection(destinationArray);
			}
			return this.values;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000EEB99 File Offset: 0x000ECD99
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000EEB9C File Offset: 0x000ECD9C
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04002A9A RID: 10906
		private Type[] types;

		// Token: 0x04002A9B RID: 10907
		private TypeConverter.StandardValuesCollection values;
	}
}
