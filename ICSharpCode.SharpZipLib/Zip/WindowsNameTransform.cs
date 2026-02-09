using System;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200004C RID: 76
	public class WindowsNameTransform : INameTransform
	{
		// Token: 0x06000307 RID: 775 RVA: 0x000122E0 File Offset: 0x000112E0
		public WindowsNameTransform(string baseDirectory)
		{
			if (baseDirectory == null)
			{
				throw new ArgumentNullException("baseDirectory", "Directory name is invalid");
			}
			this.BaseDirectory = baseDirectory;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00012318 File Offset: 0x00011318
		public WindowsNameTransform()
		{
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00012334 File Offset: 0x00011334
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00012348 File Offset: 0x00011348
		public string BaseDirectory
		{
			get
			{
				return this._baseDirectory;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._baseDirectory = Path.GetFullPath(value);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00012370 File Offset: 0x00011370
		// (set) Token: 0x0600030C RID: 780 RVA: 0x00012384 File Offset: 0x00011384
		public bool TrimIncomingPaths
		{
			get
			{
				return this._trimIncomingPaths;
			}
			set
			{
				this._trimIncomingPaths = value;
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00012398 File Offset: 0x00011398
		public string TransformDirectory(string name)
		{
			name = this.TransformFile(name);
			if (name.Length > 0)
			{
				while (name.EndsWith("\\"))
				{
					name = name.Remove(name.Length - 1, 1);
				}
				return name;
			}
			throw new ZipException("Cannot have an empty directory name");
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000123E8 File Offset: 0x000113E8
		public string TransformFile(string name)
		{
			if (name != null)
			{
				name = WindowsNameTransform.MakeValidName(name, this._replacementChar);
				if (this._trimIncomingPaths)
				{
					name = Path.GetFileName(name);
				}
				if (this._baseDirectory != null)
				{
					name = Path.Combine(this._baseDirectory, name);
				}
			}
			else
			{
				name = string.Empty;
			}
			return name;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00012438 File Offset: 0x00011438
		public static bool IsValidName(string name)
		{
			return name != null && name.Length <= 260 && string.Compare(name, WindowsNameTransform.MakeValidName(name, '_')) == 0;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0001246C File Offset: 0x0001146C
		static WindowsNameTransform()
		{
			char[] invalidPathChars = Path.InvalidPathChars;
			int num = invalidPathChars.Length + 3;
			WindowsNameTransform.InvalidEntryChars = new char[num];
			Array.Copy(invalidPathChars, 0, WindowsNameTransform.InvalidEntryChars, 0, invalidPathChars.Length);
			WindowsNameTransform.InvalidEntryChars[num - 1] = '*';
			WindowsNameTransform.InvalidEntryChars[num - 2] = '?';
			WindowsNameTransform.InvalidEntryChars[num - 3] = ':';
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000124C4 File Offset: 0x000114C4
		public static string MakeValidName(string name, char replacement)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			name = WindowsPathUtils.DropPathRoot(name.Replace("/", "\\"));
			while (name.Length > 0)
			{
				if (name[0] != '\\')
				{
					break;
				}
				name = name.Remove(0, 1);
			}
			while (name.Length > 0 && name[name.Length - 1] == '\\')
			{
				name = name.Remove(name.Length - 1, 1);
			}
			int i;
			for (i = name.IndexOf("\\\\"); i >= 0; i = name.IndexOf("\\\\"))
			{
				name = name.Remove(i, 1);
			}
			i = name.IndexOfAny(WindowsNameTransform.InvalidEntryChars);
			if (i >= 0)
			{
				StringBuilder stringBuilder = new StringBuilder(name);
				while (i >= 0)
				{
					stringBuilder[i] = replacement;
					if (i >= name.Length)
					{
						i = -1;
					}
					else
					{
						i = name.IndexOfAny(WindowsNameTransform.InvalidEntryChars, i + 1);
					}
				}
				name = stringBuilder.ToString();
			}
			if (name.Length > 260)
			{
				throw new PathTooLongException();
			}
			return name;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000312 RID: 786 RVA: 0x000125CC File Offset: 0x000115CC
		// (set) Token: 0x06000313 RID: 787 RVA: 0x000125E0 File Offset: 0x000115E0
		public char Replacement
		{
			get
			{
				return this._replacementChar;
			}
			set
			{
				for (int i = 0; i < WindowsNameTransform.InvalidEntryChars.Length; i++)
				{
					if (WindowsNameTransform.InvalidEntryChars[i] == value)
					{
						throw new ArgumentException("invalid path character");
					}
				}
				if (value == '\\' || value == '/')
				{
					throw new ArgumentException("invalid replacement character");
				}
				this._replacementChar = value;
			}
		}

		// Token: 0x04000209 RID: 521
		private const int MaxPath = 260;

		// Token: 0x0400020A RID: 522
		private string _baseDirectory;

		// Token: 0x0400020B RID: 523
		private bool _trimIncomingPaths;

		// Token: 0x0400020C RID: 524
		private char _replacementChar = '_';

		// Token: 0x0400020D RID: 525
		private static readonly char[] InvalidEntryChars;
	}
}
