using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Internal;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000213 RID: 531
	[ClassInterface(ClassInterfaceType.None)]
	public class DataObject : IDataObject, IDataObject
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002030 RID: 8240 RVA: 0x000A1601 File Offset: 0x0009F801
		// (set) Token: 0x06002031 RID: 8241 RVA: 0x000A1609 File Offset: 0x0009F809
		internal bool RestrictedFormats { get; set; }

		// Token: 0x06002032 RID: 8242 RVA: 0x000A1612 File Offset: 0x0009F812
		internal DataObject(IDataObject data)
		{
			this.innerData = data;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000A1621 File Offset: 0x0009F821
		internal DataObject(IDataObject data)
		{
			if (data is DataObject)
			{
				this.innerData = (data as IDataObject);
				return;
			}
			this.innerData = new DataObject.OleConverter(data);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000A164A File Offset: 0x0009F84A
		public DataObject()
		{
			this.innerData = new DataObject.DataStore();
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000A1660 File Offset: 0x0009F860
		public DataObject(object data)
		{
			if (data is IDataObject && !Marshal.IsComObject(data))
			{
				this.innerData = (IDataObject)data;
				return;
			}
			if (data is IDataObject)
			{
				this.innerData = new DataObject.OleConverter((IDataObject)data);
				return;
			}
			this.innerData = new DataObject.DataStore();
			this.SetData(data);
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000A16BC File Offset: 0x0009F8BC
		public DataObject(string format, object data) : this()
		{
			this.SetData(format, data);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000A16CC File Offset: 0x0009F8CC
		private IntPtr GetCompatibleBitmap(Bitmap bm)
		{
			IntPtr hbitmap = bm.GetHbitmap();
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			IntPtr handle = UnsafeNativeMethods.CreateCompatibleDC(new HandleRef(null, dc));
			IntPtr handle2 = SafeNativeMethods.SelectObject(new HandleRef(null, handle), new HandleRef(bm, hbitmap));
			IntPtr handle3 = UnsafeNativeMethods.CreateCompatibleDC(new HandleRef(null, dc));
			IntPtr intPtr = SafeNativeMethods.CreateCompatibleBitmap(new HandleRef(null, dc), bm.Size.Width, bm.Size.Height);
			IntPtr handle4 = SafeNativeMethods.SelectObject(new HandleRef(null, handle3), new HandleRef(null, intPtr));
			SafeNativeMethods.BitBlt(new HandleRef(null, handle3), 0, 0, bm.Size.Width, bm.Size.Height, new HandleRef(null, handle), 0, 0, 13369376);
			SafeNativeMethods.SelectObject(new HandleRef(null, handle), new HandleRef(null, handle2));
			SafeNativeMethods.SelectObject(new HandleRef(null, handle3), new HandleRef(null, handle4));
			UnsafeNativeMethods.DeleteCompatibleDC(new HandleRef(null, handle));
			UnsafeNativeMethods.DeleteCompatibleDC(new HandleRef(null, handle3));
			UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			SafeNativeMethods.DeleteObject(new HandleRef(bm, hbitmap));
			return intPtr;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000A17FF File Offset: 0x0009F9FF
		public virtual object GetData(string format, bool autoConvert)
		{
			return this.innerData.GetData(format, autoConvert);
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000A180E File Offset: 0x0009FA0E
		public virtual object GetData(string format)
		{
			return this.GetData(format, true);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000A1818 File Offset: 0x0009FA18
		public virtual object GetData(Type format)
		{
			if (format == null)
			{
				return null;
			}
			return this.GetData(format.FullName);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000A1834 File Offset: 0x0009FA34
		public virtual bool GetDataPresent(Type format)
		{
			return !(format == null) && this.GetDataPresent(format.FullName);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000A185C File Offset: 0x0009FA5C
		public virtual bool GetDataPresent(string format, bool autoConvert)
		{
			return this.innerData.GetDataPresent(format, autoConvert);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000A1878 File Offset: 0x0009FA78
		public virtual bool GetDataPresent(string format)
		{
			return this.GetDataPresent(format, true);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000A188F File Offset: 0x0009FA8F
		public virtual string[] GetFormats(bool autoConvert)
		{
			return this.innerData.GetFormats(autoConvert);
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000A189D File Offset: 0x0009FA9D
		public virtual string[] GetFormats()
		{
			return this.GetFormats(true);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000A18A6 File Offset: 0x0009FAA6
		public virtual bool ContainsAudio()
		{
			return this.GetDataPresent(DataFormats.WaveAudio, false);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000A18B4 File Offset: 0x0009FAB4
		public virtual bool ContainsFileDropList()
		{
			return this.GetDataPresent(DataFormats.FileDrop, true);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000A18C2 File Offset: 0x0009FAC2
		public virtual bool ContainsImage()
		{
			return this.GetDataPresent(DataFormats.Bitmap, true);
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000A18D0 File Offset: 0x0009FAD0
		public virtual bool ContainsText()
		{
			return this.ContainsText(TextDataFormat.UnicodeText);
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000A18D9 File Offset: 0x0009FAD9
		public virtual bool ContainsText(TextDataFormat format)
		{
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			return this.GetDataPresent(DataObject.ConvertToDataFormats(format), false);
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000A190E File Offset: 0x0009FB0E
		public virtual Stream GetAudioStream()
		{
			return this.GetData(DataFormats.WaveAudio, false) as Stream;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000A1924 File Offset: 0x0009FB24
		public virtual StringCollection GetFileDropList()
		{
			StringCollection stringCollection = new StringCollection();
			string[] array = this.GetData(DataFormats.FileDrop, true) as string[];
			if (array != null)
			{
				stringCollection.AddRange(array);
			}
			return stringCollection;
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000A1954 File Offset: 0x0009FB54
		public virtual Image GetImage()
		{
			return this.GetData(DataFormats.Bitmap, true) as Image;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000A1967 File Offset: 0x0009FB67
		public virtual string GetText()
		{
			return this.GetText(TextDataFormat.UnicodeText);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000A1970 File Offset: 0x0009FB70
		public virtual string GetText(TextDataFormat format)
		{
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			string text = this.GetData(DataObject.ConvertToDataFormats(format), false) as string;
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000A19C0 File Offset: 0x0009FBC0
		public virtual void SetAudio(byte[] audioBytes)
		{
			if (audioBytes == null)
			{
				throw new ArgumentNullException("audioBytes");
			}
			this.SetAudio(new MemoryStream(audioBytes));
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000A19DC File Offset: 0x0009FBDC
		public virtual void SetAudio(Stream audioStream)
		{
			if (audioStream == null)
			{
				throw new ArgumentNullException("audioStream");
			}
			this.SetData(DataFormats.WaveAudio, false, audioStream);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000A19FC File Offset: 0x0009FBFC
		public virtual void SetFileDropList(StringCollection filePaths)
		{
			if (filePaths == null)
			{
				throw new ArgumentNullException("filePaths");
			}
			string[] array = new string[filePaths.Count];
			filePaths.CopyTo(array, 0);
			this.SetData(DataFormats.FileDrop, true, array);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000A1A38 File Offset: 0x0009FC38
		public virtual void SetImage(Image image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			this.SetData(DataFormats.Bitmap, true, image);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000A1A55 File Offset: 0x0009FC55
		public virtual void SetText(string textData)
		{
			this.SetText(textData, TextDataFormat.UnicodeText);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000A1A60 File Offset: 0x0009FC60
		public virtual void SetText(string textData, TextDataFormat format)
		{
			if (string.IsNullOrEmpty(textData))
			{
				throw new ArgumentNullException("textData");
			}
			if (!ClientUtils.IsEnumValid(format, (int)format, 0, 4))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			this.SetData(DataObject.ConvertToDataFormats(format), false, textData);
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000A1AB4 File Offset: 0x0009FCB4
		private static string ConvertToDataFormats(TextDataFormat format)
		{
			switch (format)
			{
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

		// Token: 0x06002051 RID: 8273 RVA: 0x000A1AF0 File Offset: 0x0009FCF0
		private static string[] GetDistinctStrings(string[] formats)
		{
			ArrayList arrayList = new ArrayList();
			foreach (string text in formats)
			{
				if (!arrayList.Contains(text))
				{
					arrayList.Add(text);
				}
			}
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000A1B3C File Offset: 0x0009FD3C
		private static string[] GetMappedFormats(string format)
		{
			if (format == null)
			{
				return null;
			}
			if (format.Equals(DataFormats.Text) || format.Equals(DataFormats.UnicodeText) || format.Equals(DataFormats.StringFormat))
			{
				return new string[]
				{
					DataFormats.StringFormat,
					DataFormats.UnicodeText,
					DataFormats.Text
				};
			}
			if (format.Equals(DataFormats.FileDrop) || format.Equals(DataObject.CF_DEPRECATED_FILENAME) || format.Equals(DataObject.CF_DEPRECATED_FILENAMEW))
			{
				return new string[]
				{
					DataFormats.FileDrop,
					DataObject.CF_DEPRECATED_FILENAMEW,
					DataObject.CF_DEPRECATED_FILENAME
				};
			}
			if (format.Equals(DataFormats.Bitmap) || format.Equals(typeof(Bitmap).FullName))
			{
				return new string[]
				{
					typeof(Bitmap).FullName,
					DataFormats.Bitmap
				};
			}
			return new string[]
			{
				format
			};
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000A1C2C File Offset: 0x0009FE2C
		private bool GetTymedUseable(TYMED tymed)
		{
			for (int i = 0; i < DataObject.ALLOWED_TYMEDS.Length; i++)
			{
				if ((tymed & DataObject.ALLOWED_TYMEDS[i]) != TYMED.TYMED_NULL)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000A1C5C File Offset: 0x0009FE5C
		private void GetDataIntoOleStructs(ref FORMATETC formatetc, ref STGMEDIUM medium)
		{
			if (this.GetTymedUseable(formatetc.tymed) && this.GetTymedUseable(medium.tymed))
			{
				string name = DataFormats.GetFormat((int)formatetc.cfFormat).Name;
				if (!this.GetDataPresent(name))
				{
					Marshal.ThrowExceptionForHR(-2147221404);
					return;
				}
				object data = this.GetData(name);
				if ((formatetc.tymed & TYMED.TYMED_HGLOBAL) != TYMED.TYMED_NULL)
				{
					int num = this.SaveDataToHandle(data, name, ref medium);
					if (NativeMethods.Failed(num))
					{
						Marshal.ThrowExceptionForHR(num);
						return;
					}
				}
				else
				{
					if ((formatetc.tymed & TYMED.TYMED_GDI) == TYMED.TYMED_NULL)
					{
						Marshal.ThrowExceptionForHR(-2147221399);
						return;
					}
					if (name.Equals(DataFormats.Bitmap) && data is Bitmap)
					{
						Bitmap bitmap = (Bitmap)data;
						if (bitmap != null)
						{
							medium.unionmember = this.GetCompatibleBitmap(bitmap);
							return;
						}
					}
				}
			}
			else
			{
				Marshal.ThrowExceptionForHR(-2147221399);
			}
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000A1D28 File Offset: 0x0009FF28
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int IDataObject.DAdvise(ref FORMATETC pFormatetc, ADVF advf, IAdviseSink pAdvSink, out int pdwConnection)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				return ((DataObject.OleConverter)this.innerData).OleDataObject.DAdvise(ref pFormatetc, advf, pAdvSink, out pdwConnection);
			}
			pdwConnection = 0;
			return -2147467263;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000A1D5B File Offset: 0x0009FF5B
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		void IDataObject.DUnadvise(int dwConnection)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				((DataObject.OleConverter)this.innerData).OleDataObject.DUnadvise(dwConnection);
				return;
			}
			Marshal.ThrowExceptionForHR(-2147467263);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000A1D8B File Offset: 0x0009FF8B
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int IDataObject.EnumDAdvise(out IEnumSTATDATA enumAdvise)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				return ((DataObject.OleConverter)this.innerData).OleDataObject.EnumDAdvise(out enumAdvise);
			}
			enumAdvise = null;
			return -2147221501;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000A1DBC File Offset: 0x0009FFBC
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		IEnumFORMATETC IDataObject.EnumFormatEtc(DATADIR dwDirection)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				return ((DataObject.OleConverter)this.innerData).OleDataObject.EnumFormatEtc(dwDirection);
			}
			if (dwDirection == DATADIR.DATADIR_GET)
			{
				return new DataObject.FormatEnumerator(this);
			}
			throw new ExternalException(SR.GetString("ExternalException"), -2147467263);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000A1E0C File Offset: 0x000A000C
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int IDataObject.GetCanonicalFormatEtc(ref FORMATETC pformatetcIn, out FORMATETC pformatetcOut)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				return ((DataObject.OleConverter)this.innerData).OleDataObject.GetCanonicalFormatEtc(ref pformatetcIn, out pformatetcOut);
			}
			pformatetcOut = default(FORMATETC);
			return 262448;
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000A1E40 File Offset: 0x000A0040
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		void IDataObject.GetData(ref FORMATETC formatetc, out STGMEDIUM medium)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				((DataObject.OleConverter)this.innerData).OleDataObject.GetData(ref formatetc, out medium);
				return;
			}
			medium = default(STGMEDIUM);
			if (this.GetTymedUseable(formatetc.tymed))
			{
				if ((formatetc.tymed & TYMED.TYMED_HGLOBAL) != TYMED.TYMED_NULL)
				{
					medium.tymed = TYMED.TYMED_HGLOBAL;
					medium.unionmember = UnsafeNativeMethods.GlobalAlloc(8258, 1);
					if (medium.unionmember == IntPtr.Zero)
					{
						throw new OutOfMemoryException();
					}
					try
					{
						((IDataObject)this).GetDataHere(ref formatetc, ref medium);
						return;
					}
					catch
					{
						UnsafeNativeMethods.GlobalFree(new HandleRef(medium, medium.unionmember));
						medium.unionmember = IntPtr.Zero;
						throw;
					}
				}
				medium.tymed = formatetc.tymed;
				((IDataObject)this).GetDataHere(ref formatetc, ref medium);
				return;
			}
			Marshal.ThrowExceptionForHR(-2147221399);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000A1F28 File Offset: 0x000A0128
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		void IDataObject.GetDataHere(ref FORMATETC formatetc, ref STGMEDIUM medium)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				((DataObject.OleConverter)this.innerData).OleDataObject.GetDataHere(ref formatetc, ref medium);
				return;
			}
			this.GetDataIntoOleStructs(ref formatetc, ref medium);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000A1F58 File Offset: 0x000A0158
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int IDataObject.QueryGetData(ref FORMATETC formatetc)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				return ((DataObject.OleConverter)this.innerData).OleDataObject.QueryGetData(ref formatetc);
			}
			if (formatetc.dwAspect != DVASPECT.DVASPECT_CONTENT)
			{
				return -2147221397;
			}
			if (!this.GetTymedUseable(formatetc.tymed))
			{
				return -2147221399;
			}
			if (formatetc.cfFormat == 0)
			{
				return 1;
			}
			if (!this.GetDataPresent(DataFormats.GetFormat((int)formatetc.cfFormat).Name))
			{
				return -2147221404;
			}
			return 0;
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000A1FD5 File Offset: 0x000A01D5
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		void IDataObject.SetData(ref FORMATETC pFormatetcIn, ref STGMEDIUM pmedium, bool fRelease)
		{
			if (this.innerData is DataObject.OleConverter)
			{
				((DataObject.OleConverter)this.innerData).OleDataObject.SetData(ref pFormatetcIn, ref pmedium, fRelease);
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000A2004 File Offset: 0x000A0204
		private int SaveDataToHandle(object data, string format, ref STGMEDIUM medium)
		{
			int result = -2147467259;
			if (data is Stream)
			{
				result = this.SaveStreamToHandle(ref medium.unionmember, (Stream)data);
			}
			else if (format.Equals(DataFormats.Text) || format.Equals(DataFormats.Rtf) || format.Equals(DataFormats.OemText))
			{
				result = this.SaveStringToHandle(medium.unionmember, data.ToString(), false);
			}
			else if (format.Equals(DataFormats.Html))
			{
				if (WindowsFormsUtils.TargetsAtLeast_v4_5)
				{
					result = this.SaveHtmlToHandle(medium.unionmember, data.ToString());
				}
				else
				{
					result = this.SaveStringToHandle(medium.unionmember, data.ToString(), false);
				}
			}
			else if (format.Equals(DataFormats.UnicodeText))
			{
				result = this.SaveStringToHandle(medium.unionmember, data.ToString(), true);
			}
			else if (format.Equals(DataFormats.FileDrop))
			{
				result = this.SaveFileListToHandle(medium.unionmember, (string[])data);
			}
			else if (format.Equals(DataObject.CF_DEPRECATED_FILENAME))
			{
				string[] array = (string[])data;
				result = this.SaveStringToHandle(medium.unionmember, array[0], false);
			}
			else if (format.Equals(DataObject.CF_DEPRECATED_FILENAMEW))
			{
				string[] array2 = (string[])data;
				result = this.SaveStringToHandle(medium.unionmember, array2[0], true);
			}
			else if (format.Equals(DataFormats.Dib) && data is Image)
			{
				result = -2147221399;
			}
			else if (format.Equals(DataFormats.Serializable) || data is ISerializable || (data != null && data.GetType().IsSerializable))
			{
				result = this.SaveObjectToHandle(ref medium.unionmember, data);
			}
			return result;
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000A21A8 File Offset: 0x000A03A8
		private int SaveObjectToHandle(ref IntPtr handle, object data)
		{
			Stream stream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			binaryWriter.Write(DataObject.serializedObjectID);
			DataObject.SaveObjectToHandleSerializer(stream, data);
			return this.SaveStreamToHandle(ref handle, stream);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000A21DC File Offset: 0x000A03DC
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		private static void SaveObjectToHandleSerializer(Stream stream, object data)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(stream, data);
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000A21F8 File Offset: 0x000A03F8
		private int SaveStreamToHandle(ref IntPtr handle, Stream stream)
		{
			if (handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.GlobalFree(new HandleRef(null, handle));
			}
			int num = (int)stream.Length;
			handle = UnsafeNativeMethods.GlobalAlloc(8194, num);
			if (handle == IntPtr.Zero)
			{
				return -2147024882;
			}
			IntPtr intPtr = UnsafeNativeMethods.GlobalLock(new HandleRef(null, handle));
			if (intPtr == IntPtr.Zero)
			{
				return -2147024882;
			}
			try
			{
				byte[] array = new byte[num];
				stream.Position = 0L;
				stream.Read(array, 0, num);
				Marshal.Copy(array, 0, intPtr, num);
			}
			finally
			{
				UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, handle));
			}
			return 0;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000A22B0 File Offset: 0x000A04B0
		private int SaveFileListToHandle(IntPtr handle, string[] files)
		{
			if (files == null)
			{
				return 0;
			}
			if (files.Length < 1)
			{
				return 0;
			}
			if (handle == IntPtr.Zero)
			{
				return -2147024809;
			}
			bool flag = Marshal.SystemDefaultCharSize != 1;
			IntPtr intPtr = IntPtr.Zero;
			int num = 20;
			int num2 = num;
			if (flag)
			{
				for (int i = 0; i < files.Length; i++)
				{
					num2 += (files[i].Length + 1) * 2;
				}
				num2 += 2;
			}
			else
			{
				for (int j = 0; j < files.Length; j++)
				{
					num2 += NativeMethods.Util.GetPInvokeStringLength(files[j]) + 1;
				}
				num2++;
			}
			IntPtr intPtr2 = UnsafeNativeMethods.GlobalReAlloc(new HandleRef(null, handle), num2, 8194);
			if (intPtr2 == IntPtr.Zero)
			{
				return -2147024882;
			}
			IntPtr intPtr3 = UnsafeNativeMethods.GlobalLock(new HandleRef(null, intPtr2));
			if (intPtr3 == IntPtr.Zero)
			{
				return -2147024882;
			}
			intPtr = intPtr3;
			int[] array = new int[5];
			array[0] = num;
			int[] array2 = array;
			if (flag)
			{
				array2[4] = -1;
			}
			Marshal.Copy(array2, 0, intPtr, array2.Length);
			intPtr = (IntPtr)((long)intPtr + (long)num);
			for (int k = 0; k < files.Length; k++)
			{
				if (flag)
				{
					UnsafeNativeMethods.CopyMemoryW(intPtr, files[k], files[k].Length * 2);
					intPtr = (IntPtr)((long)intPtr + (long)(files[k].Length * 2));
					Marshal.Copy(new byte[2], 0, intPtr, 2);
					intPtr = (IntPtr)((long)intPtr + 2L);
				}
				else
				{
					int pinvokeStringLength = NativeMethods.Util.GetPInvokeStringLength(files[k]);
					UnsafeNativeMethods.CopyMemoryA(intPtr, files[k], pinvokeStringLength);
					intPtr = (IntPtr)((long)intPtr + (long)pinvokeStringLength);
					Marshal.Copy(new byte[1], 0, intPtr, 1);
					intPtr = (IntPtr)((long)intPtr + 1L);
				}
			}
			if (flag)
			{
				Marshal.Copy(new char[1], 0, intPtr, 1);
				intPtr = (IntPtr)((long)intPtr + 2L);
			}
			else
			{
				Marshal.Copy(new byte[1], 0, intPtr, 1);
				intPtr = (IntPtr)((long)intPtr + 1L);
			}
			UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr2));
			return 0;
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000A24BC File Offset: 0x000A06BC
		private int SaveStringToHandle(IntPtr handle, string str, bool unicode)
		{
			if (handle == IntPtr.Zero)
			{
				return -2147024809;
			}
			IntPtr intPtr = IntPtr.Zero;
			if (unicode)
			{
				int bytes = str.Length * 2 + 2;
				intPtr = UnsafeNativeMethods.GlobalReAlloc(new HandleRef(null, handle), bytes, 8258);
				if (intPtr == IntPtr.Zero)
				{
					return -2147024882;
				}
				IntPtr intPtr2 = UnsafeNativeMethods.GlobalLock(new HandleRef(null, intPtr));
				if (intPtr2 == IntPtr.Zero)
				{
					return -2147024882;
				}
				char[] array = str.ToCharArray(0, str.Length);
				UnsafeNativeMethods.CopyMemoryW(intPtr2, array, array.Length * 2);
			}
			else
			{
				int num = UnsafeNativeMethods.WideCharToMultiByte(0, 0, str, str.Length, null, 0, IntPtr.Zero, IntPtr.Zero);
				byte[] array2 = new byte[num];
				UnsafeNativeMethods.WideCharToMultiByte(0, 0, str, str.Length, array2, array2.Length, IntPtr.Zero, IntPtr.Zero);
				intPtr = UnsafeNativeMethods.GlobalReAlloc(new HandleRef(null, handle), num + 1, 8258);
				if (intPtr == IntPtr.Zero)
				{
					return -2147024882;
				}
				IntPtr intPtr3 = UnsafeNativeMethods.GlobalLock(new HandleRef(null, intPtr));
				if (intPtr3 == IntPtr.Zero)
				{
					return -2147024882;
				}
				UnsafeNativeMethods.CopyMemory(intPtr3, array2, num);
				Marshal.Copy(new byte[1], 0, (IntPtr)((long)intPtr3 + (long)num), 1);
			}
			if (intPtr != IntPtr.Zero)
			{
				UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr));
			}
			return 0;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000A2628 File Offset: 0x000A0828
		private int SaveHtmlToHandle(IntPtr handle, string str)
		{
			if (handle == IntPtr.Zero)
			{
				return -2147024809;
			}
			IntPtr intPtr = IntPtr.Zero;
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(str);
			intPtr = UnsafeNativeMethods.GlobalReAlloc(new HandleRef(null, handle), bytes.Length + 1, 8258);
			if (intPtr == IntPtr.Zero)
			{
				return -2147024882;
			}
			IntPtr intPtr2 = UnsafeNativeMethods.GlobalLock(new HandleRef(null, intPtr));
			if (intPtr2 == IntPtr.Zero)
			{
				return -2147024882;
			}
			try
			{
				UnsafeNativeMethods.CopyMemory(intPtr2, bytes, bytes.Length);
				Marshal.Copy(new byte[1], 0, (IntPtr)((long)intPtr2 + (long)bytes.Length), 1);
			}
			finally
			{
				UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, intPtr));
			}
			return 0;
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000A26F0 File Offset: 0x000A08F0
		public virtual void SetData(string format, bool autoConvert, object data)
		{
			this.innerData.SetData(format, autoConvert, data);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000A2700 File Offset: 0x000A0900
		public virtual void SetData(string format, object data)
		{
			this.innerData.SetData(format, data);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x000A270F File Offset: 0x000A090F
		public virtual void SetData(Type format, object data)
		{
			this.innerData.SetData(format, data);
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x000A271E File Offset: 0x000A091E
		public virtual void SetData(object data)
		{
			this.innerData.SetData(data);
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x000A272C File Offset: 0x000A092C
		// Note: this type is marked as 'beforefieldinit'.
		static DataObject()
		{
			TYMED[] array = new TYMED[5];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.5349A08D8A4FDDAE8155740A69720675F65FC008).FieldHandle);
			DataObject.ALLOWED_TYMEDS = array;
			DataObject.serializedObjectID = new Guid("FD9EA796-3B13-4370-A679-56106BB288FB").ToByteArray();
		}

		// Token: 0x04000DEC RID: 3564
		private static readonly string CF_DEPRECATED_FILENAME = "FileName";

		// Token: 0x04000DED RID: 3565
		private static readonly string CF_DEPRECATED_FILENAMEW = "FileNameW";

		// Token: 0x04000DEE RID: 3566
		private const int DV_E_FORMATETC = -2147221404;

		// Token: 0x04000DEF RID: 3567
		private const int DV_E_LINDEX = -2147221400;

		// Token: 0x04000DF0 RID: 3568
		private const int DV_E_TYMED = -2147221399;

		// Token: 0x04000DF1 RID: 3569
		private const int DV_E_DVASPECT = -2147221397;

		// Token: 0x04000DF2 RID: 3570
		private const int OLE_E_NOTRUNNING = -2147221499;

		// Token: 0x04000DF3 RID: 3571
		private const int OLE_E_ADVISENOTSUPPORTED = -2147221501;

		// Token: 0x04000DF4 RID: 3572
		private const int DATA_S_SAMEFORMATETC = 262448;

		// Token: 0x04000DF5 RID: 3573
		private static readonly TYMED[] ALLOWED_TYMEDS;

		// Token: 0x04000DF6 RID: 3574
		private IDataObject innerData;

		// Token: 0x04000DF8 RID: 3576
		private static readonly byte[] serializedObjectID;

		// Token: 0x020005C2 RID: 1474
		private class FormatEnumerator : IEnumFORMATETC
		{
			// Token: 0x060059F9 RID: 23033 RVA: 0x0017B2B1 File Offset: 0x001794B1
			public FormatEnumerator(IDataObject parent) : this(parent, parent.GetFormats())
			{
			}

			// Token: 0x060059FA RID: 23034 RVA: 0x0017B2C0 File Offset: 0x001794C0
			public FormatEnumerator(IDataObject parent, FORMATETC[] formats)
			{
				this.formats = new ArrayList();
				base..ctor();
				this.formats.Clear();
				this.parent = parent;
				this.current = 0;
				if (formats != null)
				{
					DataObject dataObject = parent as DataObject;
					if (dataObject != null && dataObject.RestrictedFormats && !Clipboard.IsFormatValid(formats))
					{
						throw new SecurityException(SR.GetString("ClipboardSecurityException"));
					}
					foreach (FORMATETC formatetc in formats)
					{
						FORMATETC formatetc2 = default(FORMATETC);
						formatetc2.cfFormat = formatetc.cfFormat;
						formatetc2.dwAspect = formatetc.dwAspect;
						formatetc2.ptd = formatetc.ptd;
						formatetc2.lindex = formatetc.lindex;
						formatetc2.tymed = formatetc.tymed;
						this.formats.Add(formatetc2);
					}
				}
			}

			// Token: 0x060059FB RID: 23035 RVA: 0x0017B398 File Offset: 0x00179598
			public FormatEnumerator(IDataObject parent, string[] formats)
			{
				this.formats = new ArrayList();
				base..ctor();
				this.parent = parent;
				this.formats.Clear();
				string bitmap = DataFormats.Bitmap;
				string enhancedMetafile = DataFormats.EnhancedMetafile;
				string text = DataFormats.Text;
				string unicodeText = DataFormats.UnicodeText;
				string stringFormat = DataFormats.StringFormat;
				string stringFormat2 = DataFormats.StringFormat;
				if (formats != null)
				{
					DataObject dataObject = parent as DataObject;
					if (dataObject != null && dataObject.RestrictedFormats && !Clipboard.IsFormatValid(formats))
					{
						throw new SecurityException(SR.GetString("ClipboardSecurityException"));
					}
					foreach (string text2 in formats)
					{
						FORMATETC formatetc = default(FORMATETC);
						formatetc.cfFormat = (short)((ushort)DataFormats.GetFormat(text2).Id);
						formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
						formatetc.ptd = IntPtr.Zero;
						formatetc.lindex = -1;
						if (text2.Equals(bitmap))
						{
							formatetc.tymed = TYMED.TYMED_GDI;
						}
						else if (text2.Equals(enhancedMetafile))
						{
							formatetc.tymed = TYMED.TYMED_ENHMF;
						}
						else if (text2.Equals(text) || text2.Equals(unicodeText) || text2.Equals(stringFormat) || text2.Equals(stringFormat2) || text2.Equals(DataFormats.Rtf) || text2.Equals(DataFormats.CommaSeparatedValue) || text2.Equals(DataFormats.FileDrop) || text2.Equals(DataObject.CF_DEPRECATED_FILENAME) || text2.Equals(DataObject.CF_DEPRECATED_FILENAMEW))
						{
							formatetc.tymed = TYMED.TYMED_HGLOBAL;
						}
						else
						{
							formatetc.tymed = TYMED.TYMED_HGLOBAL;
						}
						if (formatetc.tymed != TYMED.TYMED_NULL)
						{
							this.formats.Add(formatetc);
						}
					}
				}
			}

			// Token: 0x060059FC RID: 23036 RVA: 0x0017B548 File Offset: 0x00179748
			public int Next(int celt, FORMATETC[] rgelt, int[] pceltFetched)
			{
				if (this.current < this.formats.Count && celt > 0)
				{
					FORMATETC formatetc = (FORMATETC)this.formats[this.current];
					rgelt[0].cfFormat = formatetc.cfFormat;
					rgelt[0].tymed = formatetc.tymed;
					rgelt[0].dwAspect = DVASPECT.DVASPECT_CONTENT;
					rgelt[0].ptd = IntPtr.Zero;
					rgelt[0].lindex = -1;
					if (pceltFetched != null)
					{
						pceltFetched[0] = 1;
					}
					this.current++;
					return 0;
				}
				if (pceltFetched != null)
				{
					pceltFetched[0] = 0;
				}
				return 1;
			}

			// Token: 0x060059FD RID: 23037 RVA: 0x0017B5F6 File Offset: 0x001797F6
			public int Skip(int celt)
			{
				if (this.current + celt >= this.formats.Count)
				{
					return 1;
				}
				this.current += celt;
				return 0;
			}

			// Token: 0x060059FE RID: 23038 RVA: 0x0017B61E File Offset: 0x0017981E
			public int Reset()
			{
				this.current = 0;
				return 0;
			}

			// Token: 0x060059FF RID: 23039 RVA: 0x0017B628 File Offset: 0x00179828
			public void Clone(out IEnumFORMATETC ppenum)
			{
				FORMATETC[] array = new FORMATETC[this.formats.Count];
				this.formats.CopyTo(array, 0);
				ppenum = new DataObject.FormatEnumerator(this.parent, array);
			}

			// Token: 0x0400394C RID: 14668
			internal IDataObject parent;

			// Token: 0x0400394D RID: 14669
			internal ArrayList formats;

			// Token: 0x0400394E RID: 14670
			internal int current;
		}

		// Token: 0x020005C3 RID: 1475
		private class OleConverter : IDataObject
		{
			// Token: 0x06005A00 RID: 23040 RVA: 0x0017B661 File Offset: 0x00179861
			public OleConverter(IDataObject data)
			{
				this.innerData = data;
			}

			// Token: 0x170015CE RID: 5582
			// (get) Token: 0x06005A01 RID: 23041 RVA: 0x0017B670 File Offset: 0x00179870
			public IDataObject OleDataObject
			{
				get
				{
					return this.innerData;
				}
			}

			// Token: 0x06005A02 RID: 23042 RVA: 0x0017B678 File Offset: 0x00179878
			private object GetDataFromOleIStream(string format)
			{
				FORMATETC formatetc = default(FORMATETC);
				STGMEDIUM stgmedium = default(STGMEDIUM);
				formatetc.cfFormat = (short)((ushort)DataFormats.GetFormat(format).Id);
				formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
				formatetc.lindex = -1;
				formatetc.tymed = TYMED.TYMED_ISTREAM;
				stgmedium.tymed = TYMED.TYMED_ISTREAM;
				if (this.QueryGetDataUnsafe(ref formatetc) != 0)
				{
					return null;
				}
				try
				{
					IntSecurity.UnmanagedCode.Assert();
					try
					{
						this.innerData.GetData(ref formatetc, out stgmedium);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				catch
				{
					return null;
				}
				if (stgmedium.unionmember != IntPtr.Zero)
				{
					UnsafeNativeMethods.IStream stream = (UnsafeNativeMethods.IStream)Marshal.GetObjectForIUnknown(stgmedium.unionmember);
					Marshal.Release(stgmedium.unionmember);
					NativeMethods.STATSTG statstg = new NativeMethods.STATSTG();
					stream.Stat(statstg, 0);
					int num = (int)statstg.cbSize;
					IntPtr intPtr = UnsafeNativeMethods.GlobalAlloc(8258, num);
					IntPtr buf = UnsafeNativeMethods.GlobalLock(new HandleRef(this.innerData, intPtr));
					stream.Read(buf, num);
					UnsafeNativeMethods.GlobalUnlock(new HandleRef(this.innerData, intPtr));
					return this.GetDataFromHGLOBLAL(format, intPtr);
				}
				return null;
			}

			// Token: 0x06005A03 RID: 23043 RVA: 0x0017B7B8 File Offset: 0x001799B8
			private object GetDataFromHGLOBLAL(string format, IntPtr hglobal)
			{
				object result = null;
				if (hglobal != IntPtr.Zero)
				{
					if (format.Equals(DataFormats.Text) || format.Equals(DataFormats.Rtf) || format.Equals(DataFormats.OemText))
					{
						result = this.ReadStringFromHandle(hglobal, false);
					}
					else if (format.Equals(DataFormats.Html))
					{
						if (WindowsFormsUtils.TargetsAtLeast_v4_5)
						{
							result = this.ReadHtmlFromHandle(hglobal);
						}
						else
						{
							result = this.ReadStringFromHandle(hglobal, false);
						}
					}
					else if (format.Equals(DataFormats.UnicodeText))
					{
						result = this.ReadStringFromHandle(hglobal, true);
					}
					else if (format.Equals(DataFormats.FileDrop))
					{
						result = this.ReadFileListFromHandle(hglobal);
					}
					else if (format.Equals(DataObject.CF_DEPRECATED_FILENAME))
					{
						result = new string[]
						{
							this.ReadStringFromHandle(hglobal, false)
						};
					}
					else if (format.Equals(DataObject.CF_DEPRECATED_FILENAMEW))
					{
						result = new string[]
						{
							this.ReadStringFromHandle(hglobal, true)
						};
					}
					else if (!LocalAppContextSwitches.EnableLegacyDangerousClipboardDeserializationMode)
					{
						bool restrictDeserialization = format.Equals(DataFormats.StringFormat) || format.Equals(typeof(Bitmap).FullName) || format.Equals(DataFormats.CommaSeparatedValue) || format.Equals(DataFormats.Dib) || format.Equals(DataFormats.Dif) || format.Equals(DataFormats.Locale) || format.Equals(DataFormats.PenData) || format.Equals(DataFormats.Riff) || format.Equals(DataFormats.SymbolicLink) || format.Equals(DataFormats.Tiff) || format.Equals(DataFormats.WaveAudio) || format.Equals(DataFormats.Bitmap) || format.Equals(DataFormats.EnhancedMetafile) || format.Equals(DataFormats.Palette) || format.Equals(DataFormats.MetafilePict);
						result = this.ReadObjectFromHandle(hglobal, restrictDeserialization);
					}
					else
					{
						result = this.ReadObjectFromHandle(hglobal, false);
					}
					UnsafeNativeMethods.GlobalFree(new HandleRef(null, hglobal));
				}
				return result;
			}

			// Token: 0x06005A04 RID: 23044 RVA: 0x0017B9C4 File Offset: 0x00179BC4
			private object GetDataFromOleHGLOBAL(string format, out bool done)
			{
				done = false;
				FORMATETC formatetc = default(FORMATETC);
				STGMEDIUM stgmedium = default(STGMEDIUM);
				formatetc.cfFormat = (short)((ushort)DataFormats.GetFormat(format).Id);
				formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
				formatetc.lindex = -1;
				formatetc.tymed = TYMED.TYMED_HGLOBAL;
				stgmedium.tymed = TYMED.TYMED_HGLOBAL;
				object result = null;
				if (this.QueryGetDataUnsafe(ref formatetc) == 0)
				{
					try
					{
						IntSecurity.UnmanagedCode.Assert();
						try
						{
							this.innerData.GetData(ref formatetc, out stgmedium);
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						if (stgmedium.unionmember != IntPtr.Zero)
						{
							result = this.GetDataFromHGLOBLAL(format, stgmedium.unionmember);
						}
					}
					catch (DataObject.OleConverter.RestrictedTypeDeserializationException)
					{
						done = true;
					}
					catch
					{
					}
				}
				return result;
			}

			// Token: 0x06005A05 RID: 23045 RVA: 0x0017BA9C File Offset: 0x00179C9C
			private object GetDataFromOleOther(string format)
			{
				FORMATETC formatetc = default(FORMATETC);
				STGMEDIUM stgmedium = default(STGMEDIUM);
				TYMED tymed = TYMED.TYMED_NULL;
				if (format.Equals(DataFormats.Bitmap))
				{
					tymed = TYMED.TYMED_GDI;
				}
				else if (format.Equals(DataFormats.EnhancedMetafile))
				{
					tymed = TYMED.TYMED_ENHMF;
				}
				if (tymed == TYMED.TYMED_NULL)
				{
					return null;
				}
				formatetc.cfFormat = (short)((ushort)DataFormats.GetFormat(format).Id);
				formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
				formatetc.lindex = -1;
				formatetc.tymed = tymed;
				stgmedium.tymed = tymed;
				object result = null;
				if (this.QueryGetDataUnsafe(ref formatetc) == 0)
				{
					try
					{
						IntSecurity.UnmanagedCode.Assert();
						try
						{
							this.innerData.GetData(ref formatetc, out stgmedium);
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
					}
					catch
					{
					}
				}
				if (stgmedium.unionmember != IntPtr.Zero && format.Equals(DataFormats.Bitmap))
				{
					System.Internal.HandleCollector.Add(stgmedium.unionmember, NativeMethods.CommonHandles.GDI);
					Image image = null;
					IntSecurity.ObjectFromWin32Handle.Assert();
					try
					{
						image = Image.FromHbitmap(stgmedium.unionmember);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (image != null)
					{
						Image image2 = image;
						image = (Image)image.Clone();
						SafeNativeMethods.DeleteObject(new HandleRef(null, stgmedium.unionmember));
						image2.Dispose();
					}
					result = image;
				}
				return result;
			}

			// Token: 0x06005A06 RID: 23046 RVA: 0x0017BBF8 File Offset: 0x00179DF8
			private object GetDataFromBoundOleDataObject(string format, out bool done)
			{
				object obj = null;
				done = false;
				try
				{
					obj = this.GetDataFromOleOther(format);
					if (obj == null)
					{
						obj = this.GetDataFromOleHGLOBAL(format, out done);
					}
					if (obj == null && !done)
					{
						obj = this.GetDataFromOleIStream(format);
					}
				}
				catch (Exception ex)
				{
				}
				return obj;
			}

			// Token: 0x06005A07 RID: 23047 RVA: 0x0017BC44 File Offset: 0x00179E44
			private Stream ReadByteStreamFromHandle(IntPtr handle, out bool isSerializedObject)
			{
				IntPtr intPtr = UnsafeNativeMethods.GlobalLock(new HandleRef(null, handle));
				if (intPtr == IntPtr.Zero)
				{
					throw new ExternalException(SR.GetString("ExternalException"), -2147024882);
				}
				Stream result;
				try
				{
					int num = UnsafeNativeMethods.GlobalSize(new HandleRef(null, handle));
					byte[] array = new byte[num];
					Marshal.Copy(intPtr, array, 0, num);
					int num2 = 0;
					if (num > DataObject.serializedObjectID.Length)
					{
						isSerializedObject = true;
						for (int i = 0; i < DataObject.serializedObjectID.Length; i++)
						{
							if (DataObject.serializedObjectID[i] != array[i])
							{
								isSerializedObject = false;
								break;
							}
						}
						if (isSerializedObject)
						{
							num2 = DataObject.serializedObjectID.Length;
						}
					}
					else
					{
						isSerializedObject = false;
					}
					result = new MemoryStream(array, num2, array.Length - num2);
				}
				finally
				{
					UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, handle));
				}
				return result;
			}

			// Token: 0x06005A08 RID: 23048 RVA: 0x0017BD18 File Offset: 0x00179F18
			private object ReadObjectFromHandle(IntPtr handle, bool restrictDeserialization)
			{
				bool flag;
				Stream stream = this.ReadByteStreamFromHandle(handle, out flag);
				object result;
				if (flag)
				{
					result = DataObject.OleConverter.ReadObjectFromHandleDeserializer(stream, restrictDeserialization);
				}
				else
				{
					result = stream;
				}
				return result;
			}

			// Token: 0x06005A09 RID: 23049 RVA: 0x0017BD44 File Offset: 0x00179F44
			private static object ReadObjectFromHandleDeserializer(Stream stream, bool restrictDeserialization)
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				if (restrictDeserialization)
				{
					binaryFormatter.Binder = new DataObject.OleConverter.RestrictiveBinder();
				}
				binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
				return binaryFormatter.Deserialize(stream);
			}

			// Token: 0x06005A0A RID: 23050 RVA: 0x0017BD74 File Offset: 0x00179F74
			private string[] ReadFileListFromHandle(IntPtr hdrop)
			{
				string[] array = null;
				StringBuilder stringBuilder = new StringBuilder(260);
				int num = UnsafeNativeMethods.DragQueryFile(new HandleRef(null, hdrop), -1, null, 0);
				if (num > 0)
				{
					array = new string[num];
					for (int i = 0; i < num; i++)
					{
						int num2 = UnsafeNativeMethods.DragQueryFileLongPath(new HandleRef(null, hdrop), i, stringBuilder);
						if (num2 != 0)
						{
							string text = stringBuilder.ToString(0, num2);
							string fullPath = Path.GetFullPath(text);
							new FileIOPermission(FileIOPermissionAccess.PathDiscovery, fullPath).Demand();
							array[i] = text;
						}
					}
				}
				return array;
			}

			// Token: 0x06005A0B RID: 23051 RVA: 0x0017BDF0 File Offset: 0x00179FF0
			private unsafe string ReadStringFromHandle(IntPtr handle, bool unicode)
			{
				string result = null;
				IntPtr value = UnsafeNativeMethods.GlobalLock(new HandleRef(null, handle));
				try
				{
					if (unicode)
					{
						result = new string((char*)((void*)value));
					}
					else
					{
						result = new string((sbyte*)((void*)value));
					}
				}
				finally
				{
					UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, handle));
				}
				return result;
			}

			// Token: 0x06005A0C RID: 23052 RVA: 0x0017BE4C File Offset: 0x0017A04C
			private string ReadHtmlFromHandle(IntPtr handle)
			{
				string result = null;
				IntPtr source = UnsafeNativeMethods.GlobalLock(new HandleRef(null, handle));
				try
				{
					int num = UnsafeNativeMethods.GlobalSize(new HandleRef(null, handle));
					byte[] array = new byte[num];
					Marshal.Copy(source, array, 0, num);
					result = Encoding.UTF8.GetString(array);
				}
				finally
				{
					UnsafeNativeMethods.GlobalUnlock(new HandleRef(null, handle));
				}
				return result;
			}

			// Token: 0x06005A0D RID: 23053 RVA: 0x0017BEB4 File Offset: 0x0017A0B4
			public virtual object GetData(string format, bool autoConvert)
			{
				bool flag = false;
				object dataFromBoundOleDataObject = this.GetDataFromBoundOleDataObject(format, out flag);
				object obj = dataFromBoundOleDataObject;
				if (!flag && autoConvert && (dataFromBoundOleDataObject == null || dataFromBoundOleDataObject is MemoryStream))
				{
					string[] mappedFormats = DataObject.GetMappedFormats(format);
					if (mappedFormats != null)
					{
						int num = 0;
						while (!flag && num < mappedFormats.Length)
						{
							if (!format.Equals(mappedFormats[num]))
							{
								dataFromBoundOleDataObject = this.GetDataFromBoundOleDataObject(mappedFormats[num], out flag);
								if (!flag && dataFromBoundOleDataObject != null && !(dataFromBoundOleDataObject is MemoryStream))
								{
									obj = null;
									break;
								}
							}
							num++;
						}
					}
				}
				if (obj != null)
				{
					return obj;
				}
				return dataFromBoundOleDataObject;
			}

			// Token: 0x06005A0E RID: 23054 RVA: 0x0017BF32 File Offset: 0x0017A132
			public virtual object GetData(string format)
			{
				return this.GetData(format, true);
			}

			// Token: 0x06005A0F RID: 23055 RVA: 0x0017BF3C File Offset: 0x0017A13C
			public virtual object GetData(Type format)
			{
				return this.GetData(format.FullName);
			}

			// Token: 0x06005A10 RID: 23056 RVA: 0x0000704A File Offset: 0x0000524A
			public virtual void SetData(string format, bool autoConvert, object data)
			{
			}

			// Token: 0x06005A11 RID: 23057 RVA: 0x0017BF4A File Offset: 0x0017A14A
			public virtual void SetData(string format, object data)
			{
				this.SetData(format, true, data);
			}

			// Token: 0x06005A12 RID: 23058 RVA: 0x0017BF55 File Offset: 0x0017A155
			public virtual void SetData(Type format, object data)
			{
				this.SetData(format.FullName, data);
			}

			// Token: 0x06005A13 RID: 23059 RVA: 0x0017BF64 File Offset: 0x0017A164
			public virtual void SetData(object data)
			{
				if (data is ISerializable)
				{
					this.SetData(DataFormats.Serializable, data);
					return;
				}
				this.SetData(data.GetType(), data);
			}

			// Token: 0x06005A14 RID: 23060 RVA: 0x0017BF88 File Offset: 0x0017A188
			[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
			private int QueryGetDataUnsafe(ref FORMATETC formatetc)
			{
				return this.innerData.QueryGetData(ref formatetc);
			}

			// Token: 0x06005A15 RID: 23061 RVA: 0x0017BF88 File Offset: 0x0017A188
			private int QueryGetDataInner(ref FORMATETC formatetc)
			{
				return this.innerData.QueryGetData(ref formatetc);
			}

			// Token: 0x06005A16 RID: 23062 RVA: 0x0017BF96 File Offset: 0x0017A196
			public virtual bool GetDataPresent(Type format)
			{
				return this.GetDataPresent(format.FullName);
			}

			// Token: 0x06005A17 RID: 23063 RVA: 0x0017BFA4 File Offset: 0x0017A1A4
			private bool GetDataPresentInner(string format)
			{
				FORMATETC formatetc = default(FORMATETC);
				formatetc.cfFormat = (short)((ushort)DataFormats.GetFormat(format).Id);
				formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
				formatetc.lindex = -1;
				for (int i = 0; i < DataObject.ALLOWED_TYMEDS.Length; i++)
				{
					formatetc.tymed |= DataObject.ALLOWED_TYMEDS[i];
				}
				int num = this.QueryGetDataUnsafe(ref formatetc);
				return num == 0;
			}

			// Token: 0x06005A18 RID: 23064 RVA: 0x0017C010 File Offset: 0x0017A210
			public virtual bool GetDataPresent(string format, bool autoConvert)
			{
				IntSecurity.ClipboardRead.Demand();
				bool flag = false;
				IntSecurity.UnmanagedCode.Assert();
				try
				{
					flag = this.GetDataPresentInner(format);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (!flag && autoConvert)
				{
					string[] mappedFormats = DataObject.GetMappedFormats(format);
					if (mappedFormats != null)
					{
						for (int i = 0; i < mappedFormats.Length; i++)
						{
							if (!format.Equals(mappedFormats[i]))
							{
								IntSecurity.UnmanagedCode.Assert();
								try
								{
									flag = this.GetDataPresentInner(mappedFormats[i]);
								}
								finally
								{
									CodeAccessPermission.RevertAssert();
								}
								if (flag)
								{
									break;
								}
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x06005A19 RID: 23065 RVA: 0x0017C0AC File Offset: 0x0017A2AC
			public virtual bool GetDataPresent(string format)
			{
				return this.GetDataPresent(format, true);
			}

			// Token: 0x06005A1A RID: 23066 RVA: 0x0017C0B8 File Offset: 0x0017A2B8
			public virtual string[] GetFormats(bool autoConvert)
			{
				IEnumFORMATETC enumFORMATETC = null;
				ArrayList arrayList = new ArrayList();
				try
				{
					enumFORMATETC = this.innerData.EnumFormatEtc(DATADIR.DATADIR_GET);
				}
				catch
				{
				}
				if (enumFORMATETC != null)
				{
					enumFORMATETC.Reset();
					FORMATETC[] array = new FORMATETC[1];
					int[] array2 = new int[]
					{
						1
					};
					while (array2[0] > 0)
					{
						array2[0] = 0;
						try
						{
							enumFORMATETC.Next(1, array, array2);
						}
						catch
						{
						}
						if (array2[0] > 0)
						{
							string name = DataFormats.GetFormat((int)array[0].cfFormat).Name;
							if (autoConvert)
							{
								string[] mappedFormats = DataObject.GetMappedFormats(name);
								for (int i = 0; i < mappedFormats.Length; i++)
								{
									arrayList.Add(mappedFormats[i]);
								}
							}
							else
							{
								arrayList.Add(name);
							}
						}
					}
				}
				string[] array3 = new string[arrayList.Count];
				arrayList.CopyTo(array3, 0);
				return DataObject.GetDistinctStrings(array3);
			}

			// Token: 0x06005A1B RID: 23067 RVA: 0x0017C1A8 File Offset: 0x0017A3A8
			public virtual string[] GetFormats()
			{
				return this.GetFormats(true);
			}

			// Token: 0x0400394F RID: 14671
			internal IDataObject innerData;

			// Token: 0x0200088F RID: 2191
			private class RestrictiveBinder : SerializationBinder
			{
				// Token: 0x060070BD RID: 28861 RVA: 0x0019C78C File Offset: 0x0019A98C
				static RestrictiveBinder()
				{
					AssemblyName assemblyName = new AssemblyName(typeof(Bitmap).Assembly.FullName);
					if (assemblyName != null)
					{
						DataObject.OleConverter.RestrictiveBinder.s_allowedAssemblyName = assemblyName.Name;
						DataObject.OleConverter.RestrictiveBinder.s_allowedToken = assemblyName.GetPublicKeyToken();
					}
				}

				// Token: 0x060070BE RID: 28862 RVA: 0x0019C7E0 File Offset: 0x0019A9E0
				public override Type BindToType(string assemblyName, string typeName)
				{
					if (string.CompareOrdinal(typeName, DataObject.OleConverter.RestrictiveBinder.s_allowedTypeName) == 0)
					{
						AssemblyName assemblyName2 = null;
						try
						{
							assemblyName2 = new AssemblyName(assemblyName);
						}
						catch
						{
						}
						if (assemblyName2 != null && string.CompareOrdinal(assemblyName2.Name, DataObject.OleConverter.RestrictiveBinder.s_allowedAssemblyName) == 0)
						{
							byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
							if (publicKeyToken != null && DataObject.OleConverter.RestrictiveBinder.s_allowedToken != null && publicKeyToken.Length == DataObject.OleConverter.RestrictiveBinder.s_allowedToken.Length)
							{
								bool flag = false;
								for (int i = 0; i < DataObject.OleConverter.RestrictiveBinder.s_allowedToken.Length; i++)
								{
									if (DataObject.OleConverter.RestrictiveBinder.s_allowedToken[i] != publicKeyToken[i])
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									return null;
								}
							}
						}
					}
					throw new DataObject.OleConverter.RestrictedTypeDeserializationException();
				}

				// Token: 0x040043EB RID: 17387
				private static string s_allowedTypeName = typeof(Bitmap).FullName;

				// Token: 0x040043EC RID: 17388
				private static string s_allowedAssemblyName;

				// Token: 0x040043ED RID: 17389
				private static byte[] s_allowedToken;
			}

			// Token: 0x02000890 RID: 2192
			private class RestrictedTypeDeserializationException : Exception
			{
			}
		}

		// Token: 0x020005C4 RID: 1476
		private class DataStore : IDataObject
		{
			// Token: 0x06005A1D RID: 23069 RVA: 0x0017C1CC File Offset: 0x0017A3CC
			public virtual object GetData(string format, bool autoConvert)
			{
				DataObject.DataStore.DataStoreEntry dataStoreEntry = (DataObject.DataStore.DataStoreEntry)this.data[format];
				object obj = null;
				if (dataStoreEntry != null)
				{
					obj = dataStoreEntry.data;
				}
				object obj2 = obj;
				if (autoConvert && (dataStoreEntry == null || dataStoreEntry.autoConvert) && (obj == null || obj is MemoryStream))
				{
					string[] mappedFormats = DataObject.GetMappedFormats(format);
					if (mappedFormats != null)
					{
						for (int i = 0; i < mappedFormats.Length; i++)
						{
							if (!format.Equals(mappedFormats[i]))
							{
								DataObject.DataStore.DataStoreEntry dataStoreEntry2 = (DataObject.DataStore.DataStoreEntry)this.data[mappedFormats[i]];
								if (dataStoreEntry2 != null)
								{
									obj = dataStoreEntry2.data;
								}
								if (obj != null && !(obj is MemoryStream))
								{
									obj2 = null;
									break;
								}
							}
						}
					}
				}
				if (obj2 != null)
				{
					return obj2;
				}
				return obj;
			}

			// Token: 0x06005A1E RID: 23070 RVA: 0x0017C271 File Offset: 0x0017A471
			public virtual object GetData(string format)
			{
				return this.GetData(format, true);
			}

			// Token: 0x06005A1F RID: 23071 RVA: 0x0017C27B File Offset: 0x0017A47B
			public virtual object GetData(Type format)
			{
				return this.GetData(format.FullName);
			}

			// Token: 0x06005A20 RID: 23072 RVA: 0x0017C28C File Offset: 0x0017A48C
			public virtual void SetData(string format, bool autoConvert, object data)
			{
				if (data is Bitmap && format.Equals(DataFormats.Dib))
				{
					if (!autoConvert)
					{
						throw new NotSupportedException(SR.GetString("DataObjectDibNotSupported"));
					}
					format = DataFormats.Bitmap;
				}
				this.data[format] = new DataObject.DataStore.DataStoreEntry(data, autoConvert);
			}

			// Token: 0x06005A21 RID: 23073 RVA: 0x0017C2DD File Offset: 0x0017A4DD
			public virtual void SetData(string format, object data)
			{
				this.SetData(format, true, data);
			}

			// Token: 0x06005A22 RID: 23074 RVA: 0x0017C2E8 File Offset: 0x0017A4E8
			public virtual void SetData(Type format, object data)
			{
				this.SetData(format.FullName, data);
			}

			// Token: 0x06005A23 RID: 23075 RVA: 0x0017C2F7 File Offset: 0x0017A4F7
			public virtual void SetData(object data)
			{
				if (data is ISerializable && !this.data.ContainsKey(DataFormats.Serializable))
				{
					this.SetData(DataFormats.Serializable, data);
				}
				this.SetData(data.GetType(), data);
			}

			// Token: 0x06005A24 RID: 23076 RVA: 0x0017C32C File Offset: 0x0017A52C
			public virtual bool GetDataPresent(Type format)
			{
				return this.GetDataPresent(format.FullName);
			}

			// Token: 0x06005A25 RID: 23077 RVA: 0x0017C33C File Offset: 0x0017A53C
			public virtual bool GetDataPresent(string format, bool autoConvert)
			{
				if (!autoConvert)
				{
					return this.data.ContainsKey(format);
				}
				string[] formats = this.GetFormats(autoConvert);
				for (int i = 0; i < formats.Length; i++)
				{
					if (format.Equals(formats[i]))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06005A26 RID: 23078 RVA: 0x0017C37D File Offset: 0x0017A57D
			public virtual bool GetDataPresent(string format)
			{
				return this.GetDataPresent(format, true);
			}

			// Token: 0x06005A27 RID: 23079 RVA: 0x0017C388 File Offset: 0x0017A588
			public virtual string[] GetFormats(bool autoConvert)
			{
				string[] array = new string[this.data.Keys.Count];
				this.data.Keys.CopyTo(array, 0);
				if (autoConvert)
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < array.Length; i++)
					{
						if (((DataObject.DataStore.DataStoreEntry)this.data[array[i]]).autoConvert)
						{
							string[] mappedFormats = DataObject.GetMappedFormats(array[i]);
							for (int j = 0; j < mappedFormats.Length; j++)
							{
								arrayList.Add(mappedFormats[j]);
							}
						}
						else
						{
							arrayList.Add(array[i]);
						}
					}
					string[] array2 = new string[arrayList.Count];
					arrayList.CopyTo(array2, 0);
					array = DataObject.GetDistinctStrings(array2);
				}
				return array;
			}

			// Token: 0x06005A28 RID: 23080 RVA: 0x0017C43F File Offset: 0x0017A63F
			public virtual string[] GetFormats()
			{
				return this.GetFormats(true);
			}

			// Token: 0x04003950 RID: 14672
			private Hashtable data = new Hashtable(BackCompatibleStringComparer.Default);

			// Token: 0x02000891 RID: 2193
			private class DataStoreEntry
			{
				// Token: 0x060070C1 RID: 28865 RVA: 0x0019C880 File Offset: 0x0019AA80
				public DataStoreEntry(object data, bool autoConvert)
				{
					this.data = data;
					this.autoConvert = autoConvert;
				}

				// Token: 0x040043EE RID: 17390
				public object data;

				// Token: 0x040043EF RID: 17391
				public bool autoConvert;
			}
		}
	}
}
