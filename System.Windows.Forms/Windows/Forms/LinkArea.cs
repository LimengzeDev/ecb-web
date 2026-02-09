using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x020002B0 RID: 688
	[TypeConverter(typeof(LinkArea.LinkAreaConverter))]
	[Serializable]
	public struct LinkArea
	{
		// Token: 0x060027DF RID: 10207 RVA: 0x000BA09D File Offset: 0x000B829D
		public LinkArea(int start, int length)
		{
			this.start = start;
			this.length = length;
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060027E0 RID: 10208 RVA: 0x000BA0AD File Offset: 0x000B82AD
		// (set) Token: 0x060027E1 RID: 10209 RVA: 0x000BA0B5 File Offset: 0x000B82B5
		public int Start
		{
			get
			{
				return this.start;
			}
			set
			{
				this.start = value;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x000BA0BE File Offset: 0x000B82BE
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x000BA0C6 File Offset: 0x000B82C6
		public int Length
		{
			get
			{
				return this.length;
			}
			set
			{
				this.length = value;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x000BA0CF File Offset: 0x000B82CF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsEmpty
		{
			get
			{
				return this.length == this.start && this.start == 0;
			}
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x000BA0EC File Offset: 0x000B82EC
		public override bool Equals(object o)
		{
			if (!(o is LinkArea))
			{
				return false;
			}
			LinkArea linkArea = (LinkArea)o;
			return this == linkArea;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000BA118 File Offset: 0x000B8318
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{Start=",
				this.Start.ToString(CultureInfo.CurrentCulture),
				", Length=",
				this.Length.ToString(CultureInfo.CurrentCulture),
				"}"
			});
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x000BA174 File Offset: 0x000B8374
		public static bool operator ==(LinkArea linkArea1, LinkArea linkArea2)
		{
			return linkArea1.start == linkArea2.start && linkArea1.length == linkArea2.length;
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000BA194 File Offset: 0x000B8394
		public static bool operator !=(LinkArea linkArea1, LinkArea linkArea2)
		{
			return !(linkArea1 == linkArea2);
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000BA1A0 File Offset: 0x000B83A0
		public override int GetHashCode()
		{
			return this.start << 4 | this.length;
		}

		// Token: 0x04001175 RID: 4469
		private int start;

		// Token: 0x04001176 RID: 4470
		private int length;

		// Token: 0x020005FD RID: 1533
		public class LinkAreaConverter : TypeConverter
		{
			// Token: 0x06005BF4 RID: 23540 RVA: 0x000BA1C8 File Offset: 0x000B83C8
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06005BF5 RID: 23541 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x06005BF6 RID: 23542 RVA: 0x001804A0 File Offset: 0x0017E6A0
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (!(value is string))
				{
					return base.ConvertFrom(context, culture, value);
				}
				string text = ((string)value).Trim();
				if (text.Length == 0)
				{
					return null;
				}
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				char c = culture.TextInfo.ListSeparator[0];
				string[] array = text.Split(new char[]
				{
					c
				});
				int[] array2 = new int[array.Length];
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(int));
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (int)converter.ConvertFromString(context, culture, array[i]);
				}
				if (array2.Length == 2)
				{
					return new LinkArea(array2[0], array2[1]);
				}
				throw new ArgumentException(SR.GetString("TextParseFailedFormat", new object[]
				{
					text,
					"start, length"
				}));
			}

			// Token: 0x06005BF7 RID: 23543 RVA: 0x00180580 File Offset: 0x0017E780
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw new ArgumentNullException("destinationType");
				}
				if (destinationType == typeof(string) && value is LinkArea)
				{
					LinkArea linkArea = (LinkArea)value;
					if (culture == null)
					{
						culture = CultureInfo.CurrentCulture;
					}
					string separator = culture.TextInfo.ListSeparator + " ";
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(int));
					string[] array = new string[2];
					int num = 0;
					array[num++] = converter.ConvertToString(context, culture, linkArea.Start);
					array[num++] = converter.ConvertToString(context, culture, linkArea.Length);
					return string.Join(separator, array);
				}
				if (destinationType == typeof(InstanceDescriptor) && value is LinkArea)
				{
					LinkArea linkArea2 = (LinkArea)value;
					ConstructorInfo constructor = typeof(LinkArea).GetConstructor(new Type[]
					{
						typeof(int),
						typeof(int)
					});
					if (constructor != null)
					{
						return new InstanceDescriptor(constructor, new object[]
						{
							linkArea2.Start,
							linkArea2.Length
						});
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x06005BF8 RID: 23544 RVA: 0x001806DB File Offset: 0x0017E8DB
			public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
			{
				return new LinkArea((int)propertyValues["Start"], (int)propertyValues["Length"]);
			}

			// Token: 0x06005BF9 RID: 23545 RVA: 0x0000E244 File Offset: 0x0000C444
			public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x06005BFA RID: 23546 RVA: 0x00180708 File Offset: 0x0017E908
			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(LinkArea), attributes);
				return properties.Sort(new string[]
				{
					"Start",
					"Length"
				});
			}

			// Token: 0x06005BFB RID: 23547 RVA: 0x0000E244 File Offset: 0x0000C444
			public override bool GetPropertiesSupported(ITypeDescriptorContext context)
			{
				return true;
			}
		}
	}
}
