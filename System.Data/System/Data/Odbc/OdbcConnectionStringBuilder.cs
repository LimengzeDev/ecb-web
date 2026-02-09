using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.Odbc
{
	// Token: 0x02000296 RID: 662
	[DefaultProperty("Driver")]
	[TypeConverter(typeof(OdbcConnectionStringBuilder.OdbcConnectionStringBuilderConverter))]
	public sealed class OdbcConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x06002847 RID: 10311 RVA: 0x0010E290 File Offset: 0x0010D690
		static OdbcConnectionStringBuilder()
		{
			string[] array = new string[]
			{
				null,
				"Driver"
			};
			array[0] = "Dsn";
			OdbcConnectionStringBuilder._validKeywords = array;
			OdbcConnectionStringBuilder._keywords = new Dictionary<string, OdbcConnectionStringBuilder.Keywords>(2, StringComparer.OrdinalIgnoreCase)
			{
				{
					"Driver",
					OdbcConnectionStringBuilder.Keywords.Driver
				},
				{
					"Dsn",
					OdbcConnectionStringBuilder.Keywords.Dsn
				}
			};
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x0010E2E4 File Offset: 0x0010D6E4
		public OdbcConnectionStringBuilder() : this(null)
		{
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x0010E2F8 File Offset: 0x0010D6F8
		public OdbcConnectionStringBuilder(string connectionString) : base(true)
		{
			if (!ADP.IsEmpty(connectionString))
			{
				base.ConnectionString = connectionString;
			}
		}

		// Token: 0x17000688 RID: 1672
		public override object this[string keyword]
		{
			get
			{
				ADP.CheckArgumentNull(keyword, "keyword");
				OdbcConnectionStringBuilder.Keywords index;
				if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out index))
				{
					return this.GetAt(index);
				}
				return base[keyword];
			}
			set
			{
				ADP.CheckArgumentNull(keyword, "keyword");
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				OdbcConnectionStringBuilder.Keywords keywords;
				if (!OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords))
				{
					base[keyword] = value;
					base.ClearPropertyDescriptors();
					this._knownKeywords = null;
					return;
				}
				if (keywords == OdbcConnectionStringBuilder.Keywords.Dsn)
				{
					this.Dsn = OdbcConnectionStringBuilder.ConvertToString(value);
					return;
				}
				if (keywords == OdbcConnectionStringBuilder.Keywords.Driver)
				{
					this.Driver = OdbcConnectionStringBuilder.ConvertToString(value);
					return;
				}
				throw ADP.KeywordNotSupported(keyword);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0010E3DC File Offset: 0x0010D7DC
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x0010E3F0 File Offset: 0x0010D7F0
		[ResCategory("DataCategory_Source")]
		[ResDescription("DbConnectionString_Driver")]
		[DisplayName("Driver")]
		[RefreshProperties(RefreshProperties.All)]
		public string Driver
		{
			get
			{
				return this._driver;
			}
			set
			{
				this.SetValue("Driver", value);
				this._driver = value;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0010E410 File Offset: 0x0010D810
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x0010E424 File Offset: 0x0010D824
		[ResDescription("DbConnectionString_DSN")]
		[ResCategory("DataCategory_NamedConnectionString")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Dsn")]
		public string Dsn
		{
			get
			{
				return this._dsn;
			}
			set
			{
				this.SetValue("Dsn", value);
				this._dsn = value;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0010E444 File Offset: 0x0010D844
		public override ICollection Keys
		{
			get
			{
				string[] array = this._knownKeywords;
				if (array == null)
				{
					array = OdbcConnectionStringBuilder._validKeywords;
					int num = 0;
					foreach (object obj in base.Keys)
					{
						string b = (string)obj;
						bool flag = true;
						foreach (string a in array)
						{
							if (a == b)
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							num++;
						}
					}
					if (0 < num)
					{
						string[] array3 = new string[array.Length + num];
						array.CopyTo(array3, 0);
						int num2 = array.Length;
						foreach (object obj2 in base.Keys)
						{
							string text = (string)obj2;
							bool flag2 = true;
							foreach (string a2 in array)
							{
								if (a2 == text)
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								array3[num2++] = text;
							}
						}
						array = array3;
					}
					this._knownKeywords = array;
				}
				return new ReadOnlyCollection<string>(array);
			}
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x0010E5B4 File Offset: 0x0010D9B4
		public override void Clear()
		{
			base.Clear();
			for (int i = 0; i < OdbcConnectionStringBuilder._validKeywords.Length; i++)
			{
				this.Reset((OdbcConnectionStringBuilder.Keywords)i);
			}
			this._knownKeywords = OdbcConnectionStringBuilder._validKeywords;
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x0010E5EC File Offset: 0x0010D9EC
		public override bool ContainsKey(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			return OdbcConnectionStringBuilder._keywords.ContainsKey(keyword) || base.ContainsKey(keyword);
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0010E61C File Offset: 0x0010DA1C
		private static string ConvertToString(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToString(value);
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x0010E630 File Offset: 0x0010DA30
		private object GetAt(OdbcConnectionStringBuilder.Keywords index)
		{
			if (index == OdbcConnectionStringBuilder.Keywords.Dsn)
			{
				return this.Dsn;
			}
			if (index == OdbcConnectionStringBuilder.Keywords.Driver)
			{
				return this.Driver;
			}
			throw ADP.KeywordNotSupported(OdbcConnectionStringBuilder._validKeywords[(int)index]);
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x0010E660 File Offset: 0x0010DA60
		public override bool Remove(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			if (base.Remove(keyword))
			{
				OdbcConnectionStringBuilder.Keywords index;
				if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out index))
				{
					this.Reset(index);
				}
				else
				{
					base.ClearPropertyDescriptors();
					this._knownKeywords = null;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x0010E6AC File Offset: 0x0010DAAC
		private void Reset(OdbcConnectionStringBuilder.Keywords index)
		{
			if (index == OdbcConnectionStringBuilder.Keywords.Dsn)
			{
				this._dsn = "";
				return;
			}
			if (index == OdbcConnectionStringBuilder.Keywords.Driver)
			{
				this._driver = "";
				return;
			}
			throw ADP.KeywordNotSupported(OdbcConnectionStringBuilder._validKeywords[(int)index]);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x0010E6E4 File Offset: 0x0010DAE4
		private void SetValue(string keyword, string value)
		{
			ADP.CheckArgumentNull(value, keyword);
			base[keyword] = value;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x0010E700 File Offset: 0x0010DB00
		public override bool TryGetValue(string keyword, out object value)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			OdbcConnectionStringBuilder.Keywords index;
			if (OdbcConnectionStringBuilder._keywords.TryGetValue(keyword, out index))
			{
				value = this.GetAt(index);
				return true;
			}
			return base.TryGetValue(keyword, out value);
		}

		// Token: 0x04001A77 RID: 6775
		private static readonly string[] _validKeywords;

		// Token: 0x04001A78 RID: 6776
		private static readonly Dictionary<string, OdbcConnectionStringBuilder.Keywords> _keywords;

		// Token: 0x04001A79 RID: 6777
		private string[] _knownKeywords;

		// Token: 0x04001A7A RID: 6778
		private string _dsn = "";

		// Token: 0x04001A7B RID: 6779
		private string _driver = "";

		// Token: 0x02000427 RID: 1063
		private enum Keywords
		{
			// Token: 0x040022B9 RID: 8889
			Dsn,
			// Token: 0x040022BA RID: 8890
			Driver
		}

		// Token: 0x02000428 RID: 1064
		internal sealed class OdbcConnectionStringBuilderConverter : ExpandableObjectConverter
		{
			// Token: 0x060035EB RID: 13803 RVA: 0x00148D88 File Offset: 0x00148188
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060035EC RID: 13804 RVA: 0x00148DB4 File Offset: 0x001481B4
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType)
				{
					OdbcConnectionStringBuilder odbcConnectionStringBuilder = value as OdbcConnectionStringBuilder;
					if (odbcConnectionStringBuilder != null)
					{
						return this.ConvertToInstanceDescriptor(odbcConnectionStringBuilder);
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x060035ED RID: 13805 RVA: 0x00148E08 File Offset: 0x00148208
			private InstanceDescriptor ConvertToInstanceDescriptor(OdbcConnectionStringBuilder options)
			{
				Type[] types = new Type[]
				{
					typeof(string)
				};
				object[] arguments = new object[]
				{
					options.ConnectionString
				};
				ConstructorInfo constructor = typeof(OdbcConnectionStringBuilder).GetConstructor(types);
				return new InstanceDescriptor(constructor, arguments);
			}
		}
	}
}
