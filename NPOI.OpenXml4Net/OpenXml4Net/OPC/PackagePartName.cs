using System;
using System.Text.RegularExpressions;
using NPOI.OpenXml4Net.Exceptions;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000021 RID: 33
	public class PackagePartName : IComparable<PackagePartName>
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00006810 File Offset: 0x00004A10
		public PackagePartName(Uri uri, bool checkConformance)
		{
			if (checkConformance)
			{
				PackagePartName.ThrowExceptionIfInvalidPartUri(uri);
			}
			else if (!PackagingUriHelper.PACKAGE_ROOT_URI.Equals(uri))
			{
				throw new OpenXml4NetException("OCP conformance must be check for ALL part name except special cases : ['/']");
			}
			this.partNameURI = uri;
			this.isRelationship = this.IsRelationshipPartURI(this.partNameURI);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006860 File Offset: 0x00004A60
		internal PackagePartName(string partName, bool checkConformance)
		{
			Uri uri;
			try
			{
				uri = PackagingUriHelper.ParseUri(partName, UriKind.RelativeOrAbsolute);
			}
			catch (UriFormatException)
			{
				throw new ArgumentException("partName argmument is not a valid OPC part name !");
			}
			if (checkConformance)
			{
				PackagePartName.ThrowExceptionIfInvalidPartUri(uri);
			}
			else if (!PackagingUriHelper.PACKAGE_ROOT_URI.Equals(uri))
			{
				throw new OpenXml4NetException("OCP conformance must be check for ALL part name except special cases : ['/']");
			}
			this.partNameURI = uri;
			this.isRelationship = this.IsRelationshipPartURI(this.partNameURI);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000068D8 File Offset: 0x00004AD8
		private bool IsRelationshipPartURI(Uri partUri)
		{
			if (partUri == null)
			{
				throw new ArgumentException("partUri");
			}
			return Regex.IsMatch(partUri.OriginalString, string.Concat(new string[]
			{
				"^.*/",
				PackagingUriHelper.RELATIONSHIP_PART_SEGMENT_NAME,
				"/.*\\",
				PackagingUriHelper.RELATIONSHIP_PART_EXTENSION_NAME,
				"$"
			}));
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006939 File Offset: 0x00004B39
		public bool IsRelationshipPartURI()
		{
			return this.isRelationship;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006941 File Offset: 0x00004B41
		private static void ThrowExceptionIfInvalidPartUri(Uri partUri)
		{
			if (partUri == null)
			{
				throw new ArgumentException("partUri");
			}
			PackagePartName.ThrowExceptionIfEmptyURI(partUri);
			PackagePartName.ThrowExceptionIfAbsoluteUri(partUri);
			PackagePartName.ThrowExceptionIfPartNameNotStartsWithForwardSlashChar(partUri);
			PackagePartName.ThrowExceptionIfPartNameEndsWithForwardSlashChar(partUri);
			PackagePartName.ThrowExceptionIfPartNameHaveInvalidSegments(partUri);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006978 File Offset: 0x00004B78
		private static void ThrowExceptionIfEmptyURI(Uri partURI)
		{
			if (partURI == null)
			{
				throw new ArgumentException("partURI");
			}
			string originalString = partURI.OriginalString;
			if (originalString.Length == 0 || (originalString.Length == 1 && originalString[0] == PackagingUriHelper.FORWARD_SLASH_CHAR))
			{
				throw new InvalidFormatException("A part name shall not be empty [M1.1]: " + partURI.OriginalString);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000069D8 File Offset: 0x00004BD8
		private static void ThrowExceptionIfPartNameHaveInvalidSegments(Uri partUri)
		{
			if (partUri == null || "".Equals(partUri))
			{
				throw new ArgumentException("partUri");
			}
			string[] array = partUri.OriginalString.Split(new char[]
			{
				'/'
			});
			if (array.Length <= 1 || !array[0].Equals(""))
			{
				throw new InvalidFormatException("A part name shall not have empty segments [M1.3]: " + partUri.OriginalString);
			}
			for (int i = 1; i < array.Length; i++)
			{
				string text = array[i];
				if (text == null || "".Equals(text))
				{
					throw new InvalidFormatException("A part name shall not have empty segments [M1.3]: " + partUri.OriginalString);
				}
				if (text.EndsWith("."))
				{
					throw new InvalidFormatException("A segment shall not end with a dot ('.') character [M1.9]: " + partUri.OriginalString);
				}
				if ("".Equals(text.Replace("\\\\.", "")))
				{
					throw new InvalidFormatException("A segment shall include at least one non-dot character. [M1.10]: " + partUri.OriginalString);
				}
				PackagePartName.CheckPCharCompliance(text);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006AE4 File Offset: 0x00004CE4
		private static void CheckPCharCompliance(string segment)
		{
			for (int i = 0; i < segment.Length; i++)
			{
				char c = segment[i];
				bool flag = true;
				if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
				{
					flag = false;
				}
				else
				{
					for (int j = 0; j < PackagePartName.RFC3986_PCHAR_UNRESERVED_SUP.Length; j++)
					{
						if (c == PackagePartName.RFC3986_PCHAR_UNRESERVED_SUP[j][0])
						{
							flag = false;
							break;
						}
					}
					int num = 0;
					while (flag && num < PackagePartName.RFC3986_PCHAR_AUTHORIZED_SUP.Length)
					{
						if (c == PackagePartName.RFC3986_PCHAR_AUTHORIZED_SUP[num][0])
						{
							flag = false;
						}
						num++;
					}
					int num2 = 0;
					while (flag && num2 < PackagePartName.RFC3986_PCHAR_SUB_DELIMS.Length)
					{
						if (c == PackagePartName.RFC3986_PCHAR_SUB_DELIMS[num2][0])
						{
							flag = false;
						}
						num2++;
					}
				}
				if (flag && c == '%')
				{
					if (segment.Length - i < 2)
					{
						throw new InvalidFormatException("The segment " + segment + " contain invalid encoded character !");
					}
					flag = false;
					char c2 = (char)Convert.ToInt32(segment.Substring(i + 1, 2), 16);
					i += 2;
					if (c2 == '/' || c2 == '\\')
					{
						throw new InvalidFormatException("A segment shall not contain percent-encoded forward slash ('/'), or backward slash ('') characters. [M1.7]");
					}
					if ((c2 >= 'A' && c2 <= 'Z') || (c2 >= 'a' && c2 <= 'z') || (c2 >= '0' && c2 <= '9'))
					{
						flag = true;
					}
					int num3 = 0;
					while (!flag && num3 < PackagePartName.RFC3986_PCHAR_UNRESERVED_SUP.Length)
					{
						if (c == PackagePartName.RFC3986_PCHAR_UNRESERVED_SUP[num3][0])
						{
							flag = true;
							break;
						}
						num3++;
					}
					if (flag)
					{
						throw new InvalidFormatException("A segment shall not contain percent-encoded unreserved characters. [M1.8]");
					}
				}
				if (flag)
				{
					throw new InvalidFormatException("A segment shall not hold any characters other than pchar characters. [M1.6]");
				}
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006C84 File Offset: 0x00004E84
		private static void ThrowExceptionIfPartNameNotStartsWithForwardSlashChar(Uri partUri)
		{
			string originalString = partUri.OriginalString;
			if (originalString.Length > 0 && originalString[0] != PackagingUriHelper.FORWARD_SLASH_CHAR)
			{
				throw new InvalidFormatException("A part name shall start with a forward slash ('/') character [M1.4]: " + partUri.OriginalString);
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006CC8 File Offset: 0x00004EC8
		private static void ThrowExceptionIfPartNameEndsWithForwardSlashChar(Uri partUri)
		{
			string originalString = partUri.OriginalString;
			if (originalString.Length > 0 && originalString[originalString.Length - 1] == PackagingUriHelper.FORWARD_SLASH_CHAR)
			{
				throw new InvalidFormatException("A part name shall not have a forward slash as the last character [M1.5]: " + partUri.OriginalString);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006D10 File Offset: 0x00004F10
		private static void ThrowExceptionIfAbsoluteUri(Uri partUri)
		{
			if (partUri.IsAbsoluteUri)
			{
				throw new InvalidFormatException("Absolute URI forbidden: " + partUri);
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006D2B File Offset: 0x00004F2B
		public int CompareTo(PackagePartName other)
		{
			return PackagePartName.Compare(this, other);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006D34 File Offset: 0x00004F34
		public string Extension
		{
			get
			{
				string originalString = this.partNameURI.OriginalString;
				if (originalString.Length > 0)
				{
					int num = originalString.LastIndexOf(".");
					if (num > -1)
					{
						return originalString.Substring(num + 1);
					}
				}
				return "";
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006D75 File Offset: 0x00004F75
		public string Name
		{
			get
			{
				return this.partNameURI.OriginalString;
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006D82 File Offset: 0x00004F82
		public override bool Equals(object other)
		{
			return other is PackagePartName && this.partNameURI.OriginalString.ToLower().Equals(((PackagePartName)other).partNameURI.OriginalString.ToLower());
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006DB8 File Offset: 0x00004FB8
		public override int GetHashCode()
		{
			return this.partNameURI.OriginalString.ToLower().GetHashCode();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006DCF File Offset: 0x00004FCF
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00006DD7 File Offset: 0x00004FD7
		public Uri URI
		{
			get
			{
				return this.partNameURI;
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006DDF File Offset: 0x00004FDF
		public static int Compare(PackagePartName obj1, PackagePartName obj2)
		{
			if (obj1 == null)
			{
				if (obj2 != null)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (obj2 == null)
				{
					return 1;
				}
				return PackagePartName.Compare(obj1.URI.OriginalString.ToLower(), obj2.URI.OriginalString.ToLower());
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006E18 File Offset: 0x00005018
		public static int Compare(string str1, string str2)
		{
			if (str1 == null)
			{
				if (str2 != null)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (str2 == null)
				{
					return 1;
				}
				int length = str1.Length;
				int length2 = str2.Length;
				int num = 0;
				int num2 = 0;
				while (num < length && num2 < length2)
				{
					char c = str1[num++];
					char c2 = str2[num2++];
					if (char.IsDigit(c) && char.IsDigit(c2))
					{
						int num3 = num - 1;
						while (num < length && char.IsDigit(str1[num]))
						{
							num++;
						}
						int num4 = num2 - 1;
						while (num2 < length2 && char.IsDigit(str2[num2]))
						{
							num2++;
						}
						int num5 = decimal.Parse(str1.Substring(num3, num - num3)).CompareTo(decimal.Parse(str2.Substring(num4, num2 - num4)));
						if (num5 != 0)
						{
							return num5;
						}
					}
					else if (c != c2)
					{
						return (int)(c - c2);
					}
				}
				return length - length2;
			}
		}

		// Token: 0x040000A7 RID: 167
		private Uri partNameURI;

		// Token: 0x040000A8 RID: 168
		private static string[] RFC3986_PCHAR_SUB_DELIMS = new string[]
		{
			"!",
			"$",
			"&",
			"'",
			"(",
			")",
			"*",
			"+",
			",",
			";",
			"="
		};

		// Token: 0x040000A9 RID: 169
		private static string[] RFC3986_PCHAR_UNRESERVED_SUP = new string[]
		{
			"-",
			".",
			"_",
			"~"
		};

		// Token: 0x040000AA RID: 170
		private static string[] RFC3986_PCHAR_AUTHORIZED_SUP = new string[]
		{
			":",
			"@"
		};

		// Token: 0x040000AB RID: 171
		private bool isRelationship;
	}
}
