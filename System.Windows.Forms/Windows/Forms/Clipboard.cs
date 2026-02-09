using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x0200013F RID: 319
	public sealed class Clipboard
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x000027DB File Offset: 0x000009DB
		private Clipboard()
		{
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0001E799 File Offset: 0x0001C999
		private static bool IsFormatValid(DataObject data)
		{
			return Clipboard.IsFormatValid(data.GetFormats());
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
		internal static bool IsFormatValid(string[] formats)
		{
			if (formats != null && formats.Length <= 4)
			{
				foreach (string a in formats)
				{
					if (!(a == "Text") && !(a == "UnicodeText") && !(a == "System.String") && !(a == "Csv"))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0001E80C File Offset: 0x0001CA0C
		internal static bool IsFormatValid(FORMATETC[] formats)
		{
			if (formats != null && formats.Length <= 4)
			{
				for (int i = 0; i < formats.Length; i++)
				{
					short cfFormat = formats[i].cfFormat;
					if (cfFormat != 1 && cfFormat != 13 && (int)cfFormat != DataFormats.GetFormat("System.String").Id && (int)cfFormat != DataFormats.GetFormat("Csv").Id)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0001E86F File Offset: 0x0001CA6F
		public static void SetDataObject(object data)
		{
			Clipboard.SetDataObject(data, false);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0001E878 File Offset: 0x0001CA78
		public static void SetDataObject(object data, bool copy)
		{
			Clipboard.SetDataObject(data, copy, 10, 100);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0001E888 File Offset: 0x0001CA88
		[UIPermission(SecurityAction.Demand, Clipboard = UIPermissionClipboard.OwnClipboard)]
		public static void SetDataObject(object data, bool copy, int retryTimes, int retryDelay)
		{
			if (Application.OleRequired() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.GetString("ThreadMustBeSTA"));
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (retryTimes < 0)
			{
				throw new ArgumentOutOfRangeException("retryTimes", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"retryTimes",
					retryTimes.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (retryDelay < 0)
			{
				throw new ArgumentOutOfRangeException("retryDelay", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"retryDelay",
					retryDelay.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}));
			}
			DataObject dataObject = null;
			if (!(data is IDataObject))
			{
				dataObject = new DataObject(data);
			}
			bool flag = false;
			try
			{
				IntSecurity.ClipboardRead.Demand();
			}
			catch (SecurityException)
			{
				flag = true;
			}
			if (flag)
			{
				if (dataObject == null)
				{
					dataObject = (data as DataObject);
				}
				if (!Clipboard.IsFormatValid(dataObject))
				{
					throw new SecurityException(SR.GetString("ClipboardSecurityException"));
				}
			}
			if (dataObject != null)
			{
				dataObject.RestrictedFormats = flag;
			}
			int num = retryTimes;
			IntSecurity.UnmanagedCode.Assert();
			try
			{
				int num2;
				do
				{
					if (data is IDataObject)
					{
						num2 = UnsafeNativeMethods.OleSetClipboard((IDataObject)data);
					}
					else
					{
						num2 = UnsafeNativeMethods.OleSetClipboard(dataObject);
					}
					if (num2 != 0)
					{
						if (num == 0)
						{
							Clipboard.ThrowIfFailed(num2);
						}
						num--;
						Thread.Sleep(retryDelay);
					}
				}
				while (num2 != 0);
				if (copy)
				{
					num = retryTimes;
					do
					{
						num2 = UnsafeNativeMethods.OleFlushClipboard();
						if (num2 != 0)
						{
							if (num == 0)
							{
								Clipboard.ThrowIfFailed(num2);
							}
							num--;
							Thread.Sleep(retryDelay);
						}
					}
					while (num2 != 0);
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0001EA28 File Offset: 0x0001CC28
		public static IDataObject GetDataObject()
		{
			IntSecurity.ClipboardRead.Demand();
			if (Application.OleRequired() == ApartmentState.STA)
			{
				return Clipboard.GetDataObject(10, 100);
			}
			if (Application.MessageLoop)
			{
				throw new ThreadStateException(SR.GetString("ThreadMustBeSTA"));
			}
			return null;
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0001EA60 File Offset: 0x0001CC60
		private static IDataObject GetDataObject(int retryTimes, int retryDelay)
		{
			IDataObject dataObject = null;
			int num = retryTimes;
			int num2;
			do
			{
				num2 = UnsafeNativeMethods.OleGetClipboard(ref dataObject);
				if (num2 != 0)
				{
					if (num == 0)
					{
						Clipboard.ThrowIfFailed(num2);
					}
					num--;
					Thread.Sleep(retryDelay);
				}
			}
			while (num2 != 0);
			if (dataObject == null)
			{
				return null;
			}
			if (dataObject is IDataObject && !Marshal.IsComObject(dataObject))
			{
				return (IDataObject)dataObject;
			}
			return new DataObject(dataObject);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0001EAB4 File Offset: 0x0001CCB4
		public static void Clear()
		{
			Clipboard.SetDataObject(new DataObject());
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0001EAC0 File Offset: 0x0001CCC0
		public static bool ContainsAudio()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			return dataObject != null && dataObject.GetDataPresent(DataFormats.WaveAudio, false);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		public static bool ContainsData(string format)
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			return dataObject != null && dataObject.GetDataPresent(format, false);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0001EB04 File Offset: 0x0001CD04
		public static bool ContainsFileDropList()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			return dataObject != null && dataObject.GetDataPresent(DataFormats.FileDrop, true);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0001EB28 File Offset: 0x0001CD28
		public static bool ContainsImage()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			return dataObject != null && dataObject.GetDataPresent(DataFormats.Bitmap, true);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0001EB4C File Offset: 0x0001CD4C
		public static bool ContainsText()
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
			{
				return Clipboard.ContainsText(TextDataFormat.Text);
			}
			return Clipboard.ContainsText(TextDataFormat.UnicodeText);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0001EB7C File Offset: 0x0001CD7C
		public static bool ContainsText(TextDataFormat format)
		{
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			IDataObject dataObject = Clipboard.GetDataObject();
			return dataObject != null && dataObject.GetDataPresent(Clipboard.ConvertToDataFormats(format), false);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0001EBC8 File Offset: 0x0001CDC8
		public static Stream GetAudioStream()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null)
			{
				return dataObject.GetData(DataFormats.WaveAudio, false) as Stream;
			}
			return null;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
		public static object GetData(string format)
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null)
			{
				return dataObject.GetData(format);
			}
			return null;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0001EC14 File Offset: 0x0001CE14
		public static StringCollection GetFileDropList()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			StringCollection stringCollection = new StringCollection();
			if (dataObject != null)
			{
				string[] array = dataObject.GetData(DataFormats.FileDrop, true) as string[];
				if (array != null)
				{
					stringCollection.AddRange(array);
				}
			}
			return stringCollection;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0001EC50 File Offset: 0x0001CE50
		public static Image GetImage()
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null)
			{
				return dataObject.GetData(DataFormats.Bitmap, true) as Image;
			}
			return null;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0001EC79 File Offset: 0x0001CE79
		public static string GetText()
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
			{
				return Clipboard.GetText(TextDataFormat.Text);
			}
			return Clipboard.GetText(TextDataFormat.UnicodeText);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		public static string GetText(TextDataFormat format)
		{
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null)
			{
				string text = dataObject.GetData(Clipboard.ConvertToDataFormats(format), false) as string;
				if (text != null)
				{
					return text;
				}
			}
			return string.Empty;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0001ED01 File Offset: 0x0001CF01
		public static void SetAudio(byte[] audioBytes)
		{
			if (audioBytes == null)
			{
				throw new ArgumentNullException("audioBytes");
			}
			Clipboard.SetAudio(new MemoryStream(audioBytes));
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0001ED1C File Offset: 0x0001CF1C
		public static void SetAudio(Stream audioStream)
		{
			if (audioStream == null)
			{
				throw new ArgumentNullException("audioStream");
			}
			IDataObject dataObject = new DataObject();
			dataObject.SetData(DataFormats.WaveAudio, false, audioStream);
			Clipboard.SetDataObject(dataObject, true);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0001ED54 File Offset: 0x0001CF54
		public static void SetData(string format, object data)
		{
			IDataObject dataObject = new DataObject();
			dataObject.SetData(format, data);
			Clipboard.SetDataObject(dataObject, true);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0001ED78 File Offset: 0x0001CF78
		public static void SetFileDropList(StringCollection filePaths)
		{
			if (filePaths == null)
			{
				throw new ArgumentNullException("filePaths");
			}
			if (filePaths.Count == 0)
			{
				throw new ArgumentException(SR.GetString("CollectionEmptyException"));
			}
			foreach (string text in filePaths)
			{
				try
				{
					string fullPath = Path.GetFullPath(text);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
					throw new ArgumentException(SR.GetString("Clipboard_InvalidPath", new object[]
					{
						text,
						"filePaths"
					}), ex);
				}
			}
			if (filePaths.Count > 0)
			{
				IDataObject dataObject = new DataObject();
				string[] array = new string[filePaths.Count];
				filePaths.CopyTo(array, 0);
				dataObject.SetData(DataFormats.FileDrop, true, array);
				Clipboard.SetDataObject(dataObject, true);
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0001EE6C File Offset: 0x0001D06C
		public static void SetImage(Image image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			IDataObject dataObject = new DataObject();
			dataObject.SetData(DataFormats.Bitmap, true, image);
			Clipboard.SetDataObject(dataObject, true);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0001EEA1 File Offset: 0x0001D0A1
		public static void SetText(string text)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
			{
				Clipboard.SetText(text, TextDataFormat.Text);
				return;
			}
			Clipboard.SetText(text, TextDataFormat.UnicodeText);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0001EED4 File Offset: 0x0001D0D4
		public static void SetText(string text, TextDataFormat format)
		{
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentNullException("text");
			}
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			IDataObject dataObject = new DataObject();
			dataObject.SetData(Clipboard.ConvertToDataFormats(format), false, text);
			Clipboard.SetDataObject(dataObject, true);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0001EF38 File Offset: 0x0001D138
		private static string ConvertToDataFormats(TextDataFormat format)
		{
			switch (format)
			{
			case TextDataFormat.Text:
				return DataFormats.Text;
			case TextDataFormat.UnicodeText:
				return DataFormats.UnicodeText;
			case TextDataFormat.Rtf:
				return DataFormats.Rtf;
			case TextDataFormat.Html:
				return DataFormats.Html;
			case TextDataFormat.CommaSeparatedValue:
				return DataFormats.CommaSeparatedValue;
			default:
				return DataFormats.UnicodeText;
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0001EF84 File Offset: 0x0001D184
		private static void ThrowIfFailed(int hr)
		{
			if (hr != 0)
			{
				ExternalException ex = new ExternalException(SR.GetString("ClipboardOperationFailed"), hr);
				throw ex;
			}
		}
	}
}
