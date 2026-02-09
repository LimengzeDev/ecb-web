using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace System.Resources
{
	// Token: 0x020000ED RID: 237
	[TypeConverter(typeof(ResXFileRef.Converter))]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[Serializable]
	public class ResXFileRef
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0000A2FD File Offset: 0x000084FD
		public ResXFileRef(string fileName, string typeName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.fileName = fileName;
			this.typeName = typeName;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000A32F File Offset: 0x0000852F
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
			this.textFileEncoding = null;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000704A File Offset: 0x0000524A
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000A338 File Offset: 0x00008538
		public ResXFileRef(string fileName, string typeName, Encoding textFileEncoding) : this(fileName, typeName)
		{
			this.textFileEncoding = textFileEncoding;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000A349 File Offset: 0x00008549
		internal ResXFileRef Clone()
		{
			return new ResXFileRef(this.fileName, this.typeName, this.textFileEncoding);
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0000A362 File Offset: 0x00008562
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000A36A File Offset: 0x0000856A
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000A372 File Offset: 0x00008572
		public Encoding TextFileEncoding
		{
			get
			{
				return this.textFileEncoding;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000A37C File Offset: 0x0000857C
		private static string PathDifference(string path1, string path2, bool compareCase)
		{
			int num = -1;
			int i = 0;
			while (i < path1.Length && i < path2.Length && (path1[i] == path2[i] || (!compareCase && char.ToLower(path1[i], CultureInfo.InvariantCulture) == char.ToLower(path2[i], CultureInfo.InvariantCulture))))
			{
				if (path1[i] == Path.DirectorySeparatorChar)
				{
					num = i;
				}
				i++;
			}
			if (i == 0)
			{
				return path2;
			}
			if (i == path1.Length && i == path2.Length)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (i < path1.Length)
			{
				if (path1[i] == Path.DirectorySeparatorChar)
				{
					stringBuilder.Append(".." + Path.DirectorySeparatorChar.ToString());
				}
				i++;
			}
			return stringBuilder.ToString() + path2.Substring(num + 1);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000A45E File Offset: 0x0000865E
		internal void MakeFilePathRelative(string basePath)
		{
			if (basePath == null || basePath.Length == 0)
			{
				return;
			}
			this.fileName = ResXFileRef.PathDifference(basePath, this.fileName, false);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000A480 File Offset: 0x00008680
		public override string ToString()
		{
			string text = "";
			if (this.fileName.IndexOf(";") != -1 || this.fileName.IndexOf("\"") != -1)
			{
				text = text + "\"" + this.fileName + "\";";
			}
			else
			{
				text = text + this.fileName + ";";
			}
			text += this.typeName;
			if (this.textFileEncoding != null)
			{
				text = text + ";" + this.textFileEncoding.WebName;
			}
			return text;
		}

		// Token: 0x040003C2 RID: 962
		private string fileName;

		// Token: 0x040003C3 RID: 963
		private string typeName;

		// Token: 0x040003C4 RID: 964
		[OptionalField(VersionAdded = 2)]
		private Encoding textFileEncoding;

		// Token: 0x02000539 RID: 1337
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public class Converter : TypeConverter
		{
			// Token: 0x060054B8 RID: 21688 RVA: 0x00163BF6 File Offset: 0x00161DF6
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string);
			}

			// Token: 0x060054B9 RID: 21689 RVA: 0x00163BF6 File Offset: 0x00161DF6
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return destinationType == typeof(string);
			}

			// Token: 0x060054BA RID: 21690 RVA: 0x00163C10 File Offset: 0x00161E10
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				object result = null;
				if (destinationType == typeof(string))
				{
					result = ((ResXFileRef)value).ToString();
				}
				return result;
			}

			// Token: 0x060054BB RID: 21691 RVA: 0x00163C40 File Offset: 0x00161E40
			internal static string[] ParseResxFileRefString(string stringValue)
			{
				string[] result = null;
				if (stringValue != null)
				{
					stringValue = stringValue.Trim();
					string text;
					string text2;
					if (stringValue.StartsWith("\""))
					{
						int num = stringValue.LastIndexOf("\"");
						if (num - 1 < 0)
						{
							throw new ArgumentException("value");
						}
						text = stringValue.Substring(1, num - 1);
						if (num + 2 > stringValue.Length)
						{
							throw new ArgumentException("value");
						}
						text2 = stringValue.Substring(num + 2);
					}
					else
					{
						int num2 = stringValue.IndexOf(";");
						if (num2 == -1)
						{
							throw new ArgumentException("value");
						}
						text = stringValue.Substring(0, num2);
						if (num2 + 1 > stringValue.Length)
						{
							throw new ArgumentException("value");
						}
						text2 = stringValue.Substring(num2 + 1);
					}
					string[] array = text2.Split(new char[]
					{
						';'
					});
					if (array.Length > 1)
					{
						result = new string[]
						{
							text,
							array[0],
							array[1]
						};
					}
					else if (array.Length != 0)
					{
						result = new string[]
						{
							text,
							array[0]
						};
					}
					else
					{
						result = new string[]
						{
							text
						};
					}
				}
				return result;
			}

			// Token: 0x060054BC RID: 21692 RVA: 0x00163D58 File Offset: 0x00161F58
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				object result = null;
				string text = value as string;
				if (text != null)
				{
					string[] array = ResXFileRef.Converter.ParseResxFileRefString(text);
					string text2 = array[0];
					Type type = Type.GetType(array[1], true);
					if (type.Equals(typeof(string)))
					{
						Encoding encoding = Encoding.Default;
						if (array.Length > 2)
						{
							encoding = Encoding.GetEncoding(array[2]);
						}
						using (StreamReader streamReader = new StreamReader(text2, encoding))
						{
							return streamReader.ReadToEnd();
						}
					}
					byte[] array2 = null;
					using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						array2 = new byte[fileStream.Length];
						fileStream.Read(array2, 0, (int)fileStream.Length);
					}
					if (type.Equals(typeof(byte[])))
					{
						result = array2;
					}
					else
					{
						MemoryStream memoryStream = new MemoryStream(array2);
						if (type.Equals(typeof(MemoryStream)))
						{
							return memoryStream;
						}
						if (type.Equals(typeof(Bitmap)) && text2.EndsWith(".ico"))
						{
							Icon icon = new Icon(memoryStream);
							result = icon.ToBitmap();
						}
						else
						{
							result = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, new object[]
							{
								memoryStream
							}, null);
						}
					}
				}
				return result;
			}
		}
	}
}
