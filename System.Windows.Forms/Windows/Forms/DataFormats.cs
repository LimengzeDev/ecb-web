using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000169 RID: 361
	public class DataFormats
	{
		// Token: 0x060010DD RID: 4317 RVA: 0x000027DB File Offset: 0x000009DB
		private DataFormats()
		{
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0003BC40 File Offset: 0x00039E40
		public static DataFormats.Format GetFormat(string format)
		{
			object obj = DataFormats.internalSyncObject;
			DataFormats.Format result;
			lock (obj)
			{
				DataFormats.EnsurePredefined();
				for (int i = 0; i < DataFormats.formatCount; i++)
				{
					if (DataFormats.formatList[i].Name.Equals(format))
					{
						return DataFormats.formatList[i];
					}
				}
				for (int j = 0; j < DataFormats.formatCount; j++)
				{
					if (string.Equals(DataFormats.formatList[j].Name, format, StringComparison.OrdinalIgnoreCase))
					{
						return DataFormats.formatList[j];
					}
				}
				int num = SafeNativeMethods.RegisterClipboardFormat(format);
				if (num == 0)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), SR.GetString("RegisterCFFailed"));
				}
				DataFormats.EnsureFormatSpace(1);
				DataFormats.formatList[DataFormats.formatCount] = new DataFormats.Format(format, num);
				result = DataFormats.formatList[DataFormats.formatCount++];
			}
			return result;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0003BD34 File Offset: 0x00039F34
		public static DataFormats.Format GetFormat(int id)
		{
			return DataFormats.InternalGetFormat(null, (ushort)(id & 65535));
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0003BD44 File Offset: 0x00039F44
		private static DataFormats.Format InternalGetFormat(string strName, ushort id)
		{
			object obj = DataFormats.internalSyncObject;
			DataFormats.Format result;
			lock (obj)
			{
				DataFormats.EnsurePredefined();
				for (int i = 0; i < DataFormats.formatCount; i++)
				{
					if (DataFormats.formatList[i].Id == (int)id)
					{
						return DataFormats.formatList[i];
					}
				}
				StringBuilder stringBuilder = new StringBuilder(128);
				if (SafeNativeMethods.GetClipboardFormatName((int)id, stringBuilder, stringBuilder.Capacity) == 0)
				{
					stringBuilder.Length = 0;
					if (strName == null)
					{
						stringBuilder.Append("Format").Append(id);
					}
					else
					{
						stringBuilder.Append(strName);
					}
				}
				DataFormats.EnsureFormatSpace(1);
				DataFormats.formatList[DataFormats.formatCount] = new DataFormats.Format(stringBuilder.ToString(), (int)id);
				result = DataFormats.formatList[DataFormats.formatCount++];
			}
			return result;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0003BE24 File Offset: 0x0003A024
		private static void EnsureFormatSpace(int size)
		{
			if (DataFormats.formatList == null || DataFormats.formatList.Length <= DataFormats.formatCount + size)
			{
				int num = DataFormats.formatCount + 20;
				DataFormats.Format[] array = new DataFormats.Format[num];
				for (int i = 0; i < DataFormats.formatCount; i++)
				{
					array[i] = DataFormats.formatList[i];
				}
				DataFormats.formatList = array;
			}
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0003BE78 File Offset: 0x0003A078
		private static void EnsurePredefined()
		{
			if (DataFormats.formatCount == 0)
			{
				DataFormats.formatList = new DataFormats.Format[]
				{
					new DataFormats.Format(DataFormats.UnicodeText, 13),
					new DataFormats.Format(DataFormats.Text, 1),
					new DataFormats.Format(DataFormats.Bitmap, 2),
					new DataFormats.Format(DataFormats.MetafilePict, 3),
					new DataFormats.Format(DataFormats.EnhancedMetafile, 14),
					new DataFormats.Format(DataFormats.Dif, 5),
					new DataFormats.Format(DataFormats.Tiff, 6),
					new DataFormats.Format(DataFormats.OemText, 7),
					new DataFormats.Format(DataFormats.Dib, 8),
					new DataFormats.Format(DataFormats.Palette, 9),
					new DataFormats.Format(DataFormats.PenData, 10),
					new DataFormats.Format(DataFormats.Riff, 11),
					new DataFormats.Format(DataFormats.WaveAudio, 12),
					new DataFormats.Format(DataFormats.SymbolicLink, 4),
					new DataFormats.Format(DataFormats.FileDrop, 15),
					new DataFormats.Format(DataFormats.Locale, 16)
				};
				DataFormats.formatCount = DataFormats.formatList.Length;
			}
		}

		// Token: 0x040008BE RID: 2238
		public static readonly string Text = "Text";

		// Token: 0x040008BF RID: 2239
		public static readonly string UnicodeText = "UnicodeText";

		// Token: 0x040008C0 RID: 2240
		public static readonly string Dib = "DeviceIndependentBitmap";

		// Token: 0x040008C1 RID: 2241
		public static readonly string Bitmap = "Bitmap";

		// Token: 0x040008C2 RID: 2242
		public static readonly string EnhancedMetafile = "EnhancedMetafile";

		// Token: 0x040008C3 RID: 2243
		public static readonly string MetafilePict = "MetaFilePict";

		// Token: 0x040008C4 RID: 2244
		public static readonly string SymbolicLink = "SymbolicLink";

		// Token: 0x040008C5 RID: 2245
		public static readonly string Dif = "DataInterchangeFormat";

		// Token: 0x040008C6 RID: 2246
		public static readonly string Tiff = "TaggedImageFileFormat";

		// Token: 0x040008C7 RID: 2247
		public static readonly string OemText = "OEMText";

		// Token: 0x040008C8 RID: 2248
		public static readonly string Palette = "Palette";

		// Token: 0x040008C9 RID: 2249
		public static readonly string PenData = "PenData";

		// Token: 0x040008CA RID: 2250
		public static readonly string Riff = "RiffAudio";

		// Token: 0x040008CB RID: 2251
		public static readonly string WaveAudio = "WaveAudio";

		// Token: 0x040008CC RID: 2252
		public static readonly string FileDrop = "FileDrop";

		// Token: 0x040008CD RID: 2253
		public static readonly string Locale = "Locale";

		// Token: 0x040008CE RID: 2254
		public static readonly string Html = "HTML Format";

		// Token: 0x040008CF RID: 2255
		public static readonly string Rtf = "Rich Text Format";

		// Token: 0x040008D0 RID: 2256
		public static readonly string CommaSeparatedValue = "Csv";

		// Token: 0x040008D1 RID: 2257
		public static readonly string StringFormat = typeof(string).FullName;

		// Token: 0x040008D2 RID: 2258
		public static readonly string Serializable = Application.WindowsFormsVersion + "PersistentObject";

		// Token: 0x040008D3 RID: 2259
		private static DataFormats.Format[] formatList;

		// Token: 0x040008D4 RID: 2260
		private static int formatCount = 0;

		// Token: 0x040008D5 RID: 2261
		private static object internalSyncObject = new object();

		// Token: 0x02000588 RID: 1416
		public class Format
		{
			// Token: 0x170014F9 RID: 5369
			// (get) Token: 0x060057E1 RID: 22497 RVA: 0x001720AE File Offset: 0x001702AE
			public string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x170014FA RID: 5370
			// (get) Token: 0x060057E2 RID: 22498 RVA: 0x001720B6 File Offset: 0x001702B6
			public int Id
			{
				get
				{
					return this.id;
				}
			}

			// Token: 0x060057E3 RID: 22499 RVA: 0x001720BE File Offset: 0x001702BE
			public Format(string name, int id)
			{
				this.name = name;
				this.id = id;
			}

			// Token: 0x04003878 RID: 14456
			private readonly string name;

			// Token: 0x04003879 RID: 14457
			private readonly int id;
		}
	}
}
