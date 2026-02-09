using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.OpenXml4Net.Exceptions;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000026 RID: 38
	public class PackagingUriHelper
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00007AC0 File Offset: 0x00005CC0
		static PackagingUriHelper()
		{
			PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME = "_rels";
			PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME = ".rels";
			PackagingUriHelper.FORWARD_SLASH_CHAR = '/';
			PackagingUriHelper.FORWARD_SLASH_STRING = "/";
			PackagingUriHelper.PACKAGE_PROPERTIES_SEGMENT_NAME = "docProps";
			PackagingUriHelper.PACKAGE_CORE_PROPERTIES_NAME = "core.xml";
			Uri package_ROOT_URI = PackagingUriHelper.ParseUri("/", UriKind.Relative);
			Uri package_RELATIONSHIPS_ROOT_URI = PackagingUriHelper.ParseUri(string.Concat(new object[]
			{
				PackagingUriHelper.FORWARD_SLASH_CHAR,
				PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME,
				PackagingUriHelper.FORWARD_SLASH_CHAR,
				PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME
			}), UriKind.Relative);
			PackagingUriHelper.packageRootUri = PackagingUriHelper.ParseUri("/", UriKind.Relative);
			Uri core_PROPERTIES_URI = PackagingUriHelper.ParseUri(string.Concat(new object[]
			{
				PackagingUriHelper.FORWARD_SLASH_CHAR,
				PackagingUriHelper.PACKAGE_PROPERTIES_SEGMENT_NAME,
				PackagingUriHelper.FORWARD_SLASH_CHAR,
				PackagingUriHelper.PACKAGE_CORE_PROPERTIES_NAME
			}), UriKind.Relative);
			PackagingUriHelper.PACKAGE_ROOT_URI = package_ROOT_URI;
			PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_URI = package_RELATIONSHIPS_ROOT_URI;
			PackagingUriHelper.CORE_PROPERTIES_URI = core_PROPERTIES_URI;
			PackagePartName package_ROOT_PART_NAME = null;
			PackagePartName package_RELATIONSHIPS_ROOT_PART_NAME = null;
			PackagePartName core_PROPERTIES_PART_NAME = null;
			try
			{
				package_RELATIONSHIPS_ROOT_PART_NAME = PackagingUriHelper.CreatePartName(PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_URI);
				core_PROPERTIES_PART_NAME = PackagingUriHelper.CreatePartName(PackagingUriHelper.CORE_PROPERTIES_URI);
				package_ROOT_PART_NAME = new PackagePartName(PackagingUriHelper.PACKAGE_ROOT_URI, false);
			}
			catch (InvalidFormatException)
			{
			}
			PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_PART_NAME = package_RELATIONSHIPS_ROOT_PART_NAME;
			PackagingUriHelper.CORE_PROPERTIES_PART_NAME = core_PROPERTIES_PART_NAME;
			PackagingUriHelper.PACKAGE_ROOT_PART_NAME = package_ROOT_PART_NAME;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00007C54 File Offset: 0x00005E54
		public static Uri PackageRootUri
		{
			get
			{
				return PackagingUriHelper.packageRootUri;
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007C5B File Offset: 0x00005E5B
		public static Uri ParseUri(string s, UriKind kind)
		{
			if (PackagingUriHelper.IsMono)
			{
				if (kind == UriKind.Absolute)
				{
					throw new UriFormatException();
				}
				if (kind == UriKind.RelativeOrAbsolute && s.StartsWith("/"))
				{
					kind = UriKind.Relative;
				}
			}
			return new Uri(s, kind);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007C88 File Offset: 0x00005E88
		public static bool IsRelationshipPartURI(Uri partUri)
		{
			if (partUri == null)
			{
				throw new ArgumentException("partUri");
			}
			return Regex.IsMatch(partUri.OriginalString, string.Concat(new string[]
			{
				".*",
				PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME,
				".*",
				PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME,
				"$"
			}));
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007CEC File Offset: 0x00005EEC
		public static string GetFilename(Uri uri)
		{
			if (uri != null)
			{
				string originalString = uri.OriginalString;
				int length = originalString.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = originalString[num];
					if (c == PackagingUriHelper.FORWARD_SLASH_CHAR)
					{
						return originalString.Substring(num + 1);
					}
				}
			}
			return "";
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00007D3C File Offset: 0x00005F3C
		public static string GetFilenameWithoutExtension(Uri uri)
		{
			string filename = PackagingUriHelper.GetFilename(uri);
			int num = filename.LastIndexOf(".");
			if (num == -1)
			{
				return filename;
			}
			return filename.Substring(0, num);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00007D6C File Offset: 0x00005F6C
		public static Uri GetPath(Uri uri)
		{
			if (uri != null)
			{
				string originalString = uri.OriginalString;
				int length = originalString.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = originalString[num];
					if (c == PackagingUriHelper.FORWARD_SLASH_CHAR)
					{
						try
						{
							return PackagingUriHelper.ParseUri(originalString.Substring(0, num), UriKind.Absolute);
						}
						catch (UriFormatException)
						{
							return null;
						}
						continue;
					}
				}
			}
			return null;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00007DD8 File Offset: 0x00005FD8
		public static Uri Combine(Uri prefix, Uri suffix)
		{
			Uri result = null;
			try
			{
				result = PackagingUriHelper.ParseUri(PackagingUriHelper.Combine(prefix.OriginalString, suffix.OriginalString), UriKind.Absolute);
			}
			catch (UriFormatException)
			{
				throw new ArgumentException("Prefix and suffix can't be Combine !");
			}
			return result;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00007E20 File Offset: 0x00006020
		public static string Combine(string prefix, string suffix)
		{
			if (!prefix.EndsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR)) && !suffix.StartsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR)))
			{
				return prefix + PackagingUriHelper.FORWARD_SLASH_CHAR + suffix;
			}
			if ((!prefix.EndsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR)) && suffix.StartsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR))) || (prefix.EndsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR)) && !suffix.StartsWith(string.Concat(PackagingUriHelper.FORWARD_SLASH_CHAR))))
			{
				return prefix + suffix;
			}
			return "";
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00007ED8 File Offset: 0x000060D8
		public static Uri RelativizeUri(Uri sourceURI, Uri targetURI, bool msCompatible)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = sourceURI.ToString().Split(new char[]
			{
				'/'
			});
			string[] array2 = targetURI.ToString().Split(new char[]
			{
				'/'
			});
			if (array.Length == 0)
			{
				throw new ArgumentException("Can't relativize an empty source Uri !");
			}
			if (array2.Length == 0)
			{
				throw new ArgumentException("Can't relativize an empty target Uri !");
			}
			if (sourceURI.ToString().Equals("/"))
			{
				string text = targetURI.ToString();
				if (msCompatible && text.Length > 0 && text[0] == '/')
				{
					try
					{
						targetURI = PackagingUriHelper.ParseUri(text.Substring(1), UriKind.RelativeOrAbsolute);
					}
					catch (Exception)
					{
						return null;
					}
				}
				return targetURI;
			}
			int num = 0;
			int num2 = 0;
			while (num2 < array.Length && num2 < array2.Length && array[num2].Equals(array2[num2]))
			{
				num++;
				num2++;
			}
			if ((num == 0 || num == 1) && array[0].Equals("") && array2[0].Equals(""))
			{
				for (int i = 0; i < array.Length - 2; i++)
				{
					stringBuilder.Append("../");
				}
				for (int j = 0; j < array2.Length; j++)
				{
					if (!array2[j].Equals(""))
					{
						stringBuilder.Append(array2[j]);
						if (j != array2.Length - 1)
						{
							stringBuilder.Append("/");
						}
					}
				}
				try
				{
					return PackagingUriHelper.ParseUri(stringBuilder.ToString(), UriKind.RelativeOrAbsolute);
				}
				catch (Exception)
				{
					return null;
				}
			}
			if (num == array.Length && num == array2.Length)
			{
				if (sourceURI.Equals(targetURI))
				{
					stringBuilder.Append(array[array.Length - 1]);
				}
				else
				{
					stringBuilder.Append("");
				}
			}
			else
			{
				if (num == 1)
				{
					stringBuilder.Append("/");
				}
				else
				{
					for (int k = num; k < array.Length - 1; k++)
					{
						stringBuilder.Append("../");
					}
				}
				for (int l = num; l < array2.Length; l++)
				{
					if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '/')
					{
						stringBuilder.Append("/");
					}
					stringBuilder.Append(array2[l]);
				}
			}
			Uri result;
			try
			{
				result = PackagingUriHelper.ParseUri(stringBuilder.ToString(), UriKind.RelativeOrAbsolute);
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000815C File Offset: 0x0000635C
		public static Uri RelativizeUri(Uri sourceURI, Uri targetURI)
		{
			return PackagingUriHelper.RelativizeUri(sourceURI, targetURI, false);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00008168 File Offset: 0x00006368
		public static Uri ResolvePartUri(Uri sourcePartUri, Uri targetUri)
		{
			if (sourcePartUri == null || sourcePartUri.IsAbsoluteUri)
			{
				throw new ArgumentException("sourcePartUri invalid - " + sourcePartUri);
			}
			if (targetUri == null || targetUri.IsAbsoluteUri)
			{
				throw new ArgumentException("targetUri invalid - " + targetUri);
			}
			string text;
			if (sourcePartUri.OriginalString == "/")
			{
				text = "/";
			}
			else
			{
				text = Path.GetDirectoryName(sourcePartUri.OriginalString).Replace("\\", "/");
			}
			string text2 = targetUri.OriginalString;
			if (text2.StartsWith("../"))
			{
				string[] array = text.Split(new char[]
				{
					'/'
				});
				int num = array.Length - 1;
				while (text2.StartsWith("../"))
				{
					text2 = text2.Substring(3);
					num--;
				}
				text = "/";
				for (int i = 0; i <= num; i++)
				{
					if (array[i] != string.Empty)
					{
						text = text + array[i] + "/";
					}
				}
				text += text2;
			}
			else
			{
				text = Path.Combine(text, targetUri.OriginalString).Replace("\\", "/");
			}
			return PackagingUriHelper.ParseUri(text, UriKind.RelativeOrAbsolute);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000082A0 File Offset: 0x000064A0
		public static Uri GetURIFromPath(string path)
		{
			Uri result = null;
			try
			{
				result = PackagingUriHelper.ParseUri(path, UriKind.RelativeOrAbsolute);
			}
			catch (UriFormatException)
			{
				throw new ArgumentException("path");
			}
			return result;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000082D8 File Offset: 0x000064D8
		public static Uri GetSourcePartUriFromRelationshipPartUri(Uri relationshipPartUri)
		{
			if (relationshipPartUri == null)
			{
				throw new ArgumentException("Must not be null");
			}
			if (!PackagingUriHelper.IsRelationshipPartURI(relationshipPartUri))
			{
				throw new ArgumentException("Must be a relationship part");
			}
			if (Uri.Compare(relationshipPartUri, PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_URI, UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return PackagingUriHelper.PACKAGE_ROOT_URI;
			}
			string text = relationshipPartUri.OriginalString;
			string filenameWithoutExtension = PackagingUriHelper.GetFilenameWithoutExtension(relationshipPartUri);
			text = text.Substring(0, text.Length - filenameWithoutExtension.Length - PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME.Length);
			text = text.Substring(0, text.Length - PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME.Length - 1);
			text = PackagingUriHelper.Combine(text, filenameWithoutExtension);
			return PackagingUriHelper.GetURIFromPath(text);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000837A File Offset: 0x0000657A
		public static PackagePartName CreatePartName(Uri partUri)
		{
			if (partUri == null)
			{
				throw new ArgumentException("partName");
			}
			return new PackagePartName(partUri, true);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00008398 File Offset: 0x00006598
		public static PackagePartName CreatePartName(string partName)
		{
			Uri partUri;
			try
			{
				partName = partName.Replace("\\", "/");
				partUri = PackagingUriHelper.ParseUri(partName, UriKind.Relative);
			}
			catch (UriFormatException ex)
			{
				throw new InvalidFormatException(ex.Message);
			}
			return PackagingUriHelper.CreatePartName(partUri);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000083E4 File Offset: 0x000065E4
		public static PackagePartName CreatePartName(string partName, PackagePart relativePart)
		{
			Uri partUri;
			try
			{
				partUri = PackagingUriHelper.ResolvePartUri(relativePart.PartName.URI, PackagingUriHelper.ParseUri(partName, UriKind.RelativeOrAbsolute));
			}
			catch (UriFormatException ex)
			{
				throw new InvalidFormatException(ex.Message);
			}
			return PackagingUriHelper.CreatePartName(partUri);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008430 File Offset: 0x00006630
		public static PackagePartName CreatePartName(Uri partName, PackagePart relativePart)
		{
			Uri partUri = PackagingUriHelper.ResolvePartUri(relativePart.PartName.URI, partName);
			return PackagingUriHelper.CreatePartName(partUri);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00008458 File Offset: 0x00006658
		public static bool IsValidPartName(Uri partUri)
		{
			if (partUri == null)
			{
				throw new ArgumentException("partUri");
			}
			bool result;
			try
			{
				PackagingUriHelper.CreatePartName(partUri);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000849C File Offset: 0x0000669C
		public static string DecodeURI(Uri uri)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string originalString = uri.OriginalString;
			for (int i = 0; i < originalString.Length; i++)
			{
				char c = originalString[i];
				if (c == '%')
				{
					if (originalString.Length - i < 2)
					{
						throw new ArgumentException("The uri " + originalString + " contain invalid encoded character !");
					}
					char value = (char)Convert.ToInt32(originalString.Substring(i + 1, i + 3), 16);
					stringBuilder.Append(value);
					i += 2;
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00008528 File Offset: 0x00006728
		public static Uri ToUri(string value)
		{
			if (value.IndexOf("\\") != -1)
			{
				value = value.Replace('\\', '/');
			}
			int num = value.IndexOf('#');
			if (num != -1)
			{
				string str = value.Substring(0, num);
				string s = value.Substring(num + 1);
				value = str + "#" + PackagingUriHelper.Encode(s);
			}
			if (value.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int i;
				for (i = value.Length - 1; i >= 0; i--)
				{
					char c = value[i];
					if (!char.IsWhiteSpace(c) && c != '\u00a0')
					{
						break;
					}
					stringBuilder.Append(c);
				}
				if (stringBuilder.Length > 0)
				{
					char[] array = stringBuilder.ToString().ToCharArray();
					Array.Reverse(array);
					value = value.Substring(0, i + 1) + PackagingUriHelper.Encode(new string(array));
				}
			}
			if (PackagingUriHelper.missingAuthPattern.IsMatch(value))
			{
				value += "/";
			}
			return PackagingUriHelper.ParseUri(value, UriKind.RelativeOrAbsolute);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000862C File Offset: 0x0000682C
		public static string Encode(string s)
		{
			if (s.Length == 0)
			{
				return s;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				int num = (int)(b & byte.MaxValue);
				if (PackagingUriHelper.IsUnsafe(num))
				{
					stringBuilder.Append('%');
					stringBuilder.Append(PackagingUriHelper.hexDigits[num >> 4 & 15]);
					stringBuilder.Append(PackagingUriHelper.hexDigits[num & 15]);
				}
				else
				{
					stringBuilder.Append((char)num);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000086C6 File Offset: 0x000068C6
		private static bool IsUnsafe(int ch)
		{
			return ch > 128 || char.IsWhiteSpace((char)ch) || ch == 160;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000086E4 File Offset: 0x000068E4
		public static PackagePartName GetRelationshipPartName(PackagePartName partName)
		{
			if (partName == null)
			{
				throw new ArgumentException("partName");
			}
			if (PackagingUriHelper.PACKAGE_ROOT_URI.OriginalString == partName.URI.OriginalString)
			{
				return PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_PART_NAME;
			}
			if (partName.IsRelationshipPartURI())
			{
				throw new InvalidOperationException("Can't be a relationship part");
			}
			string text = partName.URI.OriginalString;
			string filename = PackagingUriHelper.GetFilename(partName.URI);
			text = text.Substring(0, text.Length - filename.Length);
			text = PackagingUriHelper.Combine(text, PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME);
			text = PackagingUriHelper.Combine(text, filename);
			text += PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME;
			PackagePartName result;
			try
			{
				result = PackagingUriHelper.CreatePartName(text);
			}
			catch (InvalidFormatException)
			{
				return null;
			}
			return result;
		}

		// Token: 0x040000D2 RID: 210
		private static Uri packageRootUri;

		// Token: 0x040000D3 RID: 211
		public static string RELATIONSHIP_PART_EXTENSION_NAME;

		// Token: 0x040000D4 RID: 212
		public static string RELATIONSHIP_PART_SEGMENT_NAME;

		// Token: 0x040000D5 RID: 213
		public static string PACKAGE_PROPERTIES_SEGMENT_NAME;

		// Token: 0x040000D6 RID: 214
		public static string PACKAGE_CORE_PROPERTIES_NAME;

		// Token: 0x040000D7 RID: 215
		public static char FORWARD_SLASH_CHAR;

		// Token: 0x040000D8 RID: 216
		public static string FORWARD_SLASH_STRING;

		// Token: 0x040000D9 RID: 217
		public static Uri PACKAGE_RELATIONSHIPS_ROOT_URI;

		// Token: 0x040000DA RID: 218
		public static PackagePartName PACKAGE_RELATIONSHIPS_ROOT_PART_NAME;

		// Token: 0x040000DB RID: 219
		public static Uri CORE_PROPERTIES_URI;

		// Token: 0x040000DC RID: 220
		public static PackagePartName CORE_PROPERTIES_PART_NAME;

		// Token: 0x040000DD RID: 221
		public static Uri PACKAGE_ROOT_URI;

		// Token: 0x040000DE RID: 222
		public static PackagePartName PACKAGE_ROOT_PART_NAME;

		// Token: 0x040000DF RID: 223
		private static Regex missingAuthPattern = new Regex("\\w+://$");

		// Token: 0x040000E0 RID: 224
		private static readonly bool IsMono = Type.GetType("Mono.Runtime") != null;

		// Token: 0x040000E1 RID: 225
		private static char[] hexDigits = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};
	}
}
